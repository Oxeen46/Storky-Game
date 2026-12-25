// Storky · Kalabalık yerleşimi (Oturum 45): Halk, Kus ve Leylek kadrosunu dünyaya dağıtır.
//   node Kaynak/Dunya/CanliKalabalik.mjs   → CanliKalabalik.json (CanliDizici.cs, CanliYerlesim.json'a ekler)
// Kişi işini bir eşyadan alır: tezgâhın arkası, bank, kafe masası, tarla sırası, iskele ucu. Elle yazılmış kişinin
// kullandığı eşya atlanır. Seçim sabit tohumludur; uymayan yer için yedekler yazılır (secenek, yerler, turlar).
import fs from 'fs';
import path from 'path';
import { fileURLToPath } from 'url';

const K = path.dirname(fileURLToPath(import.meta.url)), oku = f => JSON.parse(fs.readFileSync(path.join(K, f), 'utf8'));
const Y = oku('Yerlestirme.json').adalar, U = Object.fromEntries(oku('Yerlesim_Uretilen.json').adalar.map(a => [a.ad, a]));
const elle = oku('CanliYerlesim.json'), HALK = oku('InsanKalabalik.json');

// ---------------------------------------------------------------- Yardımcılar
let tohum = 45;
const zar = () => { tohum = (tohum * 1664525 + 1013904223) >>> 0; return tohum / 4294967296; };
const aralik = (a, b) => a + (b - a) * zar(), yuv = v => Math.round(v * 100) / 100;
const karistir = l => { l = [...l]; for (let i = l.length - 1; i > 0; i--) { const j = Math.floor(zar() * (i + 1)); [l[i], l[j]] = [l[j], l[i]]; } return l; };
const uzak = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);
const dolu = elle.bolgeler.flatMap(b => b.sabit ?? []).filter(k => k.capa).map(k => k.yakin);
const bos = e => !dolu.some(d => uzak(d, e.p) < 1.2);

// Eşyalar: ada → model → [{p, yaw, olcek, bolge}]
const esya = {};
for (const [ada, gruplar] of Object.entries(Y)) for (const [yol, satirlar] of Object.entries(gruplar)) for (const r of satirlar) {
  const h = (esya[ada] ??= {})[r[0]] ??= []; h.push({ m: r[0], p: [r[1], r[3]], yaw: r[4], olcek: r[5], bolge: yol.split('/')[0], grup: yol });
}
const bul = (ada, re, sart = () => true) => Object.entries(esya[ada] ?? {}).filter(([m]) => re.test(m)).flatMap(([, l]) => l).filter(e => bos(e) && sart(e));
// Birbirine yakın düşmeyen n eşya
function sec(l, n, ara) {
  const s = [];
  for (const e of karistir(l)) { if (s.length >= n) break; if (s.every(x => uzak(x.p, e.p) >= ara)) s.push(e); }
  for (const e of s) dolu.push(e.p);
  return s;
}
// Eşyanın ekseninden dünyaya
const dunya = (e, x, z) => { const a = e.yaw * Math.PI / 180, c = Math.cos(a), s = Math.sin(a); return [yuv(e.p[0] + (x * c + z * s) * e.olcek), yuv(e.p[1] + (-x * s + z * c) * e.olcek)]; };
const capa = (e, k) => ({ capa: e.m, yakin: [yuv(e.p[0]), yuv(e.p[1])], ...k });
// Yolun üzerinde eşit aralıklı noktalar; yan: ortadan kayma
function yolNoktalari(yol, ara, yan = 0) {
  const c = []; let kalan = ara / 2; const n = yol.noktalar;
  for (let i = 1; i < n.length; i++) {
    const a = n[i - 1], b = n[i], m = uzak(a, b); if (m < .01) continue;
    while (kalan <= m) { const t = kalan / m; c.push([yuv(a[0] + (b[0] - a[0]) * t - (b[1] - a[1]) / m * yan), yuv(a[1] + (b[1] - a[1]) * t + (b[0] - a[0]) / m * yan)]); kalan += ara; }
    kalan -= m;
  }
  return c;
}
const icinde = (p, c) => { let i = false; for (let a = 0, b = c.length - 1; a < c.length; b = a++) if ((c[a][1] > p[1]) !== (c[b][1] > p[1]) && p[0] < (c[b][0] - c[a][0]) * (p[1] - c[a][1]) / (c[b][1] - c[a][1]) + c[a][0]) i = !i; return i; };

