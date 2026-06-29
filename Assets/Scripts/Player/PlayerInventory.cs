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

        public void AddIngredient(IngredientType type)
        {
            ingredientCounts[(int)type]++;
            OnIngredientsChanged?.Invoke();
        }

        public bool HasAny(IngredientType type) => ingredientCounts[(int)type] > 0;
    }
}
