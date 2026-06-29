using Alchemist.Player;
using UnityEngine;

namespace Alchemist.Pickups
{
    public class XPPickup : MonoBehaviour
    {
        [SerializeField] int xpValue = 3;
        [SerializeField] float magnetRadius = 2.5f;
        [SerializeField] float magnetSpeed = 8f;
        [SerializeField] float collectRadius = 0.35f;

        Transform player;

        public void SetValue(int value) => xpValue = value;

        void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        void Update()
        {
            if (Core.GameManager.Instance != null && !Core.GameManager.Instance.IsPlaying)
                return;

            if (player == null)
                return;

            var toPlayer = player.position - transform.position;
            var dist = toPlayer.magnitude;

            if (dist <= collectRadius)
            {
                if (player.TryGetComponent<PlayerXP>(out var xp))
                    xp.AddXp(xpValue);
                Destroy(gameObject);
                return;
            }

            if (dist <= magnetRadius)
                transform.position += toPlayer.normalized * (magnetSpeed * Time.deltaTime);
        }
    }
}
