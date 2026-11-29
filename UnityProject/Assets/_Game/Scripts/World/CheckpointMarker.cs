using UnityEngine;

namespace Storky.World
{
    /// <summary>Sahneye elle konan başlangıç noktası; CheckpointService'e kaydolur.</summary>
    public class CheckpointMarker : MonoBehaviour
    {
        // Yaşam döngüsü

        private void Start()
        {
            CheckpointService service = CheckpointService.Instance;
            if (service == null) service = FindFirstObjectByType<CheckpointService>();
            if (service == null)
            {
                Debug.LogWarning("CheckpointMarker: sahnede CheckpointService yok.", this);
                return;
            }

            service.Register(transform.position, transform.rotation, false);
        }

        // Gizmo

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.5f, 0.5f);
            Gizmos.DrawRay(transform.position, transform.forward * 1.5f);
        }
    }
}
