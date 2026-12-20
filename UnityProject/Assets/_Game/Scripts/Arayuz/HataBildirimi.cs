using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

// Hata bildirimi (Safa, Oturum 30): F4 / D-pad aşağı ile açılır. Ekran görüntüsü, konum, kamera ve not HataNotlari klasörüne yazılır.
// Yalnızca yerleşim testi içindir; "testSurumu" kapalıysa build'de kendini kapatır. Test bitince kaldırılacak.
// Editör penceresi: Storky/Dunya/Hata notlari (Scripts/Editor/HataNotlariPenceresi.cs).
[RequireComponent(typeof(UIDocument))]
public class HataBildirimi : MonoBehaviour
{
    // Veri (HaritaVeri.json: yalnızca bölge adı için noktalar)
    [Serializable] class NoktaVeri { public string ad; public string ada; public float x; public float z; }
    [Serializable] class Veri { public NoktaVeri[] noktalar; }

    // Ayarlar
    [Tooltip("HaritaVeri.json (bölge adı için)")] public TextAsset haritaVerisi;
    [Tooltip("Test sürümü: hata bildirimi her build'de açık. Son sürümde kapatılır.")]
    public bool testSurumu = true;

    // Sabitler
    public static readonly string[] Turler = { "Yerlesim", "Carpisma", "Arazi", "Model", "Gorsel", "Oynanis", "Diger" };
    public const string Baslik = "No;Tarih;Saat;Tur;Bolge;Not;X;Y;Z;KameraX;KameraY;KameraZ;KameraPitch;KameraYaw;Durum;Hiz;FPS;Grafik;Goruntu";
    const int goruntuGenisligi = 640;
    const int jpgKalitesi = 75;
    const float bildirimSuresi = 2f;
    const float fpsYumusatma = 0.1f;

    // Durum
    public static bool Acik { get; private set; }
    static int kapanisKaresi = -10;
    public static bool Mesgul => Acik || Time.frameCount <= kapanisKaresi + 1;

    LeylekHareket leylek;
    LeylekGiris giris;
    VisualElement kok;
    Label bolgeYazisi, bildirim;
    TextField notAlani;
    readonly List<Button> turDugmeleri = new List<Button>();
    Veri veri;
    int secilenTur;
    bool giristeBekleyenVar, saklananGirisEtkin, acilisBekliyor;
    float ortalamaDt = 1f / 60f;
    float bildirimBitisi;

    // Açılış anında alınan veriler
    class Anlik
    {
        public DateTime zaman;
        public Vector3 konum, kameraKonum;
        public float pitch, yaw, hiz, fps;
        public string durum, grafik, bolge;
        public Texture2D goruntu;
    }
    Anlik anlik;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla()
    {
        Acik = false;
        kapanisKaresi = -10;
    }

    void OnEnable()
    {
        if (!testSurumu && !Application.isEditor)
        {
            gameObject.SetActive(false);
            return;
        }

        leylek = FindAnyObjectByType<LeylekHareket>();
        if (leylek != null) giris = leylek.GetComponent<LeylekGiris>();
        VisualElement koku = GetComponent<UIDocument>().rootVisualElement;
        kok = koku.Q<VisualElement>("kok");
        if (kok == null || leylek == null || giris == null)
        {
            Debug.LogError("HataBildirimi: UXML, leylek veya giriş bulunamadı.", this);
            kok?.AddToClassList("gizli");
            enabled = false;
            return;
        }

        if (haritaVerisi != null) veri = JsonUtility.FromJson<Veri>(haritaVerisi.text);
        kok.Q<Label>("baslik").text = Metinler.Al("hata.baslik");
        kok.Q<Label>("notEtiketi").text = Metinler.Al("hata.not");
        bolgeYazisi = kok.Q<Label>("bolge");
        notAlani = kok.Q<TextField>("not");
        bildirim = koku.Q<Label>("bildirim");

        VisualElement turler = kok.Q<VisualElement>("turler");
        turler.Clear();
        turDugmeleri.Clear();
        for (int i = 0; i < Turler.Length; i++)
        {
            int sira = i;
            var d = new Button(() => TurSec(sira)) { text = Metinler.Al("hata.tur." + Turler[i]), focusable = false };
            d.AddToClassList("secenek");
            d.AddToClassList("hata-tur");
            turler.Add(d);
            turDugmeleri.Add(d);
        }

        kok.RegisterCallback<KeyDownEvent>(TusBasildi, TrickleDown.TrickleDown);
        kok.AddToClassList("gizli");
        bildirim.AddToClassList("gizli");
    }

