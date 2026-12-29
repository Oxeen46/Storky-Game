using System;
using UnityEngine;

// Bir çizgi roman bölümü: sayfalar, panellerin yeri ve görüntüsü, balon ve ses yazıları.
// Yerler 1920 x 1080'lik sayfaya göredir. Yazılar metin tablosunun anahtarlarıdır (Metinler), görüntüye yazı konmaz.
[CreateAssetMenu(menuName = "Storky/Cizgi roman", fileName = "CizgiRoman")]
public class CizgiRomanVerisi : ScriptableObject
{
    // Konusma: kuyruklu balon. Bagirma: köşeli balon. Anlatici: sarı kutu. Ses: büyük eğik ses yazısı. Logo: oyunun adı. Tabela: yer adı levhası. Mektup: kâğıt.
    // Vurgu: tek cümlelik, sayfanın bütün ağırlığını taşıyan söz.
    public enum YaziTuru { Anlatici, Konusma, Bagirma, Ses, Logo, Tabela, Mektup, Vurgu }

    [Serializable]
    public class Yazi
    {
        public YaziTuru tur = YaziTuru.Konusma;
        [Tooltip("Metin tablosundaki anahtar.")]
        public string metin;
        [Tooltip("Yazının ortası; panelin sol üstü 0,0, sağ altı 1,1. Panelden taşabilir.")]
        public Vector2 yer = new Vector2(0.5f, 0.2f);
        [Tooltip("Balon kuyruğunun gösterdiği yer (ağız), panele göre.")]
        public Vector2 kuyruk = new Vector2(0.5f, 0.5f);
        [Tooltip("Yazının en geniş hâli (sayfa birimi).")]
        public float genislik = 340f;
        [Tooltip("Yazı boyu; 0 ise türün kendi boyu.")]
        public float boyut;
        [Tooltip("Eğim (derece).")]
        public float egim;
        [Tooltip("Konuşanın küçük yüzü; balonun köşesinde durur. Boş olabilir.")]
        public Texture2D yuz;
        [Tooltip("Açıksa öncekiyle aynı basışta gelir; kapalıysa kendi basışını bekler. Panelin ilk yazısı hep panelle gelir.")]
        public bool birlikte;
    }

    [Serializable]
    public class PanelSesi
    {
        public SesAdi ad;
        [Tooltip("Hangi yazıyla çalar (0: panelin ilk yazısı); -1 ise panel açılınca.")]
        public int yazi = -1;
        [Tooltip("Ondan sonra bekleme (sn).")]
        public float gecikme;
        public float duzey = 1f, perde = 1f;
        [Tooltip("Sesin kaçıncı çeşidi çalsın; 0 ise rastgele.")]
        public int cesit;
    }

    [Serializable]
    public class Panel
    {
        public string ad;
        [Tooltip("Sayfadaki yeri: sol, üst, genişlik, yükseklik (1920 x 1080).")]
        public Rect yer;
        [Tooltip("Boşsa gri örnek panel çizilir.")]
        public Texture2D resim;
        [Tooltip("Oyunun görüntüsü. Bölümün ilk paneliyse sahneye girildiği an donmuş kalır; son paneliyse oyunun kendisi görünür ve büyüyüp oyuna geçilir.")]
        public bool canli;
        [Tooltip("Açıkken görüntü ağır ağır bu yöne kayar (panel boyunun oranı).")]
        public Vector2 kayma = new Vector2(0f, -0.02f);
        public Yazi[] yazilar = { };
        public PanelSesi[] sesler = { };
    }

    [Serializable]
    public class Sayfa
    {
        public Panel[] paneller = { };
    }

    [Tooltip("Sayfalardan önce siyah ekranda sırayla beliren yazılar (metin anahtarları). Doluysa bölüm oyundan değil, siyahtan başlar.")]
    public string[] perde = { };
    [Tooltip("Bölüm boyunca çalan müzik; boşsa sessiz.")]
    public AudioClip muzik;
    public Sayfa[] sayfalar = { };
}
