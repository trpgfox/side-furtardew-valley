using Furtardew.Core;
using Furtardew.Items;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Furtardew.Farming
{
    [CreateAssetMenu(menuName = "Furtardew/Farming/Crop", fileName = "CROP_")]
    public sealed class CropDataSO : IdentifiedSO
    {
        [SerializeField] private ItemDataSO _seedItem;
        [SerializeField] private ItemDataSO _harvestItem;
        [Tooltip("Watered days needed to leave each growth stage.")]
        [SerializeField] private int[] _stageDays = { 1, 2, 2 };
        [SerializeField] private SeasonMask _seasons = SeasonMask.Spring | SeasonMask.Summer;
        [SerializeField, Min(1)] private int _yieldMin = 1;
        [SerializeField, Min(1)] private int _yieldMax = 2;
        [Tooltip("0 = single harvest. Otherwise days to regrow after harvest.")]
        [SerializeField, Min(0)] private int _regrowDays;
        [Tooltip("Counts toward the military grain quota (군량미 할당량) when grown on official plots.")]
        [SerializeField] private bool _isQuotaCrop;

        [Header("Visuals")]
        [SerializeField] private TileBase[] _stageTiles;
        [SerializeField] private TileBase _harvestableTile;
        [SerializeField] private TileBase _witheredTile;

        public ItemDataSO SeedItem => _seedItem;
        public ItemDataSO HarvestItem => _harvestItem;
        public SeasonMask Seasons => _seasons;
        public int YieldMin => _yieldMin;
        public int YieldMax => Mathf.Max(_yieldMin, _yieldMax);
        public int RegrowDays => _regrowDays;
        public bool IsQuotaCrop => _isQuotaCrop;
        public bool IsContraband => _harvestItem != null && _harvestItem.IsContraband;
        public int StageCount => _stageDays.Length;
        public TileBase HarvestableTile => _harvestableTile;
        public TileBase WitheredTile => _witheredTile;

        public int TotalGrowthDays
        {
            get
            {
                int total = 0;
                for (int i = 0; i < _stageDays.Length; i++)
                {
                    total += _stageDays[i];
                }
                return total;
            }
        }

        public bool GrowsIn(Season season) => _seasons.Contains(season);

        public bool IsMature(int daysGrown) => daysGrown >= TotalGrowthDays;

        /// <summary>Growth stage index for <paramref name="daysGrown"/>; equals <see cref="StageCount"/> when mature.</summary>
        public int GetStage(int daysGrown)
        {
            int cumulative = 0;
            for (int i = 0; i < _stageDays.Length; i++)
            {
                cumulative += _stageDays[i];
                if (daysGrown < cumulative)
                {
                    return i;
                }
            }
            return _stageDays.Length;
        }

        public TileBase GetTile(int daysGrown, bool withered)
        {
            if (withered)
            {
                return _witheredTile;
            }
            int stage = GetStage(daysGrown);
            if (stage >= _stageDays.Length)
            {
                return _harvestableTile;
            }
            return _stageTiles != null && stage < _stageTiles.Length ? _stageTiles[stage] : null;
        }
    }
}
