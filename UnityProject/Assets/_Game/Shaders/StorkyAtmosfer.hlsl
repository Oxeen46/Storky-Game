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

#endif
