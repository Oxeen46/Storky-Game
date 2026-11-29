using Storky.Player;
using UnityEngine;

namespace Storky.World
{
    /// <summary>Son kayıtlı güvenli nokta (checkpoint).</summary>
    public struct CheckpointPoint
    {
        public Vector3 position;
        public Quaternion rotation;
        public bool inThermal;
        public bool valid;
    }

    /// <summary>Son güvenli noktayı tutar ve yeniden doğmayı bildirir. Çağıran StorkController'dır.</summary>
    public class CheckpointService : MonoBehaviour
    {
        // Ayarlar

        [SerializeField] private float stillSeconds = 1f;

        // Durum

        private float stillTimer;
        private bool stillRecorded;

        public static CheckpointService Instance { get; private set; }
        public CheckpointPoint LastPoint { get; private set; }

        // Yaşam döngüsü

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        // Kayıt

        public void Register(Vector3 pos, Quaternion rot, bool inThermal)
        {
            LastPoint = new CheckpointPoint
            {
                position = pos,
                rotation = rot,
                inThermal = inThermal,
                valid = true
            };
        }

        /// <summary>
        /// Her karede çağrılır. stillOnStatic: leylek statik yüzeyde (su hariç, normal y > 0,8) ve hareketsiz.
        /// 1 sn kesintisiz durursa nokta bir kez kaydedilir; durum bozulunca sayaç sıfırlanır.
        /// </summary>
        public void NotifyStill(Vector3 pos, Quaternion rot, bool stillOnStatic, float dt)
        {
            if (!stillOnStatic)
            {
                stillTimer = 0f;
                stillRecorded = false;
                return;
            }

            if (stillRecorded) return;

            stillTimer += dt;
            if (stillTimer >= stillSeconds)
            {
                stillRecorded = true;
                Register(pos, rot, false);
            }
        }

        // Yeniden doğma

        /// <summary>Son noktayı döndürür ve Respawn olayını tetikler. Nokta yoksa valid = false.</summary>
        public CheckpointPoint Respawn()
        {
            CheckpointPoint point = LastPoint;
            stillTimer = 0f;
            stillRecorded = false;
            StorkEvents.RaiseRespawn();
            return point;
        }
    }
}
