# Balancing sim for the Banten pilot (6 stages, kotak bumbu effects). Reuses balance_sim.py (words, Sim.choose, bonus).
# Run from GameWordBlock/: python3 -I tools/balance_banten.py Assets/_Game/Resources/kata.txt
# shortcut: berkah/items are modelled only as a +heal between stages (pick "heal" proxy), add real pool when it is coded.
import sys, os, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
import balance_sim as B

VOWELS = "aeiou"
# name, hp, atk, debuff, every, buffs, extra   (debuff fires every `every` turns, telegraphed)
def stages(cfg):
    E = cfg["E"]
    return [E["badak"], E["banteng"], E["badak"], E["banteng"], E["elite"], E["macan"]]

def cfg_banten():
    c = B.cfg_default()
    c.update(inter=20, retak_mult=0.6, shield=12, amuk=1.5, summon_atk=2, summon_turns=3,
             golok=1.10, keris=1.25)
    # 2026-12-13 result (N=80, Keris only, as in the pilot): manusia 71% win, pemula 0% (3-4 letter words only), mahir ~100%
    c["E"] = {
        "badak":   dict(name="Badak", hp=50, atk=7, deb="retak", every=3, buffs={"perisai"}),
        "banteng": dict(name="Banteng", hp=45, atk=8, deb="kunci", every=3, buffs={"panggil"}),
        "elite":   dict(name="Badak*", hp=75, atk=8, deb="retak", every=2, buffs={"perisai", "amuk"}),
        "macan":   dict(name="Kapuk&Kumbang", hp=110, atk=9, deb="bisu|kabut", every=2, buffs={"amuk"}),
    }
    return c

class Banten(B.Sim):
    def __init__(s, cfg, skill, pusaka, rng):
        super().__init__(cfg, skill, pusaka, rng)
        s.crack = [False]*16; s.fog = [0]*16
    def usable(s):  # fogged tiles are hidden, so the player cannot plan with them
        return [i for i in range(16) if not s.lock[i] and not s.empty[i] and not getattr(s, "fog", [0]*16)[i]]
    def refill(s, i):
        super().refill(i)
        if hasattr(s, "crack"): s.crack[i] = False
    def run(s):
        c = s.c; log = []; turns = 0
        st = stages(c)
        for si, e in enumerate(st):
            ehp = e["hp"]; shield = c["shield"] if "perisai" in e["buffs"] else 0
            summon = 0; t = 0; et = 0; debs = e["deb"].split("|"); dk = 0
            s.crack = [False]*16; s.fog = [0]*16; s.lock = [False]*16
            while True:
                turns += 1; et += 1
                if turns > 300: return False, turns, log
                ch = s.choose()
                if ch is None:
                    for i in range(16):
                        if not (s.lock[i] or s.crack[i] or s.fog[i]): s.refill(i)  # kocok tidak menghapus retak/kabut
                    s.vowels()
                else:
                    w, picks = ch
                    d = sum(c["values"][ord(x)-97] for x in w) * B.bonus(c, len(w))
                    if any(s.kind[i] == 1 for i in picks): d *= c["fire"]
                    if len(w) >= 5 and "keris" in s.p: d *= c["keris"]
                    if len(w) >= 5 and "golok" in s.p: d *= c["golok"]
                    if any(s.crack[i] for i in picks) and "golok" not in s.p: d *= c["retak_mult"]
                    d = round(d)
                    s.hp = min(s.maxhp, s.hp + sum(c["heal"] for i in picks if s.kind[i] == 2))
                    a = min(shield, d); shield -= a; ehp -= d - a
                    if len(w) >= 5: s.lock = [False]*16
                    for i in range(16):
                        if s.empty[i]: s.refill(i)
                    for i in picks: s.refill(i)
                    if len(w) >= 6: s.kind[s.r.choice(picks)] = s.r.choice([1, 2])
                    s.vowels()
                    if ehp <= 0:
                        log.append((e["name"], et, s.hp))
                        if si < len(st)-1: s.hp = min(s.maxhp, s.hp + c["inter"])
                        break
                s.fog = [max(0, f-1) for f in s.fog]
                # enemy turn
                t += 1
                atk = e["atk"] * (c["amuk"] if "amuk" in e["buffs"] and ehp < e["hp"]/2 else 1)
                if t % e["every"] == 0:
                    deb = debs[dk % len(debs)]; dk += 1
                    u = s.usable()
                    if deb == "retak":
                        for k in s.r.sample(u, min(3, len(u))): s.crack[k] = True
                    elif deb == "kunci":
                        for k in s.r.sample(u, min(2, len(u))): s.lock[k] = True
                    elif deb == "bisu":
                        v = [i for i in u if s.letters[i] in VOWELS]
                        if v: k = s.r.choice(v); s.empty[k] = True
                    elif deb == "kabut":
                        for k in s.r.sample(u, min(3, len(u))): s.fog[k] = 2
                    if "panggil" in e["buffs"]: summon = c["summon_turns"]
                else:
                    s.hp -= round(atk)
                if summon: s.hp -= c["summon_atk"]; summon -= 1
                if s.hp <= 0: log.append((e["name"], et, 0)); return False, turns, log
        return True, turns, log

def report(cfg, N=200, sets=((), ("keris",), ("keris", "golok"))):
    for sk in B.SK:
        for ps in sets:
            wins = 0; died = {}; per = {}
            for n in range(N):
                ok, _, log = Banten(cfg, sk, ps, random.Random(n)).run(); wins += ok
                for name, et, hp in log:
                    per.setdefault(name, []).append(et)
                    if hp <= 0: died[name] = died.get(name, 0) + 1
            print(f"{sk:8s} {'+'.join(ps) or '-':12s} menang {wins/N:4.0%}  giliran {{{', '.join(f'{k}:{np.mean(v):.1f}' for k,v in per.items())}}}  mati-di {died}", flush=True)

if __name__ == "__main__":
    B.SK.clear(); B.SK.update({"pemula": (4, 0.0), "manusia": (0, 0), "mahir": (6, 1.0)})
    report(cfg_banten())
