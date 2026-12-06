using Furtardew.Core;
using Furtardew.Items;
using UnityEngine;

namespace Furtardew.Farming
{
    [CreateAssetMenu(menuName = "Furtardew/Farming/Crop Database", fileName = "DB_Crops")]
    public sealed class CropDatabaseSO : RegistrySO<CropDataSO>
    {
        public bool TryGetBySeed(ItemDataSO seed, out CropDataSO crop)
        {
            for (int i = 0; i < Entries.Count; i++)
            {
                if (Entries[i] != null && Entries[i].SeedItem == seed)
                {
                    crop = Entries[i];
                    return true;
                }
            }
            crop = null;
            return false;
        }
    }
}
