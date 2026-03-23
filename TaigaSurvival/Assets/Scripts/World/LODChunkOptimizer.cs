using UnityEngine;

namespace TaigaSurvival.World
{
    public class LODChunkOptimizer : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private float disableDistance = 400f;

        private Renderer[] cachedRenderers;

        private void Awake() => cachedRenderers = GetComponentsInChildren<Renderer>(true);

        private void Update()
        {
            if (player == null) return;
            float distance = Vector3.Distance(transform.position, player.position);
            bool visible = distance <= disableDistance;
            foreach (var r in cachedRenderers)
                if (r != null) r.enabled = visible;
        }
    }
}
