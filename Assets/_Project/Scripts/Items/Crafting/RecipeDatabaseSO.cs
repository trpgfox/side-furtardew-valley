using Furtardew.Core;
using UnityEngine;

namespace Furtardew.Items
{
    [CreateAssetMenu(menuName = "Furtardew/Items/Recipe Database", fileName = "DB_Recipes")]
    public sealed class RecipeDatabaseSO : RegistrySO<RecipeDataSO>
    {
    }
}
