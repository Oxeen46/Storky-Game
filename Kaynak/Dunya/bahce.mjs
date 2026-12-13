// parsel içi: çit, ağaç, eşya
export function bahce({parselAlan,esya,rnd,cizgiUzaklik}){
  const ek=(model,p,yaw=0,o={})=>esya.push({model,x:p[0],z:p[1],yaw:((yaw%360)+360)%360,...o});
  const Y=v=>Math.atan2(v[0],v[1])*180/Math.PI, sec=L=>L[Math.floor(rnd()*L.length)];
  const cit=(a,b,m)=>{const L=Math.hypot(b[0]-a[0],b[1]-a[1]);if(L<0.8)return;const n=Math.max(1,Math.round(L/4));
    for(let i=0;i<n;i++){const t=(i+.5)/n;ek(m,[a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t],Y([-(b[1]-a[1]),b[0]-a[0]]),{enOlcek:+(L/n/4).toFixed(3),egik:1})}};
  const cizilen=[];
  parselAlan.forEach((A,i)=>{const {P}=A;const {on,ar,nm,u,ev,w,d}=P;
    const yuzEv=Y([-nm[0],-nm[1]]);               // evin önü (yola bakar)
    const N=(a,b)=>[ev[0]+u[0]*a+nm[0]*b,ev[1]+u[1]*a+nm[1]*b];   // a: yana, b: arkaya
    const der=P.D-P.ileri-d/2;                     // ev merkezinden arka çite
    const kes=(d/2-2+P.ileri-(P.yari+3.5)+0)/(P.D-P.yari-3.5);
    const ara=(p,q,t)=>[p[0]+(q[0]-p[0])*t,p[1]+(q[1]-p[1])*t];
    const tCit=(P.ileri+d*0.55-P.yari-3.5)/(P.D-P.yari-3.5);
    const yA=ara(on[0],ar[0],tCit),yB=ara(on[1],ar[1],tCit);
    const model=["CitAhsap01","CitAhsap01","CitBeyaz01"][Math.floor(i/7)%3];
    const koy=(a,b)=>{const o=[(a[0]+b[0])/2,(a[1]+b[1])/2];if(cizilen.some(c=>cizgiUzaklik(o,c)<3.2&&Math.abs(((c[1][0]-c[0][0])*(b[0]-a[0])+(c[1][1]-c[0][1])*(b[1]-a[1]))/(Math.hypot(c[1][0]-c[0][0],c[1][1]-c[0][1])*Math.hypot(b[0]-a[0],b[1]-a[1])+1e-6))>.85))return;cizilen.push([a,b]);cit(a,b,model)};
    koy(ar[0],ar[1]);koy(yA,ar[0]);koy(yB,ar[1]);
    const bb=d*0.05, eA=N(-w/2-.1,bb), eB=N(w/2+.1,bb);
    // ev ile yan çit arası: bir yanda kapı
    const kapi=rnd()<.5; for(const [e,y,k] of [[eA,yA,kapi],[eB,yB,!kapi]]){const L=Math.hypot(e[0]-y[0],e[1]-y[1]);if(L<1.2)continue;
      if(k&&L>2.6){const g=2.3/L;const c=[e[0]+(y[0]-e[0])*g,e[1]+(y[1]-e[1])*g];ek("BahceKapisi01",ara(e,c,.5),yuzEv);if(L-2.3>.8)cit(c,y,model)}else cit(e,y,model)}
    // ön bahçe
    const yb=(Math.min(Math.hypot(on[0][0]-on[1][0],on[0][1]-on[1][1]),w+9))/2, onD=P.ileri-P.yari-3.5+d/2;
    const s=rnd()<.5?1:-1;
    ek(rnd()<.5?"PostaKutusu01":"PostaKutusu02",N(1.9*s,-onD+.5),yuzEv);
    ek(sec(["KucukAgac01","KucukAgac01","Limon01","Elma01","Yaprak02"]),N(s*(yb-3.2),-onD+2.6+rnd()),rnd()*360,{olcek:.85+rnd()*.2});
    for(const q of [-1,1]) for(let k=0;k<2;k++) if(rnd()<.8) ek(sec(["BahceCali01","Cali01","CicekObekKirmizi01","CicekObekSari01","CicekObekMor01","CicekObekBeyaz01","BahceCali01"]),N(q*(w*.2+k*w*.2),-d/2-.95),rnd()*360,{olcek:.8+rnd()*.25});
    // sokak ağacı (parsel sınırında, bordür ile kaldırım arası)
    { const k=[on[0][0]-(ar[0][0]-on[0][0])/Math.hypot(ar[0][0]-on[0][0],ar[0][1]-on[0][1])*2.55,on[0][1]-(ar[0][1]-on[0][1])/Math.hypot(ar[0][0]-on[0][0],ar[0][1]-on[0][1])*2.55];
      if(i%4==2)ek("SokakLambasi01",k,yuzEv);else ek(sec(["Yaprak02","Yaprak04","Yaprak01"]),k,rnd()*360,{olcek:.74+rnd()*.14}); }
    // arka bahçe: ev arkası d/2..der ; iki yan yuva + orta
    const ag=Math.min(Math.hypot(ar[0][0]-ar[1][0],ar[0][1]-ar[1][1]),w+9)/2-1.2;
    const bos=der-d/2, yanlar=[-1,1].sort(()=>rnd()-.5);
    const z=rnd(), b1=N(yanlar[0]*Math.min(ag-3.6,ag*.5),d/2+bos*.55);
    if(z<.24&&ag>5.5){ek("Havuz01",b1,yuzEv);ek("Semsiye01",N(yanlar[0]*Math.min(ag-3.6,ag*.5),d/2+bos*.55-3.4),0);}
    else if(z<.42){ek("Salincak01",b1,yuzEv+sec([0,90]));if(rnd()<.5)ek("Kaydirak01",N(yanlar[0]*ag*.5,d/2+bos*.25+.6),yuzEv)}
    else if(z<.64){const r=sec([["LahanaSirasi01","DomatesSirasi01","KabakSirasi01"],["DomatesSirasi01","LahanaSirasi01","LahanaSirasi01"]]);r.forEach((m,k)=>ek(m,N(yanlar[0]*ag*.5+(k-1)*1.5,d/2+bos*.55),yuzEv+90))}
    else if(z<.8){ek("Cardak01",b1,yuzEv);ek("Masa01",b1,0);ek("Sandalye01",[b1[0]+u[0]*.8,b1[1]+u[1]*.8],Y(u)+180);ek("Sandalye01",[b1[0]-u[0]*.8,b1[1]-u[1]*.8],Y(u))}
    else ek("CamasirIpi01",b1,yuzEv+sec([0,12]));
    const kose=N(yanlar[1]*(ag-2.6),der-3);
    const z2=rnd(); if(z2<.26)ek("BahceKulubesi01",kose,yuzEv);else if(z2<.72)ek(sec(["Yaprak01","Yaprak04","Elma01","Portakal01","Incir01"]),kose,rnd()*360,{olcek:1+rnd()*.25});else if(z2<.9)ek("BuyukAgac01",N(yanlar[1]*(ag-4),der-4),rnd()*360,{olcek:.7});
    if(rnd()<.45)ek(sec(["KopekKulubesi01","TasFirin01","KusBanyosu01","Bank01"]),N(yanlar[1]*ag*.45,d/2+2.2),yuzEv+180);
    if(rnd()<.6)ek(sec(["Kiraz01","KucukAgac01","Limon01"]),N(yanlar[0]*(ag-1.6),der-2),rnd()*360,{olcek:.85});
  });
}
