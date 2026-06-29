using UnityEngine;

namespace Alchemist.Core
{
    public static class GameLayers
    {
        public const string Player = "Player";
        public const string Enemy = "Enemy";
        public const string Projectile = "Projectile";
        public const string Pickup = "Pickup";

        public static int PlayerMask => LayerMask.GetMask(Player);
        public static int EnemyMask => LayerMask.GetMask(Enemy);
        public static int PickupMask => LayerMask.GetMask(Pickup);
    }
}
