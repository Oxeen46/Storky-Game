# Bangers'ın 1 ve 7 rakamları birbirine çok benziyordu (Safa, Oturum 51). Başlık yazı tipinin rakamları Comic Neue Bold'dan alınır:
# büyük harf boyuna getirilir, kalınlaştırılır, hafif yatırılır. Harfler Bangers'ındır. İkisi de OFL'dir; çıktı başka adla aynı lisansla dağıtılır.
#   python Kaynak/YaziTipiRakam.py <Bangers-Regular.ttf> <ComicNeue-Bold.ttf> <StorkyBaslik.ttf>      (gerekli: fonttools, skia-pathops)
import sys
from fontTools.ttLib import TTFont
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.pens.cu2quPen import Cu2QuPen
from fontTools.pens.transformPen import TransformPen
from pathops import Path, LineCap, LineJoin, op, PathOp

BOY, KALIN, EGIM, PAY = 715, 48, 0.14, 26        # rakam boyu, eklenen kalınlık, yatıklık, iki yan boşluk

f, c = TTFont(sys.argv[1]), TTFont(sys.argv[2])
cs, cm, fm = c.getGlyphSet(), c.getBestCmap(), f.getBestCmap()


def yol_al(h, olcek):
    p = Path()
    cs[cm[ord(h)]].draw(TransformPen(p.getPen(glyphSet=cs), (olcek, 0, EGIM * olcek, olcek, 0, 0)))
    kenar = Path(p)
    kenar.stroke(KALIN, LineCap.ROUND_CAP, LineJoin.ROUND_JOIN, 4)
    kenar.convertConicsToQuads()
    return op(p, kenar, PathOp.UNION, fix_winding=True)


ham = Path()
cs[cm[ord("1")]].draw(ham.getPen(glyphSet=cs))
olcek = (BOY - KALIN) / (ham.bounds[3] - ham.bounds[1])
yollar = {h: yol_al(h, olcek) for h in "0123456789"}
for h, p in yollar.items():
    x0, y0, x1, y1 = p.bounds
    k = TTGlyphPen(None)
    p.draw(TransformPen(Cu2QuPen(k, 1.0, reverse_direction=False), (1, 0, 0, 1, PAY - x0, 6 + KALIN / 2)))
    g = k.glyph()
    ad = fm[ord(h)]
    f["glyf"][ad] = g
    g.recalcBounds(f["glyf"])
    f["hmtx"][ad] = (round(x1 - x0 + 2 * PAY), g.xMin)
for n in f["name"].names:
    if n.nameID in (1, 3, 4, 6, 16):
        n.string = str(n).replace("Bangers", "StorkyBaslik" if n.nameID == 6 else "Storky Baslik")
f.save(sys.argv[3])