// ---------------------------------------------------------------- Kadro
const havuz = {};
for (const h of HALK) (havuz[h.rol === 'halk' ? h.tip : h.rol] ??= []).push(h);
const kuslar = karistir(Array.from({ length: 176 }, (_, i) => 'Kus' + String(i + 1).padStart(3, '0')));
const govde = Object.fromEntries(JSON.parse(fs.readFileSync(path.join(K, '../../UnityProject/Assets/_Game/Models/Karakterler/Kuslar/KusGovdeleri.json'), 'utf8')).kuslar.map(k => [k.ad, k.govde]));
const leylek = (a, b) => Array.from({ length: b - a + 1 }, (_, i) => 'Leylek' + String(a + i).padStart(3, '0'));
const siviller = [...leylek(1, 12), ...leylek(31, 48)], isciler = [...leylek(13, 20), ...leylek(49, 58)], ucanlar = leylek(21, 30);
const al = (tip, oturur) => { const l = havuz[tip] ?? [], i = l.findIndex(h => !oturur || !h.uzun); return i < 0 ? undefined : l.splice(i, 1)[0].ad; };
const YETISKIN = ['kadin', 'erkek', 'kadin', 'erkek', 'iri', 'kadin', 'erkek', 'yasli', 'nine'];
let ys = 0;
const yetiskin = (tipler = YETISKIN, oturur) => { for (let i = 0; i < 30; i++) { const a = al(tipler[ys++ % tipler.length], oturur); if (a) return a; } return al('kadin', oturur) ?? al('erkek', oturur); };
const oturan = tipler => yetiskin(tipler, true);
const kusAl = g => { const i = kuslar.findIndex(k => !g || g.includes(govde[k])); return i < 0 ? undefined : kuslar.splice(i, 1)[0]; };

const bolgeler = [], gokyuzu = [];
const bolge = ad => { const b = { ad, sabit: [], sohbet: [], yuruyen: [] }; bolgeler.push(b); return b; };
const ekle = (l, k) => { if (k.ad) l.push(k); };

// ---------------------------------------------------------------- Yürüyüş turları
// Kapıdan çıkar, bir yerde durur, başka kapıdan girer; sonra üçüncü kapıdan çıkıp başa döner
function kapiliTur(kapilar, duraklar, boy = 75) {
  const b = kapilar[Math.floor(zar() * kapilar.length)];
  const yakin = (p, l, en = 12) => l.filter(q => { const d = uzak(p, q); return d > en && d < boy; });
  const d1 = yakin(b, duraklar); if (!d1.length) return null;
  const s1 = d1[Math.floor(zar() * d1.length)], k2 = yakin(s1, kapilar).filter(k => k !== b); if (!k2.length) return null;
  const e2 = k2[Math.floor(zar() * k2.length)], k3 = yakin(b, kapilar, 8).filter(k => k !== e2); if (!k3.length) return null;
  const e3 = k3[Math.floor(zar() * k3.length)], d2 = yakin(e3, duraklar).filter(q => uzak(q, b) < boy); if (!d2.length) return null;
  const s2 = d2[Math.floor(zar() * d2.length)], sure = () => Math.round(aralik(4, 9)), K1 = k => [k[0], k[1], -Math.round(aralik(3, 8))];
  return [K1(b), [...s1, sure()], K1(e2), K1(e3), [...s2, sure()]];
}
// Parkta, sahilde, kırda: kapısız kapalı gezinti
function gezinti(noktalar, adet = 4, boy = 60) {
  const b = noktalar[Math.floor(zar() * noktalar.length)], y = karistir(noktalar.filter(q => { const d = uzak(b, q); return d > 8 && d < boy; })).slice(0, adet - 1);
  if (y.length < 1) return null;
  const t = [b, ...y], o = [t.reduce((s, p) => s + p[0], 0) / t.length, t.reduce((s, p) => s + p[1], 0) / t.length];
  if (t.length > 2) t.sort((p, q) => Math.atan2(p[1] - o[1], p[0] - o[0]) - Math.atan2(q[1] - o[1], q[0] - o[0]));
  return t.map((p, i) => i % 2 ? [...p, Math.round(aralik(3, 8))] : p);
}
const cok = (f, n = 5) => { const t = []; for (let i = 0; i < 1500 && t.length < n; i++) { const x = f(); if (x) t.push(x); } return t; };
const hizi = ad => {
  const h = HALK.find(x => x.ad === ad);
  return yuv(h ? (h.rol === 'cocuk' ? aralik(1.15, 1.35) : h.tip === 'yasli' || h.tip === 'nine' ? aralik(1.05, 1.2) : aralik(1.4, 1.75)) : ad.startsWith('Leylek') ? aralik(1.6, 1.95) : govde[ad] === 'Kucuk' ? aralik(.78, .95) : aralik(.85, 1.02));
};
function yurut(b, ad, uret, ek = {}) { if (!ad) return; const turlar = cok(uret); if (turlar.length) b.yuruyen.push({ ad, hiz: hizi(ad), turlar, ...ek }); }

