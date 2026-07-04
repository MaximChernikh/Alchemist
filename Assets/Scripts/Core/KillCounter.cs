using System;

namespace Alchemist.Core
{
    public class KillCounter : UnityEngine.MonoBehaviour
    {
        public int Count { get; private set; }

        public event Action<int> OnKillCountChanged;

        public void RegisterKill()
        {
            Count++;
            OnKillCountChanged?.Invoke(Count);
        }

        public void Reset()
        {
            Count = 0;
            OnKillCountChanged?.Invoke(Count);
        }
    }
}