    void OnDisable()
    {
        if (Acik) Kapat();
        if (giristeBekleyenVar && giris != null) giris.etkin = saklananGirisEtkin;
        giristeBekleyenVar = false;
        acilisBekliyor = false;
        if (anlik != null && anlik.goruntu != null) Destroy(anlik.goruntu);
        anlik = null;
    }

    // Açma ve kapama
    void Update()
    {
        if (giristeBekleyenVar && !Mesgul)
        {
            giristeBekleyenVar = false;
            giris.etkin = saklananGirisEtkin;
        }
        if (bildirim != null && !bildirim.ClassListContains("gizli") && Time.unscaledTime >= bildirimBitisi)
            bildirim.AddToClassList("gizli");

        var klavye = Keyboard.current;
        var gamepad = Gamepad.current;

        if (!Acik)
        {
            if (!acilisBekliyor) FpsGuncelle();
            if (acilisBekliyor || AyarlarMenusu.Acik || AcilisEkrani.Acik || HaritaEkrani.Mesgul || IcMekanGecisi.Mesgul || Mesgul) return;
            bool ac = (klavye != null && klavye.f4Key.wasPressedThisFrame) || (gamepad != null && gamepad.dpad.down.wasPressedThisFrame);
            if (ac) StartCoroutine(AcRutini());
            return;
        }

        bool kaydet = (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame)
                      || (klavye != null && (klavye.enterKey.wasPressedThisFrame || klavye.numpadEnterKey.wasPressedThisFrame));
        bool iptal = (klavye != null && klavye.escapeKey.wasPressedThisFrame) || (gamepad != null && gamepad.buttonEast.wasPressedThisFrame);

        if (iptal) { Kapat(); return; }
        if (kaydet) { Kaydet(); return; }

        if (gamepad != null)
        {
            if (gamepad.dpad.left.wasPressedThisFrame) TurSec((secilenTur + Turler.Length - 1) % Turler.Length);
            else if (gamepad.dpad.right.wasPressedThisFrame) TurSec((secilenTur + 1) % Turler.Length);
        }
    }

    void FpsGuncelle()
    {
        float dt = Time.unscaledDeltaTime;
        if (dt > 0f) ortalamaDt = Mathf.Lerp(ortalamaDt, dt, fpsYumusatma);
    }

    // Panel görünmeden önce ekran görüntüsü alınır; veriler de bu anda kaydedilir
    IEnumerator AcRutini()
    {
        acilisBekliyor = true;
        var a = new Anlik { zaman = DateTime.Now, fps = 1f / Mathf.Max(ortalamaDt, 0.0001f) };
        a.konum = leylek.transform.position;
        a.hiz = leylek.Hiz;
        a.durum = leylek.AnlikDurum.ToString();
        Camera kam = Camera.main;
        if (kam != null)
        {
            Vector3 e = kam.transform.eulerAngles;
            a.kameraKonum = kam.transform.position;
            a.pitch = Mathf.DeltaAngle(0f, e.x);
            a.yaw = e.y;
        }
        a.grafik = QualitySettings.names[QualitySettings.GetQualityLevel()];
        a.bolge = BolgeBul(a.konum);

        yield return new WaitForEndOfFrame();
        a.goruntu = GoruntuAl();

        acilisBekliyor = false;
        if (!isActiveAndEnabled || Acik || AyarlarMenusu.Acik)
        {
            if (a.goruntu != null) Destroy(a.goruntu);
            yield break;
        }
        if (anlik != null && anlik.goruntu != null) Destroy(anlik.goruntu);
        anlik = a;
        Ac();
    }