// Oturan çift ya da tek (bank)
const bankOlcu = { Bank01: { x: .36, h: .45 }, TasBank01: { x: .32, h: .54 }, KusBank01: { x: .3, h: .36 } };
function banka(b, e, a, c) {
  const o = bankOlcu[e.m], z = e.m === 'TasBank01' ? .02 : 0;
  const k = (ad, yan, es) => ekle(b.sabit, { ad, ...capa(e, { yer: [yan, z] }), oturma: o.h, durus: 'Oturma', ...(es ? { sohbet: es, konusma: ad?.startsWith('Kus') ? 'OturmaKonusma' : 'OturmaSohbet' } : { ara: ad?.startsWith('Halk') ? ['OturmaUyuklama'] : undefined }) });
  if (c) { k(a, -o.x, c); k(c, o.x, a); } else k(a, zar() < .5 ? -o.x : o.x * .9);
}
function masaya(b, e, a, c, h, x) {
  const s = a.startsWith('Halk'); if (e.m === 'KafeMasasi03') x = yuv(x + .08);      // meyhane sandalyesi masadan uzakta
  ekle(b.sabit, { ad: a, ...capa(e, { yer: [-x, e.m === 'KafeMasasi03' ? .06 : 0], don: 90 }), oturma: h, durus: 'Oturma', sohbet: c, konusma: s ? 'OturmaSohbet' : 'OturmaKonusma' });
  ekle(b.sabit, { ad: c, ...capa(e, { yer: [x, e.m === 'KafeMasasi03' ? -.03 : 0], don: -90 }), oturma: h, durus: 'Oturma', sohbet: a, konusma: s ? 'OturmaSohbet' : 'OturmaKonusma' });
}
const TEZGAH = { BalikTezgahi01: [0, -.95], MeyveTezgahi01: [-.5, -.85], CicekTezgahi01: [0, -.85], EkmekTezgahi01: [0, -.6] };

// Alanın içinden rastgele noktalar
function alanNokta(alanlar, n) {
  return alanlar.flatMap(a => { const l = [], xs = a.noktalar.map(p => p[0]), zs = a.noktalar.map(p => p[1]); for (let i = 0; i < 600 && l.length < n; i++) { const p = [yuv(aralik(Math.min(...xs), Math.max(...xs))), yuv(aralik(Math.min(...zs), Math.max(...zs)))]; if (icinde(p, a.noktalar)) l.push(p); } return l; });
}
const yonlu = l => l.map(p => [...p, Math.round(aralik(0, 360))]);

