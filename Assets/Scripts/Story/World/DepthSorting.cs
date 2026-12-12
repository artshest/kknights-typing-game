using UnityEngine;

namespace KK.Story.World
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class DepthSorting : MonoBehaviour
    {
        private SpriteRenderer _visual;

        private void Awake() => _visual = GetComponent<SpriteRenderer>();

        private void LateUpdate()
        {
            // Опорная точка спрайта находится у ног или основания объекта.
            _visual.sortingOrder = -Mathf.RoundToInt(transform.position.y * 16);
        }
    }
}
