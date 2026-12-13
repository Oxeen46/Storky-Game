// Elle tasarlanan yerler: meydanlar, rıhtımlar, avlular, çiftlik, kumsal, keşif adaları ve görev nesneleri.
// Satır: [model, x, z, yaw, ayar]. x ve z ada merkezine göre metredir; yaw: 0 kuzey, 90 doğu, 180 güney, 270 batı.
// Yer doluysa Koyucu en yakın boş yere kaydırır; bulamazsa üretim sırasında "YER YOK" diye yazar.

import { yerel, uzak, ara, yawu, kutuKose, yonu } from "./Koyucu.mjs";

export function ozelYerler(T) {
  const { G, K, W, sec, r, rnd, dizi, citUygun, cicekler, serp, alan, olcer, yolu, CICEK } = T, ada = G.adAd;
  const koyL = (kat, not, L, o = {}) => L.forEach(([m, x, z, yaw = 0, a = {}]) => K.yakin(kat, m, W([x, z]), yaw, { not, pay: 0.2, bosaGirer: false, ...o, ...a }));
  const cevre = (kat, not, model, m, yari, n, o = {}) => { for (let i = 0; i < n; i++) { const a = (i / n) * 6.2832 + (o.bas || 0), p = [m[0] + Math.sin(a) * yari, m[1] + Math.cos(a) * yari]; K.yakin(kat, model, W(p), (a * 180) / Math.PI + (o.disa ? 0 : 180), { not, ara: 3, ...o.k }); } };
  const cicekBandi = (a, b, adim = 1.1, renk) => { const L = uzak(a, b); for (let s = 0; s <= L; s += adim) K.koy("Bitki", renk || CICEK[Math.floor(s / adim / 3) % 4], W(ara(a, b, s / L)), rnd() * 360, { hayalet: true, yol: 0.3, olcek: r(0.9, 1.2) }); };
  const yapi = ad => G.yapilar.find(y => y.ad === ad), yapiNok = (ad, a, b) => { const y = yapi(ad), p = yerel(y.m, y.yaw, a, b), m = W([0, 0]); return [p[0] - m[0], p[1] - m[1]]; };
  const yY = (ad, d = 0) => yapi(ad).yaw + d;
  const citle = (model, boy, pts, o = {}) => pts.forEach((p, i) => { const q = pts[(i + 1) % pts.length]; if (i < pts.length - 1 || o.kapali) dizi("Citler", model, W(p), W(q), boy, { bas: model === "KusCit01", kosul: o.kosul || citUygun }); });
  // bir noktada üst üste ve yan yana kasa, koli, varil öbeği
  const yuk = (not, x, z, yaw, L) => { let taban = null; L.forEach(([m, a, b, ust]) => { const p = yerel(W([x, z]), yaw, a, b); if (ust) taban && K.yaz("Esya", m, p, yaw + r(-8, 8), { ust, kural: "ustunde" }); else { const k = K.koy("Esya", m, p, yaw + r(-8, 8), { pay: 0.02, yol: -0.5 }); taban ??= !!k; } }); };
  const KOLI = [["Palet01", 0, 0], ["Koli01", -0.28, -0.2, 0.17], ["Koli01", 0.3, -0.2, 0.17], ["Koli01", -0.25, 0.22, 0.17], ["Koli01", 0.32, 0.25, 0.17], ["Koli01", 0, 0, 0.53], ["PaketYigini01", 1.5, 0.1]];
  const BALIK = [["BalikKasasi01", 0, 0], ["BalikKasasi02", 0.05, 0, 0.3], ["BalikKasasi01", 1.15, 0.1], ["BalikKovasi01", 0.4, 0.9]];
  const AG = [["AgYigini01", 0, 0], ["HalatRulosu02", 1.4, 0.2], ["IstakozKapani01", -1.4, 0.1], ["IstakozKapani02", -1.5, 0.95]];
  const FICI = [["Fici01", 0, 0], ["Fici01", 0.9, 0.1], ["Fici01", 0.4, 0.85]];

  // rıhtım duvarı: kıyı boyunca 8 m'lik parçalar, her 12 m'de bağlama babası, arada merdiven
  for (const [pi, ken] of (G.rihtimKenari || []).entries()) {
    const n = ken.length - 1;
    for (let i = 0; i < n; i++) dizi("Yapilar", i % 7 === 3 ? "RihtimMerdiven01" : "RihtimDuz01", ken[i], ken[i + 1], 8, { bas: true, kural: "sabit", y: 1.4 });
    for (let i = 0; i < n; i++) { const a = ken[i], b = ken[i + 1], yon = yawu([b[0] - a[0], b[1] - a[1]]) + 270, m = ara(a, b, 0.5); if (i % 7 !== 3 && i % 2 === 0) K.yaz("Esya", "BaglamaBabasi01", yerel(m, yon, 0, -0.8), yon, { kural: "sabit", y: 1.42 }); if (i % 4 === 1) K.yaz("Sokak", ada === "Villamar" ? "SokakLambasi01" : "KusLamba01", yerel(m, yon, 0, -3), yon + (ada === "Villamar" ? 0 : 90), { kural: "sabit", y: 1.42 }); }
  }

  ({ Villamar: villamar, "Featherby Isle": featherby, "Rookstone Fort": rookstone, "Twisty Canyon": canyon, "Sunny Lagoon": lagoon, "Windmill Knoll": knoll })[ada]?.();

  // ==================== Villamar ====================
  function villamar() {
    // --- Fountain Square: ortada çeşme, kuzeybatıda pazar, çevrede dükkânlar, kuzeydoğuda belediye
    const c = [-30, 4];
    cevre("Sokak", "çeşme bankı", "TasBank01", c, 7.6, 6, { bas: 0.26 });
    koyL("Sokak", "Fountain Square", [
      ["SokakSaati01", -60, -4, 90], ["SokakLambasi01", -62, -22, 45], ["SokakLambasi01", -12, -26, 0], ["SokakLambasi01", 16, -30, 0], ["SokakLambasi01", 24, 22, 270], ["SokakLambasi01", -10, 38, 180], ["SokakLambasi01", -50, 14, 0], ["SokakLambasi01", -78, 40, 135], ["SokakLambasi01", -48, -14, 0],
      ["BayrakDirek01", 25, 42, 180], ["BayrakDirek01", 47, 42, 180], ["CicekKasasi01", 29, 47, 180], ["CicekKasasi01", 31, 47, 180], ["CicekKasasi01", 41, 47, 180], ["CicekKasasi01", 43, 47, 180],
      ["CopKutusu01", -56, 4, 0], ["CopKutusu01", -4, 18, 0], ["CopKutusu01", 6, -24, 0], ["PostaKutusu01", 18, 40, 180], ["DondurmaArabasi01", -2, 26, 220], ["Bank01", 36.5, 8.5, 270], ["Bank01", 36.5, 17.5, 270], ["Bank01", 45.5, 21.5, 270], ["Bank01", 10, 14, 250], ["Bank01", 8, -12, 290], ["KafeMasasi01", 44, 34, 0], ["SokakLambasi01", 52, 14, 270], ["Bank01", -16, 30, 190], ["Bank01", -60, -16, 20]
    ]);
    // pazar: iki sıra tezgâh karşılıklı, arası 6 m
    const TEZ = ["MeyveTezgahi01", "CicekTezgahi01", "MeyveTezgahi01", "BalikTezgahi01", "MeyveTezgahi01"];
    TEZ.forEach((m, i) => { K.yakin("Sokak", m, W([-74 + i * 5, 34]), 180, { not: "pazar" }); K.yakin("Sokak", TEZ[(i + 2) % 5], W([-74 + i * 5, 25]), 0, { not: "pazar" }); });
    koyL("Sokak", "pazar", [["PazarCardagi01", -48, 38, 0], ["MeyveArabasi01", -52, 29, 80], ["MeyveKasasi01", -71.5, 36.5, 0], ["MeyveKasasi02", -66.5, 36.4, 10], ["KarpuzYigini01", -61.5, 36.4, 0], ["KabakYigini01", -56.4, 36.2, 0], ["SebzeSepeti01", -71.5, 22.6, 0], ["EkmekSepeti01", -66.4, 22.6, 0], ["PeynirYigini01", -61.4, 22.6, 0], ["UnCuvali02", -56.4, 22.6, 0], ["ElArabasi01", -80, 29, 90]]);
    // kafeler: güney ve kuzey dükkânlarının önü
    for (const [x, z, yw] of [[-26, -29, 0], [-21, -31, 0], [-15, -32, 0], [-3, -33, 0], [2, -34, 0], [-27, 40, 0], [-21, 41, 0], [-8, 42, 0]]) K.yakin("Sokak", "KafeMasasi01", W([x, z]), yw, { not: "kafe" });
    for (const [x, z] of [[-76, -24], [-48, -30], [-32, 42], [14, 36], [-84, 14], [14, -22], [32, 4], [32, 13], [32, 22], [41, 8], [41, 17], [41, 26], [50, 24], [50, 33]]) K.yakin("Agaclar", "Portakal01", W([x, z]), rnd() * 360, { not: "meydan ağacı", olcek: 0.95 });
    koyL("Gorev", "Lucia'nın tablosu", [["LuciaTablosu01", -50, -23, 0, { bosaGirer: true, ek: { ad: "Lucia'nın tablosu (görevden sonra görünür)" } }]]);

    // --- Market Street: beş süs ipi
    const ms = olcer.get(yolu("Market Street"));
    [45.5, 113.5, 177.5, 233.5, 289.5].forEach((s, i) => { const { p, t } = ms.at(s); K.yaz("Gorev", "SusIpi01", p, yawu(t), { ek: { ad: `Süs ipi ${i + 1}` } }); });

    // --- Laundry Limbo: Laundry Lane'i kesen çamaşır ipleri
    const ll = olcer.get(yolu("Laundry Lane"));
    for (let s = 34, i = 1; s < ll.toplam - 20 && i <= 8; s += 20, i++) { const { p, t } = ll.at(s); K.yaz("Gorev", "CamasirIpi01", p, yawu(t), { ek: { ad: `Laundry Limbo ${i}` } }); }

    // --- Nonna's Corner ve Tomato Truce
    koyL("Sokak", "Nonna's Corner", [["TasKuyu01", -338, 103, 0], ["TasFirin01", -318, 122, 200], ["Masa01", -330, 118, 20], ["Sandalye01", -331.2, 118.4, 110], ["Sandalye01", -328.8, 117.6, 290], ["Begonvil01", -347, 121, 180], ["Begonvil01", -318, 100, 270], ["DuvarCesmesi01", -350, 112, 90], ["TasBank01", -344, 99, 45], ["TasBank01", -322, 99, 315], ["UnCuvali01", -316.4, 121, 0], ["EkmekSepeti02", -331.5, 116.6, 0], ["ZeytinKupu01", -349, 117, 0], ["ZeytinKupu02", -349.4, 118, 0]]);
    K.yakin("Agaclar", "YasliZeytin01", W([-326, 106]), 40, { not: "Nonna's Corner", pay: 0.4 });
    for (let i = 0; i < 5; i++) for (const s of [-1, 1]) K.koy("Gorev", i % 2 ? "DomatesSaksisi01" : "DomatesSaksisi02", W([-292 + s * 5.2, 146 + i * 1.1]), 0, { yol: -0.3, bosaGirer: true, ek: { ad: "Tomato Truce" } });

    // --- Liman: rıhtım, balık hali önünde balık pazarı, sahilde kayık
    const fh = (a, b) => yapiNok("Fish Hall", a, b), hm = (a, b) => yapiNok("Harbor Master", a, b);
    for (const [a, b, m, dy] of [[-9, 20, "BalikTezgahi01", 180], [-4, 20, "BalikTezgahi01", 180], [1, 20, "BalikTezgahi01", 180], [6, 20, "BalikTezgahi01", 180], [-6, 25, "KafeMasasi01", 0], [-1, 25.5, "KafeMasasi01", 0], [4, 25, "KafeMasasi01", 0], [-13, 20, "SokakLambasi01", 0], [11, 20, "SokakLambasi01", 0], [12, 4, "CopKutusu01", 0], [-11.8, 2, "Fici01", 0], [-11.8, 1, "Fici01", 0]]) K.yakin("Sokak", m, W(fh(a, b)), yY("Fish Hall", dy), { not: "Fish Hall önü" });
    koyL("Sokak", "Villamar Harbor", [["BalikciHeykeli01", -400, -92, 320], ["TasBank01", -408, -99, 30], ["TasBank01", -392, -98, 330], ["TasBank01", -396, -84, 190], ["SokakLambasi01", -410, -88, 320], ["SokakLambasi01", -382, -92, 200], ["YonDirek01", -392, -76, 300], ["KafeMasasi01", -428, -104, 0], ["KafeMasasi01", -421, -106, 0], ["KafeMasasi01", -425, -99, 0], ["BayrakDirek01", ...hm(8.5, 5), 0], ["Bank01", -484, -118, 320], ["Bank01", -508, -138, 315], ["Bank01", -562, -198, 310], ["MeyveArabasi01", -386, -84, 300], ["CopKutusu01", -412, -100, 320]]);
    for (const [x, z, y, L] of [[-464, -103, 310, BALIK], [-486, -121, 315, AG], [-496, -134, 315, KOLI], [-512, -152, 310, FICI], [-528, -166, 305, AG], [-546, -192, 305, BALIK], [-562, -214, 300, AG], [-574, -238, 300, KOLI]]) yuk("rıhtım", x, z, y, L);
    koyL("Esya", "rıhtım", [["Kayik01", -580, -256, 30], ["Kayik01", -577, -262, 35], ["Capa02", -418, -96, 310], ["Kova01", -518.6, -148.6, 0], ["HalatRulosu01", -486, -124, 0]]);

    // --- Bell Tower Hill ve Başkan'ın evi
    koyL("Sokak", "Bell Tower Hill", [["Bank01", 318, 284, 330], ["Bank01", 352, 286, 20], ["Bank01", 322, 246, 220], ["TasBank01", 344, 244, 180], ["SokakLambasi01", 328, 250, 180], ["SokakLambasi01", 346, 276, 45], ["CopKutusu01", 324, 243, 0], ["YonDirek01", 334, 236, 180]]);
    for (const [a, b] of [[[314, 290], [324, 296]], [[324, 296], [338, 298]], [[338, 298], [352, 294]]]) dizi("Citler", "TasDuvar01", W(a), W(b), 4, { kosul: citUygun });
    const mh = (a, b) => yapiNok("Mayor's House", a, b);
    citle("CitBeyaz01", 4, [mh(-13, 14), mh(-13, -13), mh(13, -13), mh(13, 14), mh(3, 14)]);
    koyL("Bahce", "Başkan'ın evi", [["PostaKutusu02", ...mh(1.6, 13.2), yY("Mayor's House")], ["BayrakDirek01", ...mh(-10, 11), 0], ["Bank01", ...mh(8, 10), yY("Mayor's House")], ["PazarCardagi01", ...mh(9, -10), 0], ["KusBanyosu01", ...mh(-9, -10), 0]]);
    cicekBandi(mh(-11.5, 13), mh(-3, 13), 1, "CicekObekKirmizi01"); cicekBandi(mh(4, 13), mh(11.5, 13), 1, "CicekObekBeyaz01");

    // --- Olive Farm, ahır ve keçi ağılı
    const of = (a, b) => yapiNok("Olive Farm", a, b), ah = (a, b) => yapiNok("Barn", a, b);
    koyL("Tarla", "Olive Farm", [["ZeytinPresi01", ...of(12, 2), yY("Olive Farm", 270)], ["ZeytinKupu01", ...of(12, 5), 0], ["ZeytinKupu02", ...of(12.9, 5.2), 0], ["ZeytinKupu01", ...of(13.7, 4.9), 0], ["ZeytinKupu02", ...of(12.5, 6.1), 0], ["ElArabasi01", ...of(-12, 4), 60], ["Fici01", ...of(-11.4, 0), 0], ["Fici01", ...of(-11.5, -1.1), 0], ["TasKuyu01", ...of(-14, 9), 0], ["KopekKulubesi01", ...of(11.5, -4), 200], ["TasFirin01", ...of(-12, -5), yY("Olive Farm", 90)], ["Masa01", ...of(5.5, 8.6), 0], ["Sandalye01", ...of(4.6, 8.6), 90], ["Sandalye01", ...of(6.4, 8.6), 270], ["PostaKutusu01", ...of(-4, 14), yY("Olive Farm")]]);
    koyL("Tarla", "ahır", [["SamanBalyasi01", ...ah(-9.5, 3), 0], ["SamanBalyasi02", ...ah(-9.5, 1.2), 20], ["SamanBalyasi01", ...ah(-9.6, -1), 40], ["SamanBalyasi02", ...ah(9.6, 2), 90], ["ElArabasi01", ...ah(9.6, 5), 10], ["Merdiven01", ...ah(5.6, 7), yY("Barn"), { pay: 0 }], ["Kova01", ...ah(3.5, 7.6), 0]]);
    const ag = [[480, -238], [520, -238], [520, -208], [480, -208]];
    citle("CitAhsap01", 4, ag, { kapali: true, kosul: (o, a, b) => { const k = W([480, -223]); return uzak(o, k) > 2.1 && citUygun(o, a, b); } });
    K.yaz("Citler", "BahceKapisi01", W([480, -223]), 90, { kural: "egik" });
    koyL("Tarla", "keçi ağılı", [["SamanBalyasi01", 515, -213, 0], ["SamanBalyasi02", 513, -212.6, 30], ["Fici01", 516, -233, 0], ["Kova01", 500, -220, 0], ["BahceKulubesi01", 514, -226, 270], ["DevrikKutuk01", 494, -230, 50]]);

    // --- South Beach: şemsiye sıraları, büfe önü, cankurtaran
    for (let i = 0; i < 18; i++) for (const s of [0, 1]) { const x = 62 + i * 12 + s * 6, z = -512 - s * 9 + i * 0.6; if (Math.abs(x - 206) < 9) continue; const p = W([x, z]); if (K.koy("Kiyi", "Semsiye01", p, rnd() * 360, { enAzY: 0.6, olcek: 1 })) for (const d of [-1.9, 1.9]) K.koy("Kiyi", "Sandalye01", yerel(p, 180, d, 0.6), 180, { enAzY: 0.5 }); }
    koyL("Kiyi", "South Beach", [["KumKalesi01", 96, -524, 0], ["KumKalesi02", 141, -527, 0], ["KumKalesi02", 225, -497, 0], ["KumKalesi01", 211, -504, 0], ["EskiTop01", 118, -520, 0, { olcek: 0.35 }], ["EskiTop01", 221, -492, 0, { olcek: 0.35 }], ["DenizKabugu02", 88, -528, 30], ["DenizKabugu02", 172, -529, 80], ["DenizKabugu02", 233, -495, 130], ["Kayik01", 244, -486, 200], ["Kayik01", 34, -522, 170], ["DondurmaArabasi01", 138, -501, 10], ["KafeMasasi01", 143, -499.5, 0], ["KafeMasasi01", 157, -500, 0], ["KafeMasasi01", 162, -503, 0], ["CopKutusu01", 146, -503, 0], ["CopKutusu01", 212, -497, 0], ["PiknikSepeti01", 76, -506, 0], ["PiknikSepeti02", 189, -512, 0]], { enAzY: 0.5 });
    const bp = olcer.get(yolu("Beach Promenade"));
    for (let s = 12, i = 0; s < bp.toplam; s += 26, i++) { const { p, t } = bp.at(s); K.koy("Agaclar", ["Palmiye01", "Palmiye02", "Palmiye04", "Palmiye03"][i % 4], [p[0] - t[1] * 4, p[1] + t[0] * 4], rnd() * 360, { olcek: 0.95 }); K.koy("Sokak", "SokakLambasi01", [p[0] + t[0] * 13 + t[1] * 2.6, p[1] + t[1] * 13 - t[0] * 2.6], yawu([-t[1], t[0]]), { yol: 0.3 }); }

    // --- Parklar
    koyL("Sokak", "Seagull Park", [["Bank01", -534, 346, 100], ["Bank01", -520, 334, 0], ["Bank01", -496, 350, 270], ["CopKutusu01", -534, 343.6, 0], ["SokakLambasi01", -515, 360, 180], ["KumKalesi02", -521, 345, 0], ["EskiTop01", -508, 350, 0, { olcek: 0.4 }]]);
    koyL("Sokak", "Riverside Park oyun alanı", [["Bank01", 15, -245, 90], ["Bank01", 26, -236, 250], ["CopKutusu01", 14, -248, 0], ["SokakLambasi01", 28, -241, 270]]);
    koyL("Sokak", "Harbor Green", [["PazarCardagi01", -200, -101, 0], ["Masa01", -200, -101, 0, { zor: true }], ["Bank01", -208, -98, 90], ["Bank01", -192, -104, 290], ["PiknikSepeti01", -235, -92, 0], ["KusAniti01", -120, -60, 270]]);
    cevre("Bitki", "Harbor Green tarhı", "CicekObekKirmizi01", [-120, -60], 2.4, 10, { k: { hayalet: true } });
    koyL("Sokak", "Crescent Green", [["PazarCardagi01", 243, -78, 0], ["Salincak01", 270, -62, 0], ["Kaydirak01", 276, -70, 200], ["Bank01", 264, -70, 90], ["Bank01", 226, -70, 100], ["Bank01", 243, -98, 0], ["SokakLambasi01", 252, -60, 180], ["CopKutusu01", 263, -73, 0]]);
    K.yakin("Yapilar", "MeydanCesmesi01", W([-140, 128]), 0, { not: "Fountain Gardens", olcek: 1.2 });
    cevre("Sokak", "Fountain Gardens", "Bank01", [-140, 128], 8, 5); cevre("Bitki", "Fountain Gardens", "CicekObekMor01", [-140, 128], 4.6, 16, { k: { hayalet: true } });
    koyL("Sokak", "Old Town Gardens", [["TasKuyu01", -580, 232, 0], ["Bank01", -574, 238, 220], ["Bank01", -528, 236, 60], ["KusBanyosu02", -552, 226, 0], ["Begonvil01", -519, 248, 0], ["Begonvil01", -527, 247, 0], ["SokakLambasi01", -545, 246, 180]]);
    koyL("Bahce", "Kite Hill", [["PiknikSepeti01", 258, 478, 0], ["PiknikSepeti02", 316, 506, 0], ["DevrikKutuk01", 262, 482, 30], ["Bank01", 288, 452, 0], ["Bank01", 350, 520, 60], ["DevrikKutuk01", 312, 511, 120]]);
    koyL("Kaya", "Old Mill Meadow", [["YikikDuvar01", 414, 52, 40], ["TasObegi01", 408, 30, 0], ["TasObegi01", 388, 48, 70], ["KucukKaya03", 404, 56, 0]], { kural: "yatik" });
    koyL("Bahce", "Old Mill Meadow", [["PiknikSepeti02", 424, 70, 0], ["DevrikKutuk01", 428, 72, 20], ["Bank01", 446, 92, 300]]);

    // --- Timmy'nin evi ve Hammock House bahçeleri
    const te = (a, b) => yapiNok("Timmy's House", a, b);
    citle("CitBeyaz01", 4, [te(9.6, 0), te(10, -16), te(-10, -16), te(-9.6, 0)]);
    koyL("Bahce", "Timmy'nin evi", [["Kaydirak01", ...te(-4, -11), yY("Timmy's House")], ["Salincak01", ...te(4, -12), yY("Timmy's House")], ["EskiTop01", ...te(0, -9.4), 0, { olcek: 0.4 }], ["PostaKutusu01", ...te(-0.6, 10.6), yY("Timmy's House")], ["KopekKulubesi01", ...te(8, -9), yY("Timmy's House", 180)], ["KumKalesi01", ...te(0, -13.6), 0]]);
    const hh = (a, b) => yapiNok("Hammock House", a, b);
    citle("CitAhsap01", 4, [hh(9.2, -2), hh(9.6, -14), hh(-9.6, -14), hh(-9.2, -2)]);
    koyL("Bahce", "Hammock House", [["PostaKutusu02", ...hh(-0.4, 8.4), 0], ["Masa01", ...hh(5.8, 5.4), 0], ["Semsiye01", ...hh(-5.6, -10), 0], ["TasFirin01", ...hh(5, -9), 180], ["CamasirIpi01", ...hh(-1, -11), 0]]);

    // --- Lemon Orchard ve bağ
    koyL("Tarla", "bağ", [["ElArabasi01", 148, 372, 40], ["MeyveKasasi01", 150, 364, 0], ["MeyveKasasi02", 151.2, 364.2, 8], ["Fici01", 147.5, 360, 0], ["Fici01", 147, 358.9, 0]]);
  }

  // ==================== Featherby ====================
  function featherby() {
    // --- Plume Square
    const c = [-110, -60];
    cevre("Sokak", "çeşme bankı", "KusBank01", c, 7.4, 6, { bas: 0.5 });
    koyL("Sokak", "Plume Square", [["KusAniti01", -110, -30, 180], ["BayrakDirek01", -100.5, -22, 180], ["BayrakDirek01", -119.5, -22, 180], ["KusLamba01", -126, -50, 0], ["KusLamba01", -94, -48, 180], ["KusLamba01", -126, -74, 0], ["KusLamba01", -100, -84, 180], ["KusLamba01", -84, -60, 180], ["TunekDiregi01", -132, -62, 0], ["TunekDiregi01", -122, -82, 40], ["MeyveTezgahi01", -136, -72, 90, { olcek: 0.85 }], ["CicekTezgahi01", -138, -66, 90, { olcek: 0.85 }], ["MeyveTezgahi01", -134, -79, 70, { olcek: 0.85 }], ["EkmekSepeti01", -137.6, -69, 0], ["MeyveKasasi01", -137, -75.6, 0], ["SebzeSepeti01", -136, -82, 0], ["CopKutusu01", -118, -48, 0], ["KusPostaKutusu01", -98, -26, 180], ["MeyveArabasi01", -90, -86, 20, { olcek: 0.8 }]]);
    cevre("Bitki", "Plume Square tarhı", "CicekObekSari01", [-110, -30], 2, 8, { k: { hayalet: true } });
    for (const [x, z] of [[-130, -44], [-90, -72], [-120, -90]]) K.yakin("Agaclar", "Kiraz01", W([x, z]), rnd() * 360, { not: "meydan ağacı" });

    // --- Liman: meydan, rıhtım, balık pazarı
    koyL("Sokak", "Harbor Square", [["Capa01", 244, -306, 180, { olcek: 1.3 }], ["KusBank01", 238, -302, 150], ["KusBank01", 228, -318, 90], ["KusLamba01", 232, -300, 0], ["CicekKasasi01", 241.6, -305, 0], ["CicekKasasi01", 246.4, -305, 0]]);
    koyL("Sokak", "Fish Market önü", [["BalikTezgahi01", 288, -346, 90, { olcek: 0.85 }], ["BalikTezgahi01", 288, -351.5, 90, { olcek: 0.85 }], ["BalikTezgahi01", 288, -357, 90, { olcek: 0.85 }], ["KusLamba01", 288, -341, 0], ["KusBank01", 283, -400, 90], ["KusBank01", 283, -411, 90], ["BayrakDirek01", 284, -415, 90], ["KusLamba01", 283, -397, 0], ["KusLamba01", 283, -446, 0], ["KusLamba01", 283, -470, 0]]);
    for (const [x, z, y, L] of [[294, -349, 90, BALIK], [286, -366, 0, FICI], [298, -372, 0, KOLI], [298, -404, 0, KOLI], [292, -424, 90, FICI], [278, -430, 0, KOLI], [272, -426, 10, KOLI], [296, -434, 0, AG], [288, -452, 90, AG], [288, -462, 90, BALIK], [276, -476, 0, KOLI]]) yuk("rıhtım", x, z, y, L);
    koyL("Esya", "rıhtım", [["KargoArabasi01", 292, -376, 20], ["KargoArabasi01", 296, -394, 200], ["KargoArabasi01", 282, -434, 80], ["AgYigini02", 283, -456, 0], ["IstakozKapani01", 283, -459, 0], ["HalatRulosu02", 283, -465, 0], ["PaketTartisi01", 294, -370, 0]]);

    // --- Cargo Yard: ilk görevlerin yeri; ortası boş
    koyL("Gorev", "teslimat panosu", [["TeslimatPanosu01", 230, 261, 180, { bosaGirer: true, yol: -2, ek: { ad: "Teslimat panosu" } }]]);
    for (const [x, z, y] of [[206, 196, 0], [206, 204, 5], [206, 212, 0], [307, 200, 90], [307, 208, 90], [309, 218, 95], [222, 190, 0], [232, 189, 0]]) yuk("Cargo Yard", x, z, y, KOLI);
    koyL("Esya", "Cargo Yard", [["DagitimMasasi01", 216, 250, 90], ["PaketTartisi01", 216, 247.6, 90], ["KargoArabasi01", 214, 236, 30], ["KargoArabasi01", 214, 232, 10], ["KargoArabasi01", 300, 234, 200], ["KargoArabasi01", 302, 231, 170], ["Besik01", 218, 226, 90], ["Besik01", 218, 224, 90], ["Besik01", 218, 222, 90], ["Besik01", 220, 226, 90], ["Besik01", 220, 224, 90], ["Besik01", 220, 222, 90], ["Bavul01", 224, 248, 0], ["Bavul02", 224.8, 248.4, 20], ["Fici01", 278, 250, 0], ["Fici01", 278.2, 249, 0], ["Palet01", 280, 254, 0], ["Palet01", 280, 254.1, 4, { zor: true, ust: 0.16, kural: "ustunde" }], ["MeyveKasasi01", 281.8, 246, 0]]);
    koyL("Sokak", "Cargo Yard", [["KusLamba01", 204, 222, 180], ["KusLamba01", 206, 250, 180], ["KusLamba01", 252, 190, 270], ["KusLamba01", 302, 190, 270], ["KusLamba01", 310, 230, 0], ["KusLamba01", 250, 270, 90], ["KusBank01", 226, 270, 180], ["KusBank01", 236, 271, 180], ["BayrakDirek01", 240, 264, 180], ["BayrakDirek01", 220, 264, 180], ["CopKutusu01", 229.5, 270.4, 0], ["YonDirek01", 210, 230, 270]]);

    // --- StorkWorks avlusu
    const cd = [[-25, 292], [205, 292], [238, 345], [228, 488], [30, 505], [-30, 430]];
    citle("CitAhsap01", 4, cd, { kapali: true, kosul: (o, a, b) => citUygun(o, a, b) && uzak(o, W([85, 290])) > 9 && uzak(o, W([212, 296])) > 12 });
    for (const [x, z, y] of [[170, 366, 0], [178, 366, 0], [202, 366, 0], [210, 368, 0], [214, 400, 90], [214, 408, 90], [50, 366, 0], [34, 372, 20]]) yuk("StorkWorks", x, z, y, KOLI);
    // buhar hattı: Boiler House'tan Cradle Line'a, ayaklar üstünde 1,25 m'de
    const hat = (a, b, vana) => { const L = uzak(a, b), n = Math.floor(L / 4), yon = [(b[0] - a[0]) / L, (b[1] - a[1]) / L], yaw = yawu(yon); for (let i = 0; i < n; i++) { const p = W([a[0] + yon[0] * 4 * i, a[1] + yon[1] * 4 * i]); K.yaz("Yapilar", "BoruDuz01", p, yaw, { ust: 1.25, kural: "ustunde" }); const ay = yerel(p, yaw, 0, 2); K.yaz("Yapilar", "BoruAyagi01", ay, yaw); K.katiEkle(kutuKose(p, yaw, [-0.6, 0, 0.6, 4]), "boru"); } if (vana) K.yaz("Yapilar", "BoruVana01", W([a[0] + yon[0] * 4 * n, a[1] + yon[1] * 4 * n]), yaw, { ust: 1.25, kural: "ustunde" }); };
    hat([156, 462], [128, 462], true); hat([124, 456], [124, 426], false); hat([200, 440], [200, 420], true);
    K.yaz("Yapilar", "BoruDirsek01", W([126.5, 462]), 270, { ust: 1.25, kural: "ustunde" });
    koyL("Yapilar", "StorkWorks", [["BuharKazani01", 150, 474, 180], ["BuharKazani01", 143, 474, 180], ["BuharMotoru01", 134, 474, 180], ["KucukBaca01", 156, 478, 0], ["KucukBaca01", 190, 474, 0], ["KucukBaca01", 112, 440, 0], ["DisliMakine01", 128, 472, 180], ["DisliMakine01", 162, 480, 180]]);
    koyL("Esya", "StorkWorks", [["KargoArabasi01", 186, 362, 30], ["KargoArabasi01", 190, 360, 10], ["KargoArabasi01", 60, 362, 340], ["SarmaMakinesi01", 164, 372, 180], ["Palet01", 196, 364, 0], ["Fici01", 152, 468, 0], ["Fici01", 151, 468.6, 0], ["Besik01", 70, 372, 0], ["Besik01", 72, 372, 0], ["Besik01", 74, 372, 0], ["Besik01", 70, 370.6, 0], ["Besik01", 72, 370.6, 0]]);
    koyL("Sokak", "StorkWorks", [["KusLamba01", 70, 300, 90], ["KusLamba01", 100, 300, 90], ["KusLamba01", 60, 340, 90], ["KusLamba01", 112, 340, 90], ["KusLamba01", 150, 360, 90], ["KusLamba01", 24, 300, 90], ["KusLamba01", -18, 400, 0], ["KusLamba01", 20, 420, 90], ["KusBank01", 8, 438, 180], ["KusBank01", 16, 438, 180], ["KafeMasasi01", -4, 436, 0, { olcek: 0.85 }], ["KafeMasasi01", 24, 440, 0, { olcek: 0.85 }], ["TunekDiregi01", -14, 448, 0], ["TunekDiregi01", -16, 440, 0], ["BayrakDirek01", -12, 312, 180], ["BayrakDirek01", 12, 312, 180], ["CopKutusu01", 12, 438.4, 0], ["KusPostaKutusu01", 5, 313, 180]]);
    cicekBandi([-15, 315.5], [-5, 315.5], 1.1, "CicekObekMor01"); cicekBandi([5, 315.5], [15, 315.5], 1.1, "CicekObekMor01");

    // --- Kalkış kulesi, fener ve bekçi evi
    koyL("Sokak", "Launch Tower", [["BayrakDirek01", 186, 42, 0], ["BayrakDirek01", 164, 42, 0], ["KusBank01", 190, 24, 120], ["KusBank01", 160, 20, 220], ["KusLamba01", 182, 44, 90], ["YonDirek01", 180, 52, 0]]);
    koyL("Sokak", "The Lighthouse", [["KusBank01", 792, 82, 70], ["KusBank01", 786, 58, 130], ["BayrakDirek01", 766, 80, 0], ["KusLamba01", 764, 60, 0], ["YonDirek01", 738, 62, 270]]);
    for (const [a, b] of [[[790, 92], [800, 84]], [[800, 84], [804, 70]], [[804, 70], [800, 54]], [[800, 54], [790, 48]]]) dizi("Citler", "TasDuvar01", W(a), W(b), 4, { kosul: citUygun });
    koyL("Bahce", "Cormac'ın evi", [["Kayik01", 736, 36, 80], ["AgYigini01", 751, 47, 0], ["IstakozKapani02", 752, 45, 0], ["KusPostaKutusu01", 742, 53, 350], ["CamasirIpi01", 748, 34, 10], ["Capa02", 752, 51, 0], ["LahanaSirasi01", 738, 44, 90], ["KabakSirasi01", 736.4, 44, 90]]);

    // --- Karakter evleri
    const ev = (ad, L) => L.forEach(([m, a, b, d = 0, o = {}]) => K.yakin(o.kat || "Bahce", m, W(yapiNok(ad, a, b)), yY(ad, d), { not: ad, ara: 3, ...o }));
    ev("Storky's House", [["KusPostaKutusu01", 1.2, 8.4], ["TunekDiregi01", 6.6, 3], ["KusBank01", 3, 5.6], ["KusBanyosu01", -6.6, 3.6], ["CicekObekSari01", -3.6, 4.8], ["CicekObekKirmizi01", -4.6, 4.4], ["LahanaSirasi01", -3, -7], ["DomatesSirasi01", -3, -8.6], ["CamasirIpi01", 4, -7.4], ["DevrikKutuk01", 7, -4.6, 60, { olcek: 0.7 }]]);
    for (const [a, b, c, d] of [[-8, 7.6, -2.4, 7.6], [0.2, 7.6, 8, 7.6]]) dizi("Citler", "KusCit01", W(yapiNok("Storky's House", a, b)), W(yapiNok("Storky's House", c, d)), 2, { bas: true, kosul: citUygun });
    ev("Percy's House", [["Semsiye01", -5, 6, 0], ["SallananSandalye01", -3.6, 6], ["KusPostaKutusu01", 1.6, 8], ["KusBanyosu02", 5, 6], ["DevrikKutuk01", 0, -6.4, 90, { olcek: 0.7 }]]);
    ev("Simoné's Villa", [["KusAniti01", -5, 9], ["KusBanyosu02", 4.6, 9], ["KusBank01", 1.6, 7.4], ["KusLamba01", -2.8, 10, 90], ["KusLamba01", 1, 10, 90], ["Selvi03", -8, 5, 0, { kat: "Agaclar", olcek: 0.8 }], ["Selvi03", 9, 5, 0, { kat: "Agaclar", olcek: 0.8 }], ["Havuz01", -1, -9], ["Semsiye01", -5.4, -9], ["SallananSandalye01", 4.6, -8, 180]]);
    ev("Omar's House", [["BuharMotoru01", -7.4, -5, 90, { olcek: 0.6, ara: 9 }], ["DisliMakine01", -7, 2, 90, { olcek: 0.7 }], ["Fici01", 6, 1], ["Koli01", 6.2, 2.4], ["KusPostaKutusu01", 0.6, 6.4], ["TunekDiregi01", 4, -6.6], ["ElArabasi01", 6, -2, 30]]);
    ev("Janice's House", [["KusPostaKutusu01", 1.8, 7], ["CicekKasasi01", -2.4, 4.8], ["CicekKasasi01", 2.8, 4.8], ["KusBank01", -4, 6], ["KusBanyosu01", 4.6, 7], ["CicekTezgahi01", -6.8, 2, 90, { olcek: 0.85 }], ["SulamaKabi01", -3.6, 5], ["LahanaSirasi01", 2, -6.4], ["DomatesSirasi01", 2, -8]]);

    // --- Gizli göl ve sazlık yolu: 4 m'lik tahta yol parçaları, iki ucunda basamaklı uç
    const rb = olcer.get(yolu("Reed Boardwalk")), n = Math.floor(rb.toplam / 4);
    for (let i = 0; i < n; i++) { const a = rb.at((i * rb.toplam) / n).p, b = rb.at(((i + 1) * rb.toplam) / n).p, yaw = yawu([b[0] - a[0], b[1] - a[1]]), bas = i === 0, son = i === n - 1; K.yaz("Yapilar", bas || son ? "YuruyusYoluUc01" : "YuruyusYoluDuz01", bas ? b : a, bas ? yaw + 180 : yaw, { kural: "sazlik", y: Math.max(0.1, K.h.y(...ara(a, b, 0.5))) }); }
    koyL("Bahce", "Hidden Pond", [["KusBank01", 384, 330, 30], ["DevrikKutuk01", 400, 390, 60], ["Kayik01", 448, 398, 140, { enAzY: 0, ara: 25 }], ["KusBank01", 482, 356, 270]], { enAzY: 0.2 });

    // --- Üç uzun ağaçtaki uçurtmalar
    for (const i of [1, 2, 3]) { const t = G.agaclar.find(a => a.ad === `Tall Tree ${i}`); K.yaz("Gorev", "Ucurtma01", yerel(t.m, 60 * i, 0, 4.6), 60 * i, { ust: 11.4, kural: "ustunde", ek: { ad: `Uçurtma ${i}` } }); }
    koyL("Bahce", "Owl Oak", [["KusBank01", -164, 504, 200], ["DevrikKutuk01", -174, 494, 40, { olcek: 0.8 }], ["KusLamba01", -163, 494, 0]]);
    koyL("Sokak", "parklar", [["PazarCardagi01", -260, -180, 0, { olcek: 0.8 }], ["KusBank01", -268, -176, 90], ["KusBank01", -250, -184, 270], ["PazarCardagi01", -182, 398, 0, { olcek: 0.8 }], ["TunekDiregi01", -196, 376, 0], ["TunekDiregi01", -190, 372, 60], ["KusBank01", -176, 386, 180], ["KusBanyosu01", -200, 404, 0], ["PiknikSepeti01", 320, 60, 0], ["DevrikKutuk01", 324, 62, 30], ["PiknikSepeti02", -560, -150, 0], ["DevrikKutuk01", -556, -148, 100], ["SokakSaati01", -60, -54, 200, { olcek: 0.8 }]]);
  }

  // ==================== Rookstone Fort ====================
  function rookstone() {
    // sur: burçların arasına 12,4 m'lik duvarlar; gedik ağızlarında yıkık parça
    const d = G.duvarlar[0], P = d.pts, n = P.length, top = P.reduce((s, p, i) => s + uzak(p, P[(i + 1) % n]), 0); let s0 = 0, say = 0;
    for (let i = 0; i < n; i++) {
      const a = P[i], b = P[(i + 1) % n], L = uzak(a, b), t = [(b[0] - a[0]) / L, (b[1] - a[1]) / L], yaw = yawu(t) + 270, ic = L - 13, m = Math.max(1, Math.round(ic / 12.4)), en = ic / m / 12.4;
      for (let j = 0; j < m; j++) {
        const u = 6.5 + ((j + 0.5) * ic) / m, f = (s0 + u) / top, yari = (ic / m / 2 / top) * 0.9, gedik = d.bosluklar.some(([x, y]) => f + yari > x && f - yari < y), yakin = d.bosluklar.some(([x, y]) => Math.min(Math.abs(f + yari - x), Math.abs(f - yari - y)) < yari * 1.3);
        if (gedik) continue;
        const p = [a[0] + t[0] * u, a[1] + t[1] * u], model = yakin || say % 4 === 3 ? "SurDuvari02_Yikik" : "SurDuvari01"; say++;
        K.yaz("Yapilar", model, p, yaw, { kural: "bina", ek: { en: +en.toFixed(3) } }); K.katiEkle(kutuKose(p, yaw, [-6.2 * en, -1.2, 6.2 * en, 1.2]), model);
      }
      s0 += L;
    }
    koyL("Harabe", "avlu", [["YikikDuvar01", -46, -34, 20], ["YikikDuvar01", 52, 54, 110], ["YikikDuvar01", -56, 48, 60], ["YikikKose01", -70, 26, 0], ["YikikKose01", 64, -24, 200], ["YikikKose01", 4, 72, 120], ["KirikSutun01", -24, -18, 0], ["KirikSutun01", -18, -24, 80], ["KirikSutun01", 36, 2, 30], ["KirikSutun01", -8, 48, 0], ["KirikSutun01", 46, 34, 140], ["KirikSutun01", -40, 62, 0], ["TasObegi01", 34, 46, 0], ["TasObegi01", 6, 4, 90], ["TasObegi01", -60, -12, 40], ["TasObegi01", 70, 6, 0], ["EskiTop01", -62, -44, 225], ["EskiTop01", 74, -56, 140], ["EskiTop01", 84, 26, 70], ["EskiTop01", -6, 92, 0], ["EskiTop01", -80, 40, 290], ["TasKuyu01", -26, 30, 0], ["EskiSandik01", 14, 12, 190], ["Fici01", -52, -44, 0], ["Fici01", -51, -44.6, 0], ["Fici01", 72, -50, 0]], { ara: 8 });
    koyL("Gorev", "The Fort Ghost", [["KuruAgac01", -76, -18, 0], ["KuruAgac02", 69, -42, 90], ["KuruAgac01", -14, 88, 200]], { ara: 8 });
    koyL("Sokak", "iskele yolu", [["YonDirek01", -8, -149, 180], ["BalikKasasi01", 3, -150, 0], ["HalatRulosu02", -3, -151, 0], ["Bank01", -58, -108, 220], ["BayrakDirek01", -36, -86, 180]], { ara: 8, kiyi: 1 });
    const ot = { pts: [], kutu: [...W([-185, -165]), ...W([185, 165])], icinde: p => G.karadaMi(p, 5) };
    serp(ot, 15, (p, i) => { const k = { yol: 0.6, egim: 30, enAzY: 1 }; if (i % 6 === 0) K.koy("Kaya", sec(["KucukKaya01", "KucukKaya03", "TasObegi01", "KucukKaya05"]), p, rnd() * 360, { ...k, kural: "yatik" }); else if (i % 6 === 3) K.koy("Bitki", sec(["Cali01", "Cali02"]), p, rnd() * 360, k); else for (let j = 0; j < 3; j++) K.koy("Bitki", i % 6 === 5 ? "CicekObekBeyaz01" : sec(["CimenObek01", "CimenObek02"]), [p[0] + r(-2, 2), p[1] + r(-2, 2)], rnd() * 360, { ...k, hayalet: true }); });
    for (const [x, z] of [[-130, 20], [-122, 34], [40, 136], [128, -30], [56, -116], [-60, -110]]) K.yakin("Agaclar", sec(["FistikCami02", "Selvi03", "FistikCami01"]), W([x, z]), rnd() * 360, { not: "sur dışı ağaç", ara: 10, egim: 28 });
  }

  // ==================== Twisty Canyon ====================
  function canyon() {
    const k = { egim: 30, enAzY: 1 }, kx = x => 76 * Math.sin(x / 84) + 24 * Math.sin(x / 34); // kanyonun orta çizgisi
    const al = { kutu: [...W([-300, -235]), ...W([300, 235])], icinde: p => G.karadaMi(p, 9) }, m = W([0, 0]), kanyonda = p => Math.abs(p[1] - m[1] - kx(p[0] - m[0])) < 40;
    serp(al, 21, (p, i) => {
      const t = i % 9; if (kanyonda(p)) return;
      if (t < 3) { K.koy("Bitki", "Kaktus01", p, rnd() * 360, { ...k, olcek: r(0.8, 1.35) }); if (t === 0) K.koy("Bitki", "Kaktus01", [p[0] + 2.6, p[1] + 1], rnd() * 360, { ...k, olcek: 0.6 }); }
      else if (t === 3) K.koy("Kaya", "KanyonKayasi02", p, rnd() * 360, { ...k, kural: "yatik" }); else if (t === 4) K.koy("Kaya", "KanyonKayasi01", p, rnd() * 360, { ...k, kural: "yatik" });
      else if (t === 5) K.koy("Bitki", "Agav01", p, rnd() * 360, k); else if (t === 6) { K.koy("Kaya", "KanyonKayasi04", p, rnd() * 360, { ...k, kural: "yatik" }); K.koy("Kaya", "KanyonKayasi04", [p[0] + 1.9, p[1] - 1], rnd() * 360, { ...k, kural: "yatik" }); }
      else if (t === 7) K.koy("Agaclar", sec(["KuruAgac01", "KuruAgac02"]), p, rnd() * 360, k); else K.koy("Kaya", "KanyonKayasi03", p, rnd() * 360, { ...k, kural: "yatik" });
    });
    // kanyon tabanı: yarış hattı boş, kaya yalnız duvar dibinde
    for (let x = -290, i = 0; x < 300; x += 17, i++) { const s = i % 2 ? 1 : -1, p = W([x, kx(x) + s * r(10.5, 12.5)]); K.koy("Kaya", ["KanyonKayasi01", "KanyonKayasi03", "KanyonKayasi04", "KanyonKayasi02"][i % 4], p, rnd() * 360, { egim: 40, enAzY: 0.4, kural: "yatik", pay: 0.4 }); if (i % 5 === 2) K.koy("Bitki", "KuruCali01", W([x + 6, kx(x + 6) + s * 11]), rnd() * 360, { egim: 35, enAzY: 0.4 }); }
    koyL("Sokak", "kanyon ağzı", [["YonDirek01", -292, -22, 270], ["DevrikKutuk01", -284, -16, 30]], { ara: 14, egim: 30, kiyi: 1 });
    koyL("Harabe", "mesa", [["KirikSutun01", 92, 176, 0], ["YikikDuvar01", 108, 190, 30], ["EskiSandik01", 99, 188, 200]], { ara: 10, egim: 28 });
  }

  // ==================== Sunny Lagoon ====================
  function lagoon() {
    const k = { enAzY: 0.5 };
    koyL("Kiyi", "iskele kumsalı", [["Semsiye01", -44, 118, 0], ["Sandalye01", -42, 118, 180], ["Semsiye01", 8, 120, 0], ["Sandalye01", 10, 120, 180], ["Kayik01", -70, 100, 200], ["KumKalesi01", -54, 104, 0], ["KumKalesi02", 22, 106, 0], ["Tabela01", -26, 108, 0], ["YonDirek01", -14, 116, 180], ["PiknikSepeti01", -46, 116, 0], ["DondurmaArabasi01", 14, 126, 180], ["HalatRulosu02", -16, 102, 0], ["Kova01", -24, 102, 0]], { ...k, ara: 8 });
    koyL("Kiyi", "ıssız kumsal", [["EskiSandik01", -206, -70, 60], ["DevrikKutuk01", -200, -58, 20], ["Kayik01", 196, 56, 120], ["KumKalesi02", 168, 52, 0], ["DevrikKutuk01", 130, -118, 80], ["TasYigini01", 150, 100, 0], ["TasYigini01", -144, 126, 0], ["TasYigini01", 114, -132, 0], ["Semsiye01", 190, 8, 0], ["Sandalye01", 192, 8, 90]], { ...k, ara: 10 });
    const al = { kutu: [...W([-260, -200]), ...W([260, 200])], icinde: p => G.karadaMi(p, 4) };
    serp(al, 17, (p, i) => { const t = i % 8, o = { ...k, yol: 0.8 }; if (t === 0) K.koy("Kiyi", "DenizKabugu02", p, rnd() * 360, { ...o, hayalet: true }); else if (t === 1) K.koy("Kaya", "KiyiTasi01", p, rnd() * 360, { ...o, kural: "yatik" }); else if (t === 2) { K.koy("Bitki", "CimenObek02", p, rnd() * 360, { ...o, hayalet: true }); K.koy("Bitki", "CimenObek01", [p[0] + 1.4, p[1] + 0.6], rnd() * 360, { ...o, hayalet: true }); } else if (t === 4) K.koy("Kaya", "KiyiTasi03", p, rnd() * 360, { ...o, kural: "yatik" }); else if (t === 5) K.koy("Bitki", "Agav01", p, rnd() * 360, o); else if (t === 7) K.koy("Bitki", "Cali02", p, rnd() * 360, o); });
    // palmiye koruları: kumla çimin birleştiği yerde öbek öbek
    serp(al, 8.5, (p, i) => { K.koy("Agaclar", ["Palmiye01", "Palmiye02", "Palmiye04", "Palmiye03"][i % 4], p, rnd() * 360, { enAzY: 1.5, yol: 1.4, egim: 20, olcek: r(0.8, 1.15), pay: 0.4 }); if (i % 3 === 0) K.koy("Bitki", "Cali02", [p[0] + 2.4, p[1] - 1.6], rnd() * 360, { enAzY: 1.2, yol: 1, olcek: 0.8 }); }, p => Math.sin(p[0] / 23 + 1.3) + Math.cos(p[1] / 19 + p[0] / 41) > 0.95);
    // 30 balon: altısı termikte yüksekte, ötekiler suyun ve kumun üstünde
    const B = ["BalonKirmizi01", "BalonSari01", "BalonMavi01"], m = [178, 40]; let i = 0;
    const balon = (x, z, ust) => { const p = W([x, z]); K.yaz("Gorev", B[i % 3], p, 0, { kural: "sabit", y: Math.max(0, K.h.y(...p)) + ust, ek: { ad: `Balon ${++i}` } }); };
    for (let j = 0; j < 8; j++) balon(m[0] + Math.sin(j * 1.05) * 14, m[1] + Math.cos(j * 1.05) * 14, 12 + j * 8);
    for (let j = 0; j < 12; j++) balon(Math.sin((j / 12) * 6.283) * 66 - 5, Math.cos((j / 12) * 6.283) * 52 - 18, 2.2 + (j % 3) * 1.6);
    for (const [x, z, y] of [[32, -130, 3], [32, -160, 4], [32, -190, 3], [-150, 70, 12], [-110, 120, 14], [-60, 140, 12], [60, 130, 13], [120, 90, 12], [-190, 0, 6], [150, -60, 8]]) balon(x, z, y);
  }

  // ==================== Windmill Knoll ====================
  function knoll() {
    const mh = (a, b) => yapiNok("Miller's House", a, b), gs = (a, b) => yapiNok("Grain Shed", a, b);
    koyL("Bahce", "değirmen avlusu", [["UnCuvali02", ...yapiNok("Great Windmill", 4, 7), 0], ["UnCuvali01", ...yapiNok("Great Windmill", 5.2, 7), 0], ["UnCuvali01", ...yapiNok("Great Windmill", 5.8, 6.4), 0], ["ElArabasi01", ...yapiNok("Great Windmill", -6, 8), 120], ["Merdiven01", ...yapiNok("Great Windmill", -3.6, 6.4), yY("Great Windmill"), { pay: 0 }], ["TasKuyu01", -22, 12, 0], ["Bank01", 14, 46, 30], ["Bank01", -12, 48, 330], ["YonDirek01", 18, 38, 180], ["PostaKutusu01", ...mh(1.4, 9), yY("Miller's House")], ["Masa01", ...mh(6, 8), 0], ["Sandalye01", ...mh(5.1, 8), 90], ["Sandalye01", ...mh(6.9, 8), 270], ["CamasirIpi01", ...mh(-2, -9), yY("Miller's House")], ["KopekKulubesi01", ...mh(8.4, -3), yY("Miller's House", 90)], ["TasFirin01", ...mh(-8.6, 3), yY("Miller's House", 90)], ["LahanaSirasi01", ...mh(5, -8), 0], ["DomatesSirasi01", ...mh(5, -10), 0], ["SamanBalyasi01", ...gs(-7.4, 2), 0], ["SamanBalyasi02", ...gs(-7.4, 0.2), 30], ["SamanBalyasi01", ...gs(7.6, 2), 50], ["Fici01", ...gs(4.6, 6), 0], ["ElArabasi01", ...gs(-4, 8), 10]], { ara: 6, egim: 26 });
    citle("CitAhsap01", 4, [mh(-12, 10), mh(-12, -13), mh(11, -13), mh(11, 10)]);
    // tarla ile çayırı ayıran kuru taş duvarlar ve çit sırası
    for (const [a, b] of [[[-186, -50], [-36, -72]], [[26, -72], [176, -40]], [[-206, 46], [-126, 26]]]) dizi("Citler", "TasDuvar01", W(a), W(b), 4, { kosul: (o, p, q) => citUygun(o, p, q) && uzak(o, W([-110, -60])) > 4 && uzak(o, W([100, -56])) > 4 });
    koyL("Bahce", "piknik", [["PiknikSepeti01", -60, 120, 0], ["DevrikKutuk01", -56, 122, 20], ["Bank01", -30, 168, 350], ["AriKovani01", -150, 48, 90], ["AriKovani02", -150, 49.4, 90], ["AriKovani01", -150, 50.8, 90]], { ara: 6 });
  }

  // değirmencinin dört bayrağı: halkaların ortasında direk
  if (ada === "Windmill Knoll") for (const n of G.noktalar.filter(n => n.ad.startsWith("Bayrak"))) K.yaz("Gorev", "BayrakDirek01", n.m, yawu(yonu(45)), { ek: { ad: n.ad } });
}
