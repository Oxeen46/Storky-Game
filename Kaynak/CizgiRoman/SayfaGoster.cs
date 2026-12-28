using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using System.Threading.Tasks; using UnityEngine;
// Çizgi roman bölümlerini oyundaki hâliyle, her sayfası dolunca görüntüler (yazı taşması ve panel kontrolü).
// Oyna.sh dene Kaynak/CizgiRoman/SayfaGoster.cs SayfaGoster.Yap 60 '["M1_Tur,M5_Yatak","<çıktı klasörü>"]'
public static class SayfaGoster
{
    public static async Task<string> Yap(string bolumler, string klasor)
    {
        Directory.CreateDirectory(klasor); var b = new GameObject("SAYFA").AddComponent<SayfaOkuyucu>(); b.StartCoroutine(b.Oku(bolumler.Split(','), klasor)); float son = Time.realtimeSinceStartup + 50f;
        while (!b.bitti && Time.realtimeSinceStartup < son) await Task.Delay(100);
        string r = b.rapor + (b.bitti ? "" : " YARIM"); UnityEngine.Object.DestroyImmediate(b.gameObject); return r;
    }
}
public class SayfaOkuyucu : MonoBehaviour
{
    const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    public bool bitti; public string rapor = "";
    public IEnumerator Oku(string[] adlar, string klasor)
    {
        var c = FindAnyObjectByType<CizgiRoman>(); var T = typeof(CizgiRoman); object A(string f) => T.GetField(f, F).GetValue(c); void V(string f, object d) => T.GetField(f, F).SetValue(c, d);
        var hepsi = (CizgiRomanVerisi[])typeof(GorevYonetici).GetField("bolumler", F).GetValue(GorevYonetici.Aktif); var S = T.GetNestedType("Asama", F); var P = T.GetNestedType("PanelOgesi", F);
        foreach (var ad in adlar)
        {
            var veri = hepsi.FirstOrDefault(x => x != null && x.name == ad); if (veri == null) { rapor += ad + " YOK; "; continue; }
            c.Oynat(veri); int cekilen = -1; float bas = Time.realtimeSinceStartup;
            while (CizgiRoman.Acik && Time.realtimeSinceStartup - bas < 14f)
            {
                string asama = A("asama").ToString();
                if (asama == "Perde") { V("perdeNo", veri.perde.Length); V("sure", 100f); }
                else if (asama == "Okuma")
                {
                    var liste = (IList)A("paneller"); int no = (int)A("sayfaNo"), acilan = (int)A("acilan"); object son = liste[acilan - 1]; T.GetMethod("Tamamla", F).Invoke(c, new[] { son });
                    int yaziSayisi = ((IList)P.GetField("yazilar", F).GetValue(son)).Count;
                    if ((int)P.GetField("acilanYazi", F).GetValue(son) < yaziSayisi) T.GetMethod("YaziAc", F).Invoke(c, new object[] { son, 0f });
                    else if (acilan < liste.Count) T.GetMethod("PanelAc", F).Invoke(c, null);
                    else if (cekilen != no)
                    {
                        cekilen = no; yield return new WaitForSecondsRealtime(0.25f); yield return new WaitForEndOfFrame(); var e = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(klasor + "/" + ad + "_" + (no + 1) + ".png", e.EncodeToPNG()); Destroy(e); rapor += ad + "_" + (no + 1) + ",";
                        if (no + 1 < veri.sayfalar.Length) { V("sure", 0f); V("asama", Enum.Parse(S, "Cevirme")); } else T.GetMethod("Bitir", F).Invoke(c, null);
                    }
                }
                yield return null;
            }
            yield return null;
        }
        bitti = true;
    }
}
