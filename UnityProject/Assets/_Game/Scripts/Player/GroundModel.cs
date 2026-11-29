using System;
using UnityEngine;

namespace Storky.Player
{
    /// <summary>
    /// Yerde yürüme ve koşma (docs/TEKNIK_TASARIM.md bölüm 5). Saf C#.
    /// Yatay hız ve bakış yönünü hesaplar; yerçekimi ve zıplama dikey hareketi denetleyicidedir.
    /// </summary>
    public sealed class GroundModel
    {
        // Bağımlılık
        private readonly StorkTuning tuning;

        // Durum
        private Vector3 velocity;
        private float idleTime;
        private bool idleVariantFired;

        public Vector3 Velocity => velocity;
        public float Speed => velocity.magnitude;
        public float HeadingDeg { get; private set; }

        // Olay: uzun süre hareketsiz kalınca bir kez tetiklenir (Idle_Variant)
        public event Action IdleVariantDue;

        public GroundModel(StorkTuning tuning)
        {
            this.tuning = tuning;
        }

        // Başlatma

        public void Reset(float headingDeg)
        {
            velocity = Vector3.zero;
            HeadingDeg = Mathf.Repeat(headingDeg, 360f);
            idleTime = 0f;
            idleVariantFired = false;
        }

        // Adım: çubuk kameranın yatay yönüne göre yorumlanır

        public void Step(float dt, GroundInput input, float cameraYawDeg)
        {
            if (dt <= 0f) return;

            // Hedef hız ve yön
            Vector2 move = Vector2.ClampMagnitude(input.move, 1f);
            float yawRad = cameraYawDeg * Mathf.Deg2Rad;
            Vector3 camForward = new Vector3(Mathf.Sin(yawRad), 0f, Mathf.Cos(yawRad));
            Vector3 camRight = new Vector3(camForward.z, 0f, -camForward.x);
            Vector3 wish = camRight * move.x + camForward * move.y;
            float topSpeed = input.run ? tuning.runSpeed : tuning.walkSpeed;
            Vector3 targetVelocity = wish * topSpeed;

            // Hızlanma
            velocity = Vector3.MoveTowards(velocity, targetVelocity, tuning.groundAccel * dt);

            // Dönüş: hareket yönüne
            if (wish.sqrMagnitude > 0.0001f)
            {
                float desired = Mathf.Atan2(wish.x, wish.z) * Mathf.Rad2Deg;
                HeadingDeg = Mathf.Repeat(Mathf.MoveTowardsAngle(HeadingDeg, desired, tuning.groundTurnRate * dt), 360f);
            }

            // Hareketsizlik sayacı
            if (velocity.sqrMagnitude < 0.0001f && wish.sqrMagnitude < 0.0001f)
            {
                idleTime += dt;
                if (!idleVariantFired && idleTime >= tuning.idleVariantDelay)
                {
                    idleVariantFired = true;
                    IdleVariantDue?.Invoke();
                }
            }
            else
            {
                idleTime = 0f;
                idleVariantFired = false;
            }
        }

        // Animator için: klip hızına göre oynatma çarpanı (yürüme ile koşma arasında karışır)

        public float AnimSpeed()
        {
            float speed = Speed;
            if (speed < 0.01f) return 1f;
            float t = Mathf.InverseLerp(tuning.walkSpeed, tuning.runSpeed, speed);
            float clipSpeed = Mathf.Lerp(tuning.walkClipSpeed, tuning.runClipSpeed, t);
            return speed / Mathf.Max(0.0001f, clipSpeed);
        }
    }
}
