using System.Text.RegularExpressions;
using UnityEngine.UIElements;

// İçinde tuş geçen yazı: "{buttonSouth} Select    {buttonEast} Back". Süslü parantezdeki her ad tuşun simgesiyle çizilir (Safa, Oturum 50: tuşlar yazıyla yazılmaz).
// Adlar Tuslar.Simgeler'dedir: işlem adı ({Zipla}), kol tuşu ({buttonSouth}) ya da klavye tuşu ({key:enter}). Stili Arayuz/Tus.uss'tir.
public class TusluYazi : VisualElement
{
    string yazilan;
    bool? yazilanKol;

    public TusluYazi()
    {
        pickingMode = PickingMode.Ignore;
        AddToClassList("tuslu");
    }

    // Aynı yazı yeniden verilirse bir şey yapmaz; kol ya da klavye değişince yeniden kurar
    public void Yaz(string metin, float tusBoyu = 32f) => Yaz(metin, tusBoyu, LeylekGiris.GamepadKullaniliyor);

    public void Yaz(string metin, float tusBoyu, bool kol)
    {
        if (metin == yazilan && kol == yazilanKol) return;
        yazilan = metin;
        yazilanKol = kol;
        Clear();
        if (string.IsNullOrEmpty(metin)) return;
        foreach (string parca in Regex.Split(metin, @"(\{[^}]+\})"))
        {
            if (parca.Length == 0) continue;
            if (parca[0] == '{')
            {
                foreach (TusSimgesi t in Tuslar.Simgeler(parca.Substring(1, parca.Length - 2), kol, tusBoyu)) Add(t);
                continue;
            }
            var l = new Label(parca) { pickingMode = PickingMode.Ignore };
            l.AddToClassList("tuslu-yazi");
            Add(l);
        }
    }
}