// ================================================================ VILLAMAR
{
  const A = 'Villamar', u = U[A];
  const kapi = r => u.evler.filter(e => !r || r.includes(e.bolge)).map(e => [e.kapiX, e.kapiZ]);
  const yol = (re, ara, yan) => u.yollar.filter(y => re.test(y.ad)).flatMap(y => yolNoktalari(y, ara, yan));

  // Pazar: her tezgâhın arkasında satıcı
  const pazar = bolge('Pazar');
  const tezgahlar = bul(A, /Tezgahi/);
  for (const e of tezgahlar) ekle(pazar.sabit, { ad: al('satici'), ...capa(e, { yer: TEZGAH[e.m] }), durus: 'Saticilik', konusur: true, ara: ['EtrafaBakma', 'Selam'] });
  // Tezgâh önünde alışveriş edenler
  for (const e of karistir(tezgahlar).slice(0, 15)) ekle(pazar.sabit, { ad: yetiskin(), ...capa(e, { yer: [yuv(aralik(-.5, .5)), 1.75], don: 180 }), durus: 'Bekleme', ara: ['Anlatma', 'EtrafaBakma', 'Konusma'], secenek: [{ yer: [0, 2.2] }, { yer: [.9, 1.9] }] });

  // Kafeler
  const kafe = bolge('Kafeler');
  for (const e of sec(bul(A, /^KafeMasasi0[13]$/), 17, 3)) masaya(kafe, e, oturan(), oturan(), e.m === 'KafeMasasi03' ? .47 : .5, .8);

  // Banklar: parkların hepsi, meydan, sokak
  const bank = bolge('Banklar'), park = /Park$/;
  for (const g of ['Seagull Park', 'Old Town Gardens', 'Harbor Green', 'Fountain Gardens', 'Riverside Park', 'Crescent Green', 'South Villas'])
    sec(bul(A, /^(Tas)?Bank01$/, e => e.grup === g + '/Park'), 5, 6).forEach((e, i) => i === 1 ? banka(bank, e, oturan(['nine', 'yasli', 'kadin', 'erkek']), al('cocuk')) : i === 0 ? banka(bank, e, oturan(), oturan()) : banka(bank, e, oturan(['yasli', 'erkek', 'nine', 'kadin'])));
  for (const e of sec(bul(A, /^(Tas)?Bank01$/, e => e.bolge === 'Fountain Square'), 6, 5)) zar() < .6 ? banka(bank, e, oturan(), oturan()) : banka(bank, e, oturan());
  for (const e of sec(bul(A, /^(Tas)?Bank01$/, e => !park.test(e.grup)), 9, 30)) zar() < .5 ? banka(bank, e, oturan(), oturan()) : banka(bank, e, oturan());

  // Tarla ve bağ: çapalayan ve toplayan
  const tarla = bolge('Tarlalar');
  const sira = [...sec(bul(A, /^TarlaBugday/), 6, 50), ...sec(bul(A, /^(Domates|Lahana)Sirasi/), 6, 6), ...sec(bul(A, /^AsmaSirasi/), 7, 30)];
  for (const e of sira) {
    const bugday = e.m.startsWith('Tarla'), ci = havuz.ciftci.findIndex(h => !bugday || h.esya), h = havuz.ciftci.splice(Math.max(0, ci), 1)[0]; if (!h) break;      // buğdayın içinde eğilen görünmez: oraya çapa
    const kenar = bugday ? 3.7 : .95, orta = e.m.startsWith('Asma') ? 2 : 0;
    ekle(tarla.sabit, { ad: h.ad, ...capa(e, { yer: [yuv(orta + aralik(-.8, .8)), kenar], don: 180 }), durus: h.esya ? 'Capalama' : 'Toplama', bakma: 2.5,
      secenek: [{ yer: [orta, -kenar], don: 0 }, ...(bugday ? [{ yer: [5.3, 0], don: -90 }, { yer: [-5.3, 0], don: 90 }] : [{ yer: [orta + 1, kenar + .3] }]), ...sec(bul(A, bugday ? /^TarlaBugday/ : /^(Asma|Domates|Lahana)Sirasi/), 2, 25).map(q => ({ ...capa(q, {}), yer: [q.m.startsWith('Asma') ? 2 : 0, kenar], don: 180 }))] });
  }

  // Balıkçılar: iskele kenarı ve rıhtım
  const liman = bolge('Liman');
  for (const e of esya[A].Iskele60x6) for (const [x, z, don] of [[2.15, 48, 90], [-2.15, 37, -90], [2.15, 27, 90], [-2.15, 54, -90]])
    ekle(liman.sabit, { ad: al('balikci'), ...capa(e, { yer: [x, z], don }), durus: 'BalikTutma', yuzey: 1.35, altlik: ['Koli01', 1], oturma: .5, bakma: 3, secenek: [{ yer: [x, z - 4] }, { yer: [x, z + 3] }, { yer: [-x, z - 9], don: -don }] });

  // Sahil: şezlong, kumdan kale, su kıyısında gezinti
  const sahil = bolge('Sahil');
  const sez = sec(bul(A, /^Sezlong01$/), 11, 2);
  for (const e of sez) ekle(sahil.sabit, { ad: al('plaj'), ...capa(e, { yer: [0, -.1] }), oturma: .44, durus: 'Yatma', bel: 36, yukselt: -.07 });
  for (const e of sec(bul(A, /^KumKalesi/), 3, 4)) ekle(sahil.sabit, { ad: al('cocuk'), ...capa(e, { yer: [0, -.95] }), durus: 'KumOynama', secenek: [{ yer: [0, .95], don: 180 }, { yer: [.95, 0], don: -90 }] });
  const kiyi = bul(A, /^(Sezlong01|Semsiye01)$/).map(e => dunya(e, 0, 2.6)).concat(yol(/Beach Promenade/, 14, 0));
  for (let i = 0; i < 5; i++) yurut(sahil, al('plaj') ?? yetiskin(), () => gezinti(kiyi, 3, 70));

  // Ayaküstü sohbet edenler
  const sohbet = bolge('Sohbetler');
  const yan = (re, y) => karistir(yol(re, 9, y)).slice(0, 14).map(p => [...p, Math.round(aralik(0, 360))]);
  for (const [re, n, y] of [[/Market Street/, 2, 3.2], [/Market Street/, 3, -3.2], [/North Avenue|East Road/, 2, 3.4], [/South Road|Harbor Road/, 2, 3.4], [/(Cobble|Laundry|Fisher) Lane|Alley/, 2, .9], [/Seagull Drive|Coral Way|Cypress/, 2, 3.2], [/Seabreeze|Sunset|Hillview/, 2, 3.2], [/River Walk|Park Path|Gardens Loop/, 2, 1.7]])
    sohbet.sohbet.push({ adlar: Array.from({ length: n }, () => yetiskin()).filter(Boolean), yerler: yan(re, y) });

  // Meydan, rıhtım, park ve sahilde duranlar
  const alan = (ad, n) => yonlu(alanNokta(u.alanlar.filter(a => ad.includes(a.ad)), n));
  for (const [ad, n] of [['Fountain Square', 3], ['Fountain Square', 2], ['Fountain Square', 3], ['Fountain Square', 2], ['Fountain Square', 2], ['Fountain Square', 3], ['Fountain Square', 3], ['Fountain Square', 2], ['Fountain Square', 3], ['Fountain Square', 2], ["Nonna's Corner", 2], ["Fisherman's Corner", 3], ['Harbor Quay', 2], ['Harbor Quay', 3], ['Harbor Quay', 2], ['Fountain Gardens', 2], ['Riverside Park', 3], ['Harbor Green', 2], ['Crescent Green', 2], ['Old Town Gardens', 3], ['Seagull Park', 2], ['South Beach', 3], ['South Beach', 2], ['Bell Tower Meadow', 2]])
    sohbet.sohbet.push({ adlar: Array.from({ length: n }, (_, i) => (n === 3 && i === 2 && al('cocuk')) || yetiskin()).filter(Boolean), yerler: alan([ad], 24) });
  for (const [re, n, y] of [[/Market Street/, 2, 3], [/North Avenue/, 2, -3.2], [/South Road/, 2, -3.2], [/Harbor Road/, 2, 3.2], [/(Cobble|Laundry|Fisher) Lane|Alley/, 2, -.9], [/Way|Drive|Court/, 2, 3.2], [/Way|Drive|Court/, 2, -3.2]])
    sohbet.sohbet.push({ adlar: Array.from({ length: n }, () => yetiskin()).filter(Boolean), yerler: yan(re, y) });

  // Çocuklar: parkta koşanlar
  const oyun = bolge('Oyun'), parkYolu = r => yol(r, 9, 0).concat(bul(A, /^Bank01$/, e => r.test(e.bolge)).map(e => dunya(e, 0, 1.6)));
  for (const r of [/Seagull Park|Seagull Path/, /Old Town Gardens/, /Riverside Park/, /Fountain Gardens/, /Crescent Green/]) {
    const n = parkYolu(r);
    for (let i = 0; i < 3; i++) yurut(oyun, al('cocuk'), () => { const g = gezinti(n, 4, 35); return g && g.map((p, j) => j ? p : [p[0], p[1], 2]); }, { kosar: true, hiz: yuv(aralik(2.3, 2.8)) });
  }

  const kosu = alanNokta(u.alanlar.filter(a => a.ad === 'Fountain Square'), 40);
  for (let i = 0; i < 4; i++) yurut(oyun, al('cocuk'), () => { const g = gezinti(kosu, 4, 35); return g && g.map((p, j) => j ? p : [p[0], p[1], 2]); }, { kosar: true, hiz: yuv(aralik(2.3, 2.8)) });

  // Yürüyenler: sokaklar, meydan, parklar, sahil yolu, kır
  const yuru = bolge('Yuruyenler');
  const ana = yol(/Market Street|North Avenue|East Road|South Road|Harbor Road/, 16, 2.4), ara = yol(/Lane|Alley/, 10, 0), mah = yol(/Way|Drive|Court|Crescent$/, 16, 2.6);
  const meydan = u.alanlar.find(a => a.ad === 'Fountain Square').noktalar, mey = [];
  for (let i = 0; i < 400 && mey.length < 40; i++) { const p = [yuv(aralik(2575, 2714)), yuv(aralik(-36, 46))]; if (icinde(p, meydan)) mey.push(p); }
  for (const [bol, durak, n] of [[['Old Town'], ana.concat(ara), 26], [['Villamar Harbor', 'Old Town'], ana.concat(ara), 10], [['North Villas'], mah.concat(ana), 8], [['South Villas'], mah.concat(ana), 9], [['East Villas', 'Central Villas'], mah.concat(ana), 8]])
    for (let i = 0; i < n; i++) yurut(yuru, i % 7 === 5 ? al('cocuk') ?? yetiskin() : yetiskin(), () => kapiliTur(kapi(bol), durak));
  for (const r of [/Seagull Park|Seagull Path/, /Old Town Gardens/, /Riverside Park|River Walk/, /Fountain Gardens/, /Crescent Green/, /Harbor Green/, /Park Loop|Park Path/]) { const n = parkYolu(r); for (let i = 0; i < 3; i++) yurut(yuru, yetiskin(), () => gezinti(n, 4, 60)); }
  // Meydan: yarısı çevredeki kapılardan gelip geçer, yarısı meydanda gezinir
  const orta = [2643, 4], cevre = kapi().filter(k => uzak(k, orta) < 150);
  for (let i = 0; i < 34; i++) yurut(yuru, i % 7 === 5 ? al('cocuk') ?? yetiskin() : yetiskin(), () => i % 2 ? gezinti(mey, 5, 70) : kapiliTur(cevre, mey, 150));
  const rihtim = [...yol(/Harbor Quay|Fisher Walk|Harbor Road/, 13, 0), ...yol(/Harbor Quay/, 13, 1.5)];
  for (let i = 0; i < 6; i++) yurut(yuru, yetiskin(['erkek', 'iri', 'kadin']), () => gezinti(rihtim, 4, 70));
  for (const r of [/Harbor Quay|Fisher Walk|Harbor Road/, /Grove Track|Field Track/, /Ridge Trail|Cliff/, /Hill Path|Bell Tower/]) yurut(yuru, yetiskin(['erkek', 'kadin', 'iri']), () => gezinti(yol(r, 14, 0), 3, 80));
}

