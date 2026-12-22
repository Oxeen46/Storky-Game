// Her modelin yeri: ev, yapı, ağaç, çit, bahçe eşyası, sokak eşyası, ekin, iskele, rıhtım, görev nesnesi.
// Genel kurallar burada, elle verilen yerler (meydan, avlu, liman, çiftlik) OzelYerler.mjs'dedir.
// Çıktı Yerlestirme.json'a yazılır; sütunlar ve kurallar docs/YERLESTIRME.md'de.

import { katalog } from "./evBilgi.mjs";
import { Koyucu, yonu, yawu, yerel, uzak, ara, kutuKose, kopruKotu } from "./Koyucu.mjs";
import { ozelYerler } from "./OzelYerler.mjs";

const CICEK = ["CicekObekKirmizi01", "CicekObekSari01", "CicekObekMor01", "CicekObekBeyaz01"];
const KOPRU_MODEL = { "Feather Street": "KusTasKopru01", "Garden Lane": "KusTasKopru01", "East Road": "TasKopru02", "Beach Promenade": "AhsapKopru02" };
const KARTPOSTAL = { "Featherby Isle": "KartpostalFeatherby01", Villamar: "KartpostalVillamar01", "Rookstone Fort": "KartpostalRookstone01", "Twisty Canyon": "KartpostalTwistyCanyon01", "Sunny Lagoon": "KartpostalSunnyLagoon01", "Windmill Knoll": "KartpostalWindmillKnoll01" };
// boş kalacak yerlerin yarıçapı (m)
const BOS = { gorev: 4, karakter: 2.6, yanGorev: 2.6, miniOyun: 3.5, kartpostal: 2.2, teslimat: 2.2, seyir: 3 };

