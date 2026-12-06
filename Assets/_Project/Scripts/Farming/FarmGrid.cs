using System;
using System.Collections.Generic;
using Furtardew.Core;
using UnityEngine;

namespace Furtardew.Farming
{
    /// <summary>
    /// Pure farm simulation: till → plant → water → grow (only on watered days) → harvest.
    /// Out-of-season crops wither when the season changes.
    /// </summary>
    public sealed class FarmGrid
    {
        private readonly Dictionary<Vector2Int, FarmPlot> _plots = new Dictionary<Vector2Int, FarmPlot>();
        private readonly RegistrySO<CropDataSO> _crops;

        public FarmGrid(RegistrySO<CropDataSO> crops)
        {
            _crops = crops;
        }

        public event Action<FarmPlot> PlotChanged;

        public IReadOnlyDictionary<Vector2Int, FarmPlot> Plots => _plots;

        public void AddArableCell(Vector2Int cell, FarmZone zone)
        {
            if (!_plots.ContainsKey(cell))
            {
                _plots.Add(cell, new FarmPlot(cell, zone));
            }
        }

        public bool TryGetPlot(Vector2Int cell, out FarmPlot plot) => _plots.TryGetValue(cell, out plot);

        public FarmActionResult Till(Vector2Int cell)
        {
            if (!_plots.TryGetValue(cell, out FarmPlot plot)) return FarmActionResult.NotArable;
            if (plot.IsTilled) return FarmActionResult.AlreadyTilled;
            plot.IsTilled = true;
            PlotChanged?.Invoke(plot);
            return FarmActionResult.Ok;
        }

        public FarmActionResult Plant(Vector2Int cell, CropDataSO crop, Season season)
        {
            if (!_plots.TryGetValue(cell, out FarmPlot plot)) return FarmActionResult.NotArable;
            if (!plot.IsTilled) return FarmActionResult.NotTilled;
            if (plot.HasCrop) return FarmActionResult.Occupied;
            if (!crop.GrowsIn(season)) return FarmActionResult.WrongSeason;
            plot.Crop = crop;
            plot.DaysGrown = 0;
            plot.IsWithered = false;
            PlotChanged?.Invoke(plot);
            return FarmActionResult.Ok;
        }

        public FarmActionResult Water(Vector2Int cell)
        {
            if (!_plots.TryGetValue(cell, out FarmPlot plot)) return FarmActionResult.NotArable;
            if (!plot.IsTilled) return FarmActionResult.NotTilled;
            if (plot.IsWatered) return FarmActionResult.AlreadyWatered;
            plot.IsWatered = true;
            PlotChanged?.Invoke(plot);
            return FarmActionResult.Ok;
        }

        /// <summary>Harvests a mature crop. Regrowing crops roll back to their regrow stage.</summary>
        public FarmActionResult Harvest(Vector2Int cell, IRandomSource random, out CropDataSO crop, out int yield)
        {
            crop = null;
            yield = 0;
            if (!_plots.TryGetValue(cell, out FarmPlot plot)) return FarmActionResult.NotArable;
            if (!plot.HasCrop) return FarmActionResult.Empty;
            if (plot.IsWithered) return FarmActionResult.Withered;
            if (!plot.Crop.IsMature(plot.DaysGrown)) return FarmActionResult.NotReady;

            crop = plot.Crop;
            yield = random.Range(crop.YieldMin, crop.YieldMax + 1);
            if (crop.RegrowDays > 0)
            {
                plot.DaysGrown = Mathf.Max(0, crop.TotalGrowthDays - crop.RegrowDays);
            }
            else
            {
                plot.ClearCrop();
            }
            PlotChanged?.Invoke(plot);
            return FarmActionResult.Ok;
        }

        public FarmActionResult ClearPlot(Vector2Int cell)
        {
            if (!_plots.TryGetValue(cell, out FarmPlot plot)) return FarmActionResult.NotArable;
            if (!plot.HasCrop) return FarmActionResult.Empty;
            plot.ClearCrop();
            PlotChanged?.Invoke(plot);
            return FarmActionResult.Ok;
        }

        /// <summary>Overnight growth. <paramref name="nextSeason"/> is the season of the day about to start.</summary>
        public void AdvanceDay(Season nextSeason)
        {
            foreach (FarmPlot plot in _plots.Values)
            {
                bool changed = plot.IsWatered;
                if (plot.HasCrop && !plot.IsWithered)
                {
                    if (plot.IsWatered && !plot.Crop.IsMature(plot.DaysGrown))
                    {
                        plot.DaysGrown++;
                        changed = true;
                    }
                    if (!plot.Crop.GrowsIn(nextSeason))
                    {
                        plot.IsWithered = true;
                        changed = true;
                    }
                }
                plot.IsWatered = false;
                if (changed)
                {
                    PlotChanged?.Invoke(plot);
                }
            }
        }

        public List<FarmPlotSaveData> Capture()
        {
            var list = new List<FarmPlotSaveData>(_plots.Count);
            foreach (FarmPlot plot in _plots.Values)
            {
                if (!plot.IsTilled && !plot.HasCrop)
                {
                    continue;
                }
                list.Add(new FarmPlotSaveData
                {
                    x = plot.Cell.x,
                    y = plot.Cell.y,
                    tilled = plot.IsTilled,
                    watered = plot.IsWatered,
                    cropId = plot.HasCrop ? plot.Crop.Id : string.Empty,
                    daysGrown = plot.DaysGrown,
                    withered = plot.IsWithered,
                });
            }
            return list;
        }

        public void Restore(List<FarmPlotSaveData> data)
        {
            foreach (FarmPlot plot in _plots.Values)
            {
                plot.IsTilled = false;
                plot.IsWatered = false;
                plot.ClearCrop();
            }
            for (int i = 0; i < data.Count; i++)
            {
                FarmPlotSaveData entry = data[i];
                if (!_plots.TryGetValue(new Vector2Int(entry.x, entry.y), out FarmPlot plot))
                {
                    continue;
                }
                plot.IsTilled = entry.tilled;
                plot.IsWatered = entry.watered;
                if (!string.IsNullOrEmpty(entry.cropId) && _crops.TryGet(entry.cropId, out CropDataSO crop))
                {
                    plot.Crop = crop;
                    plot.DaysGrown = entry.daysGrown;
                    plot.IsWithered = entry.withered;
                }
            }
            foreach (FarmPlot plot in _plots.Values)
            {
                PlotChanged?.Invoke(plot);
            }
        }
    }
}
