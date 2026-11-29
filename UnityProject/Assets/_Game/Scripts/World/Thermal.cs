using System;
using System.Collections.Generic;
using UnityEngine;

namespace Storky.World
{
    /// <summary>Termik örneği: kaldırma (m/s) ve içeride olup olmadığı.</summary>
    public struct ThermalSample
    {
        public float lift;
        public bool inside;
    }

    /// <summary>
    /// Dikey silindir termik. Taban nesnenin konumudur. Giriş denetimi StorkController'dan
    /// TrySample ile yapılır; checkpoint kaydını da controller çağırır.
    /// </summary>
    public class Thermal : MonoBehaviour
    {
        // Profil sabitleri (TEKNIK_TASARIM bölüm 7)

        public const float LiftCenter = 5f;
        public const float LiftEdge = 3f;
        public const float TopFade = 10f;

        // Ayarlar

        [SerializeField] private float radius = 10f;
        [SerializeField] private float height = 50f;

        // Statik kayıt

        private static readonly List<Thermal> Active = new List<Thermal>();

        /// <summary>Controller, termiğe girişte RaiseEntered ile bildirir.</summary>
        public static event Action<Thermal> Entered;

        // Çalışma zamanı

        private GameObject visualRoot;

        public float Radius => radius;
        public float Height => height;

        // Yaşam döngüsü

        private void Awake()
        {
            BuildVisuals();
        }

        private void OnEnable()
        {
            if (!Active.Contains(this)) Active.Add(this);
        }

        private void OnDisable()
        {
            Active.Remove(this);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Active.Clear();
            Entered = null;
        }

        // Saf hesap

        /// <summary>Merkezde 5, kenarda 3 m/s (doğrusal); üst 10 m'de 0'a söner; dışarıda 0.</summary>
        public static ThermalSample Evaluate(Vector3 pos, Vector3 thermalBase, float radius, float height)
        {
            ThermalSample none = default;
            if (radius <= 0f || height <= 0f) return none;

            float dy = pos.y - thermalBase.y;
            if (dy < 0f || dy > height) return none;

            float dx = pos.x - thermalBase.x;
            float dz = pos.z - thermalBase.z;
            float distSqr = dx * dx + dz * dz;
            if (distSqr > radius * radius) return none;

            float t = Mathf.Sqrt(distSqr) / radius;
            float lift = Mathf.Lerp(LiftCenter, LiftEdge, t);

            float fadeLen = Mathf.Min(TopFade, height);
            float remaining = height - dy;
            if (remaining < fadeLen) lift *= remaining / fadeLen;

            return new ThermalSample { lift = lift, inside = true };
        }

        // Sorgu

        /// <summary>Etkin tüm termikleri tarar; en güçlü kaldırmayı döndürür.</summary>
        public static bool TrySample(Vector3 pos, out float lift)
        {
            return TrySample(pos, out lift, out _);
        }

        public static bool TrySample(Vector3 pos, out float lift, out Thermal thermal)
        {
            lift = 0f;
            thermal = null;
            bool found = false;

            for (int i = 0; i < Active.Count; i++)
            {
                Thermal candidate = Active[i];
                ThermalSample s = Evaluate(pos, candidate.transform.position, candidate.radius, candidate.height);
                if (!s.inside) continue;

                if (!found || s.lift > lift)
                {
                    lift = s.lift;
                    thermal = candidate;
                    found = true;
                }
            }

            return found;
        }

        public static void RaiseEntered(Thermal thermal)
        {
            Entered?.Invoke(thermal);
        }

        // Görsel (yer tutucu)

        private void BuildVisuals()
        {
            visualRoot = new GameObject("ThermalVisuals");
            visualRoot.transform.SetParent(transform, false);

            BuildParticles();
            BuildCloud();
        }

        private void BuildParticles()
        {
            GameObject go = new GameObject("Particles");
            go.transform.SetParent(visualRoot.transform, false);

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            float rise = LiftCenter;
            float life = Mathf.Max(1f, height / rise);

            ParticleSystem.MainModule main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.duration = 5f;
            main.startLifetime = life;
            main.startSpeed = rise;
            main.startSize = 0.35f;
            main.startColor = new Color(1f, 1f, 1f, 0.35f);
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.maxParticles = 200;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 20f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = radius;
            shape.rotation = new Vector3(-90f, 0f, 0f);

            ParticleSystemRenderer rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = CreateMaterial(new Color(1f, 1f, 1f, 0.35f));

            ps.Play();
        }

        private void BuildCloud()
        {
            GameObject cloud = new GameObject("CloudPlaceholder");
            cloud.transform.SetParent(visualRoot.transform, false);
            cloud.transform.localPosition = new Vector3(0f, height, 0f);

            Mesh mesh = CreateOctahedron();
            Material mat = CreateMaterial(new Color(1f, 1f, 1f, 1f));

            Vector3[] offsets = { Vector3.zero, new Vector3(0.6f, -0.1f, 0.2f), new Vector3(-0.5f, -0.05f, -0.3f) };
            float[] scales = { 1f, 0.7f, 0.8f };

            for (int i = 0; i < offsets.Length; i++)
            {
                GameObject part = new GameObject("CloudPart" + i);
                part.transform.SetParent(cloud.transform, false);
                part.transform.localPosition = offsets[i] * radius;
                part.transform.localScale = new Vector3(radius * scales[i], radius * 0.4f * scales[i], radius * scales[i]);
                part.AddComponent<MeshFilter>().sharedMesh = mesh;
                part.AddComponent<MeshRenderer>().sharedMaterial = mat;
            }
        }

        private static Material CreateMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Hidden/InternalErrorShader");

            Material mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            return mat;
        }

        private static Mesh CreateOctahedron()
        {
            Mesh mesh = new Mesh { name = "ThermalCloudOctahedron" };
            Vector3[] v =
            {
                Vector3.up, Vector3.down, Vector3.right, Vector3.left, Vector3.forward, Vector3.back
            };
            int[] t =
            {
                0, 4, 2,  0, 3, 4,  0, 5, 3,  0, 2, 5,
                1, 2, 4,  1, 4, 3,  1, 3, 5,  1, 5, 2
            };
            mesh.vertices = v;
            mesh.triangles = t;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        // Gizmo

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.8f);
            Vector3 b = transform.position;
            Vector3 top = b + Vector3.up * height;
            int segments = 24;

            Vector3 prevB = b + new Vector3(radius, 0f, 0f);
            Vector3 prevT = top + new Vector3(radius, 0f, 0f);
            for (int i = 1; i <= segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                Vector3 off = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
                Gizmos.DrawLine(prevB, b + off);
                Gizmos.DrawLine(prevT, top + off);
                if (i % 6 == 0) Gizmos.DrawLine(b + off, top + off);
                prevB = b + off;
                prevT = top + off;
            }
        }
    }
}
