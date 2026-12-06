# Balancing sim for RAPAL! pilot (TASK-006): port of BattleLogic.cs rules, player models, pusaka.
# Run: python3 -I tools/balance_sim.py Assets/_Game/Resources/kata.txt   (needs numpy; ~1-2 min)
# Pusaka keys: keris = Keris Aksara, lontar = Lontar Anti-Lowbat, gasing = Gasing Turbo.
import numpy as np, random, sys, json
L="abcdefghijklmnopqrstuvwxyz"
W=[90,16,7,17,59,4,25,10,51,5,34,24,30,61,23,21,1,38,31,30,28,2,3,1,8,1]
VOW=set("aeiou")
words=[w.strip() for w in open(sys.argv[1]) if w.strip()]
words=[w for w in words if len(w)<=16]
M=np.zeros((len(words),26),np.int8)
for i,w in enumerate(words):
    for c in w: M[i,ord(c)-97]+=1
lens=np.array([len(w) for w in words])

# (max length, chance to find the best word); cap 0 = "manusia": wants 3/4/5/6 letters at 15/40/35/10%
SK={"pemula":(4,0.0),"manusia":(0,0),"biasa":(5,0.5),"mahir":(6,1.0)}
def cfg_default():
    return dict(values=[1,2,3,2,1,4,2,3,1,4,1,2,1,1,2,2,5,1,1,1,2,5,4,5,3,5],
        bonus={3:1.0,4:1.25,5:2.0,6:2.5,7:3.0,8:3.5},   # TASK-006 (old: 6:2.75 7:3.5, +0.75/huruf)
        php=100, inter=25, fire=1.5, heal=10,
        # (name, hp, attack, jurus, every, smash multiplier)  TASK-006 (old: 40/5/3, 70/7/3, 110/8/3, inter 20)
        enemies=[("Tuyul",45,4,"steal",2,3),("Genderuwo",80,6,"lock",3,3),("Buto",130,7,"charge",4,3)])
def bonus(cfg,n):
    b=cfg["bonus"]; return b.get(n, b[max(b)]+0.75*(n-max(b)))

