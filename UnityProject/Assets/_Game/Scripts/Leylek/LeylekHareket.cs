using UnityEngine;

// Leyleğin hareketi: yerde yürüme, koşma, zıplama; kalkış; uçuş; konma; kapaklanma ve checkpoint'e dönüş.
// Hareketi kod sürer (root motion yok). Çarpışma küre taramasıyla yapılır; Rigidbody kullanılmaz.
// Değerler KARARLAR "Uçuş", "Stamina ve termik", "Yerde hareket", "Başarısızlık ve kayıt" bölümlerinden.
//
// Uçuş modeli (enerji = hız + yükseklik):
//   hız değişimi  = -g · sin(burun açısı)         (burun aşağı hız kazandırır, yukarı hız harcar)
//   dikey hız     = hız · sin(burun açısı) - alçalma(hız) + termik
// g oyun için 9,81'den düşüktür: aynı hız farkı daha çok yüksekliğe denk gelir (tırmanış verimli, dalış daha yumuşak).
// Süzülmenin enerji kaybı alçalma eğrisidir; sürüklenme yalnızca rahat hızın üstünde belirgindir (hız tavanını tutar).
// Dalıp çıkmak düz süzülmekten verimli olamaz (iki yönde aynı g; yüksek hızda alçalma ve sürüklenme daha fazla).
[RequireComponent(typeof(LeylekGiris), typeof(LeylekStamina))]
public class LeylekHareket : MonoBehaviour
{
    public enum Durum { Yerde, Havada, Kalkis, Ucus, Kapaklanma }

    // Gövde ve çarpışma
    [Header("Gövde ve çarpışma")]
    [Tooltip("Gövde merkezinin ayak tabanından yüksekliği (m). Leylek 1,1 m.")]
    public float merkezYuksekligi = 0.55f;
    public float yaricap = 0.3f;
    [Tooltip("Uçarken çarpışma küresinin merkeze göre yukarı kayması (m) ve yarıçapı; uçuş pozundaki gövdeye oturur.")]
    public float ucusMerkezEki = 0.15f;
    public float ucusYaricapi = 0.25f;
    public LayerMask carpismaKatmanlari = ~(1 << 2);
    [Tooltip("Su sayılan katman (nehirler).")]
    public int suKatmani = 4;
    public float denizSeviyesi = 0f;

    // Yerde
    [Header("Yerde")]
    public float yurumeHizi = 3.5f;
    public float kosmaHizi = 10f;
    [Tooltip("Koşarak kalkınca kalkış sonunda varılan hız (m/s); koşma hızından bağımsız (Safa, Oturum 29).")]
    public float kosarakKalkisHizi = 13.5f;
    public float yerIvmesi = 20f;
    public float donmeHizi = 540f;
    [Tooltip("Tam koşuda dönüş hızı (derece/sn); yürümede ve dururken donmeHizi. Hızlandıkça dönüş yavaşlar, leylek ark çizer.")]
    public float kosarkenDonmeHizi = 170f;
    [Tooltip("Kamera dönüşünün hareket yönüne yansıma gecikmesi (sn), yürürken. Çubuk yönü değişimi gecikmesizdir (Zelda hissi, Safa Oturum 18).")]
    public float kameraGecikmeYuruyus = 0.1f;
    [Tooltip("Aynı gecikme tam koşuda (sn); hızla yürüme değeri arasında karışır.")]
    public float kameraGecikmeKosma = 0.3f;
    [Tooltip("Keskin dönüş (BotW tarzı, Safa Oturum 18): hareket yönü ile basılan yön arası bu açıyı geçerse (derece) kısa fren, sonra dön ve hızlan.")]
    public float keskinDonusAcisi = 120f;
    [Tooltip("Keskin dönüşün başlaması için en düşük hız (m/s).")]
    public float keskinDonusHizi = 5f;
    [Tooltip("Keskin dönüşteki fren ivmesi (m/s²); 13,5 m/s'den yaklaşık 0,25 sn.")]
    public float keskinFrenIvmesi = 55f;
    [Tooltip("Keskin dönüş, hız bu değerin altına inince biter (m/s).")]
    public float keskinDonusBitisHizi = 0.5f;
    [Tooltip("Dik yüzeyde (enDikEgim üstü) yokuş aşağı kayma ivmesi (m/s²) ve en yüksek kayma hızı (m/s). Safa, Oturum 18.")]
    public float kaymaIvmesi = 25f;
    public float kaymaEnFazlaHiz = 12f;
    [Tooltip("Zemin eğimi ayağın çevresinden 5 noktayla ölçülür: örnek noktaların ayaktan uzaklığı (m).")]
    public float zeminOrnekUzakligi = 0.25f;
    [Tooltip("Zıplamada yükselirken yer çekimi.")]
    public float yerCekimi = 20f;
    [Tooltip("Zıplamada düşerken yer çekimi (daha yumuşak iniş).")]
    public float dusmeYercekimi = 12f;
    [Tooltip("Zıplamanın ilk hızı (m/s): A basılı tutulursa en yükseğe (~2,5 m) çıkılır.")]
    public float ziplamaHizi = 9.9f;
    [Tooltip("A erken bırakılınca yükselme bu hıza kesilir (m/s); kısa basış ~0,3 m zıplar (Safa, Oturum 34).")]
    public float ziplamaKesmeHizi = 3.5f;
    [Tooltip("Zıplamadan inerken ayak yere bu kadar yakınsa (m) A uçuşa geçirmez; konunca yeniden zıplatır.")]
    public float ziplamaTamponYuksekligi = 0.5f;
    [Tooltip("Tampondaki zıplamanın geçerli kaldığı süre (sn).")]
    public float ziplamaTamponSuresi = 0.5f;
    public float havadaKontrol = 15f;
    [Tooltip("Yürürken çıkılabilen / inilebilen en büyük basamak (m).")]
    public float basamak = 0.5f;
    [Tooltip("Basamakta görünüşün yeni yüksekliğe oturma sertliği (1/sn). Çarpışma anında oturur, model yumuşak izler (Safa, Oturum 39).")]
    public float basamakYumusatma = 14f;
    [Tooltip("Yürünebilen en dik eğim (derece).")]
    public float enDikEgim = 50f;
    [Tooltip("Duvara bu açıdan (derece) daha dik basılınca leylek durur, kaymaz; daha eğik basınca açıyla orantılı kayar (Safa, Oturum 34).")]
    public float duvardaDurmaAcisi = 25f;
    [Tooltip("Bu kadar süre durunca konum checkpoint olur (sn).")]
    public float checkpointBekleme = 1f;
    [Tooltip("Kara üstünde uçarken bu aralıkla altındaki uygun yer checkpoint olur (sn; Safa, Oturum 46).")]
    public float havaCheckpointAraligi = 10f;
    [Tooltip("Altındaki yer uygun değilse bu kadar sonra yeniden bakılır (sn).")]
    public float havaCheckpointTekrari = 1f;

    // Kalkış
    [Header("Kalkış")]
    public float kalkisSuresi = 1f;
    [Tooltip("Dururken ve yürürken kalkışın yüksekliği (m). Kalkış hızı o anki yer hızıdır.")]
    public float durustanYukseklik = 6f;
    [Tooltip("Koşarken kalkışın yüksekliği (m).")]
    public float kosarakYukseklik = 4f;
    [Tooltip("Zıplamadan düşerken yer bu kadar uzaksa A kanat açar (m).")]
    public float kanatAcmaYuksekligi = 3f;

    // Uçuş
    [Header("Uçuş")]
    [Tooltip("Burun yukarı/aşağıdayken hız ↔ yükseklik dönüşümündeki yer çekimi (m/s²). Düşük değer: 18 → 12 m/s yavaşlarken 180 / (2 × g) m yükselir (6'da 15 m).")]
    public float yercekimi = 6f;
    [Tooltip("Burun yukarıdayken hızın eridiği çekim (m/s²). Dalıştakinden büyüktür: dalıp çıkan ya da R2 ile hızlanıp burnu diken, A ile çırpandan az yükselir (Safa, Oturum 54).")]
    public float tirmanisCekimi = 9f;
    [Tooltip("Çubuk tam itildiğinde burun açısının değişme hızı (derece/sn).")]
    public float pitchHizi = 105f;
    public float enFazlaPitch = 70f;
    [Tooltip("Çubuk bırakılınca burnun düz süzülmeye dönme hızı (derece/sn).")]
    public float pitchDuzelmeHizi = 50f;
    [Tooltip("Çubuğun düz uçarken verdiği dönüş (derece/sn).")]
    public float cubukDonusHizi = 45f;
    [Tooltip("Air Roll'un kendi dönüşü (derece/sn): L1/R1 basılıyken leylek yattığı yöne kendiliğinden döner. Çubuğun dönüşüne eklenir, onu değiştirmez (Safa, Oturum 54).")]
    public float yatisDonusu = 90f;
    [Tooltip("Air Roll'da yatma ve düze dönme hızı (derece/sn): 180 ile 45°'ye ~0,25 sn.")]
    public float rollHizi = 180f;
    public float enFazlaYatis = 45f;
    [Tooltip("R2'nin yavaşken ivmesi (m/s²); itmeGucHizi'ne kadar sabittir.")]
    public float itmeIvmesi = 8f;
    [Tooltip("Bu hızın üstünde R2 sabit güçlü bir motor gibidir: ivme hızla ters orantılı azalır (m/s).")]
    public float itmeGucHizi = 10f;
    [Tooltip("Bu hızın üstünde R2'nin gücü yarıya iner (m/s); itmeye ve stamina harcamaya devam eder. Düzde ~36'ya kadar çıkar (Safa, Oturum 54).")]
    public float itmeTavani = 30f;
    [Tooltip("Sürüklenme bu hızın üstünde artar: kayıp = katsayı × (hız − rahat hız)² (m/s²). 30 m/s'de ~0,4, 40 m/s'de ~1,1.")]
    public float suruklenmeKatsayisi = 0.0018f;
    public float rahatHiz = 15f;
    [Tooltip("Her hızdaki çok küçük sabit hız kaybı (m/s²); düz süzülmede hız çok yavaş azalır.")]
    public float tabanSuruklenme = 0.015f;
    [Tooltip("Fren basılı değilken bu hızın altında süzülme 'yavaş' sayılır: alçalma artar. Burun hep düz kalır (Safa, Oturum 54).")]
    public float yavasHiz = 10f;
    [Tooltip("Yavaşken gerçekten alçalan leylek bu hıza kadar kendiliğinden toparlanır (m/s). Termikte, çırparken ve frende hız kazanmaz.")]
    public float toparlanmaHizi = 11f;
    [Tooltip("Toparlanmada her 1 m/s alçalmanın verdiği ivme ve en çok ivme (m/s²).")]
    public Vector2 toparlanma = new Vector2(1.5f, 4f);
    [Tooltip("Yavaş süzülmede alçalma (m/s): 0, 3 ve 6 m/s'deki değerler; yavasHiz'de normal eğriye bağlanır.")]
    public Vector3 yavasAlcalma = new Vector3(4.5f, 4f, 2.5f);
    // Fren (paraşüt hali): hız çubuğun istediği hıza kademeli iner; burun kilitli, Air Roll dönüşü hızlandırır (Oturum 45)
    [Header("Fren")]
    [Tooltip("Frende hızın değişme ivmesi (m/s²).")]
    public float frenIvmesi = 3f;
    [Tooltip("Frende alçalmanın tavanı (m/s); fren o anki doğal alçalmayla başlar, giderek buna çıkar.")]
    public float frenAlcalmaTavani = 5f;
    [Tooltip("Fren alçalmasının tavana yumuşakça çıkma süresi (sn).")]
    public float frenGecisSuresi = 2f;
    [Tooltip("Frende yere bu kadar kala (m) alçalma en fazla frenYakinAlcalma olur; bir metre yukarıdan yumuşakça azalır.")]
    public float frenYakinMesafe = 2f;
    public float frenYakinAlcalma = 2f;
    [Tooltip("Frende çubuğun sağ/sol dönüşü (derece/sn), hızdan bağımsız.")]
    public float frenDonusHizi = 120f;
    [Tooltip("Frende Air Roll'un kendi dönüşü (derece/sn): yön vermek gerekmez. Çubuk aynı yöne eklense de toplam bunu geçmez (Safa, Oturum 54).")]
    public float frenAirRollDonusu = 170f;
    [Tooltip("Frende Air Roll'un yatış açısı (derece).")]
    public float frenYatisi = 30f;
    [Tooltip("Frende çubuk ileri itilince süzülme hızı (m/s).")]
    public float frenIleriHiz = 9f;
    [Tooltip("Frende çubuk geri çekilince geri gitme hızı (m/s).")]
    public float frenGeriHiz = 9f;
    [Tooltip("Frende çubukla ileri/geri hızlanma ivmesi (m/s²); frenin kendi yavaşlaması frenIvmesi'dir.")]
    public float frenSurusIvmesi = 14f;
    [Tooltip("Frende çubukla gezinirken çubuk bırakılınca durma ivmesi (m/s²); uçuştan gelen yavaşlama frenIvmesi'dir.")]
    public float frenDurmaIvmesi = 7f;

