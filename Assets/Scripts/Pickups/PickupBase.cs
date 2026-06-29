using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Pickups
{
    public abstract class PickupBase : MonoBehaviour
    {
        [SerializeField] float magnetRadius = 2.5f;
        [SerializeField] float magnetSpeed = 8f;
        [SerializeField] float collectRadius = 0.35f;

        Transform player;

        protected virtual void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        protected virtual void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            if (player == null)
                return;

            var toPlayer = player.position - transform.position;
            var dist = toPlayer.magnitude;

            if (dist <= collectRadius)
            {
                OnCollected(player);
                Destroy(gameObject);
                return;
            }

            if (dist <= magnetRadius)
                transform.position += toPlayer.normalized * (magnetSpeed * Time.deltaTime);
        }

        protected abstract void OnCollected(Transform playerTransform);
    }
}
