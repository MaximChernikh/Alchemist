using UnityEngine;
using UnityEngine.EventSystems;

namespace Alchemist.UI
{
    public class UIHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private Vector3 startScale = Vector3.one;
        private Vector3 targetScale = Vector3.one;

        private void Awake()
        {
            startScale = transform.localScale;
            targetScale = startScale;
        }

        private void OnEnable()
        {
            transform.localScale = startScale;
            targetScale = startScale;
        }

        private void Update()
        {
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * 12f);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            targetScale = startScale * 1.05f;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetScale = startScale;
        }
    }
}