    [Header("Uçuş (devam)")]
    public float hizTavani = 40f;
    [Tooltip("Fren basılı değilken bu hızın altında çubuk burnu kaldıramaz, kalkık burun düze iner.")]
    public float stallHizi = 3f;
    [Tooltip("Stall'da kalkık burnun düze inme hızı (derece/sn).")]
    public float stallUstDususHizi = 90f;
    [Tooltip("Stall'da burun yukarıdayken alçalma (m/s); stallAlcalmaPitch'ten 60°'ye kademeli artar.")]
    public float stallAlcalma = 5f;
    public float stallAlcalmaPitch = 30f;
    [Tooltip("Hız (m/s) → alçalma (m/s).")]
    public AnimationCurve alcalmaEgrisi;
    // Kanat çırpma (A basılı): yalnızca yükseklik verir, hıza dokunmaz. Yavaş başlar, kanatGucSuresi'nde tam hızına çıkar (Safa, Oturum 54)
    [Tooltip("Bir kanat vuruşunun süresi (sn); kısa dokunuş bir tam vuruş yapar.")]
    public float kanatVurusSuresi = 0.55f;
    [Tooltip("Tam güçte tırmanma hızı (m/s), yavaş ve orta hızda.")]
    public float kanatTirmanma = 12f;
    [Tooltip("Bu hıza kadar tırmanma tamdır; üstünde en yüksek hıza doğru azalır.")]
    public float tirmanmaTamHizi = 14f;
    [Tooltip("En yüksek hızda tam güçte tırmanma hızı (m/s).")]
    public float hizliTirmanma = 9f;
    [Tooltip("A'ya basıldığı andaki güç (tam gücün oranı).")]
    [Range(0f, 1f)] public float kanatIlkGuc = 0.5f;
    // Frende A (Safa, Oturum 54): L2 bırakılmadan hafif yükselme; fren alçalması kesilir, çubukla ileri-geri gitme sürer
    [Tooltip("Frende A basılıyken yükselme (m/s).")]
    public float frenTirmanma = 4f;
    [Tooltip("Frende çırpmanın maliyeti, normal çırpmaya oranı.")]
    public float frenCirpmaMaliyeti = 0.85f;
    [Tooltip("Frende kanat vuruşlarının sıklığı, normale oranı.")]
    public float frenVurusHizi = 1.25f;
    [Tooltip("Basılı tutunca tam güce varma süresi (sn). Bırakınca aynı sürede geri iner; art arda dokunmak basılı tutmaktan kârlı olmaz.")]
    public float kanatGucSuresi = 1.5f;
    [Tooltip("Yükselişin başlarken ve bırakınca yumuşaması (sn).")]
    public float kanatYumusakligi = 0.25f;

    // Dönüş ve çubuk
    [Tooltip("Yatışsız tam çubukla dönüşün saniyede hız kaybı (m/s²).")]
    public float donusHizKaybi = 0.5f;
    [Tooltip("Air Roll dönüşünün hız kaybı, çubuk dönüşününkine göre.")]
    [Range(0f, 1f)] public float yatikDonusKayipOrani = 0.3f;
    [Tooltip("Burun için çubuk ölü bölgesi.")]
    public float pitchOluBolge = 0.1f;
    [Tooltip("Çubuk tam yana itilince burun eşiğine eklenen pay (yana itişte burun oynamaz).")]
    public float pitchYanEsigi = 0.35f;
    [Tooltip("Hiçbir yolla (çırpma, itme, hızla tırmanma, termik) bunun üstüne çıkılmaz (m; Safa, Oturum 54).")]
    public float tavanYuksekligi = 250f;
    [Tooltip("Yükselme tavana bu kadar kala yumuşakça azalmaya başlar (m).")]
    public float tavanSonmesi = 30f;
    [Tooltip("Yer etkisi (Safa, Oturum 15): yüzeye (kara veya su) bu kadar yakın ve yerEtkisiHizi'nin üstünde uçarken stamina daha hızlı dolar (m). Alçalmaya dokunmaz.")]
    public float yerEtkisiMesafesi = 6f;
    public float yerEtkisiHizi = 12f;
    public bool YerEtkisinde { get; private set; }

    // Harita kenarı: sınırın dışında leylek kendiliğinden geri döner; duvar yoktur, sis Atmosfer'dedir (KARARLAR "Dünya sınırı")
    [Header("Harita kenarı")]
    [Tooltip("Sınırı (Atmosfer.sinir) bu kadar geçince dönüş tam güçtedir ve çubuk dışarı çeviremez (m).")]
    public float kenarDonusMesafesi = 200f;
    [Tooltip("Tam güçte geri dönüş hızı (derece/sn).")]
    public float kenarDonusHizi = 60f;
    [Tooltip("Dönerken görünen yana yatış (derece).")]
    public float kenarYatisi = 50f;

    // Ağaç tacı (Safa, Oturum 35): taca konulmaz; içinden geçerken hız yarıya düşer, leylek kısaca sendeler
    [Header("Ağaç tacı")]
    [Tooltip("Taca girince hızın kalan oranı ve bu hıza inme süresi (sn).")]
    [Range(0f, 1f)] public float tacHizOrani = 0.5f;
    public float tacYavaslamaSuresi = 0.3f;
    [Tooltip("Taç hızı bunun altına indirmez (m/s); leylek ağacın içinde stall olmasın.")]
    public float tacEnDusukHiz = 6f;
    [Tooltip("Taçtan çıkınca bu süre içinde girilen taç aynı ağaç sayılır, yeniden yavaşlatmaz (sn).")]
    public float tacAraligi = 0.5f;

    // Çarpma
    [Header("Çarpma")]
    [Tooltip("Konma ve yanma sınırı (m/s): bu hız ve altında konulur, üstünde yere değmek ve duvara dik çarpmak yanmadır.")]
    public float guvenliKonmaHizi = 16f;
    [Tooltip("Konulamayacak kadar dik ama duvar sayılmayan yamacın en dik açısı (°); yavaşça yaslanınca konulur, yerde aşağı kayılır.")]
    public float yamacaKonmaEgimi = 70f;
    [Tooltip("Dik yamaca bu süre yaslanınca konulur (sn).")]
    public float yamacaKonmaSuresi = 0.15f;
    [Tooltip("Hareketli eşyanın üstüne gelen leyleğin dışarı itilme hızı (m/s).")]
    public float hareketliItme = 2.5f;
    [Tooltip("Hareketli eşyada (tekne içi) sıkışan leyleğin dışarı sıçrama hızı (m/s): x yana, y yukarı.")]
    public Vector2 hareketliSicrama = new Vector2(4f, 6.5f);
    [Tooltip("Kanatsız düşüşte (zıplama, kenardan düşme) bu yükseklikten alçaktan düşmek güvenlidir (m); daha yükseği kapaklanma.")]
    public float guvenliDusmeYuksekligi = 10f;
    [Tooltip("Duvara bu açıdan dik gelinirse yanma; daha yatıksa sıyırır (derece).")]
    public float dikCarpmaAcisi = 35f;
    [Tooltip("Modelin dikey boyunun bu oranı su altına girince leylek batar (1 = tamamı; Safa, Oturum 45).")]
    [Range(0f, 1f)] public float suBatmaOrani = 1f;
    [Tooltip("Dibi bu derinliğe kadar olan suda dibe basılır (m). Leyleğin boyundan büyük olmalı: tamamen batınca zaten yanar.")]
    public float basilanSuDerinligi = 1.6f;
    [Tooltip("Suda yürürken derinlik bu değere varınca hız en aza iner (m; leyleğin boyu kadar).")]
    public float suYavaslamaDerinligi = 1.1f;
    [Tooltip("En derin yerde yürüyüş hızının kalan oranı.")]
    [Range(0.1f, 1f)] public float suEnAzHizOrani = 0.3f;
    [Tooltip("Yürürken su bu derinliği geçince ekranda damla uyarısı çıkar (m).")]
    public float suYuruyusUyarisi = 0.55f;
    [Tooltip("Modelin alt noktası suya boyunun bu oranı kadar yaklaşınca, henüz değmeden sıyırma başlar.")]
    [Range(0f, 1f)] public float suYaklasmaOrani = 0.75f;
    [Tooltip("Bu hızın üstünde suya değmeden de sıyırma sayılır (m/s).")]
    public float suSiyirmaHizi = 10f;
    [Tooltip("Su ölçümüne giren model parçaları (kanatlar hariç). LeylekModel doldurur.")]
    public Renderer[] suKaplamasi;
    [Tooltip("Batarken suya gömülme hızı (m/s).")]
    public float batmaHizi = 1.2f;
    public float kapaklanmaSuresi = 1.5f;
    [Tooltip("Kapaklanınca hızın ne kadarıyla yuvarlanılır; duvara çarpınca bu oranla geri sekilir.")]
    public float kapaklanmaSekmesi = 0.3f;
    [Tooltip("Kapaklanıp yere değdikten sonra kararma başlamadan önceki bekleme (sn).")]
    public float kapaklanmaYerdeBekleme = 1.2f;
    [Tooltip("Yere değmese de (çok yüksekten düşüş) kararmanın en geç başladığı an (sn).")]
    public float kapaklanmaEnUzun = 5f;
    public float karartmaSuresi = 0.35f;

    // Dışa açık durum (kamera, görünüş, arayüz okur)
    public Durum AnlikDurum => durum;
    public float Hiz => durum == Durum.Ucus || durum == Durum.Kalkis ? hiz : Time.frameCount - kayisKaresi <= 1 ? kayisHizi : yerHizi.magnitude;
    public float Yaw => yaw;
    public float Pitch => pitch;
    public float Yatis => yatis;
    public float CubukDonus { get; private set; }
    public bool Frenliyor { get; private set; }
    public float DuzeOturmaZamani { get; private set; } = -10f;
    public bool Itiyor { get; private set; }
    public bool KeskinDonus => durum == Durum.Yerde && keskinDonuyor;
    public float ZeminAcisi => zeminAcisi;
    public bool Kayiyor => durum == Durum.Yerde && zeminDik;
    public float DikeyHiz { get; private set; }
    public float TermikOrani { get; private set; }
    [Tooltip("Son su sıyırma temasının zamanı (Time.time); damlacık ve titreşim okur.")]
    public float SonSuTemasi { get; private set; } = -10f;
    public float SonTacGirisi { get; private set; } = -10f;
    public bool SudaBatiyor { get; private set; }
    // Süren vuruşun ilerlemesi (0–1), çırpmıyorsa −1. Basılı tutulurken vuruşlar bağlanır: sona varmadan yeni vuruşun içine geçer
    public float KanatVurusIlerleme => kanatT >= 0f ? kanatT / kanatVurusSuresi : -1f;
    const float vurusBaglanma = 0.8f, vurusBaslangici = 0.1f;
    // Harita kenarında geri dönüyor: oran 0–1 (kamera ve görünüş okur)
    public float KenarDonusu { get; private set; }
    public float KalkisIlerleme => durum == Durum.Kalkis ? durumT / kalkisSuresi : -1f;
    public float KapaklanmaSuresiGecen => durum == Durum.Kapaklanma ? durumT : 0f;
    // Kapaklanınca leylek yere (ya da suya) değdi mi; kararmadan sonra checkpoint'e ışınlandı mı (görünüş sıfırlanır)
    public bool KapaklanmaYerde => durum == Durum.Kapaklanma && kapaklanmaYereDegme >= 0f;
    public bool Isinlandi => durum == Durum.Kapaklanma && isinlandi;
    public Vector3 KapaklanmaHizi => kapaklanmaHizi + Vector3.up * kapaklanmaDikey;
    public float Karartma { get; private set; }
    // Görev ve mini oyunlar: konma ve yanma haberi, çarpınca yanmama, dışarıdan sürme (sabit yükseklikli mini oyunlar)
    public interface ISurucu { void Sur(float dt, ref Vector3 konum, ref float yaw, ref float pitch, ref float yatis, ref float hiz); }
    [System.NonSerialized] public ISurucu surucu;
    [System.NonSerialized] public bool yanmaz;
    public event System.Action Kondu, Yandi;

