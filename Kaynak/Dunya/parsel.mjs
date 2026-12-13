// parselli mahalle: yol boyunca ardışık parseller, çit, kaldırım, bahçe eşyası
export function parseller({yol,olc,yan,set,tipler,rnd,uygun,evCakisir}){
  const C=yol.cephe, yari=yol.gen/2, KAL=C.kal??3.5, D=C.derin??36.5, EK=C.ek??8, EN=C.enAz??21, out=[];
  let s=C.bas??0, son=olc.toplam-(C.son??0), onceki=-1;
  const n=k=>[-k.t[1]*yan,k.t[0]*yan];
  // dönemeçte parsel yönü yumuşak olsun
  const yer=s0=>{const a=olc.at(Math.max(0,s0-6)),b=olc.at(Math.min(olc.toplam,s0+6)),c=olc.at(s0);const t=[b.p[0]-a.p[0],b.p[1]-a.p[1]],l=Math.hypot(...t);return{p:c.p,t:[t[0]/l,t[1]/l]}};
  while(s+EN<son){
    let ti=Math.floor(rnd()*tipler.length); if(ti===onceki)ti=(ti+1)%tipler.length;
    const [w,d]=tipler[ti]; const f=w+EK+rnd()*EK*.3;
    if(s+f>son+3)break;
    const a=yer(s),b=yer(s+f),m=yer(s+f/2),na=n(a),nb=n(b),nm=n(m);
    // iç dönemeçte arkası daralır: genişliği arkada ölç, gerekirse ilerle
    const q=(k,nn,u)=>[k.p[0]+nn[0]*u,k.p[1]+nn[1]*u];
    const onA=q(a,na,yari+KAL),onB=q(b,nb,yari+KAL),arA=q(a,na,D),arB=q(b,nb,D);
    const gen=Math.hypot(arA[0]-arB[0],arA[1]-arB[1]), onGen=Math.hypot(onA[0]-onB[0],onA[1]-onB[1]);
    const ileri=yari+KAL+(C.on??6.2)+rnd()*(C.on??6.2)*.22, ev=q(m,nm,ileri+d/2);
    const eA=q(a,na,ileri+d),eB=q(b,nb,ileri+d),evGen=Math.hypot(eA[0]-eB[0],eA[1]-eB[1]);
    if(gen<w*0.45||onGen<w+EK*.38||evGen<w+EK*.45){s+=3;continue}
    const P={on:[onA,onB],ar:[arA,arB],nm,u:m.t,ev,w,d,ti,ileri,D,yan,yari,s0:s,f,yol:yol.ad};
    if(!uygun(P)){s+=EK*.5;continue}
    out.push(P);onceki=ti;s+=f;
  }
  return out;
}