export function dekorKur(G) {
  const { adAd, W, yollar, yapilar, evler, agaclar, alanlar, noktalar, nehir, rnd, kopruler, parselAlan } = G;
  const { yolOlcer, icindeMi, parcaUzaklik, cizgiUzaklik } = G.arac;
  const K = new Koyucu(G), V = adAd === "Villamar", F = adAd === "Featherby Isle";
  const sec = L => L[Math.floor(rnd() * L.length)], r = (a, b) => a + rnd() * (b - a);
  const olcer = new Map(yollar.map(y => [y, yolOlcer(y.pts)]));
  const yolu = ad => yollar.find(y => y.ad === ad), alan = ad => alanlar.find(a => a.ad === ad);
  const yolBoy = (y, adim, f, bas = adim / 2, son = 0) => {
    const o = olcer.get(y); let i = 0;
    for (let s = bas; s < o.toplam - son; s += adim) { const { p, t } = o.at(s); f(p, t, i++, s); }
  };

  // ==================== Yardımcılar ====================

  // kapıdan yola inen yol: 2 m genişlikte boş kalır
  function kapiYolu(kapi, on, yol) {
    let L = 1.2; const y = yol && yolu(yol);
    for (; L < 22; L += 0.5) if (y ? cizgiUzaklik([kapi[0] + on[0] * L, kapi[1] + on[1] * L], y.pts) < y.gen / 2 : L > 5) break;
    if (L > 21) L = 4;
    const s = [on[1], -on[0]];
    K.bosCokgen([[-1, 0], [1, 0], [1, L], [-1, L]].map(([a, b]) => [kapi[0] + s[0] * a + on[0] * b, kapi[1] + s[1] * a + on[1] * b]));
    return L;
  }

  // çit, duvar, rıhtım gibi uç uca dizilen parçalar; bas: pivot parçanın başında, ters: ön yüz öbür tarafa
  function dizi(kat, model, a, b, boy, o = {}) {
    const L = uzak(a, b); if (L < (o.enAz ?? boy * 0.3)) return 0;
    const n = Math.max(1, Math.round(L / boy)), yon = [(b[0] - a[0]) / L, (b[1] - a[1]) / L], yaw = (yawu(yon) + 270) % 360, en = L / n / boy, kal = [-yon[1] * 0.12, yon[0] * 0.12]; let say = 0;
    for (let i = 0; i < n; i++) {
      const p0 = ara(a, b, i / n), p1 = ara(a, b, (i + 1) / n), orta = ara(p0, p1, 0.5);
      if (o.kosul && !o.kosul(orta, p0, p1)) continue;
      K.yaz(kat, model, o.bas ? (o.ters ? p1 : p0) : orta, o.ters ? yaw + 180 : yaw, { kural: o.kural || "egik", olcek: o.olcek, ek: Math.abs(en - 1) > 0.01 ? { en: +en.toFixed(3) } : undefined, y: o.y, grup: o.grup });
      K.katiEkle([[p0[0] + kal[0], p0[1] + kal[1]], [p1[0] + kal[0], p1[1] + kal[1]], [p1[0] - kal[0], p1[1] - kal[1]], [p0[0] - kal[0], p0[1] - kal[1]]], model);
      say++;
    }
    return say;
  }

  // ahşap çit; Featherby'de kuş ölçeğinde (0,63). Kuş çiti kullanılmıyor (Safa, Oturum 36)
  const ahsapCit = (a, b, o = {}) => dizi(o.kat || "Citler", "CitAhsap01", a, b, F ? 2.52 : 4, { olcek: F ? 0.63 : undefined, ...o });
  const kusCiti = (a, b, o = {}) => dizi("Citler", "CitAhsap01", a, b, 2.52, { olcek: 0.63, ...o });
  // Çitli alan (tarla, hobi bahçesi, ayçiçeği, ağıl): çevre tam kapalı, dört kenarın her birinin ortasında 2 çitlik boşluk
  // (kapı mantığı, kapı modeli yok; Safa, Oturum 38). Alanlar yola, kuma ve binaya değmeyecek biçimde çizilir; çit parça atlamaz.
  // "Tarla" grubunda: bölge planı (BolgePlani kalsinMi) yerleşim bölgelerinde sebepsiz "Citler"i siler, tarla eşyasını korur
  const tarlaCiti = a => {
    const boy = F ? 2.52 : 4;
    for (const kenar of a.cit) {
      const o = yolOlcer(kenar), n = 2 * Math.max(2, Math.round(o.toplam / boy / 2)), s = o.toplam / n;
      for (let i = 0; i < n; i++) if (i !== n / 2 - 1 && i !== n / 2) ahsapCit(o.at(i * s).p, o.at((i + 1) * s).p, { kat: "Tarla", enAz: 0, kosul: q => yollar.every(y => cizgiUzaklik(q, y.pts) > y.gen / 2 + 0.6) });
    }
  };

  // çit parçası buraya gelir mi: yol, kapı yolu, bina ve ağaç boş kalsın
  const citUygun = (o, a, b) => G.yolaUzaklik(o) > 0.4 && G.yolaUzaklik(a) > 0.2 && G.yolaUzaklik(b) > 0.2 && G.karadaMi(o, 2) && K.h.egim(o[0], o[1], 2) < 32
    && K.bosMu([a, b, [b[0] + 0.05, b[1] + 0.05]], false) && ![...K.kati.sorgu(K.kutu([a, b], 0.3))].some(q => [o, a, b].some(p => icindeMi(p, q)));

  // aynı yerde koşut ikinci çit olmasın (bitişik parsellerin ortak sınırı)
  const citYolu = [];
  const ortakDegil = (a, b) => {
    const o = ara(a, b, 0.5), L = uzak(a, b) + 1e-6;
    if (citYolu.some(([c, d]) => parcaUzaklik(o, c, d) < 3.2 && Math.abs((d[0] - c[0]) * (b[0] - a[0]) + (d[1] - c[1]) * (b[1] - a[1])) / (uzak(c, d) * L) > 0.85)) return false;
    citYolu.push([a, b]); return true;
  };

  function cicekler(p, yari, adet, o = {}) {
    const m = o.model || sec(CICEK);
    for (let i = 0; i < adet; i++) { const a = rnd() * 6.283, d = Math.sqrt(rnd()) * yari; K.koy("Bitki", m, [p[0] + Math.cos(a) * d, p[1] + Math.sin(a) * d], rnd() * 360, { olcek: r(0.8, 1.25), hayalet: true, yol: 0.4, ...o.k }); }
  }

  // alan içinde seyrek rastgele noktalar
  function serp(al, aralik, f, kosul) {
    const [x0, z0, x1, z1] = al.kutu, dolu = [];
    for (let z = z0 + aralik / 2; z < z1; z += aralik) for (let x = x0 + aralik / 2; x < x1; x += aralik) {
      const p = [x + (rnd() - 0.5) * aralik * 0.85, z + (rnd() - 0.5) * aralik * 0.85];
      if (!al.icinde(p) || (kosul && !kosul(p)) || dolu.slice(-60).some(q => uzak(p, q) < aralik * 0.6)) continue;
      dolu.push(p); f(p, dolu.length - 1);
    }
  }

  const uzunKenar = pts => { let en = 0, y = [1, 0]; pts.forEach((a, i) => { const b = pts[(i + 1) % pts.length], l = uzak(a, b); if (l > en) { en = l; y = [(b[0] - a[0]) / l, (b[1] - a[1]) / l]; } }); return y; };

  // uzun kenara hizalı ızgara: f(nokta, yaw, satır, sütun)
  function izgara(al, dx, dz, pay, f) {
    const pts = al.pts, u = uzunKenar(pts), v = [-u[1], u[0]], yaw = (yawu(u) + 270) % 360, m = orta(pts);
    const R = Math.hypot(al.kutu[2] - al.kutu[0], al.kutu[3] - al.kutu[1]) / 2, ni = Math.ceil(R / dx), nj = Math.ceil(R / dz);
    const kenar = p => Math.min(...pts.map((a, i) => parcaUzaklik(p, a, pts[(i + 1) % pts.length])));
    for (let j = -nj; j <= nj; j++) for (let i = -ni; i <= ni; i++) {
      const p = [m[0] + u[0] * i * dx + v[0] * j * dz, m[1] + u[1] * i * dx + v[1] * j * dz];
      if (icindeMi(p, pts) && kenar(p) > pay) f(p, yaw, j, i);
    }
  }
  const orta = pts => pts.reduce((s, p) => [s[0] + p[0] / pts.length, s[1] + p[1] / pts.length], [0, 0]);
  const baskaAlanda = (a, p) => alanlar.some(b => b !== a && !b.alta && b.tur !== "koru" && b.icinde(p));

  // ==================== 1 · Binalar ve boş kalacak yerler ====================

  const binaEkle = (m, yaw, model, o = 1) => {
    const k = katalog[model]; K.katiEkle(kutuKose(m, yaw, k.taban, o), model);
    if (k.y[1] > 2.5) { const s = kutuKose(m, yaw, k.kutu, o); K.sacak.ekle(K.kutu(s), s); }
  };
  for (const e of evler) { e.yaw = yawu(e.on); binaEkle(e.m, e.yaw, e.model); }
  for (const y of yapilar) {
    y.on = [-y.u[1], y.u[0]]; y.yaw = yawu(y.on);
    if (["tekne", "samandira", "iskele"].includes(y.tur)) continue;
    if (y.tur !== "bant") binaEkle(y.m, y.yaw, y.model, y.olcek || 1);
    else for (let t = -0.5; t <= 0.501; t += 0.125) K.katiEkle(kutuKose(yerel(y.m, y.yaw, t * y.boyut[0], 0), y.yaw, [-1, -1.6, 1, 1.6]), y.model); // üstten geçen bant: yalnız ayaklar
  }
  for (const k of kopruler) K.katiEkle(kutuKose(k.m, yawu(k.u), katalog[KOPRU_MODEL[k.yol]].kutu), "kopru");

  for (const n of noktalar) if (BOS[n.tur]) K.bosDaire(n.m, n.ad.startsWith("Rapor") ? 8 : n.ad.startsWith("Ana görev") ? 5 : BOS[n.tur]);
  for (const ro of G.rotalar) {
    for (const i of ro.kapilar || []) K.bosDaire(ro.pts[i], 8, "alcak");
    for (let i = 0; i < ro.pts.length - 1; i++) {
      const a = ro.pts[i], b = ro.pts[i + 1], L = uzak(a, b), n = [(-(b[1] - a[1]) / L) * 5, ((b[0] - a[0]) / L) * 5];
      K.bosCokgen([[a[0] + n[0], a[1] + n[1]], [b[0] + n[0], b[1] + n[1]], [b[0] - n[0], b[1] - n[1]], [a[0] - n[0], a[1] - n[1]]], "alcak");
    }
  }
  for (const e of evler) e.yolBoy = kapiYolu(e.kapi, e.on, e.yol);
  for (const y of yapilar) if (["simge", "yapi", "ozelEv", "kule"].includes(y.tur)) kapiYolu(yerel(y.m, y.yaw, 0, katalog[y.model].taban[3]), y.on, null);
  for (const a of agaclar) K.katiEkle(kutuKose(a.m, a.yaw, [-0.5, -0.5, 0.5, 0.5], a.olcek), a.model);

  // ==================== 2 · Yerleştirme sırası ====================

  ozelYerler({ G, K, V, F, W, sec, r, rnd, dizi, citUygun, cicekler, serp, izgara, yolBoy, yolu, alan, olcer, orta, CICEK });

  for (const e of evler) K.yaz("Evler", e.model, e.m, e.yaw, { kural: "bina", ek: e.teslimat ? { teslimat: e.teslimat } : undefined });
  let pi = 0;
  for (const e of evler) {
    if (e.parsel) { (e.set === "V" ? villaBahcesi : kusBahcesi)(e, parselAlan[pi].P, pi); pi++; }
    else if (e.set === "K") kusBahcesi(e, null, Math.abs(Math.round(e.m[0])));
  }
  evler.filter(e => e.set === "B").forEach(balikciOnu);
  evler.filter(e => ["E", "S", "KS"].includes(e.set)).forEach(siraEvOnu);
  avluGecitleri();
  sokakEsyasi();
  alanlar.forEach(alanDoldur);
  avluIcleri();
  if (nehir) nehirKiyisi();

  for (const a of agaclar) K.yaz("Agaclar", a.model, a.m, a.yaw, { olcek: a.olcek, ek: a.ad ? { ad: a.ad } : undefined });
  yapilar.forEach(yapiYaz);
  for (const k of kopruler) K.yaz("Yapilar", KOPRU_MODEL[k.yol], k.m, yawu(k.u), { kural: "sabit", y: kopruKotu(`${adAd}/${k.yol}`), ek: { ad: `${k.yol} köprüsü` } });
  for (const n of noktalar) {
    if (n.tur === "miniOyun") K.yakin("Gorev", "PipBayragi01", n.m, rnd() * 360, { bosaGirer: true, yol: 0, ara: 45, kiyi: 0.5, egim: 35, ek: { ad: n.ad }, not: n.ad });
    // Kartpostallar (toplanabilir) simdilik konmuyor (Safa, Oturum 35)
    if (false && n.tur === "kartpostal") K.yaz("Gorev", KARTPOSTAL[adAd], n.m, 0, { kural: "havada", ust: 1.6, ek: { ad: n.ad } });
  }
  return { gruplar: K.gruplar, red: K.red, olmadi: K.olmadi };

  // ==================== 3 · Evler ve bahçeler ====================

  // adres fişinin simgesi: saksı yerde, balık ve çan kapının yanında duvarda
  function adresEsyasi(e) {
    if (!e.teslimat) return;
    const i = e.teslimat % 3, ek = { teslimat: e.teslimat };
    if (i === 0) K.yaz("Gorev", "AdresSaksi01", yerel(e.kapi, e.yaw, 1.5, 0.8), e.yaw, { ek });
    else K.yaz("Gorev", i === 1 ? "AdresBalik01" : "AdresCan01", yerel(e.kapi, e.yaw, 1.35, 0.02), e.yaw, { kural: "duvar", y: K.h.y(...e.m) + 2.1, ek });
  }

  // kapının evin ortasına göre yeri: [sağa, öne]
  function kapiYerel(e) { const dx = e.kapi[0] - e.m[0], dz = e.kapi[1] - e.m[1]; return [dx * e.on[1] - dz * e.on[0], dx * e.on[0] + dz * e.on[1]]; }

  function masaKur(p, yaw, g = {}) {
    K.yaz("Bahce", "Masa01", p, yaw, g);
    for (const s of [-1, 1]) K.yaz("Bahce", "Sandalye01", yerel(p, yaw, s * 0.85, 0), yaw - s * 90, g);
  }

  // Villamar banliyösü: önde çim, posta kutusu ve bir ağaç; arkada çitli bahçe
  function villaBahcesi(e, P, i) {
    const { on, ar } = P, yaw = e.yaw, w = e.w, d = e.d, k = katalog[e.model].taban, g = { grup: K.bolge(e.m) };
    const N = (a, b) => yerel(e.m, yaw, a, b); // a: sağa, b: yola doğru
    const der = P.D - P.ileri - d / 2, onD = P.ileri - P.yari - 3.5 + d / 2; // evin merkezinden arka çite ve ön çizgiye
    const B = (m, p, yw = yaw, o = {}) => K.koy("Bahce", m, p, yw, { ...g, egim: 24, ...o });
    const agac = (m, p, o = {}) => K.koy("Agaclar", m, p, rnd() * 360, { ...g, ...o });

    // arka ve yan çit, bir yanda bahçe kapısı
    const tCit = (P.ileri + d * 0.55 - P.yari - 3.5) / (P.D - P.yari - 3.5), yA = ara(on[0], ar[0], tCit), yB = ara(on[1], ar[1], tCit);
    const cit = "CitAhsap01", citle = (a, b) => dizi("Citler", cit, a, b, 4, { kosul: citUygun, enAz: 0.8, ...g });
    for (const [a, b] of [[ar[0], ar[1]], [yA, ar[0]], [yB, ar[1]]]) if (ortakDegil(a, b)) citle(a, b);
    const kapiYani = rnd() < 0.5 ? 1 : -1;
    for (const s of [1, -1]) {
      const e0 = N(s > 0 ? k[2] + 0.12 : k[0] - 0.12, -d * 0.05), y = uzak(e0, yA) < uzak(e0, yB) ? yA : yB, L = uzak(e0, y); if (L < 1.2) continue;
      if (s === kapiYani && L > 2.6) {
        const c = ara(e0, y, 2.3 / L), o = ara(e0, c, 0.5), yw = (yawu([y[0] - e0[0], y[1] - e0[1]]) + 270) % 360;
        K.bosDaire(o, 1.3);   // bahçe kapısı yok (Safa, Oturum 35); açıklık kalır
        if (L > 3.1) citle(c, y);
      } else citle(e0, y);
    }

    // ön bahçe
    const [kx] = kapiYerel(e), yb = Math.min(uzak(on[0], on[1]), w + 9) / 2, ss = kx > 0 ? -1 : 1, s = rnd() < 0.5 ? 1 : -1, kutu = rnd() < 0.5 ? "PostaKutusu01" : "PostaKutusu02";
    B(kutu, N(kx + 1.5 * s, onD - 0.5)) || B(kutu, N(kx - 1.5 * s, onD - 0.5));
    agac(sec(["KucukAgac01", "Limon01", "Elma01", "Yaprak02", "Kiraz01", "Nar01"]), N(ss * (yb - 2.8), onD - 2.6 - rnd()), { olcek: r(0.85, 1.05) });
    for (const q of [-1, 1]) for (let j = 0; j < 3; j++) if (rnd() < 0.8) K.koy("Bitki", sec(["BahceCali01", ...CICEK, ...CICEK]), N(q * (w * 0.12 + j * w * 0.16), k[3] + 0.6), rnd() * 360, { olcek: r(0.75, 1.05), ...g });
    if (rnd() < 0.3) B("Bank01", N(ss * w * 0.28, k[3] + 0.75));
    if (rnd() < 0.25) K.koy("Bitki", "Begonvil01", N(ss * (w / 2 + 1.9), d / 2 - 1.2), yaw, { ...g, olcek: 0.8 });

    // arka bahçe: bir yanda havuz, oyun, bostan, çardak ya da çamaşır ipi; öbür köşede kulübe ya da ağaç
    const ag = Math.min(uzak(ar[0], ar[1]), w + 9) / 2 - 1.2, bos = der - d / 2, y1 = rnd() < 0.5 ? 1 : -1, O = N(y1 * Math.min(ag - 3.6, ag * 0.5), -d / 2 - bos * 0.56), z = rnd();
    if (z < 0.22 && ag > 5.5) {
      if (B("Havuz01", O)) { B("Semsiye01", yerel(O, yaw, 0, -3.6), 0); for (const t of [-2.2, 2.2]) B("Sandalye01", yerel(O, yaw, t, -2.9)); B("EskiTop01", yerel(O, yaw, 5, 1), 0, { olcek: 0.3 }); }
    } else if (z < 0.42) {
      B("Salincak01", O, yaw + sec([0, 90])); if (rnd() < 0.5) B("Kaydirak01", N(y1 * ag * 0.5, -d / 2 - bos * 0.18)); if (rnd() < 0.5) B("EskiTop01", yerel(O, yaw, 3.4, 1.8), 0, { olcek: 0.3 });
    } else if (z < 0.64) {
      sec([["LahanaSirasi01", "DomatesSirasi01", "KabakSirasi01"], ["DomatesSirasi01", "LahanaSirasi01", "LahanaSirasi01"]]).forEach((m, j) => B(m, yerel(O, yaw, (j - 1) * 1.6, 0), yaw + 90, { pay: 0 })); B("SulamaKabi01", yerel(O, yaw, 2.8, 1.4), rnd() * 360);
    } else if (z < 0.82) { if (B("Cardak01", O)) masaKur(O, yaw, g); }
    else if (B("CamasirIpi01", O, yaw + sec([0, 10, -10]))) B("SebzeSepeti01", yerel(O, yaw, 2.2, 0.8), 0);
    const kose = N(-y1 * (ag - 2.6), -der + 3), z2 = rnd();
    if (z2 < 0.28) { if (B("BahceKulubesi01", kose)) { B("ElArabasi01", yerel(kose, yaw, 0.6, 3.2), yaw + r(-40, 40)); B("Fici01", yerel(kose, yaw, -1.6, 2.6), 0); } }
    else if (z2 < 0.75) agac(sec(["Yaprak01", "Yaprak04", "Elma01", "Portakal01", "Incir01"]), kose, { olcek: r(1, 1.2) });
    else if (z2 < 0.92) agac("BuyukAgac01", N(-y1 * (ag - 4), -der + 4.5), { olcek: 0.7 });
    if (rnd() < 0.5) B(sec(["KopekKulubesi01", "TasFirin01", "KusBanyosu01", "Bank01", "KusBanyosu02"]), N(-y1 * ag * 0.45, -d / 2 - 2.4), yaw + 180);
    if (rnd() < 0.6) agac(sec(["Kiraz01", "KucukAgac01", "Limon01", "Zeytin01"]), N(y1 * (ag - 1.8), -der + 2.2), { olcek: 0.85 });

    // kaldırımla bordür arası: sokak ağacı, her dördüncü parselde lamba
    const L0 = uzak(ar[0], on[0]), kk = [on[0][0] - ((ar[0][0] - on[0][0]) / L0) * 2.5, on[0][1] - ((ar[0][1] - on[0][1]) / L0) * 2.5], L1 = uzak(on[0], on[1]), yn = [(on[1][0] - on[0][0]) / L1, (on[1][1] - on[0][1]) / L1];
    if (i % 4 === 2) K.koy("Sokak", "SokakLambasi01", kk, yaw, { yol: 0.45, ...g }); else agac(sec(["Yaprak02", "Yaprak04", "Yaprak01"]), kk, { yol: 0.3, olcek: r(0.74, 0.88) });
    if (i % 9 === 4) K.koy("Sokak", "CopKutusu01", [kk[0] + yn[0] * 2.2, kk[1] + yn[1] * 2.2], yaw, { yol: 0.45, ...g });
    adresEsyasi(e);
  }

  // Featherby: alçak çit ya da çalı öbeği, kapının yanında posta kutusu; arkada tünek, bostan, kovan
  function kusBahcesi(e, P, i) {
    const yaw = e.yaw, w = e.w, d = e.d, k = katalog[e.model].taban, g = { grup: K.bolge(e.m) }, N = (a, b) => yerel(e.m, yaw, a, b), [kx] = kapiYerel(e);
    const onB = P ? P.ileri - P.yari - 1.4 + d / 2 : d / 2 + Math.max(1.4, e.yolBoy - 0.9), arkaB = P ? P.D - P.ileri - d / 2 : d / 2 + 7, yan = P ? Math.min(uzak(P.on[0], P.on[1]), w + 7) / 2 - 0.3 : w / 2 + 1.6;
    const B = (m, p, yw = yaw, o = {}) => K.koy(o.kat || "Bahce", m, p, yw, { ...g, egim: 25, ...o }), tip = rnd();

    // önü
    if (tip < 0.5) {
      K.yaz("Citler", "KusBahceKapisi01", N(kx, onB), yaw, { kural: "egik", ...g });
      for (const s of [-1, 1]) K.katiEkle(kutuKose(N(kx + s * 1.1, onB), yaw, [-0.15, -0.3, 0.15, 0.3]), "KusBahceKapisi01");
      for (const [a, b] of [[-yan, kx - 1.15], [kx + 1.15, yan]]) dizi("Citler", "KusCit01", N(a, onB), N(b, onB), 2, { bas: true, kosul: citUygun, ...g });
    } else if (tip < 0.8) { for (let a = -yan + 0.6; a < yan; a += r(1.5, 2)) if (Math.abs(a - kx) > 1.7) B("BahceCali01", N(a, onB - 0.2), rnd() * 360, { olcek: r(0.55, 0.75), kat: "Bitki", pay: 0 }); }
    else for (const s of [-1, 1]) cicekler(N(kx + s * 2.4, onB - 0.5), 0.8, 3, { k: g });
    if (rnd() < 0.72) B("KusPostaKutusu01", N(kx + 1.6, onB - 0.5)) || B("KusPostaKutusu01", N(kx - 1.6, onB - 0.5));
    for (const q of [-1, 1]) for (let j = 0; j < 2; j++) if (rnd() < 0.55) B(sec(CICEK), N(kx + q * (1.5 + j * 1.1), k[3] + 0.35), rnd() * 360, { olcek: r(0.7, 1), kat: "Bitki" });
    if (rnd() < 0.3) B("KusBank01", N((kx >= 0 ? -1 : 1) * w * 0.34 + kx, k[3] + 0.55));

    // arkası
    const y1 = rnd() < 0.5 ? 1 : -1, ortaB = -(d / 2 + arkaB) / 2, A = N(y1 * w * 0.28, ortaB), C = N(-y1 * w * 0.36, ortaB - 0.8), z = rnd();
    if (z < 0.24) B("TunekDiregi01", A, rnd() * 360);
    else if (z < 0.5) { for (let j = 0; j < 3; j++) B(sec(["LahanaSirasi01", "KabakSirasi01", "DomatesSirasi01"]), yerel(A, yaw, (j - 1) * 1.5, 0), yaw + 90, { pay: 0, olcek: 0.85 }); B("SulamaKabi02", yerel(A, yaw, 2.5, 0.6), rnd() * 360); }
    else if (z < 0.66) { B("KusBanyosu0" + sec([1, 2]), A, 0); B("KusBank01", yerel(A, yaw, 0, -1.7)); }
    else if (z < 0.78) { B("AriKovani01", A, yaw + 180); B("AriKovani02", yerel(A, yaw, 1.4, 0.1), yaw + 180); }
    else if (z < 0.9) B("DevrikKutuk01", A, rnd() * 360, { olcek: 0.7 });
    else { B("SallananSandalye01", A, yaw + r(-30, 30)); B("Semsiye01", yerel(A, yaw, 1.9, 0), 0, { olcek: 0.8 }); }
    if (rnd() < 0.55) K.koy("Agaclar", sec(["KucukAgac01", "Kiraz01", "Elma01", "Yaprak04", "Nar01"]), C, rnd() * 360, { ...g, olcek: r(0.75, 0.95) });
    if (P && i % 3 === 0) K.koy("Sokak", "KusLamba01", ara(P.on[0], P.ar[0], -0.04), yaw + 90, { ...g, yol: 0.3 });
  }

  function balikciOnu(e, i) {
    const N = (a, b) => yerel(e.m, e.yaw, a, b), k = katalog[e.model].taban, g = { grup: K.bolge(e.m) }, B = (m, p, yw = e.yaw) => K.koy("Bahce", m, p, yw, g), s = kapiYerel(e)[0] > 0 ? -1 : 1;
    ["AgYigini01", "IstakozKapani02", "HalatRulosu02", "BalikKasasi01"].slice(i % 3, (i % 3) + 2).forEach((m, j) => B(m, N(s * (1.8 + j * 1.5), k[3] + 0.8), e.yaw + r(-20, 20)));
    if (i % 4 === 1) { B("Kayik01", N(s * 2, k[1] - 1.8), e.yaw + r(-8, 8)); B("Kova01", N(s * 3.6, k[1] - 1.4), 0); }
    if (i % 4 === 3) B("CamasirIpi01", N(0, k[1] - 3));
    if (i % 4 === 2) B("Capa01", N(-s * 2.6, k[3] + 0.9));
    if (i % 4 === 0) K.koy("Agaclar", "Limon01", N(-s * 2.2, k[1] - 2.6), rnd() * 360, { ...g, olcek: 0.9 });
    adresEsyasi(e);
  }

  // Dükkân önü masaları: kafeler sokak köşelerinde (2–3 masa), öbür dükkânların dörtte birinde tek masa, çoğunda hiç;
  // masa ön duvarın dibinde durur, yaya sokağının ortası boş kalır (Safa, notlar 90–92; Oturum 38)
  function kafeMasalari(e, i, N, g, s, u, kx, on) {
    const kapi = N(kx, on), kose = yollar.some(y => y.ad !== e.yol && y.sinif !== "patika" && cizgiUzaklik(kapi, y.pts) < 15) || alanlar.some(a => a.tur === "meydan" && Math.min(...a.pts.map((p, j) => parcaUzaklik(kapi, p, a.pts[(j + 1) % a.pts.length]))) < 15);
    const z = Math.abs(Math.sin(e.m[0] * 12.9898 + e.m[1] * 78.233) * 43758.5453) % 1, n = kose ? 2 + (z > 0.5 ? 1 : 0) : z < 0.26 ? 1 : 0;
    const yer = [[-s * (u - 0.75), 1.5], [-s * (u - 1.1), 4], [s * (u - 0.9), 3.6]].slice(0, n);
    yer.forEach(([a, b], j) => { if (Math.abs(a - kx) > 1.5 || b > 2.5) K.koy("Sokak", "KafeMasasi01", N(a, on + b), e.yaw + [0, 20, -15][j], { ...g, yol: -3.4, pay: 0.05 }); });
  }

  // Sıra evlerin önü: dar sokakta yalnız duvar dibi (saksı, bank, kasa), duvarda fener; Market Street'te dükkân malı ve kafe masası
  function siraEvOnu(e, i) {
    const N = (a, b) => yerel(e.m, e.yaw, a, b), g = { grup: K.bolge(e.m) }, [kx, kz] = kapiYerel(e);
    const s = kx > 0.5 ? -1 : kx < -0.5 ? 1 : i % 2 ? 1 : -1, u = e.w / 2 - 0.7, onu = Math.max(0, katalog[e.model].taban[3] - kz), D = (m, a, o = {}) => K.koy("Sokak", m, N(a, kz + onu + (o.b ?? 0.4)), e.yaw, { ...g, yol: e.set === "S" ? -1.5 : -0.6, pay: 0.04, ...o });
    if (e.set === "E") {
      if (rnd() < 0.62) { D(sec(["DomatesSaksisi01", "DomatesSaksisi02", "CicekKasasi01", "CicekKasasi01", "KaktusSaksisi01", "ZeytinKupu01"]), s * (u - 0.1)); if (rnd() < 0.5) D(sec(["DomatesSaksisi02", "CicekKasasi01", "KaktusSaksisi02"]), s * (u - 1.1)); }
      else if (rnd() < 0.5) D("TasBank01", s * (u - 0.5));
      if (i % 3 === 0) K.yaz("Sokak", "DuvarFeneri01", N(kx + (s > 0 ? 1.05 : -1.05), kz), e.yaw, { ...g, kural: "duvar", y: K.h.y(...e.m) + 2.5 });
    } else if (e.set === "S") {
      [["MeyveKasasi01", "MeyveKasasi02", "KarpuzYigini01"], ["CicekKasasi01", "CicekKasasi01", "SulamaKabi01"], ["EkmekSepeti01", "PeynirYigini02", "SebzeSepeti01"], ["ZeytinKupu01", "ZeytinKupu02", "UnCuvali01"], ["BalikKasasi01", "BalikKasasi02", "BalikKovasi01"]][i % 5].forEach((m, j) => D(m, s * (u - 0.2 - j * 0.95), { b: 1.0 }));
      kafeMasalari(e, i, N, g, s, u, kx, kz + onu);
    } else {
      if (rnd() < 0.5) D(sec(["CicekKasasi01", "DomatesSaksisi02", "CicekKasasi01", "ZeytinKupu02"]), s * (u - 0.4), { olcek: 0.85 });
      if (i % 6 === 2) D("KusBank01", -s * (u - 1.1), { b: 0.5, olcek: 0.9 });
    }
    adresEsyasi(e);
  }

  // Sıra evler arasındaki geçitler: küçük ağaçlı avlu
  function avluGecitleri() {
    for (const y of yollar) {
      const o = olcer.get(y), S = evler.filter(e => e.yol === y.ad && ["E", "KS", "S"].includes(e.set)).map(e => {
        let en = 1e9, s = 0; for (let q = 0; q < o.toplam; q += 2) { const u = uzak(o.at(q).p, e.m); if (u < en) { en = u; s = q; } }
        const { p, t } = o.at(s); return { e, s, yan: Math.sign(t[0] * (e.m[1] - p[1]) - t[1] * (e.m[0] - p[0])) };
      }).sort((a, b) => a.yan - b.yan || a.s - b.s);
      for (let i = 1; i < S.length; i++) {
        if (S[i].yan !== S[i - 1].yan) continue;
        const a = S[i - 1].e, b = S[i].e, bos = uzak(a.m, b.m) - (a.w + b.w) / 2; if (bos < 3.5 || bos > 32) continue;
        const yaw = a.yaw, m = ara(a.m, b.m, 0.5 + (a.w - b.w) / 4 / uzak(a.m, b.m)), g = { grup: K.bolge(m) }, A = (mo, p, yw = yaw, q = {}) => K.koy(q.kat || "Sokak", mo, p, yw, { ...g, pay: 0.1, ...q });
        if (a.set === "KS") {
          A(sec(["KucukAgac01", "Kiraz01", "Yaprak04", "Elma01", "Yaprak02"]), yerel(m, yaw, r(-1, 1), -1.2), rnd() * 360, { kat: "Agaclar", olcek: r(0.85, 1) });
          A("KusBank01", yerel(m, yaw, 0, 1.5));
          if (bos > 9) { A("KusLamba01", yerel(m, yaw, -bos / 2 + 1.2, 3.2), yaw, { yol: 0.1 }); A(sec(["KusBanyosu01", "KusBanyosu02", "TunekDiregi01"]), yerel(m, yaw, bos * 0.26, 0.4), 0); cicekler(yerel(m, yaw, -bos * 0.25, 1.6), 1.2, 4, { k: g }); }
          if (bos > 12) kusCiti(yerel(m, yaw, -bos / 2 + 0.4, -4.2), yerel(m, yaw, bos / 2 - 0.4, -4.2), { kosul: citUygun, ...g });
        } else {
          A(sec(["Limon01", "Portakal01", "Incir01", "Selvi03"]), yerel(m, yaw, 0, -1.5), rnd() * 360, { kat: "Agaclar", olcek: r(0.75, 0.9) });
          A(sec(["TasBank01", "DuvarCesmesi02", "TasBank01"]), yerel(m, yaw, 0, 1.6)); A(sec(["DomatesSaksisi01", "ZeytinKupu01", "CicekKasasi01"]), yerel(m, yaw, bos * 0.3, 2.4));
          if (bos > 6.5) A("Begonvil01", yerel(m, yaw, -bos / 2 + 2, -3.2), yaw, { kat: "Bitki", olcek: 0.8 });
        }
      }
    }
  }

  // ==================== 4 · Sokaklar ====================

  function sokakEsyasi() {
    const lamba = F ? "KusLamba01" : "SokakLambasi01", bank = F ? "KusBank01" : "Bank01";
    for (const y of yollar) {
      const parsel = y.cephe?.duzen === "parsel"; if (parsel) continue; // parselli sokakta lamba ve ağaç parsel kenarında
      if (y.sinif === "cadde" || (F && y.sinif === "sokak") || (V && y.sinif === "sokak")) {
        const adim = y.sinif === "cadde" ? 24 : 26, uz = y.gen / 2 + (y.kaldirim ? 0.75 : V ? 1.3 : 0.7);
        yolBoy(y, adim, (p, t, i) => {
          const s = i % 2 ? 1 : -1, n = [-t[1] * s, t[0] * s], yola = yawu([-n[0], -n[1]]), yer = (u, k) => [p[0] + n[0] * u + t[0] * k, p[1] + n[1] * u + t[1] * k];
          for (let k = 0; k < 4; k++) if (K.koy("Sokak", lamba, yer(uz, k * 1.6), yola + (F ? 90 : 0), { yol: 0.2, pay: 0.3 })) break;
          if (i % 3 === 1 && y.sinif === "cadde" && K.koy("Sokak", bank, yer(uz + 0.6, adim * 0.4), yola, { pay: 0.5, yol: 0.5 })) K.koy("Sokak", "CopKutusu01", yer(uz + 0.6, adim * 0.4 + 1.6), 0, { yol: 0.5 });
        }, 10);
      } else if (y.sinif === "patika") yolBoy(y, 62, (p, t, i) => {
        const s = i % 2 ? 1 : -1, n = [-t[1] * s, t[0] * s], kutuk = i % 3 === 2, c = [p[0] + n[0] * (y.gen / 2 + 1.1), p[1] + n[1] * (y.gen / 2 + 1.1)];
        if (K.koy("Sokak", kutuk ? "DevrikKutuk01" : bank, c, yawu([-n[0], -n[1]]), { pay: 0.4, yol: 0.3, olcek: kutuk ? 0.8 : 1 })) cicekler([c[0] + t[0] * 2.4, c[1] + t[1] * 2.4], 1, 3);
      }, 30, 12);
    }
    // seyir terası: yolun denize bakan sonu; taş daire, dışa bakan iki bank, bir lamba (Oturum 38)
    for (const t of G.teraslar) {
      const kiyi = t.bak ? W(t.bak) : G.kiyi.reduce((en, p) => (uzak(p, t.m) < uzak(en, t.m) ? p : en)), L = uzak(kiyi, t.m), n = [(kiyi[0] - t.m[0]) / L, (kiyi[1] - t.m[1]) / L], yw = yawu(n), g = { yol: -99, bosaGirer: true };
      for (const s of [-1, 1]) K.koy("Esya", bank, yerel(t.m, yw, s * t.r * 0.36, t.r * 0.42), yw, g);
      K.koy("Esya", lamba, yerel(t.m, yw, t.r * 0.78, t.r * 0.2), yw + (F ? 90 : 0), g);
      K.koy("Esya", "CopKutusu01", yerel(t.m, yw, -t.r * 0.8, 0), yw, g);
    }
    // taş basamak: patikanın dikleştiği yerde, inişe bakar
    for (const y of yollar.filter(y => /Steps|Hill Path|Ridge Trail|Cape Path|Headland Walk/.test(y.ad))) {
      const o = olcer.get(y); let son = -9;
      for (let s = 5; s < o.toplam - 5; s += 0.5) {
        const { p, t } = o.at(s), q = u => K.h.y(p[0] + t[0] * u, p[1] + t[1] * u), fark = q(1.6) - q(-1.6); if (Math.abs(fark) < 0.62 || s - son < 10) continue;
        const asagi = fark > 0 ? [-t[0], -t[1]] : t, on = [p[0] + asagi[0] * 1.2, p[1] + asagi[1] * 1.2];
        K.yaz("Yapilar", "Basamak01", on, yawu(asagi), { olcek: 0.9, ek: { ad: y.ad } }); K.katiEkle(kutuKose(on, yawu(asagi), katalog.Basamak01.taban, 0.9), "Basamak01"); son = s;
      }
    }
    // istinat duvarı: yolun yamaç tarafında toprağı tutar (4 m'lik parçalar, yüzü yola bakar)
    for (const y of yollar.filter(y => y.sinif !== "patika" && y.cephe?.duzen !== "parsel" && !y.cephe)) {
      const o = olcer.get(y);
      for (const yan of [1, -1]) for (let s = 6; s < o.toplam - 8; s += 4) {
        const A = o.at(s), B = o.at(s + 4), kenar = (q, u) => [q.p[0] - q.t[1] * yan * u, q.p[1] + q.t[0] * yan * u], u = y.gen / 2 + 1.9, a = kenar(A, u), b = kenar(B, u);
        const fark = (K.h.y(...kenar(A, u + 4)) + K.h.y(...kenar(B, u + 4))) / 2 - (K.h.y(...A.p) + K.h.y(...B.p)) / 2; if (fark < 1.15 || fark > 4) continue;
        const [p, q] = yan > 0 ? [b, a] : [a, b]; // +X boyunca uzar, ön yüz +Y yola baksın
        if (G.yolaUzaklik(ara(a, b, 0.5)) < 1.2 || !K.bosMu([a, b, [b[0] + 0.05, b[1]]], false) || !citUygun(ara(a, b, 0.5), a, b)) continue;
        dizi("Citler", fark > 2.4 ? "IstinatDuvari02" : "IstinatDuvari01", p, q, 4, { bas: true });
      }
    }
    // yön direği: bir yolun ötekine bağlandığı köşede
    const direk = [];
    for (const y of yollar) for (const [uc, ic] of [[y.pts[0], y.pts[Math.min(4, y.pts.length - 1)]], [y.pts[y.pts.length - 1], y.pts[Math.max(0, y.pts.length - 5)]]]) {
      const o = yollar.find(q => q !== y && cizgiUzaklik(uc, q.pts) < q.gen / 2 + 1.5); if (!o || direk.some(q => uzak(q, uc) < 34)) continue;
      const L = uzak(uc, ic) || 1, t = [(ic[0] - uc[0]) / L, (ic[1] - uc[1]) / L], b = o.gen / 2 + 1.5;
      for (const s of [1, -1]) { const c = s * (y.gen / 2 + 1.3); if (K.koy("Sokak", "YonDirek01", [uc[0] + t[0] * b - t[1] * c, uc[1] + t[1] * b + t[0] * c], yawu([-t[0], -t[1]]), { yol: 0.2, pay: 0.3 })) { direk.push(uc); break; } }
    }
  }

  // ==================== 5 · Alanlar ====================

  function alanDoldur(a) {
    const ad = a.ad, tas = (m, p, o = {}) => K.koy("Kaya", m, p, rnd() * 360, { kural: "yatik", yol: 0.8, ...o }), ot = (m, p, o = {}) => K.koy("Bitki", m, p, rnd() * 360, { hayalet: true, yol: 0.6, ...o });
    if (a.cit) tarlaCiti(a);
    if (/Goat Pen/.test(ad)) return; // içi OzelYerler'de
    if (/Sunflower/.test(ad)) return izgara(a, 1.7, 3, 2.5, (p, yaw, j, i) => { if (i % 14 !== 5) K.koy("Tarla", "Aycicegi01", [p[0] + r(-0.2, 0.2), p[1] + r(-0.2, 0.2)], rnd() * 360, { pay: -0.3, yol: 0.8, olcek: r(0.85, 1.1), egim: 25 }); });

    if (a.tur === "tarla") {
      const m = orta(a.pts);
      if (/Vineyard/.test(ad)) return izgara(a, 4, 3.4, 2.5, (p, yaw, j, i) => { if ((i + 90) % 9 !== 4) K.koy("Tarla", j % 2 ? "AsmaSirasi01" : "AsmaSirasi02", yerel(p, yaw, -2, 0), yaw, { kural: "egik", pay: -0.2, egim: 26, yol: 0.6 }); });
      if (/Lavender/.test(ad)) return izgara(a, 4.2, 2.6, 2, (p, yaw, j, i) => { if ((i + 80) % 8 !== 3) K.koy("Tarla", "Lavanta01", p, yaw, { pay: -0.3, yol: 0.6 }); });
      // buğday: sıralar bitişik; her dokuz sırada bir ve ortada yürüme payı
      izgara(a, 2.25, 3, 2, (p, yaw, j, i) => { if ((j + 90) % 9 !== 4 && i !== 0 && uzak(p, m) > 4) K.koy("Tarla", (i * 7 + j * 3) % 5 === 0 ? "Bugday02" : "Bugday01", p, yaw + (rnd() < 0.5 ? 180 : 0), { pay: -0.4, yol: 0.6, egim: 26, kiyi: 15 }); });
      K.yakin("Tarla", "Korkuluk01", m, r(0, 360), { pay: 0, not: ad });
      for (let i = 0; i < a.pts.length; i += 2) { const q = ara(a.pts[i], m, 0.05); if (K.koy("Tarla", "SamanBalyasi01", q, rnd() * 360, { pay: -0.2 })) K.koy("Tarla", "SamanBalyasi02", [q[0] + 1.7, q[1] + 0.4], rnd() * 360, { pay: -0.2 }); }
      K.koy("Tarla", "ElArabasi01", ara(a.pts[1], m, 0.05), rnd() * 360, { pay: -0.1 });
      return;
    }

    if (a.tur === "bahce") { // hobi bahçeleri: 9 × 8 m'lik parseller, arası 2 m patika
      const ekin = ["LahanaSirasi01", "DomatesSirasi01", "KabakSirasi01"];
      izgara(a, 11, 10, 4.5, (p, yaw, j, i) => {
        const tip = Math.abs(i * 3 + j * 5) % 7, B = (m, x, z, yw = yaw, o = {}) => K.koy("Bahce", m, yerel(p, yaw, x, z), yw, { pay: 0.05, ...o });
        for (let s = 0; s < 4; s++) for (const u of [-1.5, 1.5]) K.koy("Tarla", ekin[Math.abs(s + i + j) % 3], yerel(p, yaw, u, -3 + s * 1.8), yaw, { pay: -0.1, egim: 25 });
        if (tip === 1 || tip === 4) { B("BahceKulubesi01", -2.2, 3.9, yaw + 180, { olcek: 0.6 }); B("ElArabasi01", 1.2, 3.8, yaw + r(-30, 30)); }
        else if (tip === 2) B("Korkuluk01", 0, 3.8);
        else if (tip === 5) { B("AriKovani01", -1.2, 3.8); B("AriKovani02", 0.4, 3.8); }
        else { B("SulamaKabi02", 2.4, 3.7, rnd() * 360); B(sec(["KabakYigini02", "SebzeSepeti02", "KarpuzYigini02", "KabakYigini01"]), -1.6, 3.8); }
      });
      return;
    }

    if (a.tur === "cicek") return serp(a, 15, (p, i) => {
      cicekler(p, r(2, 3.6), 6 + Math.floor(rnd() * 5), { k: { yol: 0.7 } });
      if (i % 3 === 0) ot(sec(["CimenObek01", "CimenObek02"]), [p[0] + 4, p[1] + 2]);
      if (i % 11 === 5) tas(sec(["KucukKaya04", "KucukKaya03", "TasObegi01"]), [p[0] - 4, p[1] + 3]);
    }, p => !baskaAlanda(a, p));

    if (a.tur === "cayir") return serp(a, a.alta ? 26 : 17, (p, i) => {
      for (let j = 0; j < 3; j++) ot(sec(["CimenObek01", "CimenObek02"]), [p[0] + r(-2.5, 2.5), p[1] + r(-2.5, 2.5)], { olcek: r(0.9, 1.3) });
      if (i % 3 === 1) cicekler([p[0] + 3, p[1] - 2], 1.6, 4, { k: { yol: 0.6 } });
      if (i % 7 === 3) tas(sec(["KucukKaya01", "KucukKaya02", "TasObegi01", "KucukKaya05"]), [p[0] - 3, p[1]]);
    }, p => !baskaAlanda(a, p));

    if (a.tur === "orman") return serp(a, 11, (p, i) => {
      const m = ["Cali01", "CimenObek02", "KucukKaya03", "Cali02", "DevrikKutuk01", "CimenObek01"][i % 6];
      K.koy(i % 6 === 2 ? "Kaya" : "Bitki", m, p, rnd() * 360, { olcek: r(0.85, 1.2), yol: 0.8, kural: i % 6 === 2 ? "yatik" : "zemin", egim: 30 });
    });

    if (a.tur === "koru") {
      if (adAd === "Twisty Canyon" || adAd === "Sunny Lagoon") return; // OzelYerler
      return serp(a, a.kume ? 46 : 19, (p, i) => {
        const kaya = i % 5 === 3; K.koy(kaya ? "Kaya" : "Bitki", ["Cali01", "CimenObek01", "Cali02", "KucukKaya01", "CimenObek02"][i % 5], p, rnd() * 360, { olcek: r(0.9, 1.2), yol: 1, kural: kaya ? "yatik" : "zemin", egim: 30 });
        if (i % 4 === 0) cicekler([p[0] + 3, p[1] + 1], 1.5, 4, { k: { yol: 0.8 } });
      }, p => !baskaAlanda(a, p) && !parselAlan.some(q => icindeMi(p, q.pts)));
    }

    if (a.tur === "sazlik") return serp(a, 6.5, (p, i) => {
      for (let j = rnd() < 0.45 ? 3 : 1; j > 0; j--) ot("Kamis01", [p[0] + r(-1.6, 1.6), p[1] + r(-1.6, 1.6)], { yol: 0.9, enAzY: -0.35, olcek: r(0.8, 1.2) });
      if (i % 13 === 6) tas(sec(["KiyiTasi01", "KiyiTasi03"]), [p[0] + 2.4, p[1]], { yol: 1 });
    }, p => Math.sin(p[0] / 19) + Math.cos(p[1] / 15) > -0.7 && !alanlar.some(b => b.tur === "gol" && b.icinde(p)));

    if (a.tur === "gol") {
      const su = K.h.goller[0] ?? 0.5, m = orta(a.pts);
      serp(a, 9, (p, i) => { for (let j = 0; j < 2 + (i % 2); j++) K.yaz("Bitki", "Nilufer01", [p[0] + r(-1.6, 1.6), p[1] + r(-1.6, 1.6)], rnd() * 360, { kural: "su", y: su + 0.02, olcek: r(0.8, 1.2) }); }, p => Math.sin(p[0] / 13) > -0.3 && noktalar.every(n => uzak(n.m, p) > 12));
      for (let i = 0; i < a.pts.length; i += 2) { const q = ara(a.pts[i], m, -0.04); if (i % 6 !== 4) for (let j = 0; j < 2; j++) ot("Kamis01", [q[0] + r(-1.2, 1.2), q[1] + r(-1.2, 1.2)], { enAzY: -0.2 }); else tas(sec(["KiyiTasi01", "KiyiTasi03", "TasObegi01"]), q); }
      return;
    }

    if (a.tur === "meyve") return izgara(a, 16, 18, 4, (p, yaw, j, i) => {
      const q = yerel(p, yaw, 3.6, 3.6), t = Math.abs(i + j) % 4;
      if (t === 0) { K.koy("Tarla", "MeyveKasasi01", q, yaw); K.koy("Tarla", "MeyveKasasi02", yerel(q, yaw, 1.1, 0.1), yaw + 12); } else if (t === 1) K.koy("Tarla", "ElArabasi01", q, rnd() * 360);
      else if (t === 2) { K.koy("Tarla", "AriKovani01", q, yaw); K.koy("Tarla", "AriKovani02", yerel(q, yaw, 1.3, 0), yaw); } else cicekler(q, 1.5, 4);
    });

    if (a.tur === "zeytinlik") { // ağaç sıralarına koşut kuru taş teras duvarları, aralarda geçit
      const yon = yonu(90 - (a.aci || 0)), v = [-yon[1], yon[0]], c = [(a.kutu[0] + a.kutu[2]) / 2, (a.kutu[1] + a.kutu[3]) / 2], bo = a.ara || 9;
      for (let j = -24; j <= 24; j += 4) for (let i = -260; i < 260; i += 4) {
        if (Math.floor((i + j * 13 + 900) / 28) % 3 === 0) continue;
        const A = [c[0] + yon[0] * i + v[0] * (j + 0.5) * bo, c[1] + yon[1] * i + v[1] * (j + 0.5) * bo], B = [A[0] + yon[0] * 4, A[1] + yon[1] * 4];
        if (a.icinde(A) && a.icinde(B)) dizi("Citler", "TasDuvar01", A, B, 4, { kosul: (o, p, q) => citUygun(o, p, q) && G.yolaUzaklik(o) > 2.5 });
      }
      return serp(a, 34, (p, i) => i % 2 ? tas("KucukKaya03", p, { egim: 28 }) : K.koy("Bitki", "Agav01", p, rnd() * 360, { yol: 1, egim: 28 }));
    }

    if (a.tur === "kumsal" && F) return serp(a, 20, (p, i) => { const m = ["KiyiTasi01", "DenizKabugu02", "DevrikKutuk01", "KiyiTasi03", "DenizKabugu02", "CimenObek02"][i % 6]; tas(m, p, { enAzY: 0.5, olcek: m === "DevrikKutuk01" ? 0.8 : 1 }); });

    if (a.tur === "park") serp(a, 24, (p, i) => { // bank, yuvarlak çiçek tarhı, lamba, kuş banyosu
      const yaw = rnd() * 360;
      if (i % 4 === 0) { if (K.koy("Sokak", F ? "KusBank01" : "Bank01", p, yaw, { pay: 0.5 })) cicekler(yerel(p, yaw, 0, -1.4), 0.9, 4); }
      else if (i % 4 === 1) { if (K.koy("Bitki", "BahceCali01", p, 0, { olcek: 1.1, pay: 1.5 })) for (let j = 0; j < 9; j++) ot(CICEK[(i + j) % 2 ? i % 4 : (i + 1) % 4], [p[0] + Math.cos(j * 0.698) * 1.9, p[1] + Math.sin(j * 0.698) * 1.9]); }
      else if (i % 4 === 2) K.koy("Sokak", F ? "KusLamba01" : "SokakLambasi01", p, yaw, { pay: 0.5 });
      else K.koy("Bahce", sec(["KusBanyosu01", "KusBanyosu02", "Cali01"]), p, yaw, { pay: 0.5 });
    });
  }

  // Kasaba adalarının içi: evlerin arkasında kalan boşluk ortak avludur
  function avluIcleri() {
    const bol = V ? "Old Town" : F ? "Old Featherby" : null; if (!bol) return;
    const E = evler.filter(e => e.set === (V ? "E" : "KS")), kutu = G.arac.sinirKutusu(E.map(e => e.m));
    serp({ kutu, icinde: p => K.bolge(p) === bol && G.yolaUzaklik(p) > 9 && E.some(e => uzak(e.m, p) < 26) && !alanlar.some(a => a.tur !== "koru" && a.icinde(p)) }, 13, (p, i) => {
      const yaw = rnd() * 360, A = (m, q, yw = yaw, o = {}) => K.koy(o.kat || "Bahce", m, q, yw, { pay: 0.3, ...o }), agac = L => K.koy("Agaclar", sec(L), p, rnd() * 360, { olcek: r(0.85, 1.05), pay: 0.6 });
      const L = V ? [
        () => { agac(["Incir01", "Limon01", "Portakal01"]); A("TasBank01", yerel(p, yaw, 0, 2.2)); },
        () => A("CamasirIpi01", p),
        () => { A("Begonvil01", p, yaw, { kat: "Bitki" }); A("ZeytinKupu01", yerel(p, yaw, 2.3, 0)); },
        () => { if (A("Masa01", p)) for (const s of [-1, 1]) A("Sandalye01", yerel(p, yaw, s * 0.95, 0), yaw - s * 90, { pay: 0 }); },
        () => ["DomatesSirasi01", "LahanaSirasi01"].forEach((m, j) => A(m, yerel(p, yaw, 0, j * 1.6), yaw)),
        () => agac(["Selvi03", "Incir01", "Zeytin02"]),
        () => { A("TasFirin01", p); A("UnCuvali01", yerel(p, yaw, 1.6, 0.2)); }
      ] : [
        () => { agac(["KucukAgac01", "Yaprak02", "Kiraz01"]); A("KusBank01", yerel(p, yaw, 0, 2)); },
        () => A("TunekDiregi01", p),
        () => ["LahanaSirasi01", "KabakSirasi01", "DomatesSirasi01"].forEach((m, j) => A(m, yerel(p, yaw, 0, j * 1.6 - 1.6), yaw, { olcek: 0.85 })),
        () => { A("KusBanyosu01", p); cicekler(p, 1.8, 5); },
        () => agac(["Yaprak04", "Elma01", "Yaprak01"]),
        () => { A("AriKovani01", p); A("AriKovani02", yerel(p, yaw, 1.4, 0)); }
      ];
      L[i % L.length]();
    });
  }

  function nehirKiyisi() {
    const o = yolOlcer(nehir), k = { nehirde: true, enAzY: -0.2, yol: 1, egim: 38, kiyi: 0.5 }, tas = (m, q) => K.koy("Kaya", m, q, rnd() * 360, { ...k, kural: "yatik" });
    for (let s = 20, i = 0; s < o.toplam - 10; s += 9, i++) {
      const { p, t } = o.at(s), yan = i % 2 ? 1 : -1, uz = r(9.5, 12.5) * yan, q = [p[0] - t[1] * uz, p[1] + t[0] * uz], ileri = u => [q[0] + t[0] * u, q[1] + t[1] * u];
      if (kopruler.some(c => uzak(c.m, q) < 17)) continue;
      if (i % 5 < 2) for (let j = 0; j < 4; j++) K.koy("Bitki", "Kamis01", [q[0] + r(-1.8, 1.8), q[1] + r(-1.8, 1.8)], rnd() * 360, { ...k, hayalet: true, olcek: r(0.7, 1.05) });
      else if (i % 5 === 2) tas("TasObegi01", q);
      else if (i % 5 === 3) { tas("KiyiTasi03", q); tas("KiyiTasi02", ileri(2.6)); }
      else { K.koy("Bitki", "CimenObek02", q, 0, { ...k, hayalet: true, olcek: 1.3 }); tas("KiyiTasi01", ileri(2)); }
    }
  }

  // ==================== 6 · Yapılar ====================

  function yapiYaz(y) {
    const ek = { ad: y.ad };
    if (y.tur === "iskele") { // pivot kara ucunda, güverte 1,3 m; denizden uzak uç daha yüksek uçtur
      const uc = [1, -1].map(s => [y.m[0] + (y.u[0] * s * y.boyut[0]) / 2, y.m[1] + (y.u[1] * s * y.boyut[0]) / 2]), k = K.h.y(...uc[0]) >= K.h.y(...uc[1]) ? 0 : 1;
      K.yaz("Yapilar", y.model, uc[k], yawu([uc[1 - k][0] - uc[k][0], uc[1 - k][1] - uc[k][1]]), { kural: "deniz", ek }); return;
    }
    if (y.tur === "tekne" || y.tur === "samandira") { K.yaz("Tekneler", y.model, y.m, /^(BalikciTeknesi|Yelkenli01|Kayik)/.test(y.model) ? y.yaw - 90 : y.yaw, { kural: "deniz", ek }); return; } // bu üçünün burnu +X
    if (y.ad === "Bottle") { K.yaz("Gorev", y.model, y.m, y.yaw, { ek }); return; }
    K.yaz(y.tur === "agacSimge" ? "Agaclar" : "Yapilar", y.model, y.m, y.yaw, { olcek: y.olcek || 1, kural: /Reed House/.test(y.ad) || y.tur === "agacSimge" || y.tur === "bant" ? "zemin" : "bina", ek });
    if (y.model === "DegirmenGovde01") K.yaz("Yapilar", "DegirmenKanat01", yerel(y.m, y.yaw, 0, 4.35), y.yaw, { kural: "sabit", y: K.h.y(...y.m) + 11.9, ek: { ad: "Değirmen kanadı (döner)" } });
    if (y.model === "HammockHouse01") K.yaz("Gorev", "Hamak01", yerel(y.m, y.yaw, 1.75, 4.6), y.yaw, { ek: { ad: "M3 hamağı" } });
  }
}