    // İç mekân kuralları (KARARLAR "İç mekânda"): uçma yok, evde koşma yok; IcMekanGecisi ayarlar
    public bool IcMekan { get; set; }
    public bool KosmaKapali { get; set; }
    bool Kosuyor => giris.Kosma && !KosmaKapali;
    public float YerUstu { get; private set; }
    public float YerUstuMesafe => YerUstu;
    public Vector3 Merkez => transform.position + Vector3.up * merkezYuksekligi;

    // Bileşenler
    LeylekGiris giris;
    LeylekStamina stamina;

    // Durum değişkenleri
    Durum durum;
    float durumT;
    float yaw, pitch, yatis;
    float hiz;
    Vector3 yerHizi;
    bool keskinDonuyor;
    Vector3 kaymaHizi, zeminYokus;
    TasiyanBant bant;       // üstünde durulan taşıma bandı
    Collider bantZemini;
    bool zeminDik;
    float zeminAcisi;
    float kameraYawYumusak;
    bool kameraYawHazir;
    float dikeyHiz;
    bool ziplandi;
    float istenenYerHizi;   // bu karede basılan yönde ulaşılmak istenen yer hızı (m/s); duvar boyunca kayma bununla sınırlanır
    float kanatT = -1f;
    float kanatGuc, kanatDikey;       // çırpmanın gücü (0–1, süreyle artar) ve verdiği dikey hız (m/s)
    bool kanatKilidi;                 // stamina bitince A bırakılana kadar çırpılmaz
    Atmosfer atmosfer;

    float tacHedefHiz = -1f, tacIvmesi, tacSonTemas = -10f;   // taçta inilecek hız (−1: yok)

    float durmaSayaci;
    float kalkisYukseklik, kalkisHedefHiz, kalkisBaslangicHiz;
    const float zeminAramaYuksekligi = 200f;   // başlangıç ve dönüşte zeminin aranacağı yükseklik (m)
    Vector3 kapaklanmaHizi;
    float kapaklanmaDikey;
    float kapaklanmaYereDegme, isinlanmaBas;
    bool isinlandi;
    float batmaSuY;         // batılan suyun yüzeyi: leylek önce yüzeye çıkar, çırpınır, sonra gömülür

    // İçe girme önleme: küre zaten bir yüzeyin içindeyken tarama o yüzeyi görmez; önce dışarı itilir.
    // Ölçü küresi Ignore Raycast katmanında bir tetiktir (kendi ışınlarımız ve başka hiçbir şey onu görmez).
    SphereCollider olcuKuresi;
    readonly Collider[] ortusenler = new Collider[16];
    float frenOrani;
    float tamKarsilama;     // çırpmanın alçalmayı tümüyle karşıladığı yükselme hızı (m/s)
    bool frendeGeziniyor;   // frende çubukla ileri-geri gidildi; bırakınca çabuk durulur
    float dususTepeY;
    float takilmaSuresi;   // havada düşmesi gerekirken yerinde kaldığı süre
    const float sikismaSuresi = 0.3f;
    float ziplamaTamponZamani = -10f;

    // Checkpoint
    Vector3 checkpointKonum;
    float checkpointYaw;
    float havaCheckpointSayaci;
    Vector3 baslangicKonum;
    float baslangicYaw;
    const float checkpointAramaDerinligi = 400f, checkpointYaricapi = 0.7f, checkpointEnDikEgim = 30f, checkpointPuruz = 0.35f;

    const float deri = 0.02f;
    float egimCos;

    // Modelin kök konumuna göre anlık dikey kayması (m); basamakta dolar, sıfıra söner
    public float GorselOfset { get; private set; }

    // Yaşam döngüsü
    void Reset()
    {
        alcalmaEgrisi = VarsayilanAlcalma();
    }

    void Awake()
    {
        giris = GetComponent<LeylekGiris>();
        stamina = GetComponent<LeylekStamina>();
        if (alcalmaEgrisi == null || alcalmaEgrisi.length == 0) alcalmaEgrisi = VarsayilanAlcalma();
        yaw = transform.eulerAngles.y;

        var olcu = new GameObject("CarpismaOlcusu") { layer = 2 };
        olcu.transform.SetParent(transform, false);
        olcuKuresi = olcu.AddComponent<SphereCollider>();
        olcuKuresi.isTrigger = true;
    }

    void Start()
    {
        egimCos = Mathf.Cos(enDikEgim * Mathf.Deg2Rad);
        transform.position = ZemineOtur(transform.position);
        baslangicKonum = transform.position;
        baslangicYaw = yaw;
        CheckpointKaydet();
        Gec(Durum.Yerde);
    }

    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        if (dt <= 0f) return;
        egimCos = Mathf.Cos(enDikEgim * Mathf.Deg2Rad);

        YerUstu = YerMesafesi(60f);
        Frenliyor = false;
        Itiyor = false;
        CubukDonus = 0f;
        TermikOrani = 0f;
        GorselOfset *= Mathf.Exp(-basamakYumusatma * dt);

        if (surucu != null)
        {
            if (durum != Durum.Ucus) Gec(Durum.Ucus);
            durumT += dt;
            CubukDonus = giris.Hareket.x;
            Vector3 surulen = transform.position;
            surucu.Sur(dt, ref surulen, ref yaw, ref pitch, ref yatis, ref hiz);
            transform.SetPositionAndRotation(surulen, Quaternion.Euler(0f, yaw, 0f));
            DikeyHiz = 0f;
            return;
        }

        Vector3 kareBasi = transform.position;
        switch (durum)
        {
            case Durum.Yerde: YerdeGuncelle(dt); break;
            case Durum.Havada: HavadaGuncelle(dt); break;
            case Durum.Kalkis: KalkisGuncelle(dt); break;
            case Durum.Ucus: UcusGuncelle(dt); break;
            case Durum.Kapaklanma: KapaklanmaGuncelle(dt); break;
        }
        KarakterdenKay(kareBasi, dt);
        HavaCheckpointGuncelle(dt);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    void Gec(Durum yeni)
    {
        Durum durumOnce = durum;
        durum = yeni;
        durumT = 0f;
        keskinDonuyor = false;
        kameraYawHazir = false;
        tacHedefHiz = -1f;
        bant = null;
        bantZemini = null;
        if (yeni == Durum.Yerde) { kaymaHizi = Vector3.zero; zeminDik = false; }
        if (yeni != Durum.Ucus) { kanatT = -1f; kanatGuc = kanatDikey = 0f; kanatKilidi = false; KenarDonusu = 0f; }
        // kalkış sırasındaki fazladan basış uçuşa geçince vuruş yaptırmaz; basılı tutulan A sürer
        else if (durumOnce == Durum.Kalkis) giris.ZiplamaTuket();
        takilmaSuresi = 0f;
        if (yeni == Durum.Havada) dususTepeY = transform.position.y;
    }

    // Yerde
    void YerdeGuncelle(float dt)
    {
        durumT += dt;
        Vector2 g = giris.Hareket;

        // Kamera dönüşü hareket yönüne hıza bağlı gecikmeyle yansır (Zelda hissi, Safa Oturum 18):
        // koşarken kamera çevrilince leylek kameraya yay çizerek döner; çubuk yönü değişimi gecikmesizdir
        Vector3 hamIleri = KameraIleri();
        float kameraYaw = Mathf.Atan2(hamIleri.x, hamIleri.z) * Mathf.Rad2Deg;
        if (!kameraYawHazir) { kameraYawYumusak = kameraYaw; kameraYawHazir = true; }
        float onHiz = new Vector2(yerHizi.x, yerHizi.z).magnitude;
        float gecikme = Mathf.Lerp(kameraGecikmeYuruyus, kameraGecikmeKosma, Mathf.InverseLerp(yurumeHizi, kosmaHizi, onHiz));
        kameraYawYumusak = Mathf.LerpAngle(kameraYawYumusak, kameraYaw, 1f - Mathf.Exp(-dt / Mathf.Max(gecikme, 0.001f)));
        Vector3 ileri = Yon(kameraYawYumusak, 0f);
        Vector3 sag = new Vector3(ileri.z, 0f, -ileri.x);
        Vector3 istek = sag * g.x + ileri * g.y;
        if (istek.sqrMagnitude > 1f) istek.Normalize();

        // Hareket ve dönüş (Safa, Oturum 18): hız yüzün baktığı yönü izler (yana kayma yok), koştukça dönüş yavaşlar;
        // hızlıyken ters yöne basılırsa BotW gibi kısa fren yapılır, sonra bastığı yöne dönüp hızlanır
        bool girisVar = istek.sqrMagnitude > 0.01f;
        Vector3 yatayHiz = new Vector3(yerHizi.x, 0f, yerHizi.z);
        float hizDegeri = yatayHiz.magnitude;
        float aciFarki = girisVar && hizDegeri > 0.01f ? Vector3.Angle(yatayHiz, istek) : 0f;

        if (keskinDonuyor)
        {
            if (!girisVar || hizDegeri < keskinDonusBitisHizi || aciFarki < 90f) keskinDonuyor = false;
        }
        else if (girisVar && hizDegeri > keskinDonusHizi && aciFarki > keskinDonusAcisi)
            keskinDonuyor = true;

        if (keskinDonuyor)
        {
            // fren: yön değişmez, yüz eski yöne bakmaya devam eder
            yerHizi = Vector3.MoveTowards(yerHizi, Vector3.zero, keskinFrenIvmesi * dt);
            istenenYerHizi = yerHizi.magnitude;
        }
        else if (!girisVar)
        {
            yerHizi = Vector3.MoveTowards(yerHizi, Vector3.zero, yerIvmesi * dt);
            istenenYerHizi = 0f;
        }
        else
        {
            float donme = Mathf.Lerp(donmeHizi, kosarkenDonmeHizi, Mathf.InverseLerp(yurumeHizi, kosmaHizi, hizDegeri));
            yaw = Mathf.MoveTowardsAngle(yaw, Mathf.Atan2(istek.x, istek.z) * Mathf.Rad2Deg, donme * dt);

            // yüz henüz basılan yöne dönmediyse hız düşük tutulur
            Vector3 yon = Yon(yaw, 0f);
            float hedefHiz = istek.magnitude * (Kosuyor ? kosmaHizi : yurumeHizi);
            hedefHiz *= Mathf.Lerp(0.4f, 1f, Mathf.Clamp01(Vector3.Dot(yon, istek.normalized)));
            // suda derinleştikçe yavaşlar; koşarak girince de hız hemen kesilir (su direnci), yoksa bir anda batılır
            float suOrani = Mathf.Clamp01((SuYuzeyi() - transform.position.y) / suYavaslamaDerinligi);
            if (suOrani > 0f)
            {
                float suSiniri = Mathf.Lerp(Kosuyor ? kosmaHizi : yurumeHizi, yurumeHizi * suEnAzHizOrani, Mathf.Sqrt(suOrani));
                hedefHiz = Mathf.Min(hedefHiz, suSiniri);
                yerHizi = Vector3.ClampMagnitude(yerHizi, suSiniri);
            }
            Vector3 hedef = yon * hedefHiz;
            istenenYerHizi = hedefHiz;
            if (hizDegeri < 0.01f) yerHizi = Vector3.MoveTowards(yerHizi, hedef, yerIvmesi * dt);
            else yerHizi = Vector3.RotateTowards(yerHizi, hedef, 900f * Mathf.Deg2Rad * dt, yerIvmesi * dt);
        }

        stamina.YerdeDoldur(dt);

        // Dik yüzeyde (enDikEgim üstü) yokuş aşağı kayılır; sıkışma yok, zıplama açık (Safa, Oturum 18)
        if (zeminDik) kaymaHizi = Vector3.MoveTowards(kaymaHizi, zeminYokus * kaymaEnFazlaHiz, kaymaIvmesi * dt);
        else kaymaHizi = Vector3.MoveTowards(kaymaHizi, Vector3.zero, 3f * kaymaIvmesi * dt);

        if (!YerdeIlerle((yerHizi + kaymaHizi) * dt)) return;
        if (!BantlaIlerle(dt)) return;

        // Suya yürüyerek girme: derinleşince damla uyarısı, model tamamen batınca yanma (Safa, Oturum 45)
        if (SuYuzeyi() - transform.position.y > suYuruyusUyarisi)
        {
            SonSuTemasi = Time.time;
            if (Batti()) { Kapaklan(true); return; }
        }

        // Checkpoint: sabit yüzeyde 1 sn durunca
        if (yerHizi.sqrMagnitude < 0.01f && !zeminDik)
        {
            durmaSayaci += dt;
            if (durmaSayaci >= checkpointBekleme && bant == null && SuYuzeyi() <= transform.position.y + 0.02f && !(ZeminBul(transform.position, basamak, out RaycastHit altta) && HareketliMi(altta.collider))) CheckpointKaydet();
        }
        else durmaSayaci = 0f;

        // inişten hemen önce basılmış zıplama (tampon) konunca hemen zıplatır
        bool tampon = Time.time - ziplamaTamponZamani < ziplamaTamponSuresi;
        ziplamaTamponZamani = -10f;
        if (giris.ZiplamaTuket() || tampon)
        {
            dikeyHiz = ziplamaHizi;
            ziplandi = true;
            yerHizi += kaymaHizi + (bant != null ? bant.Hiz : Vector3.zero);
            kaymaHizi = Vector3.zero;
            Gec(Durum.Havada);
        }
    }