class Sim:
    def __init__(s,cfg,skill,pusaka,rng):
        s.dmgs=[]; s.c=cfg; s.sk=skill; s.p=set(pusaka); s.r=rng
        s.maxhp=cfg["php"]+(20 if "lontar" in s.p else 0)
        s.hp=s.maxhp
        s.letters=[None]*16; s.kind=[0]*16; s.lock=[False]*16; s.empty=[False]*16
        for i in range(16): s.refill(i)
        s.vowels()
    def refill(s,i):
        s.letters[i]=s.r.choices(L,W)[0]; s.kind[i]=0; s.lock[i]=False; s.empty[i]=False
    def usable(s): return [i for i in range(16) if not s.lock[i] and not s.empty[i]]
    def vowels(s):
        u=s.usable(); v=sum(1 for i in u if s.letters[i] in VOW)
        cons=[i for i in u if s.letters[i] not in VOW and s.kind[i]==0]
        while v<4 and cons:
            k=cons.pop(s.r.randrange(len(cons))); s.letters[k]=s.r.choice("aeiou"); v+=1
    def choose(s):
        u=s.usable(); bv=np.zeros(26,np.int8)
        for i in u: bv[ord(s.letters[i])-97]+=1
        ok=np.all(M<=bv,axis=1)
        idx=np.nonzero(ok)[0]
        cap,popt=SK[s.sk]
        if cap==0:  # 'manusia': wants a length from a human-like spread, takes the longest it can get up to that
            want=s.r.choices([3,4,5,6],[15,40,35,10])[0]
            sub=idx[lens[idx]<=want]
            if len(sub)==0: return None
            sub=sub[lens[sub]==lens[sub].max()]; w=words[s.r.choice(list(sub))]
            s.dmgs.append(round(sum(s.c['values'][ord(ch)-97] for ch in w)*bonus(s.c,len(w))))
            return s.map(w,u)
        idx=idx[lens[idx]<=cap]
        if len(idx)==0: return None
        vals=s.c["values"]
        def dmg_of(w):
            return sum(vals[ord(c)-97] for c in w)*bonus(s.c,len(w))
        # popt: chance to find the best-damage word; else a random word of the longest length it can find
        if s.r.random()<popt: w=max((words[i] for i in idx),key=dmg_of)
        else:
            idx=idx[lens[idx]==lens[idx].max()]; w=words[s.r.choice(list(idx))]
        s.dmgs.append(round(dmg_of(w)))
        return s.map(w,u)
    def map(s,w,u):
        picks=[]; pool=sorted(u,key=lambda i:-s.kind[i])
        for c in w:
            j=next(i for i in pool if s.letters[i]==c and i not in picks); picks.append(j)
        return w,picks
    def run(s):
        turns=0; log=[]
        for ei,(name,hp,atk,ab,every,_) in enumerate(s.c["enemies"]):
            ehp=hp; t=0; nxt="attack"; t+=1; nxt=ab if t%every==0 else "attack"
            et=0; gas_used=0
            while True:
                turns+=1; et+=1
                if turns>200: return False,turns,log
                ch=s.choose()
                if ch is None:  # shuffle
                    free = "gasing" in s.p and gas_used<2
                    if free: gas_used+=1
                    for i in range(16):
                        if s.empty[i]: s.refill(i)
                    for i in range(16):
                        if not s.lock[i]: s.refill(i)
                    s.vowels()
                    if free: continue
                else:
                    w,picks=ch
                    d=sum(s.c["values"][ord(c)-97] for c in w)*bonus(s.c,len(w))
                    if any(s.kind[i]==1 for i in picks): d*=s.c["fire"]
                    if "keris" in s.p and len(w)>=5: d*=1.25
                    d=round(d)
                    h=sum(s.c["heal"] for i in picks if s.kind[i]==2)
                    if False and len(w)>=5: h+=4
                    s.hp=min(s.maxhp,s.hp+h)
                    ehp-=d
                    if len(w)>=5: s.lock=[False]*16
                    for i in range(16):
                        if s.empty[i]: s.refill(i)
                    for i in picks: s.refill(i)
                    if len(w)>=6: s.kind[s.r.choice(picks)]=s.r.choice([1,2])
                    s.vowels()
                    if ehp<=0:
                        log.append((name,et,s.hp)); s.lock=[False]*16
                        if ei<len(s.c["enemies"])-1: s.hp=min(s.maxhp,s.hp+s.c["inter"])
                        break
                # enemy turn
                a=atk
                if nxt=="attack": s.hp-=round(a)
                elif nxt=="smash": s.hp-=round(a*s.c["enemies"][ei][5])
                elif nxt=="steal":
                    u=s.usable()
                    if u: k=s.r.choice(u); s.empty[k]=True; s.kind[k]=0
                elif nxt=="lock":
                    u=s.usable()
                    for _ in range(2):
                        if u: k=u.pop(s.r.randrange(len(u))); s.lock[k]=True
                if s.hp<=0: log.append((name,et,0)); return False,turns,log
                if nxt=="charge": nxt="smash"
                else:
                    t+=1; nxt=ab if t%every==0 else "attack"
        return True,turns,log

def report(cfg,label,N=300,pusaka_sets=None):
    out={}
    for sk in SK:
        for ps in (pusaka_sets or [()]):
            dm=[]; wins=0; per={e[0]:[] for e in cfg["enemies"]}; hpend={e[0]:[] for e in cfg["enemies"]}; died={e[0]:0 for e in cfg["enemies"]}
            for n in range(N):
                sm=Sim(cfg,sk,ps,random.Random(n)); ok,tt,log=sm.run(); dm.extend(sm.dmgs)
                wins+=ok
                for name,et,hp in log:
                    per[name].append(et)
                    if hp>0: hpend[name].append(hp)
                    else: died[name]+=1
            key=f"{sk} {'+'.join(ps) or '-'}"
            out[key]=(wins/N,{k:(round(float(np.mean(v)),1) if v else None) for k,v in per.items()},{k:(round(np.mean(v)) if v else None) for k,v in hpend.items()},died)
            print(f"{label:10s} {key:22s} menang {wins/N:5.0%} dmg/kata {np.mean(dm):4.1f}  giliran {out[key][1]}  HP-sisa {out[key][2]}  mati-di {died}",flush=True)
    return out

if __name__=="__main__":
    SK.clear(); SK.update({"pemula":(4,0.0),"manusia":(0,0),"mahir":(6,1.0)})
    report(cfg_default(),"TASK-006",N=100,pusaka_sets=[(),("keris","lontar"),("keris","gasing"),("lontar","gasing")])
