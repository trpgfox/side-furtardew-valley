using System;
using System.IO;
using UnityEngine;

namespace Furtardew.Core
{
    /// <summary>
    /// Composition root for the session: owns the shared RNG, the save system and the top-level
    /// game state. Systems receive it through a serialized reference (no static singleton).
    /// </summary>
    [DefaultExecutionOrder(ExecutionOrder)]
    public sealed class GameManager : MonoBehaviour, ISaveable
    {
        public const int ExecutionOrder = -1000;
        private const string SaveKeyValue = "core.game";
        private const string SaveFolder = "saves";

        [Tooltip("0 = random seed per session.")]
        [SerializeField] private uint _seed;
        [SerializeField] private TimeScheduleManager _time;
        [SerializeField] private string _defaultSlot = "slot0";
        [SerializeField] private bool _loadOnStart;

        private XorShiftRandom _random;
        private SaveSystem _saves;
        private GameState _state = GameState.Boot;

        /// <summary>(previous, current)</summary>
        public event Action<GameState, GameState> StateChanged;

        public IRandomSource Random => RandomInternal;
        public SaveSystem Saves => _saves ??= new SaveSystem(new FileSaveStorage(Path.Combine(Application.persistentDataPath, SaveFolder)));
        public GameState State => _state;
        public TimeScheduleManager TimeSchedule => _time;
        public string SaveKey => SaveKeyValue;

        private XorShiftRandom RandomInternal => _random ??= new XorShiftRandom(_seed != 0 ? _seed : (uint)Environment.TickCount);

        private void Start()
        {
            RegisterSceneSaveables();
            if (_loadOnStart)
            {
                Saves.TryLoad(_defaultSlot);
            }
            ChangeState(GameState.Playing);
        }

        public void ChangeState(GameState next)
        {
            if (next == _state)
            {
                return;
            }
            GameState previous = _state;
            _state = next;

            if (_time != null)
            {
                if (next == GameState.Playing)
                {
                    _time.Resume(this);
                }
                else
                {
                    _time.Pause(this);
                }
            }
            StateChanged?.Invoke(previous, next);
        }

        public void SaveGame() => Saves.Save(_defaultSlot);

        public bool LoadGame() => Saves.TryLoad(_defaultSlot);

        public string CaptureState() => JsonUtility.ToJson(new GameSaveData { rngState = RandomInternal.State });

        public void RestoreState(string json)
        {
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);
            RandomInternal.State = data.rngState;
        }

        private void RegisterSceneSaveables()
        {
            MonoBehaviour[] behaviours = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Saves.Register(this);
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is ISaveable saveable && !ReferenceEquals(saveable, this))
                {
                    Saves.Register(saveable);
                }
            }
        }

        [Serializable]
        private sealed class GameSaveData
        {
            public uint rngState;
        }
    }
}
