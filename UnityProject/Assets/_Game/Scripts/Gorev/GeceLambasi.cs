using System.Collections.Generic;
using UnityEngine;

// Gece görevlerinde kundağın ve teslimat kapısının başındaki sıcak ışık. Dış mekân gölgelendiricisi (Dunya.shader) tek güneşle çalışır;
// en çok dört lamba ona genel değerle verilir; daha çoksa kameraya en yakın dördü yanar.
public class GeceLambasi : MonoBehaviour
{
    const int enCok = 4;
    static readonly int idYer = Shader.PropertyToID("_StorkyLambaYer"), idGuc = Shader.PropertyToID("_StorkyLambaGuc");
    static readonly List<GeceLambasi> acik = new List<GeceLambasi>();
    static readonly Vector4[] yerler = new Vector4[enCok];
    static readonly float[] gucler = new float[enCok];

    public float guc = 1f, menzil = 10f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Sifirla()
    {
        acik.Clear();
        Yolla();
    }

    void OnEnable() => acik.Add(this);

    void Start() => Yolla();

    static float sonrakiSira;
    void Update()
    {
        if (acik.Count <= enCok || Time.unscaledTime < sonrakiSira) return;
        sonrakiSira = Time.unscaledTime + 0.2f;
        if (Camera.main == null) return;
        Vector3 k = Camera.main.transform.position;
        acik.Sort((a, b) => (b.transform.position - k).sqrMagnitude.CompareTo((a.transform.position - k).sqrMagnitude));
        Yolla();
    }

    void OnDisable()
    {
        acik.Remove(this);
        Yolla();
    }

    static void Yolla()
    {
        for (int i = 0; i < enCok; i++)
        {
            GeceLambasi l = i < acik.Count ? acik[acik.Count - 1 - i] : null;
            Vector3 p = l != null ? l.transform.position : Vector3.zero;
            yerler[i] = new Vector4(p.x, p.y, p.z, l != null ? l.menzil : 1f);
            gucler[i] = l != null ? l.guc : 0f;
        }
        Shader.SetGlobalVectorArray(idYer, yerler);
        Shader.SetGlobalFloatArray(idGuc, gucler);
    }
}
