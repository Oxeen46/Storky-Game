using UnityEngine;

// Mini oyunların ortak kabuğu. GorevYonetici.Mini.cs oyun başlayınca geçici bir nesneye takar, geri sayımdan sonra Basla() der,
// Bitti olana kadar bekler, sonucu gösterir ve nesneyi siler. Oyunun bütün objeleri bu nesnenin çocuğudur (KARARLAR: yalnızca oyun sürerken vardır).
public abstract class MiniOyun : MonoBehaviour
{
    // Kabuk verir
    public LeylekHareket leylek;
    public LeylekKamera kamera;
    public LeylekGiris giris;
    public GorevEkrani ekran;
    public System.Func<string, Vector3, float, GameObject> koy;     // kalıp adı, yer, yön: bu nesnenin çocuğu olarak koyar
    public Material halkaMalzemesi;                                 // düz parlayan renk ("_Renk")

    // Sonuç
    public int Puan { get; protected set; }
    public bool Bitti { get; protected set; }
    // Test: oyun o anki puanla biter
    public void TestBitir() => Bitti = true;
    // Oyuncu alandan çok uzaklaştı: oyun iptal olur, Storky olduğu yerde kalır (Safa, Oturum 50)
    public virtual bool Uzakta => false;

    // Alanı ve objeleri kurar, Storky'yi başlangıç yerine koyar. Ekran bu sırada siyahtır
    public abstract void Kur();
    // Geri sayım bitti, süre başlar. Bundan önce Storky yerinde bekletilir (gerekiyorsa surucu ile)
    public abstract void Basla();
    // Uçuş ayarlarını, kamerayı, girişi ve surucu'yu eski hâline getirir. Her çıkışta çağrılır (bırakınca da)
    public abstract void Topla();

    protected virtual void OnDestroy() => Topla();

    // Sabit yükseklikli oyunlar (Roll With It, Ribbon Snake) oyunun kendi dönüşünü kullanır: çubuk döndürür, Air Roll aynı yöndeki dönüşü keskinleştirir.
    // Hesap LeylekHareket.UcusGuncelle ile aynıdır; sayılar oradan okunur
    protected void KendiDonusu(float dt, ref float yaw, ref float yatis)
    {
        float g = giris.Hareket.x, sinir = Mathf.Max(1f, leylek.enFazlaYatis);
        float hedef = giris.RollSol != giris.RollSag ? (giris.RollSag ? sinir : -sinir) : 0f;
        yatis = Mathf.MoveTowards(yatis, hedef, leylek.rollHizi * dt);
        float oran = Mathf.Clamp(yatis / sinir, -1f, 1f);
        float donus = g * oran >= 0f ? leylek.cubukDonusHizi + leylek.yatisDonusEki * Mathf.Abs(oran) : leylek.cubukDonusHizi * (1f - leylek.tersCubukAzalmasi * Mathf.Abs(oran));
        yaw += g * donus * dt;
    }

    // Verilen noktadaki en üst zemin
    protected static Vector3 Zemin(float x, float z, float yedek = 0f) =>
        Physics.Raycast(new Vector3(x, 400f, z), Vector3.down, out RaycastHit h, 500f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point : new Vector3(x, yedek, z);
}
