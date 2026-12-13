using UnityEngine;

namespace SirrineProgramming.VRMenu
{
    /// <summary>Keeps a physics ray target aligned with a resized uGUI button.</summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class MenuButtonColliderSync : MonoBehaviour
    {
        private RectTransform rectTransform;
        private BoxCollider boxCollider;

        private void Awake() => Cache();
        private void OnEnable() => Sync();
        private void OnValidate() => Sync();
        private void LateUpdate() => Sync();

        private void Cache()
        {
            if (rectTransform == null) rectTransform = transform as RectTransform;
            if (boxCollider == null) boxCollider = GetComponent<BoxCollider>();
        }

        private void Sync()
        {
            Cache();
            if (rectTransform == null || boxCollider == null) return;
            Rect rect = rectTransform.rect;
            boxCollider.size = new Vector3(Mathf.Max(1f, rect.width), Mathf.Max(1f, rect.height), Mathf.Max(1f, boxCollider.size.z));
            boxCollider.center = Vector3.zero;
        }
    }
}
