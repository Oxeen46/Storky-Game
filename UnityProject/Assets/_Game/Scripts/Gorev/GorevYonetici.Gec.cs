using UnityEngine;
using UnityEngine.InputSystem;

// Hedef atlama (test aracı, son sürümden önce kaldırılır; Safa, Oturum 53): F1 ya da kolda D-pad sol basılı tutulur.
// O an hangi hedef varsa yapılmış sayılır; ana, yan görev ve mini oyunda aynıdır. Konuşma ve çizgi roman da geçilir.
// Bir hedefi bekleyen her döngü Gec() sorar: doğru dönünce, gerekiyorsa Storky hedefin yanına konur.
public partial class GorevYonetici
{
    // Tuş
    const float gecTutma = 0.45f, gecOmru = 0.5f;
    float gecBasili, gecBitis;
    bool gecTuketildi;      // bir basış tek hedef geçer
    bool dersAtlandi;       // son donan ders yapılmadan geçildi

    void GecGuncelle()
    {
        bool basili = Keyboard.current != null && Keyboard.current.f1Key.isPressed || Gamepad.current != null && Gamepad.current.dpad.left.isPressed;
        if (!basili) gecTuketildi = false;
        // Menü, harita ve kartta D-pad'in kendi işi vardır
        bool uygun = !AnaMenu.Acik && !AyarlarMenusu.Acik && !HaritaEkrani.Acik && !HaritaEkrani.Mesgul && !GorevKartlari.Acik;
        gecBasili = basili && uygun ? gecBasili + Time.unscaledDeltaTime : 0f;
        if (gecBasili >= gecTutma && !gecTuketildi)
        {
            gecTuketildi = true;
            if (Diyalog.Acik || CizgiRoman.Acik) AtlamaIpucu.TestAtla();
            else gecBitis = Time.unscaledTime + gecOmru;
        }
        if (gecBitis > 0f && Time.unscaledTime > gecBitis) gecBitis = 0f;
    }

    // Geçme

    // Bekleyen hedef sorar; bir kez doğru döner
    bool Gec()
    {
        if (gecBitis <= 0f) return false;
        gecBitis = 0f;
        return true;
    }

    // Storky'yi hedefe koyar; iç mekândaysa önce dışarı çıkarır
    void TestYerde(Vector3 yer, float? yaw = null)
    {
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        StorkyKoy(yer, yaw ?? leylek.Yaw);
    }

    void TestHavada(Vector3 yer, Vector3 bakilan)
    {
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        Physics.SyncTransforms();
        float yaw = Duz(bakilan - yer).sqrMagnitude > 0.01f ? YanYon(bakilan - yer) : leylek.Yaw;
        leylek.HavayaKoy(yer, yaw, 14f);
        kamera.IsinlanmayaUy(yaw);
    }

    // Konuşulacak kişinin önüne
    void TestYanina(Canli kim)
    {
        Vector3 on = Zemin(kim.transform.position + Duz(kim.transform.forward).normalized * 2.2f);
        float yaw = YanYon(kim.transform.position - on);
        bool ic = IcMekanGecisi.Iceride && kim.gameObject.scene.name == IcMekanGecisi.SahneAdi;
        if (!ic) { TestYerde(on, yaw); return; }
        Physics.SyncTransforms();
        leylek.Yerlestir(on, yaw);
        kamera.IsinlanmayaUy(yaw);
    }

    // Kapıdan içeri; başka bir iç mekândaysa önce dışarı
    void TestIceri(KapiGecisi kapi)
    {
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        if (IcMekanGecisi.GecisHazir) IcMekanGecisi.Aktif.KapidanGec(kapi);
    }
}
