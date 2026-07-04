using System.Collections.Generic;
using UnityEngine;

namespace Alchemist.Enemies
{
    public static class EnemyRegistry
    {
        static readonly List<Transform> enemies = new();

        public static IReadOnlyList<Transform> All => enemies;

        public static void Register(Transform enemy)
        {
            if (enemy != null && !enemies.Contains(enemy))
                enemies.Add(enemy);
        }

        public static void Unregister(Transform enemy)
        {
            enemies.Remove(enemy);
        }

        public static void Clear()
        {
            enemies.Clear();
        }
    }
}