// ================================================================ FEATHERBY ISLE
{
  const A = 'Featherby Isle', u = U[A];
  const kapi = r => u.evler.filter(e => !r || r.includes(e.bolge)).map(e => [e.kapiX, e.kapiZ]);
  const yol = (re, ara, yan) => u.yollar.filter(y => re.test(y.ad)).flatMap(y => yolNoktalari(y, ara, yan));
  const hepsi = yol(/./, 14, 1.4);

  const pazar = bolge('Kus pazari');
  for (const e of bul(A, /Tezgahi/)) { const ad = kusAl(['Kucuk', 'Orta']); ekle(pazar.sabit, { ad, ...capa(e, { yer: [e.p[0] < -2800 ? -1.78 : e.m === 'MeyveTezgahi01' ? 1.72 : 1.7, .2] }), altlik: ['Koli01', 1.5, 0, true], durus: 'Saticilik', konusur: true, secenek: [{ yer: [-1.7, .2] }, { yer: [0, -1], altlik: ['Koli01', 1.5, 0, true] }] }); }
  const kafe = bolge('Kus kafeleri');
  for (const e of sec(bul(A, /^KafeMasasi0[13]$/), 8, 3)) masaya(kafe, e, kusAl(['Kucuk', 'Orta']), kusAl(['Kucuk', 'Orta']), .47, .78);
  const bank = bolge('Kus banklari');
  sec(bul(A, /^KusBank01$/), 18, 14).forEach((e, i) => banka(bank, e, kusAl(), i % 2 ? kusAl() : null));

  // Bahçe: sıra başında toprağı eşeleyen
  const bahce = bolge('Kus bahceleri');
  for (const e of sec(bul(A, /^(Domates|Kabak|Lahana)Sirasi/), 10, 40)) ekle(bahce.sabit, { ad: kusAl(['Kucuk', 'Orta']), ...capa(e, { yer: [yuv(aralik(-.7, .7)), .95], don: 180 }), durus: 'Gagalama', bakma: 3, secenek: [{ yer: [0, -.95], don: 0 }, { yer: [1.9, 0], don: -90 }] });

  // Fabrika avlusu ve kargo: çalışan ve dolaşan leylekler
  const isYeri = bolge('Avlu'), avlu = u.alanlar.filter(a => a.tur === 'avlu').flatMap(a => { const l = []; for (let i = 0; i < 300 && l.length < 24; i++) { const xs = a.noktalar.map(p => p[0]), zs = a.noktalar.map(p => p[1]), p = [yuv(aralik(Math.min(...xs), Math.max(...xs))), yuv(aralik(Math.min(...zs), Math.max(...zs)))]; if (icinde(p, a.noktalar)) l.push(p); } return l; });
  for (let i = 0; i < 12; i++) yurut(isYeri, isciler.shift(), () => gezinti(avlu, 3, 70));
  isYeri.sohbet.push({ adlar: [isciler.shift(), isciler.shift()], ara: .7, yerler: karistir(avlu).slice(0, 14).map(p => [...p, Math.round(aralik(0, 360))]) });

  const sohbet = bolge('Kus sohbetleri'), sokak = karistir(yol(/Street|Road|Lane/, 9, 2.2));
  const yer = i => sokak.slice(i * 14, i * 14 + 14).map(p => [...p, Math.round(aralik(0, 360))]);
  sohbet.sohbet.push({ adlar: [siviller.shift(), siviller.shift()], ara: .7, yerler: yer(0) }, { adlar: [siviller.shift(), kusAl(['Orta'])], ara: .6, yerler: yer(1) });
  for (let i = 2; i < 5; i++) sohbet.sohbet.push({ adlar: [kusAl(), kusAl()], ara: .5, yerler: yer(i) });

  const alan = (ad, n) => yonlu(alanNokta(u.alanlar.filter(a => ad.includes(a.ad)), n));
  isYeri.sohbet.push({ adlar: [isciler.shift(), isciler.shift()], ara: .7, yerler: alan(['Cargo Yard'], 20) }, { adlar: [isciler.shift(), isciler.shift()], ara: .7, yerler: alan(['Factory Yard'], 20) });
  for (const ad of ['Plume Square', 'Plume Square', 'Harbor Square']) sohbet.sohbet.push({ adlar: [siviller.shift(), siviller.shift()], ara: .7, yerler: alan([ad], 24) });
  for (const ad of ['Plume Square', 'Plume Square', 'Plume Square', 'Harbor Square', 'Featherby Quay', 'Featherby Quay', 'Harbor Square', 'Plume Square', 'Tower Green', 'River Green', 'Grove Green', 'South Cove']) sohbet.sohbet.push({ adlar: [kusAl(), kusAl()], ara: .5, yerler: alan([ad], 24) });

  const yuru = bolge('Kus yuruyenleri');
  const plume = alanNokta(u.alanlar.filter(a => a.ad === 'Plume Square'), 40), iskele = alanNokta(u.alanlar.filter(a => /Quay|Harbor Square/.test(a.ad)), 30);
  for (let i = 0; i < 4; i++) yurut(yuru, siviller.shift(), () => kapiliTur(kapi(['Old Featherby']), plume));
  for (let i = 0; i < 7; i++) yurut(yuru, kusAl(), () => gezinti(plume, 4, 45));
  for (let i = 0; i < 8; i++) yurut(yuru, i ? kusAl() : siviller.shift(), () => gezinti(iskele, 4, 60));
  for (const r of ['Tower Green', 'River Green', 'Grove Green']) { const n = alanNokta(u.alanlar.filter(a => a.ad === r), 25); for (let i = 0; i < 2; i++) yurut(yuru, kusAl(), () => gezinti(n, 4, 40)); }
  for (const [bol, n] of [[['Old Featherby'], 6], [['Riverside', 'Featherby Harbor'], 4], [['The Grove', 'Cliffside'], 1], [['Eastridge', 'South Gardens'], 2]]) for (let i = 0; i < n; i++) yurut(yuru, siviller.shift(), () => kapiliTur(kapi(bol), hepsi));
  for (const [bol, n] of [[['Old Featherby'], 5], [['Riverside'], 2], [['Featherby Harbor'], 1], [['The Grove', 'Cliffside'], 2], [['Eastridge', 'South Gardens'], 1]]) for (let i = 0; i < n; i++) yurut(yuru, kusAl(), () => kapiliTur(kapi(bol), hepsi, 48));
}