    // Taşıma bandının üstündeyse bant onu götürür; kendi yürüyüş hızı değişmez
    bool BantlaIlerle(float dt)
    {
        Collider altta = ZeminBul(transform.position, basamak, out RaycastHit zemin) ? zemin.collider : null;
        if (altta != bantZemini)
        {
            bantZemini = altta;
            bant = altta != null ? altta.GetComponentInParent<TasiyanBant>() : null;
        }
        if (bant == null) return true;
        Vector3 once = yerHizi;
        bool yerde = YerdeIlerle(bant.Hiz * dt);
        yerHizi = once;
        return yerde;
    }

    // Yatay adım atar, zemine oturtur. Yer biterse düşmeye geçer ve false döner.
    bool YerdeIlerle(Vector3 adim)
    {
        // küre bir duvarın içinde kaldıysa SphereCast onu görmez: önce yatayda dışarı çıkılır
        DisariIt(Merkez, yaricap, carpismaKatmanlari & ~(1 << suKatmani), true);
        Vector3 konum = transform.position;

        // duvar boyunca kayılır; kayılan yön de denetlenir, köşede iki duvar arasına girilmez
        Vector3 ilkDuvar = Vector3.zero;
        for (int tur = 0; tur < 3 && adim.sqrMagnitude > 1e-10f; tur++)
        {
            float mes = adim.magnitude;
            Vector3 yon = adim / mes;
            if (!Physics.SphereCast(konum + Vector3.up * merkezYuksekligi, yaricap, yon, out RaycastHit duvar, mes + deri, carpismaKatmanlari, QueryTriggerInteraction.Ignore)
                || duvar.normal.y >= egimCos)
                break;
            Vector3 duvarYatay = new Vector3(duvar.normal.x, 0f, duvar.normal.z).normalized;
            // yüzeye paralel ya da ondan uzağa gidiş çarpma değildir (iki eşya arasında sıkışıp kalınmasın, Oturum 32)
            if (Vector3.Dot(yon, duvarYatay) > -0.01f) break;
            // Kayma basılan yöne göre (Oturum 34): leyleğin baktığı yön duvara dike yakınsa durulur (yuvarlak evlerde de
            // ortaya basınca); eğikse duvar boyunca, basılan yönün duvar boyundaki payı kadar (hız × sin açı) kayılır.
            // Eskiden kalan yan hız her karede büyüyüp 3°'lik sapmada bile tam hıza çıkıyordu.
            Vector3 bakis = Yon(yaw, 0f);
            bool duvaraDonuk = Vector3.Dot(bakis, duvarYatay) < 0f;
            if (tur == 0 && duvaraDonuk && Vector3.Angle(-bakis, duvarYatay) < duvardaDurmaAcisi)
            {
                ilkDuvar = duvarYatay;
                adim = Vector3.zero;
                break;
            }
            adim = Vector3.ProjectOnPlane(adim, duvarYatay);
            yerHizi = Vector3.ProjectOnPlane(yerHizi, duvarYatay);
            if (duvaraDonuk)
            {
                float enFazla = istenenYerHizi * Vector3.ProjectOnPlane(bakis, duvarYatay).magnitude;
                float hiz = yerHizi.magnitude;
                if (hiz > enFazla && hiz > 1e-5f)
                {
                    yerHizi *= enFazla / hiz;
                    adim *= enFazla / hiz;
                }
            }
            if (tur == 0) ilkDuvar = duvarYatay;
            else if (tur == 2 || Vector3.Dot(adim, ilkDuvar) < -1e-6f) adim = Vector3.zero;
        }
        // adım tümüyle tıkandıysa eski hız da atılır; yoksa her karede aynı köşeye iter ve ters yöne basınca bile çıkılamaz
        if (ilkDuvar != Vector3.zero && adim.sqrMagnitude <= 1e-10f) yerHizi = Vector3.zero;

        Vector3 yeni = konum + adim;
        if (!ZeminBul(yeni, basamak + 1f, out RaycastHit zemin))
        {
            transform.position = yeni;
            DusmeyeGec();
            return false;
        }

        float fark = zemin.point.y - konum.y;
        bool su = SuMu(zemin.collider) || zemin.point.y < denizSeviyesi - basilanSuDerinligi;

        // Eğim ayağın çevresinden ölçülür (tek üçgenin dikliği yanıltmasın; Safa, Oturum 18)
        Vector3 zn = ZeminNormali(yeni, zemin);
        zeminAcisi = Vector3.Angle(zn, Vector3.up);
        bool dik = zn.y < egimCos && !su;
        zeminDik = dik;
        if (dik) zeminYokus = new Vector3(zn.x, 0f, zn.z).normalized;   // yokuş aşağı yön

        if (su)
        {
            // önü basılamayacak kadar derin: kenardan düşer gibi suya düşülür
            transform.position = yeni;
            DusmeyeGec();
            return false;
        }
        if (fark > basamak)
        {
            // yüksek basamağa çıkılmaz
            yerHizi = Vector3.zero;
            return true;
        }
        if (dik && fark > 0f)
        {
            // dik yokuşa çıkılmaz: yokuş yukarı hız atılır, yana gidilebilir; kayma YerdeGuncelle'de aşağı taşır
            if (Vector3.Dot(adim, zeminYokus) < 0f) yerHizi = Vector3.ProjectOnPlane(yerHizi, zeminYokus);
            return true;
        }
        if (fark < -basamak)
        {
            transform.position = yeni;
            DusmeyeGec();
            return false;
        }

        // Basamak: eğimin açıklamadığı yükseklik farkı görünüşe aktarılmaz, GorselOfset ile yumuşakça kapanır
        float egimFarki = zn.y > 0.2f ? -(zn.x * adim.x + zn.z * adim.z) / zn.y : 0f;
        float sicrama = fark - egimFarki;
        if (Mathf.Abs(sicrama) > 0.03f) GorselOfset = Mathf.Clamp(GorselOfset - sicrama, -basamak, basamak);

        yeni.y = zemin.point.y;
        transform.position = yeni;
        return true;
    }

    void DusmeyeGec()
    {
        yerHizi += kaymaHizi;
        kaymaHizi = Vector3.zero;
        dikeyHiz = 0f;
        ziplandi = false;
        Gec(Durum.Havada);
    }

    // Havada (zıplama veya düşme; kanatlar kapalı)
    void HavadaGuncelle(float dt)
    {
        durumT += dt;
        Vector2 g = giris.Hareket;
        Vector3 ileri = KameraIleri();
        Vector3 sag = new Vector3(ileri.z, 0f, -ileri.x);
        Vector3 istek = sag * g.x + ileri * g.y;
        if (istek.sqrMagnitude > 1f) istek.Normalize();

        float yatayHiz = Mathf.Max(yerHizi.magnitude, Kosuyor ? kosmaHizi : yurumeHizi);
        yerHizi = Vector3.MoveTowards(yerHizi, istek * yatayHiz, havadaKontrol * dt);
        if (istek.sqrMagnitude > 0.01f)
            yaw = Mathf.MoveTowardsAngle(yaw, Mathf.Atan2(istek.x, istek.z) * Mathf.Rad2Deg, donmeHizi * dt);

        if (giris.ZiplamaTuket() && !giris.tamZiplama)
        {
            // Zıplama tamponu (Safa, Oturum 15): inerken yere çok yakınsa A uçuşa geçirmez, konunca yeniden zıplatır.
            // Pay küçüktür; havadaki sürenin büyük kısmında A kalkış yapar.
            if (dikeyHiz < 0f && YerUstu < ziplamaTamponYuksekligi)
                ziplamaTamponZamani = Time.time;
            else if (IcMekan) { }   // içeride uçulmaz
            else if (!ziplandi && YerUstu > kanatAcmaYuksekligi) { KanatAc(); return; }
            else { KalkisBaslat(); return; }
        }

        // A erken bırakılırsa yükselme kesilir: kısa basış alçak, basılı tutmak yüksek zıplar
        if (ziplandi && dikeyHiz > ziplamaKesmeHizi && !giris.ZiplamaBasili) dikeyHiz = ziplamaKesmeHizi;

        dikeyHiz -= (dikeyHiz > 0f ? yerCekimi : dusmeYercekimi) * dt;
        DikeyHiz = dikeyHiz;
        dususTepeY = Mathf.Max(dususTepeY, transform.position.y);
        Vector3 hiz3 = yerHizi + Vector3.up * dikeyHiz;

        // çarpılan yüzey zemin değilse adımın kalanı yüzey boyunca kaydırılır (duvara yaslanınca havada asılı kalınmaz)
        float baslangicY = transform.position.y;
        Vector3 hareket = hiz3 * dt;
        for (int tur = 0; tur < 2; tur++)
        {
            Vector3 once = transform.position;
            if (!Tasi(hareket, out RaycastHit hit, false)) break;
            Vector3 n = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
            if (hit.normal.y >= egimCos)
            {
                // yalnız küre kenara değdiyse ve ayağın altı boşsa konulmaz, kenardan dışarı kayılır
                if (!ZeminBul(transform.position, basamak, out _))
                {
                    yerHizi = n * Mathf.Max(yerHizi.magnitude, yurumeHizi);
                    break;
                }
                // kanatsız düşüşte ölçü düşülen yüksekliktir (Safa, Oturum 15): güvenli yükseklikten alçaksa konulur
                bool yuksektenDustu = dususTepeY - transform.position.y > guvenliDusmeYuksekligi;
                if (yuksektenDustu) Kapaklan(false);
                else Kon();
                return;
            }
            yerHizi = Vector3.ProjectOnPlane(yerHizi, n);
            if (hit.normal.y < -0.5f && dikeyHiz > 0f) dikeyHiz = 0f;
            hareket = Vector3.ProjectOnPlane(hareket - (transform.position - once), hit.normal);
        }

        // iki yüzey arasına sıkışıp düşemiyorsa olduğu yere konar
        bool dusemiyor = dikeyHiz < -2f && baslangicY - transform.position.y < -dikeyHiz * dt * 0.25f;
        takilmaSuresi = dusemiyor ? takilmaSuresi + dt : 0f;
        if (takilmaSuresi > 0.25f) { Kon(); return; }

        // suya düşünce yalnızca model tamamen batarsa yanılır; o ana kadar A ile kanat açılabilir
        if (Batti()) Kapaklan(true);
    }

    void KanatAc()
    {
        Vector3 yatay = new Vector3(yerHizi.x, 0f, yerHizi.z);
        hiz = Mathf.Max(yatay.magnitude, 6f);
        if (yatay.sqrMagnitude > 0.25f) yaw = Mathf.Atan2(yatay.x, yatay.z) * Mathf.Rad2Deg;
        pitch = -15f;
        yatis = 0f;
        Gec(Durum.Ucus);
    }

