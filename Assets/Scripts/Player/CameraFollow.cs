using UnityEngine;

namespace Alchemist.Player
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector3 offset = new(0f, 0f, -10f);
        [SerializeField] float smoothSpeed = 8f;

        private float shakeTime;
        private float shakeAmount;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void Shake(float duration, float amount)
        {
            if (duration > shakeTime)
                shakeTime = duration;
            if (amount > shakeAmount)
                shakeAmount = amount;
        }

        void LateUpdate()
        {
            if (target == null)
                return;

            var desired = target.position + offset;
            var pos = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);

            if (shakeTime > 0f)
            {
                shakeTime -= Time.deltaTime;
                var randOffset = Random.insideUnitCircle * shakeAmount;
                pos += new Vector3(randOffset.x, randOffset.y, 0f);
            }
            else
            {
                shakeAmount = 0f;
            }

            transform.position = pos;
        }
    }
}
