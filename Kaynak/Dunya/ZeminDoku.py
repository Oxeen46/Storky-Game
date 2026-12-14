"""Zemin dokuları (Oturum 28 denemesi). Blender içinde çalıştırılır; Textures/ZeminDoku.png dosyasını yazar.
Üstten alta 6 katman: çim, toprak, kum, kaya, asfalt, taş döşeme. Değer 0,5 = palet rengi aynen kalır."""
import numpy as np, bpy, math, os
N=512; R=np.random.default_rng(28)
yy,xx=np.mgrid[0:N,0:N].astype(np.float32)
def sarma(a,c): d=a-c; return d-N*np.round(d/N)
def gurultu(hucre,seed,kat=3):
    r=np.random.default_rng(seed); out=np.zeros((N,N)); g=1;t=0
    for k in range(kat):
        n=hucre*2**k; G=r.random((n,n)); fx=xx/N*n; fy=yy/N*n
        ix=fx.astype(int); iy=fy.astype(int); u=fx-ix; v=fy-iy; u=u*u*(3-2*u); v=v*v*(3-2*v)
        a=G[iy%n,ix%n]*(1-u)+G[iy%n,(ix+1)%n]*u; b=G[(iy+1)%n,ix%n]*(1-u)+G[(iy+1)%n,(ix+1)%n]*u
        out+=(a*(1-v)+b*v)*g; t+=g; g*=.5
    return out/t
def voronoi(n,seed):
    r=np.random.default_rng(seed); m=int(round(n**.5)); p=[((i+.5+r.uniform(-.42,.42))*N/m,(j+.5+r.uniform(-.42,.42))*N/m) for i in range(m) for j in range(m)]
    d1=np.full((N,N),1e9); d2=d1.copy(); idx=np.zeros((N,N),int)
    for k,(x,y) in enumerate(p):
        d=np.hypot(sarma(xx,x),sarma(yy,y)); y1=d<d1
        d2=np.where(y1,d1,np.minimum(d2,d)); idx=np.where(y1,k,idx); d1=np.where(y1,d,d1)
    return d1,d2,idx,len(p),r
def yama(img,cx,cy,r,fn):
    """küçük pencereyi sararak boyar: fn(dx,dy)->(alfa,renk)"""
    k=int(r)+2; ix=np.arange(int(cx)-k,int(cx)+k+1); iy=np.arange(int(cy)-k,int(cy)+k+1)
    dx,dy=np.meshgrid(ix-cx,iy-cy); a,c=fn(dx,dy); s=np.ix_(iy%N,ix%N); img[s]=img[s]*(1-a[...,None])+c*a[...,None]
def bas(v): return np.repeat(v[...,None],3,2).astype(float)
def yapraklar(img,adet,boy,en,renkler,r):
    for _ in range(adet):
        L=r.uniform(*boy); W=r.uniform(*en); A=r.uniform(0,2*math.pi); egri=r.uniform(-.25,.25); c=np.array(renkler[r.integers(len(renkler))])*r.uniform(.96,1.04)
        ca,sa=math.cos(A),math.sin(A)
        def fn(dx,dy):
            t=(dx*ca+dy*sa)/L+.5; s=-dx*sa+dy*ca-egri*L*(t-.5)**2*2
            w=W*np.clip(1-t,0,1)**.7*np.clip(t*8,0,1); a=np.clip(w-np.abs(s)+.5,0,1)*(t>0)*(t<1)
            return a, c*(0.90+0.16*np.clip(t,0,1))[...,None]
        yama(img,r.uniform(0,N),r.uniform(0,N),L*.62,fn)
def taslar(img,adet,boy,renkler,r):
    for _ in range(adet):
        s=r.uniform(*boy); k=r.integers(5,8); ac=np.sort(r.uniform(0,2*math.pi,k)); c=np.array(renkler[r.integers(len(renkler))]); bz=r.uniform(.7,1); A=r.uniform(0,3)
        def fn(dx,dy):
            u=dx*math.cos(A)+dy*math.sin(A); v=(-dx*math.sin(A)+dy*math.cos(A))/bz
            m=np.max([u*math.cos(q)+v*math.sin(q) for q in np.arange(k)*2*math.pi/k],0)
            a=np.clip(s-m+.5,0,1); ust=np.where(dy*.8-dx*.6>0.15*s,1.08,.95)
            return a,c*ust[...,None]
        yama(img,r.uniform(0,N),r.uniform(0,N),s*1.6,fn)
kat={}
# 0 çim
g=bas(.97+.06*(gurultu(4,1)-.5)*2); yapraklar(g,1500,(34,62),(3.2,6),[(.90,.93,.92),(.96,.98,.95),(1.02,1.01,.97),(1.07,1.05,.98),(1.12,1.08,.97)],R); kat[0]=g
# 1 toprak
n=gurultu(5,2); g=bas(.94+.05*np.floor(n*5)/2.0); taslar(g,150,(3,9),[(1.14,1.13,1.12),(.86,.86,.88),(1.06,1.04,1.0)],R); taslar(g,260,(1.2,2.6),[(.82,.82,.82),(1.15,1.13,1.1)],R); kat[1]=g
# 2 kum: hafif dalga izi
n=gurultu(3,3); w=np.sin((yy/N*9+n*1.5+.25*np.sin(xx/N*2*math.pi*2))*2*math.pi); g=bas(1+.035*np.clip(w*2,-1,1)+.04*(gurultu(8,4)-.5)); taslar(g,130,(1.2,3),[(.88,.87,.86),(1.08,1.08,1.07)],R); kat[2]=g
# 3 kaya: yüzler ve çatlaklar
d1,d2,ix,m,r=voronoi(49,5); t=r.uniform(.88,1.12,m); eg=(d2-d1); g=bas(t[ix]); yon=r.uniform(0,6.28,m); g*= (1+.0)
g*=np.where(eg<3.0,.80,np.where(eg<7,1.07,1.0))[...,None]; g*= (1+.07*(np.floor(gurultu(10,6)*6)/3-1))[...,None]; kat[3]=g
# 4 asfalt
n=gurultu(6,7); g=bas(.98+.035*(np.floor(n*6)/3-1)); taslar(g,520,(1.2,3.2),[(.90,.90,.91),(1.09,1.09,1.08),(1.05,1.05,1.05)],R); kat[4]=g
# 5 taş döşeme
d1,d2,ix,m,r=voronoi(64,8); t=r.uniform(.92,1.09,m); eg=d2-d1; g=bas(t[ix]); g*=np.where(eg<4.5,.80,np.where(eg<9,.97,1.02))[...,None]; g*=(1+.04*(gurultu(12,9)-.5)*2)[...,None]; kat[5]=g
# ortalama 1 olsun: uzakta palet rengi değişmez
out=np.zeros((N*6,N,4),np.float32); out[...,3]=1
for k in range(6):
    a=kat[k]/kat[k].mean((0,1)); out[N*(5-k):N*(6-k),:,:3]=np.clip(a*.5,0,1)  # blender satırı alttan: 0. katman en üstte
im=bpy.data.images.get("ZeminDoku") or bpy.data.images.new("ZeminDoku",N,N*6,alpha=False)
im.colorspace_settings.name="Non-Color"; im.pixels.foreach_set(out.ravel()); im.filepath_raw=r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\UnityProject\Assets\_Game\Textures\ZeminDoku.png"; im.file_format="PNG"; im.save()
