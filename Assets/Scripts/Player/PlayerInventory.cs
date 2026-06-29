using System;
using Alchemist.Progression;
using UnityEngine;

namespace Alchemist.Player
{
    public class PlayerInventory : MonoBehaviour
    {
        readonly int[] ingredientCounts = new int[3];

        public event Action OnIngredientsChanged;

        public int GetCount(IngredientType type) => ingredientCounts[(int)type];

        public void AddIngredient(IngredientType type, int amount = 1)
        {
            if (amount <= 0)
                return;

            ingredientCounts[(int)type] += amount;
            OnIngredientsChanged?.Invoke();
        }

        public bool HasAny(IngredientType type) => ingredientCounts[(int)type] > 0;

        public bool HasAtLeast(IngredientType type, int amount) => ingredientCounts[(int)type] >= amount;

        public bool TryConsume(IngredientType type, int amount = 1)
        {
            if (!HasAtLeast(type, amount))
                return false;

            ingredientCounts[(int)type] -= amount;
            OnIngredientsChanged?.Invoke();
            return true;
        }

        public void GiveStarterPack()
        {
            ingredientCounts[(int)IngredientType.Herb] = 3;
            ingredientCounts[(int)IngredientType.Crystal] = 2;
            ingredientCounts[(int)IngredientType.Essence] = 2;
            OnIngredientsChanged?.Invoke();
        }
    }
}