    // Kalkış (2–3 güçlü vuruş; stamina harcamaz)
    void KalkisBaslat()
    {
        Vector3 yatay = new Vector3(yerHizi.x, 0f, yerHizi.z);
        bool kosarak = yatay.magnitude > yurumeHizi + 0.5f;
        kalkisYukseklik = kosarak ? kosarakYukseklik : durustanYukseklik;
        // havaya o anki hızla çıkılır (Safa, Oturum 15): dururken 0, yürürken ~3,5; koşarak kalkışta hız kalkış boyunca 13,5 m/s'ye çıkar (Oturum 29)
        kalkisHedefHiz = kosarak ? Mathf.Max(yatay.magnitude, kosarakKalkisHizi) : yatay.magnitude;
        kalkisBaslangicHiz = yatay.magnitude;
        if (yatay.sqrMagnitude > 0.25f) yaw = Mathf.Atan2(yatay.x, yatay.z) * Mathf.Rad2Deg;
        pitch = 0f;
        yatis = 0f;
        hiz = kalkisBaslangicHiz;
        Gec(Durum.Kalkis);
    }

    void KalkisGuncelle(float dt)
    {
        durumT += dt;
        float u = Mathf.Clamp01(durumT / kalkisSuresi);

        yaw += giris.Hareket.x * cubukDonusHizi * dt;
        CubukDonus = giris.Hareket.x;

        hiz = Mathf.Lerp(kalkisBaslangicHiz, kalkisHedefHiz, Mathf.SmoothStep(0f, 1f, u));
        float s = Mathf.Sin(Mathf.PI * u);
        float dikey = kalkisYukseklik / kalkisSuresi * 2f * s * s;
        DikeyHiz = dikey;

        Vector3 hiz3 = Yon(yaw, 0f) * hiz + Vector3.up * dikey;
        if (Tasi(hiz3 * dt, out RaycastHit hit) && hit.normal.y < egimCos && !SuMu(hit.collider))
        {
            // kalkışta duvara sürtünme: yana kay
            Vector3 n = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
            Vector3 kay = Vector3.ProjectOnPlane(Yon(yaw, 0f), n);
            if (kay.sqrMagnitude > 0.01f) yaw = Mathf.Atan2(kay.x, kay.z) * Mathf.Rad2Deg;
        }

        if (u >= 1f)
        {
            hiz = kalkisHedefHiz;
            Gec(Durum.Ucus);
        }
    }

