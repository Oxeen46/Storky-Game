// Storky ortak atmosfer: gök rengi, sis ve harita kenarı sisi.
// Değerleri sahnedeki Atmosfer bileşeni global olarak verir; bütün dünya shader'ları aynı fonksiyonu kullanır.
#ifndef STORKY_ATMOSFER_INCLUDED
#define STORKY_ATMOSFER_INCLUDED

// Gök renkleri
float3 _StorkyGokTepe;      // başın üstündeki gök
float3 _StorkyGokUfuk;      // ufuk çizgisi
float3 _StorkyGokAlt;       // ufkun altı (uzak deniz sisi)
float3 _StorkyGunesParilti; // güneş tarafındaki sıcak parıltı
float4 _StorkyGunesYonu;    // xyz: güneşe doğru yön, w: parıltı gücü

// Sis: x yoğunluk (1/m), y yükseklik azalması (1/m), z taban yüksekliği (m), w başlangıç mesafesi (m)
float4 _StorkySis;
// x en fazla sis, y uzak sis rengi için ufka karışma, z,w boş
float4 _StorkySis2;
// Harita kenarı: xy en küçük (x,z), zw en büyük (x,z)
float4 _StorkySinir;
// x geçiş genişliği (m), y en fazla yoğunluk
float4 _StorkySinir2;
// Gece (GunSaati): 0 gündüz, 1 gece; pencere, lamba, yıldız ve ayın gücü
float _StorkyGece;

// Gök rengi: bakış yönüne göre
float3 StorkyGokRengi(float3 yon)
{
    float y = yon.y;
    float ust = saturate(y);
    // ufka yakın renkler geniş, tepeye doğru yumuşak geçiş
    float3 gok = lerp(_StorkyGokUfuk, _StorkyGokTepe, pow(ust, 0.55));
    float3 alt = lerp(_StorkyGokUfuk, _StorkyGokAlt, saturate(-y * 6.0));
    gok = y >= 0 ? gok : alt;

    // güneş tarafındaki sıcak parıltı, ufka yakın daha güçlü
    float gunes = saturate(dot(normalize(float3(yon.x, max(y, 0) * 0.6, yon.z) + 1e-5), normalize(float3(_StorkyGunesYonu.x, 0, _StorkyGunesYonu.z))));
    float pariltiMiktari = pow(gunes, 6.0) * _StorkyGunesYonu.w * (1.0 - ust * 0.7);
    return gok + _StorkyGunesParilti * pariltiMiktari;
}

// Yıldızlar ve ay (yalnızca gökyüzü çizer; sise girmez)
float3 StorkyKaristir3(float3 p)
{
    p = frac(p * float3(0.1031, 0.1030, 0.0973));
    p += dot(p, p.yxz + 33.33);
    return frac((p.xxy + p.yxx) * p.zyx);
}

float3 StorkyGeceGogu(float3 yon, float3 ayYonu)
{
    float3 p = yon * 95.0, i = floor(p), h = StorkyKaristir3(i + 7.0);
    float uzak = length(frac(p) - 0.5 - (h - 0.5) * 0.5);
    float parlak = frac(h.x * 17.3), goz = 0.75 + 0.25 * sin(_Time.y * (1.0 + 3.0 * h.y) + h.z * 40.0);
    float yildiz = step(0.955, h.z) * smoothstep(0.10 + 0.12 * parlak, 0.0, uzak) * (0.35 + 0.9 * parlak) * goz;
    float3 sonuc = float3(0.82, 0.90, 1.0) * yildiz * smoothstep(0.02, 0.22, yon.y);

    // Ay: büyük, hafif lekeli disk ve geniş hale
    float3 sag = normalize(cross(float3(0, 1, 0), ayYonu)), ust = cross(ayYonu, sag);
    float2 d = float2(dot(yon, sag), dot(yon, ust)) / 0.062;
    float r = length(d), onde = step(0.0, dot(yon, ayYonu));
    float disk = smoothstep(1.0, 0.965, r) * onde;
    float leke = smoothstep(0.36, 0.30, length(d - float2(-0.30, 0.28))) + smoothstep(0.24, 0.19, length(d - float2(0.34, 0.10))) + smoothstep(0.30, 0.25, length(d - float2(0.02, -0.46))) + smoothstep(0.13, 0.09, length(d - float2(-0.52, -0.22)));
    float3 ay = float3(1.0, 0.965, 0.84) * (1.32 - 0.16 * saturate(leke));
    float hale = (exp(-max(r - 1.0, 0.0) * 1.5) * 0.30 + exp(-max(r - 1.0, 0.0) * 0.35) * 0.10) * onde;
    return lerp(sonuc, ay, disk) + float3(0.55, 0.68, 0.95) * hale * (1.0 - disk);
}

// Sis rengi: aynı yöndeki ufuk gök rengi (adalar uzakta göğe karışır)
float3 StorkySisRengi(float3 yon)
{
    float3 duz = normalize(float3(yon.x, yon.y * _StorkySis2.y, yon.z) + 1e-5);
    return StorkyGokRengi(duz);
}

// Mesafe ve yükseklik sisi miktarı (0..1)
float StorkySisMiktari(float3 konumWS)
{
    float3 kamera = _WorldSpaceCameraPos;
    float3 fark = konumWS - kamera;
    float mesafe = length(fark);
    float etkin = max(mesafe - _StorkySis.w, 0.0);

    // yüksekliğe göre azalan yoğunluk, ışın boyunca analitik integral
    float b = _StorkySis.y;
    float kameraYog = exp(-b * (kamera.y - _StorkySis.z));
    float dy = fark.y * (etkin / max(mesafe, 1e-3));
    float katsayi = abs(b * dy) > 1e-4 ? (1.0 - exp(-b * dy)) / (b * dy) : 1.0;
    float integral = _StorkySis.x * kameraYog * etkin * katsayi;
    float sis = (1.0 - exp(-integral)) * _StorkySis2.x;

    // harita kenarı: adaların çevresindeki dikdörtgenin dışında yoğunlaşan sis
    float2 disari = max(_StorkySinir.xy - konumWS.xz, konumWS.xz - _StorkySinir.zw);
    float kenarMesafe = length(max(disari, 0.0));
    float kenar = saturate(kenarMesafe / max(_StorkySinir2.x, 1.0));
    kenar = kenar * kenar * (3.0 - 2.0 * kenar) * _StorkySinir2.y;

    return 1.0 - (1.0 - sis) * (1.0 - kenar);
}

// Rengi sise karıştırır
float3 StorkySisUygula(float3 renk, float3 konumWS)
{
    float3 yon = normalize(konumWS - _WorldSpaceCameraPos);
    return lerp(renk, StorkySisRengi(yon), StorkySisMiktari(konumWS));
}

// Gece lambaları (GeceLambasi.cs): xyz yer, w menzil
float4 _StorkyLambaYer[4];
float _StorkyLambaGuc[4];
half3 StorkyLambalar(float3 konumWS, float3 n)
{
    half3 t = 0;
    for (int i = 0; i < 4; i++)
    {
        float3 d = _StorkyLambaYer[i].xyz - konumWS;
        float u = length(d);
        half z = saturate(1.0 - u / _StorkyLambaYer[i].w);
        t += _StorkyLambaGuc[i] * z * z * saturate(dot(n, d / max(u, 0.01)) * 0.7 + 0.3);
    }
    return t * half3(1.0, 0.70, 0.38);
}

#endif