// ================================================================ KEŞİF ADALARI: yalnız kuşlar
{
  const kesif = bolge('Kesif kuslari');
  for (const A of ['Rookstone Fort', 'Twisty Canyon', 'Sunny Lagoon', 'Windmill Knoll']) {
    for (const e of sec(bul(A, /^Sezlong01$/), 4, 3)) ekle(kesif.sabit, { ad: kusAl(), ...capa(e, { yer: [0, -.1] }), oturma: .44, durus: 'Oturma' });
    for (const e of sec(bul(A, /^(Kus|Tas)?Bank01$/), 2, 10)) banka(kesif, e, kusAl());
  }
  for (const [A, n] of [['Rookstone Fort', 5], ['Twisty Canyon', 5], ['Sunny Lagoon', 6], ['Windmill Knoll', 6]]) {
    const p = U[A].yollar.flatMap(y => yolNoktalari(y, 10, 0)), yanlar = karistir(U[A].yollar.flatMap(y => yolNoktalari(y, 8, 2.4))).map(q => [...q, Math.round(aralik(0, 360))]);
    for (let i = 0; i < n - 1; i++) yurut(kesif, kusAl(), () => gezinti(p, 3, 45));
    for (let i = 0; i < 2; i++) { const a = kusAl(), c = kusAl(); if (a && c) kesif.sohbet.push({ adlar: [a, c], ara: .5, yerler: yanlar.slice(i * 12, i * 12 + 16) }); }
  }
}

