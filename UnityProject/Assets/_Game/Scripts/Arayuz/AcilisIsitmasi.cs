using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;

// İlk kullanım takılmalarını ana menünün arkasına alır (Oturum 51). İlk kez gösterilen harf yazı tipi dokusuna çizilir, ilk kez çalışan
// kod o anda derlenir; menü ve harita ilk açılışta bu yüzden 50-80 ms takılıyordu. Üç adım vardır:
//   1. Harfler: oyundaki bütün metinlerin harfleri, iki yazı tipinde ekranın dışında bir kez yazılır.
//   2. Sayfalar: ayarlar ve How to Play ana menüde, görev listesi, harita ve çizgi roman görünüşü oyuna girilirken ekranın dışında bir kez çizilir.
//   3. Kod: oyunun bütün metotları kare başına kısa sürelerle önceden derlenir (IL2CPP'de gerekmez).
public static class AcilisIsitmasi
{
    // Ayarlar
    const float kareSuresi = 3f;            // kod derlemeye karede ayrılan süre (ms)
    const float enCokBekleme = 5f;          // Play'e basılınca ısınmanın bitmesi en çok bu kadar beklenir (sn)
    static readonly string[] yaziTipleri = { "ComicNeue-Bold", "ComicNeue-BoldItalic", "Bangers-Regular" };

    // Durum
    static bool basladi, bitti;
    static float baslangic;

    public static bool Bitti => bitti || !basladi || Time.realtimeSinceStartup - baslangic > enCokBekleme;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => basladi = bitti = false;

    public static void Basla(MonoBehaviour sahip, VisualElement panel, AyarlarMenusu ayarlar)
    {
        if (basladi) return;
        basladi = true;
        baslangic = Time.realtimeSinceStartup;
        sahip.StartCoroutine(Yap(panel, ayarlar));
    }

    static IEnumerator Yap(VisualElement panel, AyarlarMenusu ayarlar)
    {
        yield return null;      // menünün ilk karesi beklemesin
        yield return Harfler(panel);
        if (ayarlar != null) yield return ayarlar.Isit(false);
        yield return Kod();
        bitti = true;
    }

    // Öğeyi ekranın dışına taşır (orada da çizilir) ya da yerine koyar
    public static void DisariAl(VisualElement oge, bool disarida) =>
        oge.style.translate = disarida ? new StyleTranslate(new Translate(0f, Length.Percent(300f))) : new StyleTranslate(StyleKeyword.Null);

    // Harfler
    static IEnumerator Harfler(VisualElement panel)
    {
        string harfler = Metinler.Harfler();
        var yazilar = new List<Label>();
        foreach (Font f in Resources.FindObjectsOfTypeAll<Font>())
        {
            if (Array.IndexOf(yaziTipleri, f.name) < 0) continue;
            var l = new Label(harfler) { pickingMode = PickingMode.Ignore, enableRichText = false };
            l.style.position = Position.Absolute;
            l.style.unityFontDefinition = FontDefinition.FromFont(f);
            // Yüzdeyle taşımak yazının kendi boyuna göredir ve ekranda bırakır; yazı rengi verilmediği için siyah görünüyordu
            l.style.translate = new Translate(0f, 5000f);
            panel.Add(l);
            yazilar.Add(l);
            yield return null;
            yield return null;
        }
        foreach (Label l in yazilar) l.RemoveFromHierarchy();
    }

    // Kod
    static IEnumerator Kod()
    {
#if ENABLE_IL2CPP
        yield break;
#else
        const BindingFlags hepsi = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        var saat = Stopwatch.StartNew();
        foreach (Type t in typeof(AcilisIsitmasi).Assembly.GetTypes())
        {
            // Durağan alanı olan tipler kendi zamanında kurulmalı; genel tiplerin kodu kullanılınca belli olur
            if (t.ContainsGenericParameters || t.TypeInitializer != null) continue;
            foreach (MethodInfo m in t.GetMethods(hepsi)) Derle(m);
            foreach (ConstructorInfo m in t.GetConstructors(hepsi)) Derle(m);
            if (saat.Elapsed.TotalMilliseconds < kareSuresi) continue;
            yield return null;
            saat.Restart();
        }
#endif
    }

    static void Derle(MethodBase m)
    {
        if (m.IsAbstract || m.ContainsGenericParameters || (m.GetMethodImplementationFlags() & (MethodImplAttributes.InternalCall | MethodImplAttributes.Runtime)) != 0 || (m.Attributes & MethodAttributes.PinvokeImpl) != 0) return;
        try { m.MethodHandle.GetFunctionPointer(); }
        catch (Exception) { }       // önceden derlenemeyen, kullanıldığı anda derlenir
    }
}