    // Uçuş
    void UcusGuncelle(float dt)
    {
        durumT += dt;
        Vector2 g = giris.Hareket;
        bool fren = giris.Fren;
        bool itme = giris.Itme && !fren;
        Frenliyor = fren;
        CubukDonus = g.x;
        // Frende çırparken fren alçalması silinir; A bırakılınca baştan, yumuşakça gelir
        frenOrani = !fren ? 0f : kanatT >= 0f ? Mathf.MoveTowards(frenOrani, 0f, dt / 0.3f) : Mathf.MoveTowards(frenOrani, 1f, dt / Mathf.Max(0.01f, frenGecisSuresi));
        if (!fren) frendeGeziniyor = false;
        bool geriGidiyor = hiz < 0f;

        // Burun açısı: çubuk bırakılınca yavaşça düz süzülmeye döner. Frende çubuk burnu oynatmaz.
        // Çubuk yana itilirken parmağın verdiği küçük aşağı-yukarı burnu oynatmasın: eşik yana itme oranında büyür.
        float pitchHam = giris.BurunTers ? g.y : -g.y;
        float pitchEsigi = pitchOluBolge + pitchYanEsigi * Mathf.Abs(g.x);
        float pitchGirdi = Mathf.Sign(pitchHam) * Mathf.Max(0f, Mathf.Abs(pitchHam) - pitchEsigi) / Mathf.Max(0.01f, 1f - pitchEsigi);
        if (fren) pitchGirdi = 0f;
        // Stall (Safa, Oturum 16): çok yavaşken çubuk burnu kaldıramaz (asılı kalınmasın); aşağı vermek serbest
        bool stall = !fren && hiz < stallHizi;
        if (stall) pitchGirdi = Mathf.Min(pitchGirdi, 0f);
        if (pitchGirdi != 0f)
            pitch = Mathf.Clamp(pitch + pitchGirdi * pitchHizi * dt, -enFazlaPitch, enFazlaPitch);
        // Çubuk bırakılınca burun düze döner ve düz kalır; stall'da kalkık burun daha hızlı iner
        else pitch = Mathf.MoveTowards(pitch, 0f, (stall && pitch > 0f ? stallUstDususHizi : pitchDuzelmeHizi) * dt);
        if (stall && pitchGirdi != 0f && pitch > 0f) pitch = Mathf.MoveTowards(pitch, 0f, stallUstDususHizi * dt);

        // Air Roll (Safa, Oturum 16): basılıyken tam yatış (45°), bırakınca düze döner; ara açı yok.
        // İkisi birden basılıysa düz; frende yatış daha azdır (frenYatisi). Düze varınca görünüş kısa bir "oturma" sallantısı yapar.
        float yatisSiniri = fren ? frenYatisi : enFazlaYatis;
        float hedefYatis = 0f;
        if (giris.RollSol != giris.RollSag) hedefYatis = giris.RollSag ? yatisSiniri : -yatisSiniri;
        float oncekiYatis = yatis;
        yatis = Mathf.MoveTowards(yatis, hedefYatis, rollHizi * dt);
        if (oncekiYatis != 0f && yatis == 0f) DuzeOturmaZamani = Time.time;

        // Dönüş: çubuk ve Air Roll ayrı ayrı döndürür, birbirini değiştirmez (Safa, Oturum 54). Leylek yattığı yöne kendiliğinden döner.
        float yatisOrani = Mathf.Clamp(yatis / Mathf.Max(1f, yatisSiniri), -1f, 1f);
        float donus = g.x * (fren ? frenDonusHizi : cubukDonusHizi) + yatisOrani * (fren ? frenAirRollDonusu : yatisDonusu);
        if (fren) donus = Mathf.Clamp(donus, -frenAirRollDonusu, frenAirRollDonusu);
        yaw += KenardaDondur(donus, dt);

        // Hız: burun açısı, dönüş, itme, fren
        float sinP = Mathf.Sin(pitch * Mathf.Deg2Rad);
        // Tavana yaklaşınca yükselme söner; tırmanamayan leylek hızını da boşuna harcamaz
        float tavanOrani = Mathf.Clamp01((tavanYuksekligi - transform.position.y) / Mathf.Max(0.01f, tavanSonmesi));
        hiz -= (sinP > 0f ? tirmanisCekimi * sinP * tavanOrani : yercekimi * sinP) * dt;
        // Dönüş hız kaybettirir; Air Roll daha az
        if (!fren) hiz -= donusHizKaybi * (Mathf.Abs(g.x) + yatikDonusKayipOrani * Mathf.Abs(yatisOrani)) * dt;
        // R2: sabit güçlü motor gibi iter. itmeTavani'nın üstünde gücü yarıya iner, basılı tutuldukça itmeye ve harcamaya devam eder.
        float ust = Mathf.InverseLerp(itmeTavani - 1f, itmeTavani + 1f, hiz);
        if (itme && stamina.ItmeHarca(dt, ust))
        {
            hiz += itmeIvmesi * Mathf.Min(1f, itmeGucHizi / Mathf.Max(1f, hiz)) * Mathf.Lerp(1f, 0.5f, ust) * dt;
            Itiyor = true;
        }
        // Sürüklenme: düz süzülmede hız çok yavaş azalır, rahat hızın üstünde belirgin
        float fazla = Mathf.Max(0f, hiz - rahatHiz);
        if (hiz > 0f) hiz = Mathf.Max(0f, hiz - (tabanSuruklenme + suruklenmeKatsayisi * fazla * fazla) * dt);
        // Fren: hız kademeli olarak çubuğun istediği hıza iner (ileri itince yavaş süzülme, geri çekince geri, bırakınca durma)
        if (fren)
        {
            float hedefHiz = g.y >= 0f ? frenIleriHiz * g.y : frenGeriHiz * g.y;
            // aynı yönde hedefe doğru yavaşlamak frenin kendisidir (yumuşak); hızlanmak çubuğun işidir (çevik);
            // gidişin tersine itmek, çubuk ne kadar itildiyse o kadar sert yavaşlatır
            bool tersYon = hiz * hedefHiz < 0f, yalnizYavaslama = !tersYon && Mathf.Abs(hedefHiz) < Mathf.Abs(hiz);
            if (!yalnizYavaslama && Mathf.Abs(g.y) > 0.2f && Mathf.Abs(hiz) <= Mathf.Max(frenIleriHiz, frenGeriHiz)) frendeGeziniyor = true;
            float durma = frendeGeziniyor ? frenDurmaIvmesi : frenIvmesi;
            hiz = Mathf.MoveTowards(hiz, hedefHiz, (yalnizYavaslama ? durma : tersYon ? Mathf.Lerp(durma, frenSurusIvmesi, Mathf.Abs(g.y)) : frenSurusIvmesi) * dt);
        }
        // Geri giderken fren bırakılırsa hız birden kesilmez
        else if (geriGidiyor) hiz = Mathf.MoveTowards(hiz, 0f, frenSurusIvmesi * dt);
        // Yavaşken toparlanma: ancak gerçekten alçalıyorsa (önceki karenin dikey hızı) kaybettiği yükseklik hıza döner.
        // Termikte asılıyken ya da çırparken alçalmadığı için ileri kaymaz (Safa, Oturum 54)
        else if (hiz < toparlanmaHizi && pitch <= 0f && DikeyHiz < 0f && TermikOrani <= 0f && kanatT < 0f)
            hiz = Mathf.Min(toparlanmaHizi, hiz + Mathf.Min(toparlanma.y, -DikeyHiz * toparlanma.x) * dt);
        TacYavaslat(dt);
        hiz = Mathf.Clamp(hiz, fren || geriGidiyor ? -frenGeriHiz : 0f, hizTavani);

        // Alçalma
        float alcalma = alcalmaEgrisi.Evaluate(Mathf.Abs(hiz));
        // Yavaş süzülme (Safa, Oturum 16): düşük hızda leylek asılı kalmasın; frende değil
        if (!fren && hiz < yavasHiz)
        {
            float yavas = hiz <= 3f ? Mathf.Lerp(yavasAlcalma.x, yavasAlcalma.y, hiz / 3f)
                : hiz <= 6f ? Mathf.Lerp(yavasAlcalma.y, yavasAlcalma.z, (hiz - 3f) / 3f)
                : Mathf.Lerp(yavasAlcalma.z, alcalmaEgrisi.Evaluate(yavasHiz), (hiz - 6f) / Mathf.Max(0.01f, yavasHiz - 6f));
            alcalma = Mathf.Max(alcalma, yavas);
        }
        // Stall'da burun yukarıdayken leylek tutunamaz, belirgin düşer (hız azaldıkça ve burun kalktıkça artar)
        if (stall && pitch > stallAlcalmaPitch)
        {
            float t = Mathf.InverseLerp(stallHizi, 0f, hiz) * Mathf.InverseLerp(stallAlcalmaPitch, 60f, pitch);
            alcalma = Mathf.Lerp(alcalma, Mathf.Max(alcalma, stallAlcalma), t);
        }
        YerEtkisinde = YerUstu < yerEtkisiMesafesi && hiz > yerEtkisiHizi;
        // Fren (Safa, Oturum 15): alçalma o anki doğal alçalmayla başlar, frenGecisSuresi içinde yumuşakça
        // frenAlcalmaTavani'na çıkar; yere frenYakinMesafe kala en fazla frenYakinAlcalma olur (1 m yukarıdan yumuşakça azalır).
        if (fren)
        {
            alcalma = Mathf.Lerp(alcalma, Mathf.Max(alcalma, frenAlcalmaTavani), Mathf.SmoothStep(0f, 1f, frenOrani));
            float yakinlik = Mathf.InverseLerp(frenYakinMesafe + 1f, frenYakinMesafe, YerUstu);
            alcalma = Mathf.Lerp(alcalma, Mathf.Min(alcalma, frenYakinAlcalma), yakinlik);
        }

        // Kanat çırpma: A basılı tutulduğu sürece vuruşlar birbirine bağlanır, güç kanatGucSuresi'nde tama çıkar; bırakınca vuruş biter,
        // leylek süzülür. Kısa dokunuş bir tam vuruştur. Güç bırakınca da aynı hızla azaldığı için dokunup bırakmak basılı tutmayı geçemez.
        bool yeniBasis = giris.ZiplamaTuket();
        bool basili = giris.CirpmaBasili;
        if (!giris.CirpmaBasili) kanatKilidi = false;
        // Frende aynı vuruş daha küçük ve sıktır, yalnızca hafifçe yükseltir.
        if (kanatT < 0f && !kanatKilidi && (yeniBasis || basili))
        {
            if (stamina.CirpmaYeter()) { kanatT = 0f; kanatGuc = Mathf.Max(kanatGuc, kanatIlkGuc); }
            else kanatKilidi = true;
        }
        if (kanatT >= 0f && !stamina.CirpmaHarca(dt * (fren ? frenCirpmaMaliyeti : Mathf.Max(kanatGuc, kanatIlkGuc)))) { kanatT = -1f; kanatKilidi = true; }
        bool cirpiyor = kanatT >= 0f;
        kanatGuc = Mathf.MoveTowards(kanatGuc, !basili || !cirpiyor ? 0f : fren ? kanatIlkGuc : 1f, (1f - kanatIlkGuc) / Mathf.Max(0.01f, kanatGucSuresi) * dt);
        if (cirpiyor)
        {
            kanatT += dt * (fren ? frenVurusHizi : 1f);
            if (fren && basili && kanatT >= kanatVurusSuresi) kanatT -= kanatVurusSuresi;
            else if (!fren && basili && kanatT >= kanatVurusSuresi * vurusBaglanma) kanatT = kanatVurusSuresi * vurusBaslangici;
            else if (kanatT >= kanatVurusSuresi) kanatT = -1f;
        }
        float tirmanma = !cirpiyor ? 0f : fren ? frenTirmanma : Mathf.Max(kanatGuc, kanatIlkGuc) * Mathf.Lerp(kanatTirmanma, hizliTirmanma, Mathf.InverseLerp(tirmanmaTamHizi, hizTavani, hiz));
        kanatDikey = Mathf.Lerp(kanatDikey, tirmanma, 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, kanatYumusakligi)));
        // Çırpma gücü oranında doğal alçalmayı da karşılar: yarım güçte kısa kısa basmak alçalmayı yarı fiyata silmez (Neon, Oturum 54)
        // (frenden çıkarken ölçü yumuşakça değişir ki yükselme birden kesilmesin)
        tamKarsilama = Mathf.MoveTowards(tamKarsilama, fren ? frenTirmanma : hizliTirmanma, 10f * dt);
        alcalma *= 1f - Mathf.Clamp01(kanatDikey / Mathf.Max(0.01f, tamKarsilama));

        // Termik: alçalmayı karşılar ve net "güç" kadar yükseltir; tepede söner (leylek tepeye yakın asılı kalır).
        // L2 ile durunca da yerinde yükselinir (fren alçalması da karşılanır).
        Termik termik = Termik.Bul(transform.position, out float termikOran);
        float termikDikey = termik != null ? (termik.guc + alcalma) * termikOran : 0f;
        TermikOrani = termikOran;

        // Stamina: süzülürken dolar; yere yakın uçarken (yer etkisi, adrenalin) daha hızlı, termiğin içinde de hızlı (Safa, Oturum 51)
        // R2 ya da A basılı tutulurken dolmaz (yoksa stamina bitince itme ve çırpma açılıp kapanır)
        if (!giris.Itme && kanatT < 0f && !kanatKilidi) stamina.SuzulurkenDoldur(dt, YerEtkisinde || termik != null);

        float dikey = hiz * sinP - alcalma + kanatDikey + termikDikey;
        if (dikey > 0f) dikey *= tavanOrani;
        Vector3 hiz3 = Yon(yaw, 0f) * (hiz * Mathf.Cos(pitch * Mathf.Deg2Rad)) + Vector3.up * dikey;
        DikeyHiz = dikey;

        // Su, çarpışmayla değil modelin suya gömülme oranıyla denetlenir (SuDenetle)
        Vector3 once = transform.position;
        if (Tasi(hiz3 * dt, out RaycastHit hit, false))
        {
            // hareketli eşyaya (sallanan tekne, değirmen kanadı) konulmaz: üstünden dışarı kayılır (KARARLAR "Konma")
            bool hareketli = hiz3.magnitude <= guvenliKonmaHizi && HareketliMi(hit.collider);
            if (hit.normal.y >= egimCos && !hareketli)
            {
                // konulabilir zemin: konma hızı ve altında konulur, üstünde kapaklanma
                if (hiz3.magnitude <= guvenliKonmaHizi) Kon();
                else Kapaklan(false);
                return;
            }
            // Duvar (konulamayan dik yüzey): yalnızca konma hızının üstünde dik çarpma yanmadır.
            // Diğer her temasta leylek yüzey boyunca kayar; hız kaybı yok.
            float aci = Mathf.Asin(Mathf.Clamp01(Vector3.Dot(hiz3.normalized, -hit.normal))) * Mathf.Rad2Deg;
            if (aci > dikCarpmaAcisi && hiz3.magnitude > guvenliKonmaHizi) { Kapaklan(false, hit.normal); return; }
            Vector3 n = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
            Vector3 kay = Vector3.ProjectOnPlane(Yon(yaw, 0f), n);
            if (kay.sqrMagnitude > 0.01f) yaw = Mathf.Atan2(kay.x, kay.z) * Mathf.Rad2Deg;
            // Adımın kalanı yüzey boyunca sürer; alçalırken yamaca değen leylek olduğu yerde asılı kalmaz (hata notu 13, Oturum 44)
            Tasi(Vector3.ProjectOnPlane(hiz3 * dt - (transform.position - once), hit.normal), out _, false);
            bool sikisti = false;
            if (hareketli)
            {
                Vector3 disari = Vector3.ProjectOnPlane(transform.position - hit.collider.bounds.center, Vector3.up);
                disari = disari.sqrMagnitude > 0.0001f ? disari.normalized : Yon(yaw, 0f);
                Vector3 itmeOnce = transform.position;
                Tasi(disari * (hareketliItme * dt), out _, false);
                // dışarı itilemiyor ve ilerleyemiyorsa (teknenin içi) kısa süre sonra dışarı sıçrar; uçuş hâlinde asılı kalmaz
                sikisti = (transform.position - itmeOnce).magnitude < hareketliItme * 0.4f * dt
                    && (transform.position - once).magnitude < hiz3.magnitude * 0.5f * dt;
                if (sikisti && takilmaSuresi + dt > sikismaSuresi)
                {
                    DusmeyeGec();
                    hiz = pitch = yatis = 0f;
                    yerHizi = disari * hareketliSicrama.x;
                    dikeyHiz = hareketliSicrama.y;
                    return;
                }
            }
            // Dik yamaca ya da iki çıkıntının arasına yaslanıp kalınca konulur; dik yamaçta yerdeyken aşağı kayılır
            bool oturdu = dikey < -0.5f && once.y - transform.position.y < -dikey * dt * 0.25f;
            bool yaslandi = !hareketli && dikey < 0f && hiz3.magnitude <= guvenliKonmaHizi && (hit.normal.y >= Mathf.Cos(yamacaKonmaEgimi * Mathf.Deg2Rad) || oturdu);
            takilmaSuresi = yaslandi || sikisti ? takilmaSuresi + dt : 0f;
            if (yaslandi && takilmaSuresi > yamacaKonmaSuresi) { Kon(); return; }
        }
        else takilmaSuresi = 0f;

        if (SuDenetle(hiz3)) return;

        // Yer teması: suda olduğu gibi modelin o anki pozdaki en alt noktasıyla ölçülür (uçarken bacaklar geride,
        // model ayak noktasının ~0,4 m üstündedir; ayak noktasıyla ölçmek yere değmeden yanmaya yol açıyordu)
        Kaplama(out float modelAlt, out _);
        Vector3 olcum = new Vector3(transform.position.x, modelAlt + 1f, transform.position.z);
        if (hiz3.y <= 0f && Physics.Raycast(olcum, Vector3.down, out RaycastHit ayak, 1.05f, carpismaKatmanlari & ~(1 << suKatmani), QueryTriggerInteraction.Ignore)
            && ayak.point.y >= modelAlt - 0.05f)
        {
            if (SuMu(ayak.collider)) return;
            if (ayak.normal.y < egimCos) return;
            if (hiz3.magnitude <= guvenliKonmaHizi && HareketliMi(ayak.collider)) return;
            if (hiz3.magnitude <= guvenliKonmaHizi) Kon();
            else Kapaklan(false);
        }
    }

    // Harita kenarı: istenen dönüşü (derece/sn) alır, bu karede dönülecek açıyı verir. Sınırın dışında leylek en yakın iç noktaya döner;
    // ne kadar dışarıdaysa o kadar kuvvetli, çubuğun dışarı çevirmesi de o kadar zayıf. İçeri yönelince dönüş biter.
    float KenardaDondur(float istenen, float dt)
    {
        if (atmosfer == null) atmosfer = FindAnyObjectByType<Atmosfer>();
        if (atmosfer == null) return istenen * dt;
        Vector3 p = transform.position;
        Vector4 s = atmosfer.sinir;
        var icNokta = new Vector2(Mathf.Clamp(p.x, s.x + kenarDonusMesafesi, s.z - kenarDonusMesafesi), Mathf.Clamp(p.z, s.y + kenarDonusMesafesi, s.w - kenarDonusMesafesi));
        float disari = Mathf.Max(Mathf.Max(s.x - p.x, p.x - s.z), Mathf.Max(s.y - p.z, p.z - s.w));
        float guc = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(disari / Mathf.Max(1f, kenarDonusMesafesi)));
        float fark = 0f;
        if (guc > 0f)
        {
            // frende geri geri gidiyorsa sırtı içeri döner
            fark = Mathf.DeltaAngle(yaw, Mathf.Atan2(icNokta.x - p.x, icNokta.y - p.z) * Mathf.Rad2Deg + (hiz < 0f ? 180f : 0f));
            if (istenen * fark < 0f) istenen *= 1f - guc;
        }
        float hedef = Mathf.Clamp(fark * 2f, -kenarDonusHizi, kenarDonusHizi) * guc;
        KenarDonusu = Mathf.MoveTowards(KenarDonusu, hedef / Mathf.Max(1f, kenarDonusHizi), dt * 1.5f);
        return (istenen + KenarDonusu * kenarDonusHizi) * dt;
    }

    // Taca girişte bir kez: hız, giriş hızının tacHizOrani katına tacYavaslamaSuresi içinde iner
    void TacYavaslat(float dt)
    {
        if (AgacTaci.Icinde(Merkez + Vector3.up * ucusMerkezEki, ucusYaricapi))
        {
            if (Time.time - tacSonTemas > tacAraligi && hiz > tacEnDusukHiz)
            {
                tacHedefHiz = Mathf.Max(hiz * tacHizOrani, tacEnDusukHiz);
                tacIvmesi = (hiz - tacHedefHiz) / Mathf.Max(0.01f, tacYavaslamaSuresi);
                SonTacGirisi = Time.time;
            }
            // yavaş (tacEnDusukHiz altı) temas sayılmaz: içeride hızlanınca yavaşlama yine başlar
            if (hiz > tacEnDusukHiz || tacHedefHiz >= 0f) tacSonTemas = Time.time;
        }
        if (tacHedefHiz < 0f) return;
        hiz = Mathf.Max(tacHedefHiz, hiz - tacIvmesi * dt);
        if (hiz <= tacHedefHiz || Time.time - SonTacGirisi > tacYavaslamaSuresi * 2f) tacHedefHiz = -1f;
    }

    // Su: modelin o anki pozundaki dikey kaplaması ölçülür (kanatlar hariç; açıya göre değişir).
    // Sıyırma: hızlıyken modelin alt noktası suya boyunun %75'i kadar yaklaşınca (henüz değmeden), yavaşken değince başlar;
    // hız kaybı yok, süre yok, yüzeyde tutma yok. Hız ne olursa olsun yalnızca modelin tamamı batınca yanılır (Safa, Oturum 45).
    bool SuDenetle(Vector3 hiz3)
    {
        float suY = SuYuzeyi();
        Kaplama(out float alt, out float ust);
        float gomulme = suY - alt;
        float boy = Mathf.Max(0.1f, ust - alt);
        if (gomulme < -boy * suYaklasmaOrani) return false;
        bool hizli = hiz3.magnitude > suSiyirmaHizi;
        if (gomulme <= 0f && !hizli) return false;   // yavaşken suyun üstündeki bölge bir şey yapmaz
        SonSuTemasi = Time.time;
        if (gomulme < boy * suBatmaOrani) return false;
        Kapaklan(true);
        return true;
    }

    bool Batti()
    {
        Kaplama(out float alt, out float ust);
        return SuYuzeyi() - alt >= Mathf.Max(0.1f, ust - alt) * suBatmaOrani;
    }

    // Leyleğin altındaki su yüzeyi: deniz (denizSeviyesi) ya da nehir çarpıştırıcısının üstü
    float SuYuzeyi()
    {
        float suY = denizSeviyesi;
        Vector3 p = transform.position;
        if (Physics.Raycast(p + Vector3.up * 3f, Vector3.down, out RaycastHit h, 6f, 1 << suKatmani, QueryTriggerInteraction.Ignore))
            suY = Mathf.Max(suY, h.point.y);
        return suY;
    }

    // Altında su var mı (efektler okur): su yüzü ve modelin alt noktasının sudan yüksekliği (suya girince eksi)
    public bool SuUstunde(out float suY, out float yukseklik)
    {
        suY = denizSeviyesi;
        yukseklik = 1000f;
        Vector3 p = transform.position;
        if (p.y > denizSeviyesi + 200f || IcMekan) return false;
        if (Physics.Raycast(p + Vector3.up * 1.5f, Vector3.down, out RaycastHit h, 45f, carpismaKatmanlari, QueryTriggerInteraction.Ignore) && h.point.y > denizSeviyesi)
        {
            if (!SuMu(h.collider)) return false;
            suY = h.point.y;
        }
        Kaplama(out float alt, out _);
        yukseklik = alt - suY;
        return yukseklik < 40f;
    }

    // Modelin dünyadaki en alt ve en üst noktası; ölçülecek parça yoksa ayak tabanı ve 1,1 m boy
    void Kaplama(out float alt, out float ust)
    {
        alt = float.MaxValue;
        ust = float.MinValue;
        if (suKaplamasi != null)
            foreach (var r in suKaplamasi)
            {
                if (r == null) continue;
                Bounds b = r.bounds;
                alt = Mathf.Min(alt, b.min.y);
                ust = Mathf.Max(ust, b.max.y);
            }
        if (alt > ust)
        {
            alt = transform.position.y;
            ust = alt + 1.1f;
        }
    }

    // Konma
    void Kon()
    {
        // su dibine değdi ama su durulamayacak kadar derinse konulmaz, batılır (küre değince ayak dibin altına inebilir; derinlik dipten ölçülür)
        float yukari = basamak + 0.5f;
        if (Physics.Raycast(transform.position + Vector3.up * yukari, Vector3.down, out RaycastHit dip, yukari + basamak, carpismaKatmanlari & ~(1 << suKatmani), QueryTriggerInteraction.Ignore)
            && SuYuzeyi() - dip.point.y > basilanSuDerinligi) { Kapaklan(true); return; }
        bool zeminVar = ZeminBul(transform.position, basamak * 2f, out RaycastHit zemin);
        if (zeminVar && SuMu(zemin.collider)) return;   // ayağın altı derin su: suyun yüzüne konulmaz
        Vector3 yatay = durum == Durum.Ucus ? Yon(yaw, 0f) * hiz * Mathf.Cos(pitch * Mathf.Deg2Rad) : yerHizi;
        yatay.y = 0f;
        yerHizi = Vector3.ClampMagnitude(yatay, kosmaHizi);
        // çıkıntının kenarına konarken ışın boşluğa bakarsa aşağıya ışınlanılmaz, yerde düşmeye geçilir
        if (zeminVar) transform.position = new Vector3(transform.position.x, zemin.point.y, transform.position.z);
        pitch = 0f;
        yatis = 0f;
        hiz = 0f;
        dikeyHiz = 0f;
        durmaSayaci = 0f;
        Gec(Durum.Yerde);
        Kondu?.Invoke();
    }

    // Kapaklanma → kararma → checkpoint
    // Karada: leylek yer çekimiyle zemine düşer, hızının bir kısmıyla yuvarlanır; duvardan geri seker (Safa, Oturum 17).
    // Suda: leylek hızla yavaşlayıp çırpınarak suya gömülür (görünüş SudaBatiyor'u okur)
    void Kapaklan(bool su, Vector3 duvarNormali = default)
    {
        if (yanmaz)
        {
            // Yanmaz: yüzeyden seker, uçuş sürer
            Vector3 s = Yon(yaw, 0f), dn = new Vector3(duvarNormali.x, 0f, duvarNormali.z);
            if (dn.sqrMagnitude > 1e-4f && Vector3.Dot(s, dn) < 0f) { s = Vector3.Reflect(s, dn.normalized); yaw = Mathf.Atan2(s.x, s.z) * Mathf.Rad2Deg; }
            hiz = Mathf.Max(8f, hiz * 0.6f);
            pitch = Mathf.Max(pitch, 12f);
            transform.position += Vector3.up * 0.4f;
            if (durum != Durum.Ucus) Gec(Durum.Ucus);
            return;
        }
        Yandi?.Invoke();
        bool ucarken = durum == Durum.Ucus || durum == Durum.Kalkis;
        Vector3 v = ucarken ? Yon(yaw, 0f) * hiz : new Vector3(yerHizi.x, 0f, yerHizi.z);
        Vector3 n = new Vector3(duvarNormali.x, 0f, duvarNormali.z);
        if (n.sqrMagnitude > 1e-4f && Vector3.Dot(v, n) < 0f) v = Vector3.Reflect(v, n.normalized);
        kapaklanmaHizi = v * kapaklanmaSekmesi;
        kapaklanmaDikey = durum == Durum.Havada ? Mathf.Min(dikeyHiz, 0f) * 0.3f : 0f;
        SudaBatiyor = su;
        if (su) batmaSuY = SuYuzeyi();
        isinlandi = false;
        kapaklanmaYereDegme = -1f;
        Gec(Durum.Kapaklanma);
        // uçuş küresinden yer küresine geçince küre yüzeye taşabilir
        DisariIt(Merkez, yaricap, carpismaKatmanlari & ~(1 << suKatmani));
    }

    void KapaklanmaGuncelle(float dt)
    {
        durumT += dt;
        kapaklanmaHizi = Vector3.MoveTowards(kapaklanmaHizi, Vector3.zero, (SudaBatiyor ? 12f : 8f) * dt);
        if (!isinlandi && SudaBatiyor)
        {
            // önce yüzeye çıkıp çırpınır (yoksa suyun altında kalıp görünmezdi), sonra gömülür
            Vector3 p = transform.position + kapaklanmaHizi * dt;
            float yuzeyde = batmaSuY - merkezYuksekligi;
            if (durumT < 0.4f && p.y < yuzeyde) p.y = Mathf.MoveTowards(p.y, yuzeyde, 4f * dt);
            else p.y -= batmaHizi * Mathf.Clamp01((durumT - 0.4f) * 1.5f) * dt;
            transform.position = p;
        }
        else if (!isinlandi) KapaklanmaDus(dt);

        // Kararma yere (ya da suya) değdikten sonra başlar; yüksekten düşerken en geç kapaklanmaEnUzun sn'de
        if (!isinlandi && kapaklanmaYereDegme < 0f && SudaBatiyor) kapaklanmaYereDegme = durumT;
        float kararmaBas = kapaklanmaYereDegme >= 0f
            ? Mathf.Max(kapaklanmaSuresi, kapaklanmaYereDegme + kapaklanmaYerdeBekleme)
            : kapaklanmaEnUzun;
        if (isinlandi) kararmaBas = isinlanmaBas;
        if (!isinlandi)
        {
            Karartma = Mathf.Clamp01((durumT - kararmaBas) / karartmaSuresi);
            if (Karartma >= 1f)
            {
                SudaBatiyor = false;
                CheckpointeDon();
                isinlandi = true;
                System.GC.Collect();    // ekran karanlıkken
                isinlanmaBas = kararmaBas;
                durumT = kararmaBas + karartmaSuresi;
            }
        }
        else
        {
            Karartma = Mathf.Clamp01(1f - (durumT - kararmaBas - karartmaSuresi) / karartmaSuresi);
            if (Karartma <= 0f) Gec(Durum.Yerde);
        }
    }

    // Kapaklanınca karada: yatayda kayar ve duvardan seker, dikeyde zemine kadar düşer
    void KapaklanmaDus(float dt)
    {
        if (kapaklanmaHizi.sqrMagnitude > 1e-4f && Tasi(kapaklanmaHizi * dt, out RaycastHit duvar, false))
        {
            Vector3 n = new Vector3(duvar.normal.x, 0f, duvar.normal.z);
            if (n.sqrMagnitude > 1e-4f && Vector3.Dot(kapaklanmaHizi, n) < 0f)
                kapaklanmaHizi = Vector3.Reflect(kapaklanmaHizi, n.normalized) * 0.5f;
        }

        kapaklanmaDikey -= dusmeYercekimi * dt;
        float dy = kapaklanmaDikey * dt;
        Vector3 bas = transform.position + Vector3.up * 0.5f;
        if (Physics.Raycast(bas, Vector3.down, out RaycastHit zemin, 0.5f + Mathf.Max(0f, -dy) + 0.05f, carpismaKatmanlari, QueryTriggerInteraction.Ignore)
            && transform.position.y + dy <= zemin.point.y)
        {
            transform.position = new Vector3(transform.position.x, zemin.point.y, transform.position.z);
            kapaklanmaDikey = 0f;
            if (kapaklanmaYereDegme < 0f) kapaklanmaYereDegme = durumT;
            if (SuMu(zemin.collider)) SudaBatiyor = true;
        }
        else transform.position += Vector3.up * dy;

        if (transform.position.y < denizSeviyesi) SudaBatiyor = true;
    }

    // Mini oyunda açık: geçici sahanın üstü kalıcı kayda yazılmaz (oyun orada kapanırsa kayıt denizin ortasında kalırdı)
    [System.NonSerialized] public bool kayitKapali;

    // Checkpoint (tek konum); dışarıdaki her checkpoint kalıcı kayda da geçer
    void CheckpointKaydet() => CheckpointVer(transform.position);

    public void CheckpointVer(Vector3 konum)
    {
        checkpointKonum = konum;
        checkpointYaw = yaw;
        if (!IcMekan && !kayitKapali) OyunKaydi.KonumVer(konum, yaw);
    }

    // Uçarken: aralık dolunca altındaki yer uygunsa kaydedilir; değilse (su, ağaç, dik yer) eski nokta kalır, az sonra yeniden bakılır
    void HavaCheckpointGuncelle(float dt)
    {
        if (durum != Durum.Ucus && durum != Durum.Kalkis || IcMekan)
        {
            if (durum != Durum.Havada) havaCheckpointSayaci = 0f;
            return;
        }
        havaCheckpointSayaci += dt;
        if (havaCheckpointSayaci < havaCheckpointAraligi) return;
        if (AltindaUygunYer(out Vector3 yer))
        {
            havaCheckpointSayaci = 0f;
            CheckpointVer(yer);
        }
        else havaCheckpointSayaci = havaCheckpointAraligi - havaCheckpointTekrari;
    }

    // Leyleğin altında, ayakta durulabilecek kuru, sabit, düzce ve çevresi boş yer
    bool AltindaUygunYer(out Vector3 yer)
    {
        yer = default;
        if (!Physics.Raycast(Merkez, Vector3.down, out RaycastHit h, checkpointAramaDerinligi, carpismaKatmanlari, QueryTriggerInteraction.Ignore)) return false;
        if (h.point.y <= denizSeviyesi + 0.1f || SuMu(h.collider) || HareketliMi(h.collider)
            || h.collider.GetComponentInParent<TasiyanBant>() != null
            || h.normal.y < Mathf.Cos(checkpointEnDikEgim * Mathf.Deg2Rad)) return false;

        // çevresi: çit, direk, saçak ucu ve basamaklı yer elenir
        for (int i = 0; i < 8; i++)
        {
            Vector3 p = h.point + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * checkpointYaricapi;
            if (!Physics.Raycast(p + Vector3.up, Vector3.down, out RaycastHit k, 1f + checkpointPuruz * 2f, carpismaKatmanlari, QueryTriggerInteraction.Ignore)
                || SuMu(k.collider) || Mathf.Abs(k.point.y - h.point.y) > checkpointPuruz) return false;
        }
        // gövdenin sığacağı boşluk; ağaç tacının altı da olmaz
        if (Physics.CheckCapsule(h.point + Vector3.up * 0.85f, h.point + Vector3.up * 1.4f, 0.4f, carpismaKatmanlari, QueryTriggerInteraction.Ignore)) return false;
        if (AgacTaci.Icinde(h.point + Vector3.up * 1f, 0.8f) || AgacTaci.Icinde(h.point + Vector3.up * 3f, 1f)) return false;
        yer = h.point;
        return true;
    }

    // Kayıttan başlama ve yeni oyun (AnaMenu, bölgeler yüklenince çağırır). Kayıttaki yer artık yoksa ya da suysa ev
    public void KayittanBasla(Vector3 konum, float yeniYaw)
    {
        Vector3 yer = ZemineOtur(konum);
        bool saglam = Physics.Raycast(yer + Vector3.up, Vector3.down, out RaycastHit h, 1.5f, carpismaKatmanlari, QueryTriggerInteraction.Ignore)
                      && !SuMu(h.collider) && h.point.y > denizSeviyesi;
        if (saglam) Yerlestir(yer, yeniYaw);
        else BastanBasla();
    }

    public void BastanBasla() => Yerlestir(baslangicKonum, baslangicYaw);

    // Başlangıç ve dönüş noktası arazi değişince toprağın altında kalabilir: zemini yukarıdan arar
    Vector3 ZemineOtur(Vector3 konum)
    {
        // içeride yukarıdan aranırsa çatı bulunur
        float yukari = IcMekan ? 0f : zeminAramaYuksekligi;
        // Üstünde balkon ya da saçak varsa onun altından bakılır
        if (Physics.Raycast(konum + Vector3.up * 0.5f, Vector3.up, out RaycastHit tavan, yukari + 1.5f, carpismaKatmanlari, QueryTriggerInteraction.Ignore)) yukari = Mathf.Max(0f, tavan.distance - 1.5f);
        if (ZeminBul(konum + Vector3.up * yukari, yukari + 50f, out RaycastHit zemin))
            konum.y = zemin.point.y;
        return konum;
    }

    void CheckpointeDon()
    {
        GorselOfset = 0f;
        transform.position = ZemineOtur(checkpointKonum);
        yaw = checkpointYaw;
        pitch = 0f;
        yatis = 0f;
        hiz = 0f;
        yerHizi = Vector3.zero;
        dikeyHiz = 0f;
        stamina.Doldur();
    }

    // Geliştirme ışınlanması: kapaklanma sonrası checkpoint dönüşünün aynısı (görünüş ve yığılma sıfırlanır, ekran açılır)
    public void Isinla(Vector3 konum, float yeniYaw)
    {
        checkpointKonum = konum;
        checkpointYaw = yeniYaw;
        SudaBatiyor = false;
        Gec(Durum.Kapaklanma);
        CheckpointeDon();
        isinlandi = true;
        isinlanmaBas = 0f;
        durumT = karartmaSuresi;
        Karartma = 1f;
    }

    // Kapı geçişi: leylek verilen noktada ayakta, duruyor olarak başlar; nokta yeni checkpoint olur
    public void Yerlestir(Vector3 konum, float yeniYaw)
    {
        checkpointKonum = konum;
        checkpointYaw = yeniYaw;
        CheckpointeDon();
        SudaBatiyor = false;
        Karartma = 0f;      // kaza kararırken çağrılabilir (görev süresi biter); karanlıkta kalmasın
        kaymaHizi = Vector3.zero;
        durmaSayaci = 0f;
        Gec(Durum.Yerde);
        CheckpointKaydet();
    }

    // Havada, verilen hızla uçarak başlar (mini oyun, yarış, takip)
    public void HavayaKoy(Vector3 konum, float yeniYaw, float yeniHiz)
    {
        // Altı su ya da uygunsuz yerse eski checkpoint kalır; çarpınca denizin dibinde ya da dalın içinde doğmasın
        Vector3 eski = checkpointKonum;
        Yerlestir(konum, yeniYaw);
        transform.position = konum;
        CheckpointVer(AltindaUygunYer(out Vector3 yer) ? yer : eski);
        hiz = yeniHiz;
        Gec(Durum.Ucus);
    }

    // Konuşurken karşısındakine döner (yalnızca yerde)
    public void Don(float hedefYaw, float derece)
    {
        if (durum == Durum.Yerde) yaw = Mathf.MoveTowardsAngle(yaw, hedefYaw, derece);
    }

    // Yerde küçük kayma: konuşmadan önce aralık açma, kundağın başına geçme. Duvarda durur
    // yuru: uzun kaymada adım atıyormuş gibi görünür (yürüme canlandırması Hiz'dan okunur)
    int kayisKaresi = -10;
    float kayisHizi;
    public void Kay(Vector3 adim, bool yuru = false)
    {
        adim.y = 0f;
        if (durum != Durum.Yerde) return;
        Tasi(adim, out _, false);
        if (!yuru || Time.deltaTime <= 0f) return;
        kayisKaresi = Time.frameCount;
        kayisHizi = adim.magnitude / Time.deltaTime;
    }

    // Görevdeki tehlike (dalga, avcı): mevcut kaza kuralı işler, son checkpoint'ten sürülür
    // normal verilirse duvara çarpmış gibi geri savrulur; altı denizse düşünce batar
    public void Carpildi(bool su, Vector3 normal = default)
    {
        if (durum != Durum.Kapaklanma) Kapaklan(su, normal);
    }

    // Karakterler katıdır ama yakmaz, üstlerine konulmaz (KarakterTemasi). Işınlanma karesinde bakılmaz
    void KarakterdenKay(Vector3 once, float dt)
    {
        Vector3 yer = transform.position;
        if ((yer - once).sqrMagnitude > 9f) return;
        bool ucus = durum == Durum.Ucus;
        float alt = ucus ? Merkez.y + ucusMerkezEki - ucusYaricapi : yer.y + 0.05f, ust = ucus ? Merkez.y + ucusMerkezEki + ucusYaricapi : yer.y + 1.1f;
        if (!KarakterTemasi.Coz(once, ref yer, ucus ? ucusYaricapi : yaricap, alt, ust, durum != Durum.Yerde, dt, carpismaKatmanlari & ~(1 << suKatmani), out Vector3 n)) return;
        transform.position = yer;
        float ice = Vector3.Dot(yerHizi, n);
        if (ice < 0f) yerHizi -= n * ice;
    }

    // Yardımcılar
    static bool HareketliMi(Collider c) => c != null && c.GetComponentInParent<EsyaHareketi>() != null;

    bool Tasi(Vector3 hareket, out RaycastHit hit, bool suyuSay = true)
    {
        float mes = hareket.magnitude;
        if (mes < 1e-6f) { hit = default; return false; }
        Vector3 yon = hareket / mes;
        int maske = suyuSay ? carpismaKatmanlari : carpismaKatmanlari & ~(1 << suKatmani);
        // uçarken gövde küresi modelin uçuş pozuna oturur (aşağı taşmaz)
        bool ucus = durum == Durum.Ucus;
        float r = ucus ? ucusYaricapi : yaricap;
        DisariIt(ucus ? Merkez + Vector3.up * ucusMerkezEki : Merkez, r, maske & ~(1 << suKatmani));
        Vector3 merkez = ucus ? Merkez + Vector3.up * ucusMerkezEki : Merkez;
        if (Physics.SphereCast(merkez, r, yon, out hit, mes + deri, maske, QueryTriggerInteraction.Ignore))
        {
            transform.position += yon * Mathf.Max(0f, hit.distance - deri);
            return true;
        }
        transform.position += hareket;
        return false;
    }

    // Küre bir yüzeyin içindeyse leyleği en kısa yoldan dışarı iter.
    // yalnizYatay: yerde yürürken zemin sayılan yüzeyler atlanır, duvarlardan yalnızca yana çıkılır
    void DisariIt(Vector3 merkez, float r, int maske, bool yalnizYatay = false)
    {
        if (olcuKuresi == null) return;
        olcuKuresi.radius = r;
        int sayi = Physics.OverlapSphereNonAlloc(merkez, r, ortusenler, maske, QueryTriggerInteraction.Ignore);
        Vector3 toplam = Vector3.zero;
        for (int i = 0; i < sayi; i++)
        {
            Collider c = ortusenler[i];
            if (c == olcuKuresi) continue;
            if (Physics.ComputePenetration(olcuKuresi, merkez + toplam, Quaternion.identity, c, c.transform.position, c.transform.rotation, out Vector3 yon, out float mesafe))
            {
                if (!yalnizYatay) toplam += yon * (mesafe + 0.005f);
                else if (yon.y < egimCos)
                {
                    Vector3 yatay = new Vector3(yon.x, 0f, yon.z);
                    toplam += yatay.normalized * Mathf.Min((mesafe + 0.005f) / Mathf.Max(yatay.magnitude, 0.3f), r);
                }
            }
        }
        transform.position += toplam;
    }

    bool ZeminBul(Vector3 ayak, float asagiMesafe, out RaycastHit hit)
    {
        float yukari = basamak + 0.5f;
        if (!Physics.Raycast(ayak + Vector3.up * yukari, Vector3.down, out hit, yukari + asagiMesafe, carpismaKatmanlari, QueryTriggerInteraction.Ignore)) return false;
        // basılabilen suda zemin suyun yüzü değil dibidir; derinse suyun kendisi döner
        if (SuMu(hit.collider) && Physics.Raycast(hit.point + Vector3.up * 0.01f, Vector3.down, out RaycastHit dip, basilanSuDerinligi + 0.01f, carpismaKatmanlari & ~(1 << suKatmani), QueryTriggerInteraction.Ignore)) hit = dip;
        return true;
    }

    // Zemin normali: merkez ışın ve ayağın çevresindeki 4 ışının ortalaması (low poly yüzlerin tek tek dikliği yanıltmasın)
    Vector3 ZeminNormali(Vector3 ayak, RaycastHit merkez)
    {
        Vector3 toplam = merkez.normal;
        float yukari = basamak + 0.5f;
        for (int i = 0; i < 4; i++)
        {
            Vector3 ofset = Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * zeminOrnekUzakligi;
            if (Physics.Raycast(ayak + ofset + Vector3.up * yukari, Vector3.down, out RaycastHit h, yukari + basamak + 1f, carpismaKatmanlari, QueryTriggerInteraction.Ignore)
                && !SuMu(h.collider) && Mathf.Abs(h.point.y - merkez.point.y) < 1f)
                toplam += h.normal;
        }
        return toplam.normalized;
    }

    float YerMesafesi(float enFazla)
    {
        float denize = transform.position.y - denizSeviyesi;
        if (Physics.Raycast(Merkez, Vector3.down, out RaycastHit hit, enFazla, carpismaKatmanlari, QueryTriggerInteraction.Ignore))
            return Mathf.Min(hit.distance - merkezYuksekligi, denize);
        return Mathf.Min(enFazla, denize);
    }

    bool SuMu(Collider c) => c != null && c.gameObject.layer == suKatmani;

    static Vector3 Yon(float yawDerece, float pitchDerece) => Quaternion.Euler(-pitchDerece, yawDerece, 0f) * Vector3.forward;

    Vector3 KameraIleri()
    {
        Camera kam = Camera.main;
        Vector3 f = kam != null ? kam.transform.forward : transform.forward;
        f.y = 0f;
        return f.sqrMagnitude > 1e-4f ? f.normalized : transform.forward;
    }

    static AnimationCurve VarsayilanAlcalma()
    {
        // En az 12–14 m/s'de; hızlandıkça artar ama R2 yolculuğunu yere çekmez (Oturum 54). yavasHiz'in altında yavasAlcalma geçerlidir
        var e = new AnimationCurve(
            new Keyframe(0f, 2.25f), new Keyframe(6f, 1.5f), new Keyframe(9f, 1.05f),
            new Keyframe(12f, 0.85f), new Keyframe(14f, 0.86f), new Keyframe(18f, 1.1f), new Keyframe(25f, 1.55f), new Keyframe(30f, 2f), new Keyframe(40f, 3.2f));
        for (int i = 0; i < e.length; i++) e.SmoothTangents(i, 0f);
        return e;
    }
}