    // Küçültme işlemcide yapılır (GPU blit'i renk uzayı yüzünden görüntüyü soluklaştırıyordu)
    Texture2D GoruntuAl()
    {
        Texture2D tam = null;
        try
        {
            tam = ScreenCapture.CaptureScreenshotAsTexture();
            if (tam == null) return null;
            int tg = tam.width, ty = tam.height;
            int g = Mathf.Min(goruntuGenisligi, tg);
            int y = Mathf.Max(1, Mathf.RoundToInt(g * (float)ty / tg));
            Color32[] kaynak = tam.GetPixels32();
            var hedef = new Color32[g * y];
            for (int j = 0; j < y; j++)
            {
                int y0 = j * ty / y, y1 = Mathf.Max(y0 + 1, (j + 1) * ty / y);
                for (int i = 0; i < g; i++)
                {
                    int x0 = i * tg / g, x1 = Mathf.Max(x0 + 1, (i + 1) * tg / g);
                    int r = 0, gr = 0, b = 0, n = 0;
                    for (int yy = y0; yy < y1; yy++)
                        for (int xx = x0; xx < x1; xx++)
                        {
                            Color32 c = kaynak[yy * tg + xx];
                            r += c.r; gr += c.g; b += c.b; n++;
                        }
                    hedef[j * g + i] = new Color32((byte)(r / n), (byte)(gr / n), (byte)(b / n), 255);
                }
            }
            var kucuk = new Texture2D(g, y, TextureFormat.RGB24, false);
            kucuk.SetPixels32(hedef);
            kucuk.Apply(false);
            return kucuk;
        }
        catch (Exception h)
        {
            Debug.LogWarning("HataBildirimi: ekran görüntüsü alınamadı: " + h.Message, this);
            return null;
        }
        finally
        {
            if (tam != null) Destroy(tam);
        }
    }

    string BolgeBul(Vector3 p)
    {
        if (IcMekanGecisi.Iceride) return IcMekanGecisi.YerAdi;
        if (veri == null || veri.noktalar == null) return "";
        NoktaVeri en = null;
        float enD = float.MaxValue;
        foreach (NoktaVeri n in veri.noktalar)
        {
            float dx = n.x - p.x, dz = n.z - p.z;
            float d = dx * dx + dz * dz;
            if (d < enD) { enD = d; en = n; }
        }
        return en == null ? "" : en.ada + " / " + en.ad;
    }

    void Ac()
    {
        Acik = true;
        if (!giristeBekleyenVar) saklananGirisEtkin = giris.etkin;
        giristeBekleyenVar = false;
        giris.etkin = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        bolgeYazisi.text = string.Format(Metinler.Al("hata.bolge"), string.IsNullOrEmpty(anlik.bolge) ? "?" : anlik.bolge);
        kok.Q<Label>("bilgi").text = Tuslar.Doldur(Metinler.Al("hata.bilgi"));
        notAlani.value = "";
        TurSec(0);
        kok.RemoveFromClassList("gizli");
        notAlani.schedule.Execute(() => notAlani.Focus());
    }

    void Kapat()
    {
        Acik = false;
        kapanisKaresi = Time.frameCount;
        giristeBekleyenVar = true;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        kok?.AddToClassList("gizli");
        notAlani?.Blur();
        if (anlik != null && anlik.goruntu != null) Destroy(anlik.goruntu);
        if (anlik != null) anlik.goruntu = null;
    }

    // Girdi
    void TurSec(int sira)
    {
        secilenTur = sira;
        for (int i = 0; i < turDugmeleri.Count; i++)
            turDugmeleri[i].EnableInClassList("secili", i == sira);
        if (Acik) notAlani.Focus();
    }

