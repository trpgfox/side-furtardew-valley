using System;
using UnityEngine;

namespace Furtardew.Farming
{
    /// <summary>Runtime state of a single arable cell. Mutated only by <see cref="FarmGrid"/>.</summary>
    public sealed class FarmPlot
    {
        public FarmPlot(Vector2Int cell, FarmZone zone)
        {
            Cell = cell;
            Zone = zone;
        }

        public Vector2Int Cell { get; }
        public FarmZone Zone { get; }
        public bool IsTilled { get; internal set; }
        public bool IsWatered { get; internal set; }
        public CropDataSO Crop { get; internal set; }
        public int DaysGrown { get; internal set; }
        public bool IsWithered { get; internal set; }

        public bool HasCrop => Crop != null;
        public bool IsHarvestable => HasCrop && !IsWithered && Crop.IsMature(DaysGrown);

        internal void ClearCrop()
        {
            Crop = null;
            DaysGrown = 0;
            IsWithered = false;
        }
    }

    [Serializable]
    public sealed class FarmPlotSaveData
    {
        public int x;
        public int y;
        public bool tilled;
        public bool watered;
        public string cropId;
        public int daysGrown;
        public bool withered;
    }
}
