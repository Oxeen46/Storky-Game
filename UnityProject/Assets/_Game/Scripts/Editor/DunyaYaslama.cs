using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Dizimden sonraki son düzeltme (Oturum 36): plan 2B ölçüyle çalışır, burada gerçek çarpışmayla yaslanır.
    //   Duvar eşyası (fener, çeşme): düz bir duvar parçasına değene kadar itilir. Merdiven duvara eğik yaslanır.
    //   Gruplu eşya (varil, küp, balya, çuval): 1 m'den dar boşluk kapanır; leylek araya düşüp sıkışmaz (hata notu 23, 79).
    // DunyaDizici her bölgeden sonra çağırır; tekrar çalışması sonucu değiştirmez.
    public static class DunyaYaslama
    {
        // ==================== Ayarlar ====================

        static readonly string[] duvarEsyasi = { "DuvarFeneri", "DuvarCesmesi" };
        static readonly string[] gruplu = { "Fici", "ZeytinKupu", "SamanBalyasi", "UnCuvali" };
        const float duvarArama = 2.2f, cesmeArama = 8f, merdivenEgimi = 15f, darAralik = 1f, pay = 0.02f, enAzOynama = 0.04f;
        const float gecmeYuksekligi = 2000f;     // geçici görünüş kopyaları dünyanın üstünde durur, ışınlara karışmaz
        const int yonSayisi = 36;

        // ==================== Uygulama ====================

        public static string AcikBolgeler()
        {
            if (Application.isPlaying) return "Play modunda çalışmaz.";
            int f = 0, g = 0, sahne = 0;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i); if (!s.isLoaded || !s.path.Contains("/Bolgeler/")) continue;
                var (a, b) = Uygula(s); f += a; g += b;
                if (a + b > 0) { EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s); sahne++; }
            }
            return f + " duvar eşyası yaslandı, " + g + " gruplu eşya yanaştırıldı, " + sahne + " sahne kaydedildi.";
        }

        public static (int duvar, int grup) Uygula(Scene sahne)
        {
            Physics.SyncTransforms();
            int duvar = 0, grup = 0;
            foreach (GameObject kok in sahne.GetRootGameObjects())
                foreach (Transform tur in kok.transform)
                    foreach (Transform esya in tur.Cast<Transform>().ToList())
                    {
                        if (duvarEsyasi.Any(a => esya.name.StartsWith(a, StringComparison.Ordinal))) { if (DuvaraYasla(esya)) duvar++; }
                        else if (esya.name.StartsWith("Merdiven", StringComparison.Ordinal)) { if (MerdivenYasla(esya)) duvar++; }
                        else if (gruplu.Any(a => esya.name.StartsWith(a, StringComparison.Ordinal))) { if (Yanastir(esya)) grup++; }
                    }
            GorunusleriSil();
            return (duvar, grup);
        }

        // ==================== Duvar ====================

        // Fener ve çeşme: önünde engel olmayan düz duvar parçası, olduğu yerden yana doğru en az kayarak aranır
        // (kuş evinde kapının üstündeki saçak duvar değildir)
        static bool DuvaraYasla(Transform t)
        {
            var r = t.GetComponentInChildren<Renderer>(); if (r == null) return false;
            bool cesme = t.name.StartsWith("DuvarCesmesi", StringComparison.Ordinal);
            Vector3 ileri = new Vector3(t.forward.x, 0f, t.forward.z).normalized, orta = r.bounds.center;
            Vector3 yari = Vector3.Scale(r.localBounds.extents, r.transform.lossyScale);   // modelin kendi ölçüsü; dönük kutu yanıltır
            Vector3 yan = Vector3.zero, yon = Vector3.zero; float uzak = 0f;
            if (!cesme) { if (!DuvarBul(t, orta, ileri, yari, duvarArama, 3f, out yan, out yon, out uzak)) { UnityEngine.Object.DestroyImmediate(t.gameObject); return true; } }   // duvarsız fener havada kalmaz, kalkar
            else
            {
                // çeşme: zaten duvardaysa kalır, değilse en yakın çıplak duvara gider ve sırtını ona döner
                float en = float.MaxValue;
                for (int i = 0; i < 12; i++)
                    if (DuvarBul(t, orta, Quaternion.Euler(0f, i * 15f, 0f) * ileri, yari, cesmeArama, 3f, out Vector3 y1, out Vector3 y2, out float u) && u + y1.magnitude < en - 0.01f) { en = u + y1.magnitude; yan = y1; yon = y2; uzak = u; }
                if (en == float.MaxValue) return false;
            }
            Vector3 fark = yan + yon * (uzak - yari.z); if (fark.magnitude < enAzOynama) return false;
            if (cesme)
            {
                if (Zemin(orta, out float z0) && Zemin(orta + fark, out float z1)) fark.y += z1 - z0;
                t.RotateAround(orta, Vector3.up, Vector3.SignedAngle(ileri, -yon, Vector3.up));
            }
            t.position += fark; Physics.SyncTransforms(); return true;
        }

        // Merdiven: üst ucu duvara değecek kadar eğilir (hata notu 68)
        static bool MerdivenYasla(Transform t)
        {
            var r = t.GetComponentInChildren<Renderer>(); if (r == null || Mathf.Abs(Mathf.DeltaAngle(0f, t.eulerAngles.x)) > 2f) return false;
            Vector3 ileri = new Vector3(t.forward.x, 0f, t.forward.z).normalized; Vector3 yari = Vector3.Scale(r.localBounds.extents, r.transform.lossyScale);
            if (!DuvarBul(t, r.bounds.center, ileri, yari, 4f, 4f, out Vector3 yan, out Vector3 yon, out float uzak)) return false;
            float acik = yari.y * 2f * Mathf.Sin(merdivenEgimi * Mathf.Deg2Rad) + yari.z;
            Vector3 yeni = t.position + yan + yon * (uzak - acik);
            if (Zemin(t.position + Vector3.up, out float y0) && Zemin(yeni + Vector3.up, out float y1)) yeni.y += y1 - y0;
            t.SetPositionAndRotation(yeni, Quaternion.LookRotation(yon) * Quaternion.Euler(merdivenEgimi, 0f, 0f)); Physics.SyncTransforms(); return true;
        }

        // Eşyanın ortası ve kenarları aynı uzaklıkta, dik bir yüzeye değmeli
        static bool DuvarBul(Transform t, Vector3 orta, Vector3 ileri, Vector3 yari, float arama, float enCokYan, out Vector3 yan, out Vector3 yon, out float uzak)
        {
            bool kucuk = yari.y < 0.5f;   // fener: kapı kasası ve söve de elenir; boylu eşyada evin alt pervazı serbest
            Vector3 sag = Vector3.Cross(Vector3.up, ileri); yan = yon = Vector3.zero; uzak = 0f;
            for (int i = 0; i * 0.15f <= enCokYan; i++)
                foreach (float isaret in i == 0 ? new[] { 1f } : new[] { 1f, -1f })
                {
                    yan = sag * (i * 0.15f * isaret); float en = float.MaxValue;
                    foreach (Vector3 y in new[] { -ileri, ileri })
                        if (DuzDuvar(t, orta + yan, y, sag * yari.x, Vector3.up * yari.y * (kucuk ? 0.9f : 0.5f), arama, kucuk ? 0.04f : 0.3f, out float d) && d < en) { en = d; yon = y; }
                    if (en < float.MaxValue) { uzak = en; return true; }
                }
            return false;
        }

        static bool DuzDuvar(Transform t, Vector3 orta, Vector3 yon, Vector3 sag, Vector3 ust, float arama, float puruz, out float uzak)
        {
            uzak = 0f; float az = float.MaxValue, cok = 0f;
            sag *= 1.4f;   // panjur ve kapı çerçevesine pay
            foreach (Vector3 p in new[] { Vector3.zero, sag, -sag, ust, -ust, sag + ust, sag - ust, ust - sag, -ust - sag })
            {
                RaycastHit en = default; bool var_ = false;
                // başlangıç biraz geriden: eşya duvara ya da saçağa gömülü olabilir
                foreach (RaycastHit h in Physics.RaycastAll(orta + p - yon * 0.5f, yon, arama + 0.5f, ~0, QueryTriggerInteraction.Ignore))
                    if (!h.transform.IsChildOf(t) && !Arazi(h.collider) && (!var_ || h.distance < en.distance)) { en = h; var_ = true; }
                if (!var_ || Mathf.Abs(en.normal.y) > 0.2f || Vector3.Dot(-en.normal, yon) < 0.75f || !BinaMi(en.transform)) return false;
                if (!CiplakMi(en, yon)) return false;
                az = Mathf.Min(az, en.distance - 0.5f); cok = Mathf.Max(cok, en.distance - 0.5f);
            }
            uzak = az; return cok - az < puruz;
        }

        // Pencere, panjur ve kapı çarpışmada yoktur: görünen yüzey çarpışmayla aynı yerdeyse duvar çıplaktır
        static readonly Dictionary<Transform, List<MeshCollider>> gorunusler = new Dictionary<Transform, List<MeshCollider>>();

        static bool CiplakMi(RaycastHit h, Vector3 yon)
        {
            Transform bina = h.transform; while (bina.parent != null && !BinaTuru(bina.parent)) bina = bina.parent;
            if (!gorunusler.TryGetValue(bina, out List<MeshCollider> L))
            {
                gorunusler[bina] = L = new List<MeshCollider>();
                foreach (MeshFilter f in bina.GetComponentsInChildren<MeshFilter>())
                {
                    if (f.sharedMesh == null || f.GetComponent<MeshRenderer>() == null) continue;
                    // geçici kopya: yalnız Collider.Raycast ile sorulur, bölge bitince silinir
                    var g = new GameObject("GeciciGorunus") { hideFlags = HideFlags.HideAndDontSave };
                    g.transform.SetPositionAndRotation(f.transform.position + Vector3.up * gecmeYuksekligi, f.transform.rotation); g.transform.localScale = f.transform.lossyScale;
                    var c = g.AddComponent<MeshCollider>(); c.sharedMesh = f.sharedMesh; L.Add(c);
                }
                Physics.SyncTransforms();
            }
            var isin = new Ray(h.point - yon * 0.5f + Vector3.up * gecmeYuksekligi, yon); float en = float.MaxValue;
            foreach (var c in L) if (c.Raycast(isin, out RaycastHit g, 1.5f)) en = Mathf.Min(en, g.distance);
            return Mathf.Abs(en - 0.5f) < 0.03f;
        }

        static void GorunusleriSil()
        {
            foreach (var L in gorunusler.Values) foreach (var c in L) if (c != null) UnityEngine.Object.DestroyImmediate(c.gameObject);
            gorunusler.Clear();
        }

        static bool BinaTuru(Transform t) => t.name == "Evler" || t.name == "Yapilar";

        static bool BinaMi(Transform t)
        {
            for (; t != null; t = t.parent) if (BinaTuru(t)) return true;
            return false;
        }

        // ==================== Gruplu eşya ====================

        static bool Yanastir(Transform t)
        {
            var kendi = t.GetComponentsInChildren<Collider>().Where(c => !c.isTrigger).ToList(); if (kendi.Count == 0) return false;
            Bounds k = kendi[0].bounds; foreach (var c in kendi) k.Encapsulate(c.bounds);
            Vector3 orta = new Vector3(k.center.x, k.min.y + Mathf.Min(0.35f, k.extents.y), k.center.z);
            if (!Zemin(k.center, out float y0) || k.min.y - y0 > 0.4f) return false;   // yerde durmayan (arabada, tezgâhta) oynamaz

            float menzil = Mathf.Max(k.extents.x, k.extents.z) * 1.5f + darAralik;
            float en = float.MaxValue; Vector3 yon = Vector3.zero;
            for (int i = 0; i < yonSayisi; i++)
            {
                Vector3 y = Quaternion.Euler(0f, i * 360f / yonSayisi, 0f) * Vector3.forward;
                foreach (RaycastHit h in Physics.RaycastAll(orta, y, menzil, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (h.transform.IsChildOf(t) || Arazi(h.collider)) continue;
                    // karşı yüzeyden geriye: aradaki gerçek boşluk
                    float bosluk = float.MaxValue;
                    foreach (var c in kendi) if (c.Raycast(new Ray(h.point, -y), out RaycastHit g, menzil)) bosluk = Mathf.Min(bosluk, g.distance);
                    if (bosluk < en) { en = bosluk; yon = y; }
                }
            }
            if (en > darAralik || en < enAzOynama + pay) return false;

            Vector3 eski = t.position, yeni = eski + yon * (en - pay);
            if (Zemin(k.center + yon * (en - pay), out float y1)) yeni.y += y1 - y0;
            t.position = yeni; Physics.SyncTransforms();
            // başka bir şeyin içine girdiyse geri al
            foreach (var c in kendi) foreach (Collider o in Physics.OverlapBox(c.bounds.center, c.bounds.extents, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
                if (!o.transform.IsChildOf(t) && !Arazi(o) && Physics.ComputePenetration(c, c.transform.position, c.transform.rotation, o, o.transform.position, o.transform.rotation, out _, out float d) && d > 0.05f)
                { t.position = eski; Physics.SyncTransforms(); return false; }
            return true;
        }

        // ==================== Yardımcılar ====================

        static bool Arazi(Collider c) => c.name.StartsWith("Arazi", StringComparison.Ordinal) || c.name.StartsWith("Yol_", StringComparison.Ordinal);

        static bool Zemin(Vector3 p, out float y)
        {
            y = 0f; float en = float.MaxValue;
            foreach (RaycastHit h in Physics.RaycastAll(p + Vector3.up * 2f, Vector3.down, 8f, ~0, QueryTriggerInteraction.Ignore))
                if (Arazi(h.collider) && h.distance < en) { en = h.distance; y = h.point.y; }
            return en < float.MaxValue;
        }
    }
}
