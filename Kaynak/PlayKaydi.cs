// Play'i sanal gamepad'le oynatıp mp4 kaydeder (sessiz). Neon'a izletmek için; kullanımı `neon-kontrol` tarifinde.
// Unity'nin parçası değildir: Play'deyken `unity command script eval_file --file <bu dosyanın kopyası>` ile çalışır.
// Her deneme için dosyayı geçici klasöre kopyala, "Senaryo" bölümünü değiştir. `using` satırı kabul edilmez, tam ad yazılır.

// Senaryo: süre, çıktı ve saniyeye göre tuşlar
const string yol = @"CIKTI_YOLU";       // .mp4; bitince yanına .bitti yazılır
const int sure = 12;                     // saniye
float[] resimler = { 6f, 10f };           // bu saniyelerde leyleği yandan gösteren küçük png
UnityEngine.InputSystem.LowLevel.GamepadState Tuslar(float t)
{
    var g = new UnityEngine.InputSystem.LowLevel.GamepadState
    {
        leftStick = new Vector2(t > 7f && t < 9f ? 0.6f : 0f, t < 2.5f ? 1f : 0f),
        rightTrigger = t < 6f ? 1f : 0f
    };
    bool a = t > 1f && t < 1.15f || t > 1.35f && t < 1.5f || t > 3f && t < 6f && t % 0.6f < 0.2f;   // zıpla, kalk, çırp
    return a ? g.WithButton(UnityEngine.InputSystem.LowLevel.GamepadButton.South) : g;
}

// Kayıt
System.Collections.IEnumerator Kaydet(LeylekHareket leylek)
{
    const int en = 960, boy = 540, kareHizi = 30;
    var eskiKol = UnityEngine.InputSystem.InputSystem.GetDevice("TestKol");
    if (eskiKol != null) UnityEngine.InputSystem.InputSystem.RemoveDevice(eskiKol);
    var kol = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Gamepad>("TestKol");
    var ayar = new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(kareHizi), width = en, height = boy, includeAlpha = false, bitRateMode = UnityEditor.VideoBitrateMode.Medium };
    var video = new UnityEditor.Media.MediaEncoder(yol, ayar);
    var hedef = new RenderTexture(en, boy, 0);
    var kare = new Texture2D(en, boy, TextureFormat.RGBA32, false);
    int eskiHiz = Time.captureFramerate;
    Time.captureFramerate = kareHizi;
    try
    {
        for (int i = 0; i < sure * kareHizi; i++)
        {
            UnityEngine.InputSystem.InputSystem.QueueStateEvent(kol, Tuslar(i / (float)kareHizi));
            yield return new WaitForEndOfFrame();
            var ekran = ScreenCapture.CaptureScreenshotAsTexture();
            Graphics.Blit(ekran, hedef);
            RenderTexture.active = hedef;
            kare.ReadPixels(new Rect(0, 0, en, boy), 0, 0);
            kare.Apply();
            RenderTexture.active = null;
            video.AddFrame(kare);
            UnityEngine.Object.Destroy(ekran);
            foreach (float r in resimler)
                if (i == (int)(r * kareHizi))
                {
                    var g = new GameObject("GeciciYan"); var c = g.AddComponent<Camera>(); c.CopyFrom(Camera.main); c.fieldOfView = 35f;
                    var t = leylek.transform; var yon = Quaternion.Euler(0, leylek.Yaw, 0);
                    g.transform.position = t.position + yon * new Vector3(4.5f, 0.6f, 0f); g.transform.LookAt(t.position + Vector3.up * 0.4f);
                    var h = new RenderTexture(480, 270, 24); c.targetTexture = h; c.Render(); RenderTexture.active = h;
                    var p = new Texture2D(480, 270); p.ReadPixels(new Rect(0, 0, 480, 270), 0, 0); p.Apply(); RenderTexture.active = null;
                    System.IO.File.WriteAllBytes(yol + "_" + r + ".png", p.EncodeToPNG());
                    c.targetTexture = null; UnityEngine.Object.Destroy(g); UnityEngine.Object.Destroy(h); UnityEngine.Object.Destroy(p);
                }
        }
    }
    finally
    {
        video.Dispose();
        Time.captureFramerate = eskiHiz;
        UnityEngine.InputSystem.InputSystem.RemoveDevice(kol);
        UnityEngine.Object.Destroy(hedef);
        UnityEngine.Object.Destroy(kare);
    }
    System.IO.File.WriteAllText(yol + ".bitti", leylek.AnlikDurum + " " + leylek.transform.position);
}

if (!Application.isPlaying || AnaMenu.Acik) return "once oyuna gir";
var oyuncu = UnityEngine.Object.FindAnyObjectByType<LeylekGiris>().GetComponent<LeylekHareket>();
oyuncu.StartCoroutine(Kaydet(oyuncu));
return "basladi";