    void TusBasildi(KeyDownEvent e)
    {
        if (!Acik) return;
        if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
        {
            e.StopPropagation();
            Kaydet();
        }
    }

    // Kayıt
    void Kaydet()
    {
        if (!Acik || anlik == null) return;
        Anlik a = anlik;
        string mesaj;
        try
        {
            string klasor = KayitKlasoru();
            string goruntuKlasoru = Path.Combine(klasor, "Goruntuler");
            Directory.CreateDirectory(goruntuKlasoru);
            string csv = Path.Combine(klasor, "Notlar.csv");
            var utf8 = new UTF8Encoding(false);

            if (!File.Exists(csv)) File.WriteAllText(csv, Baslik + "\r\n", new UTF8Encoding(true));
            int no = SatirSayisi(csv) + 1;

            string goruntuYolu = "";
            if (a.goruntu != null)
            {
                try
                {
                    string ad = no.ToString("000") + ".jpg";
                    File.WriteAllBytes(Path.Combine(goruntuKlasoru, ad), a.goruntu.EncodeToJPG(jpgKalitesi));
                    goruntuYolu = "Goruntuler/" + ad;
                }
                catch (Exception h)
                {
                    Debug.LogError("HataBildirimi: görüntü yazılamadı: " + h.Message, this);
                }
            }

            var ci = CultureInfo.InvariantCulture;
            string[] alanlar =
            {
                no.ToString(ci),
                a.zaman.ToString("yyyy-MM-dd", ci),
                a.zaman.ToString("HH:mm:ss", ci),
                Turler[secilenTur],
                Kac(a.bolge),
                Kac(notAlani.value),
                a.konum.x.ToString("F2", ci), a.konum.y.ToString("F2", ci), a.konum.z.ToString("F2", ci),
                a.kameraKonum.x.ToString("F2", ci), a.kameraKonum.y.ToString("F2", ci), a.kameraKonum.z.ToString("F2", ci),
                a.pitch.ToString("F2", ci), a.yaw.ToString("F2", ci),
                Kac(a.durum),
                a.hiz.ToString("F2", ci),
                a.fps.ToString("F2", ci),
                Kac(a.grafik),
                goruntuYolu,
            };
            File.AppendAllText(csv, string.Join(";", alanlar) + "\r\n", utf8);
            mesaj = string.Format(Metinler.Al("hata.kaydedildi"), no);
        }
        catch (Exception h)
        {
            Debug.LogError("HataBildirimi: rapor yazılamadı: " + h, this);
            mesaj = Metinler.Al("hata.hata");
        }

        Kapat();
        bildirim.text = mesaj;
        bildirim.RemoveFromClassList("gizli");
        bildirimBitisi = Time.unscaledTime + bildirimSuresi;
    }

    // Biçim: ; " ve satır sonu varsa tırnakla; satır sonları boşluğa çevrilir
    static string Kac(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        s = s.Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ');
        if (s.IndexOfAny(new[] { ';', '"' }) < 0) return s;
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }

    static int SatirSayisi(string csv)
    {
        int sayi = 0;
        foreach (string satir in File.ReadLines(csv))
            if (!string.IsNullOrWhiteSpace(satir)) sayi++;
        return Mathf.Max(0, sayi - 1);   // başlık satırı sayılmaz
    }

    // Kayıt yeri: build'de exe'nin yanındaki HataNotlari, editörde Others/Storky-Others/HataNotlari/Editor
    static string KayitKlasoru()
    {
        if (!Application.isEditor)
            return Path.Combine(Directory.GetParent(Application.dataPath).FullName, "HataNotlari");

        string digerleri = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Others/Storky-Others"));
        if (Directory.Exists(digerleri)) return Path.Combine(digerleri, "HataNotlari", "Editor");

        string yedek = Path.GetFullPath(Path.Combine(Application.dataPath, "../Temp/HataNotlari"));
        Debug.LogWarning("HataBildirimi: Others/Storky-Others bulunamadı, yedek klasör: " + yedek);
        return yedek;
    }
}
