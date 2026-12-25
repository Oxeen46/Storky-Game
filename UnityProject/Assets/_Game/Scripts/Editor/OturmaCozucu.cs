using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Oturan kişinin bacağını oturduğu eşyayla karşılaştırır ve ikisini iç içe sokmayan duruşu seçer (Oturum 46).
    // Kişi oturduğu yerde oynatacağı bütün kliplerde, bacağının görünen yüzeyiyle ölçülür. Ölçü: baldır, ayak ve eşya hiç kesişmez;
    // uyluk koltuğa en çok uylukPayi kadar gömülür (kumaş gibi). Kalça koltuğun ön kenarının gerisinde kalır (kişi düşecekmiş gibi oturmaz).
    // Seçilen: öne kayma, ayağı öne alma, ayağın yerden kalkması (kısa bacak yüksek koltukta sarkar), yükselme.
    public static class OturmaCozucu
    {
        // Ayarlar
        const float uylukPayi = 0.015f;
        const int anSayisi = 5;                      // klip başına ölçülen an
        const float govdePayi = 0.07f;               // gövdenin koltuğa değen altı sayılmaz (m)
        static readonly float[] insanAyak = { 0f, 0.06f, 0.12f, 0.18f, 0.24f }, insanSarkma = { 0f, 0.04f, 0.08f, 0.12f, 0.16f, 0.20f, 0.24f, 0.28f, 0.32f }, insanYukseklik = { 0f, 0.012f, 0.025f };
        static readonly float[] tek = { 0f }, kusYukseklik = { 0f, 0.012f, 0.025f, 0.04f };
        const int geriKayma = 2;                     // en çok bu kadar adım geri de oturabilir
        const float kaymaAdimi = 0.03f, enCokKayma = 0.36f, kalcaPayi = 0.06f;      // kalçanın ortası ön kenardan en az bu kadar geride (m)
        const float ayakBedeli = 0.5f, sarkmaBedeli = 1.3f, yukseklikBedeli = 6f, kaymaBedeli = 0.5f;

        public struct Sonuc
        {
            public bool tamam;
            public float kayma, ayakIleri, sarkma, yukselt;
            public int kesisen;                      // uymadıysa en iyi hâlde kesişen an sayısı
            public string klip;                      // ilk kesişen klip
            public Vector3 yer;                      // eşyanın kesişen parçası, kişinin kök ekseninde
        }

        // Kişi "kok" yerinde ve "yon" yönünde otururken eşyaya göre en iyi duruş. indir: ayakların klipten ne kadar aşağıda olduğu
        // koltukY: oturulan yüzeyin kökten yüksekliği; kalcaZ: kalçanın kökten öne uzaklığı; kus: bacağını koltuğun üstünde öne uzatır
        public static Sonuc Coz(GameObject prefab, string[] klipler, Transform esya, Vector3 kok, Quaternion yon, float indir, bool ayakOynar, float koltukY, float kalcaZ, bool kus)
        {
            var eniyi = new Sonuc { kesisen = int.MaxValue, klip = klipler[0] };
            Vector3[] ucgen = EsyaUcgenleri(esya, kok, yon);
            if (ucgen.Length == 0) return new Sonuc { tamam = true };
            Bounds[] kutular = Kutular(ucgen);
            int kaySay = geriKayma + 1 + Mathf.FloorToInt((Mathf.Clamp(OnKenar(ucgen, koltukY, kalcaZ) - kalcaPayi, 0f, enCokKayma) + 0.001f) / kaymaAdimi);

            // Denemeler ucuzdan pahalıya: bulunan çözümden pahalısına bakılmaz
            var denemeler = new List<(float bedel, float yuk, float ileri, float sark)>();
            foreach (float yuk in kus ? kusYukseklik : insanYukseklik)
                foreach (float ileri in ayakOynar && !kus ? insanAyak : tek)
                    foreach (float sark in ayakOynar && !kus ? insanSarkma : tek)
                        denemeler.Add((yuk * yukseklikBedeli + ileri * ayakBedeli + sark * sarkmaBedeli, yuk, ileri, sark));
            denemeler.Sort((a, b) => a.bedel.CompareTo(b.bedel));

            float enAz = float.MaxValue;
            var g = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            try
            {
                g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                var uzuv = g.TryGetComponent(out ElAyak e) ? e : g.AddComponent<ElAyak>();
                uzuv.bacakUzat = kus;
                var kisi = new Kisi(g, uzuv);
                string[] kl = klipler.Distinct().ToArray();
                int pozSay = kl.Length * anSayisi;
                foreach (var (temel, yuk, ileri, sark) in denemeler)
                {
                    if (temel >= enAz) break;
                    uzuv.ayakIleri = ileri;
                    uzuv.ayakIndir = ayakOynar && !kus ? indir + yuk - sark : indir;
                    uzuv.bacakYer = koltukY - yuk;
                    // Her pozda uymayan kaymalar elenir; hiç kalmayınca sıradaki denemeye geçilir
                    var kalan = Enumerable.Range(0, kaySay).OrderBy(i => Mathf.Abs(i - geriKayma)).ToList();
                    int gecen = 0;
                    for (; gecen < pozSay && kalan.Count > 0; gecen++)
                    {
                        kisi.Poz(kl[gecen / anSayisi], gecen % anSayisi / (float)anSayisi);
                        var ince = kisi.Al(3); var uyluk = kisi.Al(2);
                        int son = kalan[0];
                        kalan.RemoveAll(i =>
                        {
                            Vector3 k = new Vector3(0f, yuk, (i - geriKayma) * kaymaAdimi);
                            return Kesisir(ince, k, ucgen, kutular) || Kesisir(uyluk, k + Vector3.up * uylukPayi, ucgen, kutular);
                        });
                        if (kalan.Count == 0 && !eniyi.tamam && pozSay - gecen < eniyi.kesisen)
                            eniyi = new Sonuc { kayma = (son - geriKayma) * kaymaAdimi, ayakIleri = ileri, sarkma = sark, yukselt = yuk, kesisen = pozSay - gecen, klip = kl[gecen / anSayisi], yer = SonKesisme };
                    }
                    if (kalan.Count == 0) continue;
                    // Kol ve gövde de eşyaya girmesin isteriz; şart değil, bedeldir
                    var ek = new float[kaySay];
                    for (int i = 0; i < pozSay; i += 2)
                    {
                        kisi.Poz(kl[i / anSayisi], i % anSayisi / (float)anSayisi);
                        var kol = kisi.Al(1); var govde = kisi.Al(0);
                        foreach (int j in kalan)
                        {
                            Vector3 k = new Vector3(0f, yuk, (j - geriKayma) * kaymaAdimi);
                            if (Kesisir(kol, k, ucgen, kutular)) ek[j] += 0.20f / pozSay;
                            if (Kesisir(govde, k, ucgen, kutular)) ek[j] += 0.30f / pozSay;
                        }
                    }
                    foreach (int j in kalan)
                    {
                        float bedel = temel + Mathf.Abs(j - geriKayma) * kaymaAdimi * kaymaBedeli + ek[j];
                        if (bedel >= enAz) continue;
                        enAz = bedel;
                        eniyi = new Sonuc { tamam = true, kayma = (j - geriKayma) * kaymaAdimi, ayakIleri = ileri, sarkma = sark, yukselt = yuk };
                    }
                }
                return eniyi;
            }
            finally { Object.DestroyImmediate(g); }
        }

        // Oturma pozunda kalçanın yeri (yerel x, z) ve gövdenin altının yüksekliği; kişi ölçeği dahildir
        static readonly Dictionary<string, (Vector2, float)> olculer = new Dictionary<string, (Vector2, float)>();
        public static (Vector2 kalca, float alt) KalcaOlc(GameObject prefab, string klip)
        {
            string anahtar = prefab.name + "/" + klip;
            if (olculer.TryGetValue(anahtar, out var o)) return o;
            var g = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            try
            {
                g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                var kisi = new Kisi(g, null);
                kisi.Poz(klip, 0f);
                return olculer[anahtar] = kisi.Kalca();
            }
            finally { Object.DestroyImmediate(g); }
        }

        // ==================== Kişinin pozları ====================

        // Animator'ı oyundaki gibi oynatır, bacağın ve gövdenin görünen üçgenlerini kök ekseninde verir.
        // Etek bacak sayılmaz: kumaş koltuğa yayılır; altındaki bacağın yerini kemik çevresindeki ince boru tutar
        class Kisi
        {
            const float etekSiniri = 0.09f, uylukBorusu = 0.045f, baldirBorusu = 0.035f, etekKalcasi = 0.07f;

            class Parca { public SkinnedMeshRenderer r; public int[][] ucgen = new int[4][]; public Vector3[] v; public List<Vector3> okunan = new List<Vector3>(); public byte[] tur; }

            readonly GameObject g;
            readonly Animator anim;
            readonly ElAyak uzuv;
            readonly List<Parca> parcalar = new List<Parca>();
            readonly List<(Transform a, Transform b, float r)> borular = new List<(Transform, Transform, float)>();
            readonly Transform kalca;
            readonly Mesh ag = new Mesh();
            readonly float boy;
            public readonly bool etekli;

            public Kisi(GameObject kisi, ElAyak uzuvlar)
            {
                g = kisi;
                uzuv = uzuvlar;
                boy = g.transform.lossyScale.y;
                anim = g.GetComponent<Animator>();
                anim.applyRootMotion = false;
                anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                anim.Rebind();
                kalca = g.GetComponentsInChildren<Transform>().First(t => t.name == "Kalca");
                foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    var p = new Parca { r = r };
                    var agirlik = r.sharedMesh.boneWeights;
                    var kemikTuru = r.bones.Select(k => (byte)Tur(k != null ? k.name : "")).ToArray();
                    p.tur = agirlik.Select(w => kemikTuru[w.boneIndex0]).ToArray();
                    bool etek = Boru(r, agirlik, "UstBacak", "AltBacak", uylukBorusu), uzunEtek = Boru(r, agirlik, "AltBacak", "Ayak", baldirBorusu);
                    etekli |= etek;
                    var liste = new[] { new List<int>(), new List<int>(), new List<int>(), new List<int>() };
                    for (int s = 0; s < r.sharedMesh.subMeshCount; s++)
                    {
                        var t = r.sharedMesh.GetIndices(s, 0);
                        for (int i = 0; i + 2 < t.Length; i += 3)
                        {
                            int a = p.tur[t[i]], b = p.tur[t[i + 1]], c = p.tur[t[i + 2]], en = Mathf.Max(a, Mathf.Max(b, c));
                            // Gövdeyle uyluğun birleştiği yer koltuğa zaten değer
                            if (en == 2 && (etek || Mathf.Min(a, Mathf.Min(b, c)) == 0)) continue;
                            if (en == 3 && uzunEtek && !(Ayakta(r, agirlik[t[i]]) && Ayakta(r, agirlik[t[i + 1]]) && Ayakta(r, agirlik[t[i + 2]]))) continue;
                            liste[en].Add(t[i]); liste[en].Add(t[i + 1]); liste[en].Add(t[i + 2]);
                        }
                    }
                    for (int i = 0; i < 4; i++) p.ucgen[i] = liste[i].ToArray();
                    parcalar.Add(p);
                }
            }

            static bool Ayakta(SkinnedMeshRenderer r, BoneWeight w) => r.bones[w.boneIndex0].name.StartsWith("Ayak");

            // Kemiğe bağlı yüzey kemikten çok uzaksa etektir; yerine boru konur
            bool Boru(SkinnedMeshRenderer r, BoneWeight[] agirlik, string kemik, string sonraki, float yaricap)
            {
                bool etek = false;
                foreach (string yan in new[] { "_L", "_R" })
                {
                    int i = System.Array.FindIndex(r.bones, k => k != null && k.name == kemik + yan), j = System.Array.FindIndex(r.bones, k => k != null && k.name == sonraki + yan);
                    if (i < 0 || j < 0) continue;
                    Vector3 a = r.sharedMesh.bindposes[i].inverse.GetColumn(3), b = r.sharedMesh.bindposes[j].inverse.GetColumn(3), ab = b - a;
                    var v = r.sharedMesh.vertices;
                    var uzaklik = Enumerable.Range(0, v.Length).Where(k => agirlik[k].boneIndex0 == i).Select(k => Vector3.Distance(v[k], a + ab * Mathf.Clamp01(Vector3.Dot(v[k] - a, ab) / ab.sqrMagnitude))).OrderBy(d => d).ToArray();
                    if (uzaklik.Length == 0 || uzaklik[(int)(uzaklik.Length * 0.8f)] < etekSiniri + 0.02f) continue;
                    etek = true;
                    borular.Add((r.bones[i], r.bones[j], yaricap * boy));
                }
                return etek;
            }

            public void Poz(string klip, float an)
            {
                anim.Play(klip, 0, an);
                anim.Update(0f);
                g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                if (uzuv != null) uzuv.Uygula(0f);
                foreach (var p in parcalar)
                {
                    p.r.BakeMesh(ag, true);
                    ag.GetVertices(p.okunan);
                    if (p.v == null) p.v = new Vector3[p.okunan.Count];
                    Matrix4x4 m = p.r.transform.localToWorldMatrix;
                    for (int i = 0; i < p.v.Length; i++) p.v[i] = m.MultiplyPoint3x4(p.okunan[i]);
                }
            }

            // Bir türün üçgenleri. Gövdenin koltuğa değen altı sayılmaz
            public Vector3[] Al(int tur)
            {
                var c = new List<Vector3>();
                foreach (var p in parcalar) foreach (int i in p.ucgen[tur]) c.Add(p.v[i]);
                if (tur == 2 || tur == 3)
                    foreach (var (a, b, r) in borular) if (a.name.StartsWith("UstBacak") == (tur == 2)) BoruEkle(c, a.position, b.position, r);
                if (tur != 0 || c.Count == 0) return c.ToArray();
                float alt = c.Min(p => p.y) + govdePayi;
                var ust = new List<Vector3>();
                for (int i = 0; i < c.Count; i += 3) if (c[i].y > alt && c[i + 1].y > alt && c[i + 2].y > alt) { ust.Add(c[i]); ust.Add(c[i + 1]); ust.Add(c[i + 2]); }
                return ust.ToArray();
            }

            static void BoruEkle(List<Vector3> c, Vector3 a, Vector3 b, float r)
            {
                Quaternion d = Quaternion.LookRotation(b - a, Vector3.up);
                a = Vector3.Lerp(a, b, 0.25f);      // kalçaya yakın ucu gövdenin içindedir
                for (int i = 0; i < 6; i++)
                {
                    Vector3 p = d * Quaternion.Euler(0f, 0f, i * 60f) * Vector3.up * r, q = d * Quaternion.Euler(0f, 0f, i * 60f + 60f) * Vector3.up * r;
                    c.Add(a + p); c.Add(b + p); c.Add(b + q);
                    c.Add(a + p); c.Add(b + q); c.Add(a + q);
                }
            }

            // Yalnız gövdeye ve uyluğa bağlı köşeler sayılır: bacak ve ayak kalçanın altına gelebilir. Eteklide kumaş değil uyluk ölçülür
            public (Vector2, float) Kalca()
            {
                Vector3 k = kalca.position;
                float en = 0.12f * boy, alt = float.MaxValue;
                if (etekli)
                {
                    foreach (var (a, b, _) in borular)
                        if (a.name.StartsWith("UstBacak")) alt = Mathf.Min(alt, Vector3.Lerp(a.position, b.position, en / Mathf.Max(0.01f, Vector3.Distance(a.position, b.position))).y - etekKalcasi * boy);
                }
                else
                    foreach (var p in parcalar)
                    {
                        var kemikler = p.r.bones;
                        var agirlik = p.r.sharedMesh.boneWeights;
                        for (int i = 0; i < p.v.Length; i++)
                        {
                            string kemik = kemikler[agirlik[i].boneIndex0].name;
                            if (kemik != "Kalca" && !kemik.StartsWith("Omurga") && !kemik.StartsWith("UstBacak")) continue;
                            if (Mathf.Abs(p.v[i].x - k.x) < en && Mathf.Abs(p.v[i].z - k.z) < en) alt = Mathf.Min(alt, p.v[i].y);
                        }
                    }
                return (new Vector2(k.x, k.z), alt);
            }
        }

        // 3 baldır ve ayak · 2 uyluk · 1 kol · 0 gövde ve baş
        static int Tur(string kemik)
        {
            if (kemik.StartsWith("AltBacak") || kemik.StartsWith("Ayak") || kemik.StartsWith("Incik") || kemik.StartsWith("Tarsus") || kemik.StartsWith("Parmak")) return 3;
            if (kemik.StartsWith("UstBacak") || kemik.StartsWith("Uyluk")) return 2;
            if (kemik.StartsWith("AltKol") || kemik.StartsWith("El_")) return 1;
            return 0;
        }

        // ==================== Eşya ====================

        // Kişinin çevresindeki üçgenler, kişinin kök ekseninde
        static Vector3[] EsyaUcgenleri(Transform esya, Vector3 kok, Quaternion yon)
        {
            var sonuc = new List<Vector3>();
            Matrix4x4 ters = Matrix4x4.TRS(kok, yon, Vector3.one).inverse;
            var cevre = new Bounds(new Vector3(0f, 0.4f, 0.3f), new Vector3(1.6f, 3.4f, 2.4f));
            foreach (var f in esya.GetComponentsInChildren<MeshFilter>())
            {
                if (f.sharedMesh == null || !f.TryGetComponent(out MeshRenderer _)) continue;
                Matrix4x4 m = ters * f.transform.localToWorldMatrix;
                var v = f.sharedMesh.vertices.Select(p => m.MultiplyPoint3x4(p)).ToArray();
                for (int s = 0; s < f.sharedMesh.subMeshCount; s++)
                {
                    var t = f.sharedMesh.GetIndices(s, 0);
                    for (int i = 0; i + 2 < t.Length; i += 3)
                    {
                        var k = new Bounds(v[t[i]], Vector3.zero); k.Encapsulate(v[t[i + 1]]); k.Encapsulate(v[t[i + 2]]);
                        if (!k.Intersects(cevre)) continue;
                        sonuc.Add(v[t[i]]); sonuc.Add(v[t[i + 1]]); sonuc.Add(v[t[i + 2]]);
                    }
                }
            }
            return sonuc.ToArray();
        }

        // Kalçadan koltuğun ön kenarına uzaklık: oturulan yüzey öne doğru izlenir (tahta aralıkları atlanır)
        static float OnKenar(Vector3[] ucgen, float koltukY, float kalcaZ)
        {
            float en = 0f, sonra = 0f;
            for (float z = 0f; z <= 0.6f && sonra < 0.09f; z += 0.015f)
            {
                bool var = false;
                for (int i = 0; i < ucgen.Length && !var; i += 3)
                    foreach (float x in new[] { -0.07f, 0.07f })
                        if (Altinda(ucgen[i], ucgen[i + 1], ucgen[i + 2], x, kalcaZ + z, out float y) && y > koltukY - 0.07f && y < koltukY + 0.04f) { var = true; break; }
                if (var) { en = z; sonra = 0f; } else sonra += 0.015f;
            }
            return en;
        }

        static bool Altinda(Vector3 a, Vector3 b, Vector3 c, float x, float z, out float y)
        {
            y = 0f;
            float payda = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
            if (Mathf.Abs(payda) < 1e-8f) return false;
            float u = ((b.z - c.z) * (x - c.x) + (c.x - b.x) * (z - c.z)) / payda, v = ((c.z - a.z) * (x - c.x) + (a.x - c.x) * (z - c.z)) / payda, w = 1f - u - v;
            if (u < 0f || v < 0f || w < 0f) return false;
            y = u * a.y + v * b.y + w * c.y;
            return true;
        }

        // ==================== Kesişme ====================

        static Bounds Kutu(Vector3[] v, int bas, int say)
        {
            var b = new Bounds(v[bas], Vector3.zero);
            for (int i = 1; i < say; i++) b.Encapsulate(v[bas + i]);
            return b;
        }

        static Bounds[] Kutular(Vector3[] ucgen)
        {
            var k = new Bounds[ucgen.Length / 3];
            for (int i = 0; i < k.Length; i++) k[i] = Kutu(ucgen, i * 3, 3);
            return k;
        }

        internal static Vector3 SonKesisme;      // rapor için: eşyanın son kesişen üçgeni (kişinin kök ekseninde)

        // Kaydırılmış parça eşyanın bir üçgeniyle kesişiyor mu
        static bool Kesisir(Vector3[] parca, Vector3 kayma, Vector3[] ucgen, Bounds[] kutular)
        {
            if (parca.Length == 0) return false;
            Bounds kutu = Kutu(parca, 0, parca.Length);
            kutu.center += kayma;
            for (int e = 0; e < kutular.Length; e++)
            {
                if (!kutular[e].Intersects(kutu)) continue;
                Vector3 a = ucgen[e * 3], b = ucgen[e * 3 + 1], c = ucgen[e * 3 + 2];
                Vector3 enAz = kutular[e].min, enCok = kutular[e].max;
                for (int i = 0; i < parca.Length; i += 3)
                {
                    Vector3 p = parca[i] + kayma, q = parca[i + 1] + kayma, r = parca[i + 2] + kayma;
                    if (Mathf.Max(p.y, Mathf.Max(q.y, r.y)) < enAz.y || Mathf.Min(p.y, Mathf.Min(q.y, r.y)) > enCok.y) continue;
                    if (Mathf.Max(p.x, Mathf.Max(q.x, r.x)) < enAz.x || Mathf.Min(p.x, Mathf.Min(q.x, r.x)) > enCok.x) continue;
                    if (Mathf.Max(p.z, Mathf.Max(q.z, r.z)) < enAz.z || Mathf.Min(p.z, Mathf.Min(q.z, r.z)) > enCok.z) continue;
                    if (Deler(p, q, a, b, c) || Deler(q, r, a, b, c) || Deler(r, p, a, b, c) || Deler(a, b, p, q, r) || Deler(b, c, p, q, r) || Deler(c, a, p, q, r)) { SonKesisme = (a + b + c) / 3f; return true; }
                }
            }
            return false;
        }

        // p-q çizgisi a b c üçgenini deler mi
        static bool Deler(Vector3 p, Vector3 q, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 d = q - p, e1 = b - a, e2 = c - a, h = Vector3.Cross(d, e2);
            float det = Vector3.Dot(e1, h);
            if (det > -1e-10f && det < 1e-10f) return false;
            float f = 1f / det;
            Vector3 s = p - a;
            float u = f * Vector3.Dot(s, h);
            if (u < 0f || u > 1f) return false;
            Vector3 k = Vector3.Cross(s, e1);
            float v = f * Vector3.Dot(d, k);
            if (v < 0f || u + v > 1f) return false;
            float t = f * Vector3.Dot(e2, k);
            return t >= 0f && t <= 1f;
        }
    }
}
