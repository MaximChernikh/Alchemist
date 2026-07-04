using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Pickups
{
    public abstract class PickupBase : MonoBehaviour
    {
        [SerializeField] float magnetRadius = 2.5f;
        [SerializeField] float magnetSpeed = 8f;
        [SerializeField] float collectRadius = 0.35f;

        protected Transform player;

        /// <summary>
        /// If true, pickup is active during Hub state as well as Playing.
        /// Override in subclass to allow hub collection (e.g. ingredients).
        /// </summary>
        protected virtual bool ActiveInHub => false;

        protected virtual void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        protected virtual void Update()
        {
            var gm = GameManager.Instance;
            if (gm != null && !gm.IsPlaying && !(ActiveInHub && gm.IsHub))
                return;

            if (player == null)
                return;

            var toPlayer = player.position - transform.position;
            var dist = toPlayer.magnitude;

            if (dist <= collectRadius)
            {
                if (OnCollected(player))
                {
                    Destroy(gameObject);
                }
                return;
            }

            if (dist <= magnetRadius && CanMagnetize)
                transform.position += toPlayer.normalized * (magnetSpeed * Time.deltaTime);
        }

        protected virtual bool CanMagnetize => true;

        protected abstract bool OnCollected(Transform playerTransform);
    }
}