// ================================================================ GÖKYÜZÜ: sürüler
{
  const suru = (adlar, sayi, merkez, yaricap, hiz, ek = {}) => gokyuzu.push({ adlar, sayi, merkez, yaricap, hiz, faz: yuv(zar()), ters: zar() < .5, dalga: 4, ...ek });
  const marti = ['Marti03', 'Marti04'], kir = ['Kirlangic01'], serce = ['Serce02'];
  // Leylek katarları (V)
  suru(ucanlar.slice(0, 5), 5, [-2700, 115, 60], [330, 250], 12, { dizilis: 'V', ara: 3.4, gorunme: 600 });
  suru(ucanlar.slice(5, 10), 5, [2600, 120, 40], [340, 240], 12, { dizilis: 'V', ara: 3.4, gorunme: 600 });
  // Limanlar ve sahiller: martı
  for (const [x, z] of [[2150, -170], [2230, -60], [2740, -560], [2420, -540], [-2380, -420], [-2330, -330], [620, -760], [-1750, 860]]) suru(marti, 6, [x, yuv(aralik(24, 42)), z], [yuv(aralik(45, 90)), yuv(aralik(40, 80))], 8, { ara: 4 });
  // Kent ve köy üstü: kırlangıç, serçe
  for (const [x, z] of [[2330, 110], [2600, 10], [2520, -320], [2500, 330], [-2840, 90], [-2620, -230]]) suru(kir, 6, [x, yuv(aralik(30, 48)), z], [yuv(aralik(40, 75)), yuv(aralik(35, 60))], 11, { ara: 2.6, gorunme: 300 });
  for (const [x, z] of [[2560, 100], [3000, -300], [-2930, 350], [-2250, -60], [2350, 1180], [-3130, -1150]]) suru(serce, 7, [x, yuv(aralik(16, 26)), z], [yuv(aralik(28, 50)), yuv(aralik(25, 45))], 7, { ara: 1.6, dalga: 2.5, gorunme: 250 });
  // Deniz taşları: geçen kuş martıyla karşılaşır
  for (const [x, z] of [[-1300, 150], [-650, -110], [0, 180], [650, -140], [1340, 120]]) suru(marti, 3, [x, 26, z], [55, 45], 8, { ara: 4 });
}

