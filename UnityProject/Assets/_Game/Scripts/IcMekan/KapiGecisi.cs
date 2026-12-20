using UnityEngine;

// İç mekân kapısı (KARARLAR "İç mekânlar"). Dışarıda binanın kapısına, iç sahnede çıkış kapısına konur.
// Nesne kapının dibinde durur, ileri yönü (mavi ok) kapıdan uzağa bakar. Geçişi IcMekanGecisi yapar.
public class KapiGecisi : EtkilesimNoktasi
{
    // Ayarlar
    [Tooltip("Girilecek iç mekân sahnesinin adı. Boşsa bu bir çıkış kapısıdır.")]
    public string icSahne = "";
    [Tooltip("Bu kapıdan çıkan leylek kapının bu kadar önüne konur (m).")]
    public float varisUzakligi = 2.2f;

    public bool Cikis => string.IsNullOrEmpty(icSahne);
    public Vector3 Varis => transform.position + transform.forward * varisUzakligi;
    public float VarisYaw => transform.eulerAngles.y;

    // Etkileşim
    public override string YaziAnahtari => Cikis ? "etkilesim.cik" : "etkilesim.gir";
    public override bool Kullanilabilir => Cikis == IcMekanGecisi.Iceride && IcMekanGecisi.GecisHazir;
    public override void Etkiles() => IcMekanGecisi.Aktif.KapidanGec(this);

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(Vector3.zero, Vector3.forward * varisUzakligi);
        Gizmos.DrawWireSphere(Vector3.forward * varisUzakligi, 0.3f);
    }
}
