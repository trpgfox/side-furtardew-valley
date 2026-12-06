using System;
using System.Collections.Generic;
using Furtardew.Core;
using Furtardew.Items;
using Furtardew.Survival;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Furtardew.Farming
{
    /// <summary>
    /// Scene adapter for the farm: builds the <see cref="FarmGrid"/> from tilemaps, exposes player
    /// actions (till/plant/water/harvest), renders soil/crop tiles and runs the farming day step.
    /// </summary>
    public sealed class TileGridManager : MonoBehaviour, IDayCycleListener, ISaveable
    {
        private const string SaveKeyValue = "farming.grid";

        [SerializeField] private GameManager _game;
        [SerializeField] private TimeScheduleManager _time;
        [SerializeField] private PlayerSurvival _player;
        [SerializeField] private InventoryHolder _pockets;
        [SerializeField] private CropDatabaseSO _crops;
        [SerializeField] private FarmingConfigSO _config;

        [Header("Tilemaps")]
        [Tooltip("Any tile here marks an arable cell.")]
        [SerializeField] private Tilemap _arableTilemap;
        [Tooltip("Any tile here marks an arable cell as a hidden (secret) plot.")]
        [SerializeField] private Tilemap _hiddenZoneTilemap;
        [SerializeField] private Tilemap _soilTilemap;
        [SerializeField] private Tilemap _cropTilemap;
        [SerializeField] private TileBase _tilledSoilTile;
        [SerializeField] private TileBase _wateredSoilTile;

        private readonly QuotaLedger _ledger = new QuotaLedger();
        private FarmGrid _grid;

        public event Action<HarvestReport> Harvested;
        public event Action<QuotaLedger> QuotaChanged;

        public FarmGrid Grid => _grid;
        public QuotaLedger Quota => _ledger;
        public int DayCycleOrder => DayCycleOrders.Farming;
        public string SaveKey => SaveKeyValue;

        private void Awake()
        {
            _grid = new FarmGrid(_crops);
            ScanArableCells();
            _ledger.Reset(_config.DailyQuota);
        }

        private void OnEnable()
        {
            _grid.PlotChanged += RenderPlot;
            if (_time != null) _time.Register(this);
        }

        private void OnDisable()
        {
            _grid.PlotChanged -= RenderPlot;
            if (_time != null) _time.Unregister(this);
        }

        public Vector2Int WorldToCell(Vector3 worldPosition)
        {
            Vector3Int cell = _arableTilemap.WorldToCell(worldPosition);
            return new Vector2Int(cell.x, cell.y);
        }

        public FarmActionResult Till(Vector2Int cell) => RunAction(cell, _config.TillMinutes, () => _grid.Till(cell));

        public FarmActionResult Water(Vector2Int cell) => RunAction(cell, _config.WaterMinutes, () => _grid.Water(cell));

        public FarmActionResult Plant(Vector2Int cell, ItemDataSO seed)
        {
            if (!_crops.TryGetBySeed(seed, out CropDataSO crop)) return FarmActionResult.NotASeed;
            Inventory pockets = _pockets.Inventory;
            if (!pockets.Contains(seed)) return FarmActionResult.MissingSeed;

            FarmActionResult result = RunAction(cell, _config.PlantMinutes, () => _grid.Plant(cell, crop, _time.Now.Season));
            if (result == FarmActionResult.Ok)
            {
                pockets.TryRemove(seed, 1);
            }
            return result;
        }

        public HarvestReport Harvest(Vector2Int cell, bool attemptSkim)
        {
            if (!CanWork(cell, out FarmActionResult denied))
            {
                return HarvestReport.Failed(denied);
            }

            HarvestReport report = FarmingRules.Harvest(
                _grid,
                cell,
                attemptSkim,
                _time.CurrentPhase.Surveillance.DifficultyModifier(),
                _config,
                _ledger,
                _pockets.Inventory,
                _player.SkillChecks,
                _player.Stats,
                _game.Random);

            if (report.Result == FarmActionResult.Ok)
            {
                _time.Spend(_config.HarvestMinutes);
                Harvested?.Invoke(report);
                QuotaChanged?.Invoke(_ledger);
            }
            return report;
        }

        public void OnDayEnding(in DayEndContext context)
        {
            FarmingRules.ApplyQuotaShortfall(_ledger, _config, _player.Stats);
            _grid.AdvanceDay(context.NextDaySeason);
        }

        public void OnDayStarted(GameTime now)
        {
            _ledger.Reset(_config.DailyQuota);
            QuotaChanged?.Invoke(_ledger);
        }

        public string CaptureState() => JsonUtility.ToJson(new FarmSaveData
        {
            plots = _grid.Capture(),
            quotaTarget = _ledger.Target,
            quotaSubmitted = _ledger.Submitted,
        });

        public void RestoreState(string json)
        {
            FarmSaveData data = JsonUtility.FromJson<FarmSaveData>(json);
            _grid.Restore(data.plots);
            _ledger.Restore(data.quotaTarget, data.quotaSubmitted);
            QuotaChanged?.Invoke(_ledger);
        }

        private bool CanWork(Vector2Int cell, out FarmActionResult denied)
        {
            if (!_grid.TryGetPlot(cell, out FarmPlot plot))
            {
                denied = FarmActionResult.NotArable;
                return false;
            }
            if (!FarmingRules.IsWorkAllowed(plot.Zone, _time.CurrentPhase))
            {
                denied = FarmActionResult.ActivityForbidden;
                return false;
            }
            denied = FarmActionResult.Ok;
            return true;
        }

        private FarmActionResult RunAction(Vector2Int cell, int minutes, Func<FarmActionResult> action)
        {
            if (!CanWork(cell, out FarmActionResult denied))
            {
                return denied;
            }
            FarmActionResult result = action();
            if (result == FarmActionResult.Ok)
            {
                _time.Spend(minutes);
            }
            return result;
        }

        private void ScanArableCells()
        {
            if (_arableTilemap == null)
            {
                return;
            }
            BoundsInt bounds = _arableTilemap.cellBounds;
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                for (int y = bounds.yMin; y < bounds.yMax; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    if (!_arableTilemap.HasTile(cell))
                    {
                        continue;
                    }
                    bool hidden = _hiddenZoneTilemap != null && _hiddenZoneTilemap.HasTile(cell);
                    _grid.AddArableCell(new Vector2Int(x, y), hidden ? FarmZone.Hidden : FarmZone.Official);
                }
            }
        }

        private void RenderPlot(FarmPlot plot)
        {
            var cell = new Vector3Int(plot.Cell.x, plot.Cell.y, 0);
            if (_soilTilemap != null)
            {
                TileBase soil = plot.IsWatered ? _wateredSoilTile : plot.IsTilled ? _tilledSoilTile : null;
                _soilTilemap.SetTile(cell, soil);
            }
            if (_cropTilemap != null)
            {
                _cropTilemap.SetTile(cell, plot.HasCrop ? plot.Crop.GetTile(plot.DaysGrown, plot.IsWithered) : null);
            }
        }

        [Serializable]
        private sealed class FarmSaveData
        {
            public List<FarmPlotSaveData> plots = new List<FarmPlotSaveData>();
            public int quotaTarget;
            public int quotaSubmitted;
        }
    }
}