for (const b of bolgeler) for (const a of ['sabit', 'sohbet', 'yuruyen']) if (!b[a].length) delete b[a];
const satir = l => l.map(x => '      ' + JSON.stringify(x)).join(',\n');
fs.writeFileSync(path.join(K, 'CanliKalabalik.json'), '{\n  "aciklama": "CanliKalabalik.mjs üretir; elle düzenlenmez. Biçim CanliYerlesim.json ile aynıdır.",\n  "bolgeler": [\n' +
  bolgeler.map(b => `    { "ad": ${JSON.stringify(b.ad)},\n` + ['sabit', 'sohbet', 'yuruyen'].filter(a => b[a]).map(a => `      "${a}": [\n${satir(b[a])}\n      ]`).join(',\n') + ' }').join(',\n') + '\n  ],\n  "gokyuzu": [\n' + satir(gokyuzu) + '\n  ]\n}\n');
const say = b => (b.sabit?.length ?? 0) + (b.sohbet ?? []).reduce((s, k) => s + k.adlar.length, 0) + (b.yuruyen?.length ?? 0);
console.log(bolgeler.map(b => b.ad + ' ' + say(b)).join(' · '), '\nyerde', bolgeler.reduce((s, b) => s + say(b), 0), 'gökte', gokyuzu.reduce((s, k) => s + k.sayi, 0));
console.log('kalan', Object.entries(havuz).map(([k, l]) => k + ':' + l.length).join(' '), 'kuş', kuslar.length, 'sivil', siviller.length, 'işçi', isciler.length);
