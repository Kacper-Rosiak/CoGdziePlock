"""
Generator przykładowych plakatów wydarzeń (SVG 800×500) dla danych startowych CoGdziePłock.

Uruchomienie (z katalogu głównego repozytorium):
    python tools/plakaty.py

Każdy plakat składa się z tych samych warstw:
  1) tło – gradient w kolorach motywu i rozmyte plamy światła,
  2) scena – ilustracja związana z tematem wydarzenia (np. lampki, boisko, katedra),
  3) winieta i delikatne ziarno, które nadają głębię,
  4) tekst – nadtytuł, tytuł z cieniem i „pigułka” z podtytułem.
"""
import math
import os
import random

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "src", "CoGdziePlock.Web", "wwwroot")
W, H = 800, 500
FONT_TITLE = "'Arial Black', 'Segoe UI Black', Arial, Helvetica, sans-serif"
FONT_TEXT = "Arial, Helvetica, sans-serif"


# ---------------------------------------------------------------- elementy wspólne
def defs(c1, c2, glow):
    return f'''<defs>
<linearGradient id="bg" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="{c1}"/><stop offset="1" stop-color="{c2}"/></linearGradient>
<radialGradient id="glow" cx=".78" cy=".12" r=".55"><stop offset="0" stop-color="{glow}" stop-opacity=".55"/><stop offset="1" stop-color="{glow}" stop-opacity="0"/></radialGradient>
<radialGradient id="vignette" cx=".5" cy=".45" r=".75"><stop offset=".55" stop-color="#000" stop-opacity="0"/><stop offset="1" stop-color="#000" stop-opacity=".45"/></radialGradient>
<radialGradient id="scrim" cx=".5" cy=".5" r=".5"><stop offset="0" stop-color="#000" stop-opacity=".32"/><stop offset="1" stop-color="#000" stop-opacity="0"/></radialGradient>
<filter id="blur" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="28"/></filter>
<filter id="soft" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="6"/></filter>
<filter id="shadow" x="-10%" y="-20%" width="120%" height="150%"><feDropShadow dx="0" dy="5" stdDeviation="6" flood-color="#000" flood-opacity=".45"/></filter>
<filter id="grain"><feTurbulence type="fractalNoise" baseFrequency=".85" numOctaves="2" seed="7"/><feColorMatrix values="0 0 0 0 1  0 0 0 0 1  0 0 0 0 1  0 0 0 .55 0"/></filter>
</defs>'''


def background():
    return ('<rect width="800" height="500" fill="url(#bg)"/>'
            '<rect width="800" height="500" fill="url(#glow)"/>'
            '<circle cx="90" cy="430" r="150" fill="#fff" opacity=".10" filter="url(#blur)"/>'
            '<circle cx="690" cy="110" r="120" fill="#fff" opacity=".10" filter="url(#blur)"/>')


def finish():
    return ('<rect width="800" height="500" fill="url(#vignette)"/>'
            '<rect width="800" height="500" filter="url(#grain)" opacity=".07"/>')


def stars(n, seed, y_max=260, color="#fff"):
    rnd = random.Random(seed)
    out = []
    for _ in range(n):
        x, y = rnd.uniform(10, 790), rnd.uniform(10, y_max)
        r = rnd.choice([1, 1.3, 1.8, 2.4])
        out.append(f'<circle cx="{x:.0f}" cy="{y:.0f}" r="{r}" fill="{color}" opacity="{rnd.uniform(.4, .95):.2f}"/>')
    return "".join(out)


def snow(n, seed):
    rnd = random.Random(seed)
    return "".join(f'<circle cx="{rnd.uniform(0, 800):.0f}" cy="{rnd.uniform(0, 500):.0f}" r="{rnd.uniform(1.5, 4):.1f}" '
                   f'fill="#fff" opacity="{rnd.uniform(.35, .8):.2f}"/>' for _ in range(n))


def panorama(base, color, opacity=1.0, windows=None):
    """Sylwetka Wzgórza Tumskiego: wieża zamkowa, katedra z dwiema wieżami i kopułą."""
    b = base
    d = (f"M0 {b} L0 {b-22} Q90 {b-40} 170 {b-46} L200 {b-50} "
         f"L200 {b-120} L212 {b-150} L224 {b-120} L224 {b-58} "                      # wieża zamkowa
         f"L290 {b-60} L290 {b-120} L300 {b-120} L300 {b-190} L311 {b-232} L322 {b-190} L322 {b-120} "  # wieża 1
         f"L352 {b-120} L352 {b-150} Q385 {b-205} 418 {b-150} L418 {b-120} "        # kopuła
         f"L448 {b-120} L448 {b-190} L459 {b-232} L470 {b-190} L470 {b-120} L480 {b-120} L480 {b-64} "  # wieża 2
         f"Q600 {b-70} 680 {b-50} Q750 {b-40} 800 {b-30} L800 500 L0 500 Z")
    svg = f'<path d="{d}" fill="{color}" opacity="{opacity}"/>'
    if windows:
        for x, y in [(306, b-170), (455, b-170), (370, b-140), (395, b-140), (206, b-100), (330, b-95), (430, b-95)]:
            svg += f'<rect x="{x}" y="{y}" width="8" height="14" rx="4" fill="{windows}" opacity=".9"/>'
    return svg


def gear(cx, cy, r, teeth, color, opacity):
    pts = []
    for i in range(teeth * 2):
        a = math.pi * i / teeth
        rr = r if i % 2 == 0 else r * .82
        for da in (-.18, .18):
            pts.append(f"{cx + rr * math.cos(a + da * math.pi / teeth * 2):.1f},{cy + rr * math.sin(a + da * math.pi / teeth * 2):.1f}")
    return (f'<g opacity="{opacity}"><polygon points="{" ".join(pts)}" fill="{color}"/>'
            f'<circle cx="{cx}" cy="{cy}" r="{r * .35:.0f}" fill="url(#bg)"/></g>')


def paw(x, y, s, color, opacity, rot=0):
    return (f'<g transform="translate({x} {y}) rotate({rot}) scale({s})" fill="{color}" opacity="{opacity}">'
            '<ellipse cx="0" cy="14" rx="20" ry="16"/><ellipse cx="-20" cy="-10" rx="7" ry="10"/>'
            '<ellipse cx="-7" cy="-20" rx="7" ry="10"/><ellipse cx="7" cy="-20" rx="7" ry="10"/>'
            '<ellipse cx="20" cy="-10" rx="7" ry="10"/></g>')


def heart(x, y, s, color, opacity):
    return (f'<path transform="translate({x} {y}) scale({s})" d="M0 12 C-24 -6 -14 -26 0 -14 C14 -26 24 -6 0 12 Z" '
            f'fill="{color}" opacity="{opacity}"/>')


def firework(cx, cy, r, color):
    out = [f'<circle cx="{cx}" cy="{cy}" r="{r * .9:.0f}" fill="{color}" opacity=".18" filter="url(#blur)"/>']
    for i in range(18):
        a = 2 * math.pi * i / 18
        x1, y1 = cx + r * .25 * math.cos(a), cy + r * .25 * math.sin(a)
        x2, y2 = cx + r * math.cos(a), cy + r * math.sin(a)
        out.append(f'<line x1="{x1:.0f}" y1="{y1:.0f}" x2="{x2:.0f}" y2="{y2:.0f}" stroke="{color}" stroke-width="3" stroke-linecap="round" opacity=".85"/>')
        out.append(f'<circle cx="{x2:.0f}" cy="{y2:.0f}" r="3.5" fill="{color}"/>')
    return "".join(out)


def die(x, y, s, rot, pips, color="#fff", pip="#3d2b1f"):
    pos = {1: [(0, 0)], 2: [(-1, -1), (1, 1)], 3: [(-1, -1), (0, 0), (1, 1)],
           4: [(-1, -1), (1, -1), (-1, 1), (1, 1)], 5: [(-1, -1), (1, -1), (0, 0), (-1, 1), (1, 1)],
           6: [(-1, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (1, 1)]}[pips]
    p = "".join(f'<circle cx="{px * 14}" cy="{py * 14}" r="5.5" fill="{pip}"/>' for px, py in pos)
    return (f'<g transform="translate({x} {y}) rotate({rot}) scale({s})" filter="url(#shadow)">'
            f'<rect x="-30" y="-30" width="60" height="60" rx="12" fill="{color}"/>{p}</g>')


def meeple(x, y, s, color):
    return (f'<path transform="translate({x} {y}) scale({s})" fill="{color}" filter="url(#shadow)" '
            'd="M0 -40 C10 -40 14 -32 14 -26 C14 -20 10 -16 8 -14 L30 -6 C38 -3 38 8 28 8 L16 8 L26 36 L6 36 L0 22 L-6 36 L-26 36 L-16 8 L-28 8 C-38 8 -38 -3 -30 -6 L-8 -14 C-10 -16 -14 -20 -14 -26 C-14 -32 -10 -40 0 -40 Z"/>')


# ---------------------------------------------------------------- sceny tematyczne
def scene_jarmark():
    out = [snow(45, 1)]
    for k, (y0, sag) in enumerate([(22, 55), (60, 45)]):
        out.append(f'<path d="M-10 {y0} Q400 {y0 + sag * 2} 810 {y0}" stroke="#2a0710" stroke-width="2.5" fill="none" opacity=".7"/>')
        for i in range(1, 22):
            t = i / 22
            x = (1 - t) ** 2 * -10 + 2 * (1 - t) * t * 400 + t ** 2 * 810
            y = (1 - t) ** 2 * y0 + 2 * (1 - t) * t * (y0 + sag * 2) + t ** 2 * y0
            c = ["#ffd54f", "#ff8a65", "#aed581", "#fff8e1"][(i + k) % 4]
            out.append(f'<circle cx="{x:.0f}" cy="{y + 9:.0f}" r="13" fill="{c}" opacity=".35" filter="url(#soft)"/>'
                       f'<circle cx="{x:.0f}" cy="{y + 9:.0f}" r="5.5" fill="{c}"/>')
    for x0 in (-30, 250, 530):                     # budki jarmarczne z pasiastymi daszkami
        out.append(f'<rect x="{x0 + 20}" y="420" width="260" height="90" fill="#3a0610"/>')
        for j in range(8):
            fill = "#f5c242" if j % 2 == 0 else "#fff3e0"
            out.append(f'<path d="M{x0 + j * 37.5} 425 L{x0 + 150} 370 L{x0 + (j + 1) * 37.5} 425 Z" fill="{fill}" opacity=".95"/>')
        out.append(f'<path d="M{x0} 425 Q{x0 + 18.75} 445 {x0 + 37.5} 425 ' + " ".join(
            f'Q{x0 + 37.5 * j + 18.75} 445 {x0 + 37.5 * (j + 1)} 425' for j in range(1, 8)) + '" fill="#c62828"/>')
        out.append(f'<rect x="{x0 + 60}" y="455" width="180" height="16" rx="4" fill="#ffd54f" opacity=".35" filter="url(#soft)"/>')
    return "".join(out)


def scene_bieg():
    out = ['<circle cx="640" cy="105" r="60" fill="#fff6c8" opacity=".85"/>',
           '<circle cx="640" cy="105" r="110" fill="#fff6c8" opacity=".35" filter="url(#blur)"/>',
           panorama(430, "#083a5a", .55), snow(30, 2)]
    for i, (y, op) in enumerate([(420, .55), (445, .7), (470, .85)]):
        out.append(f'<path d="M0 {y} Q100 {y - 14} 200 {y} T400 {y} T600 {y} T800 {y} L800 500 L0 500 Z" fill="#0b5584" opacity="{op}"/>')
        out.append(f'<path d="M30 {y + 12} q40 -10 80 0 M330 {y + 16} q40 -10 80 0 M600 {y + 10} q40 -10 80 0" stroke="#bfe9ff" stroke-width="3" fill="none" stroke-linecap="round" opacity=".6"/>')
    for k in range(3):                              # tor biegu
        out.append(f'<path d="M-20 {300 + k * 22} Q260 {250 + k * 22} 820 {330 + k * 22}" stroke="#fff" stroke-width="3" stroke-dasharray="18 14" fill="none" opacity=".25"/>')
    return "".join(out)


def scene_robotyka():
    out = [gear(110, 420, 120, 12, "#0f4a33", .35), gear(700, 90, 90, 10, "#0f4a33", .3), gear(600, 440, 55, 8, "#0f4a33", .35)]
    for path in ["M0 120 L120 120 L160 160 L260 160", "M800 300 L690 300 L650 340 L540 340", "M0 330 L70 330 L100 300 L200 300"]:
        out.append(f'<path d="{path}" stroke="#d9fbe8" stroke-width="3" fill="none" opacity=".45"/>')
        end = path.split("L")[-1].split()          # ostatni punkt ścieżki
        out.append(f'<circle cx="{end[0]}" cy="{end[1]}" r="7" fill="#d9fbe8" opacity=".8"/>')
    # przyjazny robot w prawym dolnym rogu
    out.append('<g transform="translate(690 395)" filter="url(#shadow)">'
               '<line x1="0" y1="-78" x2="0" y2="-55" stroke="#1a3060" stroke-width="5"/><circle cx="0" cy="-82" r="8" fill="#ef702f"/>'
               '<rect x="-52" y="-56" width="104" height="80" rx="20" fill="#e8fff2"/>'
               '<circle cx="-20" cy="-18" r="11" fill="#1a3060"/><circle cx="20" cy="-18" r="11" fill="#1a3060"/>'
               '<circle cx="-17" cy="-21" r="3.5" fill="#fff"/><circle cx="23" cy="-21" r="3.5" fill="#fff"/>'
               '<path d="M-18 6 Q0 18 18 6" stroke="#1a3060" stroke-width="5" fill="none" stroke-linecap="round"/>'
               '<rect x="-38" y="30" width="76" height="60" rx="14" fill="#c9f2dc"/></g>')
    return "".join(out)


def scene_schronisko():
    out = []
    for x, y, s, r in [(90, 420, 2.2, -20), (190, 470, 1.4, 10), (720, 410, 2.0, 15), (620, 470, 1.3, -10), (700, 90, 1.5, 25), (90, 90, 1.2, -25)]:
        out.append(paw(x, y, s, "#fff", .22, r))
    for x, y, s in [(400, 455, 2.2), (300, 440, 1.1), (500, 440, 1.1)]:
        out.append(heart(x, y, s, "#ffe0e6", .85))
    return "".join(out)


def scene_mecz():
    out = []
    for i in range(7):                              # pasy murawy w perspektywie
        x0, x1 = -400 + i * 230, -400 + (i + 1) * 230
        out.append(f'<path d="M{400 + (x0 - 400) * .35:.0f} 300 L{400 + (x1 - 400) * .35:.0f} 300 L{x1 + 200} 500 L{x0 + 200} 500 Z" '
                   f'fill="{"#3fb766" if i % 2 else "#2a8a4a"}" opacity=".55"/>')
    out.append('<path d="M0 300 L800 300" stroke="#fff" stroke-width="3" opacity=".6"/>')
    out.append('<ellipse cx="400" cy="470" rx="190" ry="45" stroke="#fff" stroke-width="3" fill="none" opacity=".6"/>')
    for x, flip in ((70, 1), (730, -1)):            # maszty oświetleniowe
        out.append(f'<path d="M{x} 300 L{x} 70" stroke="#0a2a14" stroke-width="8"/>'
                   f'<rect x="{x - 34}" y="40" width="68" height="34" rx="6" fill="#0a2a14"/>'
                   f'<path d="M{x - 30} 74 L{x + 260 * flip} 300 L{x + 120 * flip} 300 Z" fill="#fff" opacity=".10"/>')
        for k in range(3):
            out.append(f'<circle cx="{x - 20 + k * 20}" cy="57" r="7" fill="#fffde0"/><circle cx="{x - 20 + k * 20}" cy="57" r="16" fill="#fffde0" opacity=".4" filter="url(#soft)"/>')
    out.append('<g transform="translate(640 430)" filter="url(#shadow)"><circle r="34" fill="#fff"/>'
               '<path d="M0 -12 L11 -4 L7 10 L-7 10 L-11 -4 Z" fill="#1d1d1d"/>'
               '<path d="M0 -12 L0 -34 M11 -4 L32 -11 M7 10 L20 28 M-7 10 L-20 28 M-11 -4 L-32 -11" stroke="#1d1d1d" stroke-width="3"/></g>')
    return "".join(out)


def scene_wyklad():
    rnd = random.Random(3)
    nodes = [(rnd.uniform(30, 230), rnd.uniform(40, 460)) for _ in range(9)] + [(rnd.uniform(570, 770), rnd.uniform(40, 460)) for _ in range(9)]
    out = []
    for i, (x1, y1) in enumerate(nodes):
        for x2, y2 in nodes[i + 1:i + 4]:
            if abs(x1 - x2) < 260:
                out.append(f'<line x1="{x1:.0f}" y1="{y1:.0f}" x2="{x2:.0f}" y2="{y2:.0f}" stroke="#bad0ff" stroke-width="1.5" opacity=".35"/>')
    for x, y in nodes:
        out.append(f'<circle cx="{x:.0f}" cy="{y:.0f}" r="7" fill="#bad0ff" opacity=".8"/><circle cx="{x:.0f}" cy="{y:.0f}" r="16" fill="#bad0ff" opacity=".25" filter="url(#soft)"/>')
    out.append('<path d="M0 440 L250 440 L280 440 L300 400 L325 480 L350 380 L372 460 L392 440 L800 440" stroke="#ef702f" stroke-width="5" fill="none" stroke-linejoin="round"/>')
    out.append('<path d="M0 440 L250 440 L280 440 L300 400 L325 480 L350 380 L372 460 L392 440 L800 440" stroke="#ef702f" stroke-width="14" fill="none" opacity=".3" filter="url(#soft)"/>')
    return "".join(out)


def scene_koledy():
    out = [stars(90, 4, 300), '<circle cx="660" cy="90" r="42" fill="#fff4cf"/><circle cx="676" cy="80" r="40" fill="url(#bg)"/>',
           '<circle cx="660" cy="90" r="110" fill="#fff4cf" opacity=".25" filter="url(#blur)"/>',
           '<ellipse cx="385" cy="420" rx="260" ry="90" fill="#f5c242" opacity=".18" filter="url(#blur)"/>',
           panorama(510, "#10062a", 1, windows="#f5c242")]
    for x, y, s in [(70, 120, 1.1), (150, 70, .85), (700, 300, .9), (740, 210, .7)]:
        out.append(f'<g transform="translate({x} {y}) scale({s})" fill="#f5c242" opacity=".8"><ellipse cx="0" cy="22" rx="11" ry="8" transform="rotate(-20 0 22)"/>'
                   '<rect x="8" y="-20" width="4" height="42"/><path d="M12 -20 Q30 -12 26 4 Q22 -6 12 -6 Z"/></g>')
    return "".join(out)


def scene_spektakl():
    out = ['<path d="M400 -20 L250 500 L550 500 Z" fill="#ffe9a8" opacity=".22" filter="url(#soft)"/>',
           '<ellipse cx="400" cy="470" rx="200" ry="40" fill="#ffe9a8" opacity=".35" filter="url(#blur)"/>',
           '<rect x="0" y="455" width="800" height="45" fill="#2a0b3f" opacity=".7"/>', stars(25, 5, 200, "#ffe9a8")]
    for side in (0, 1):                             # kurtyny
        folds = []
        for i in range(5):
            x = i * 34 if side == 0 else 800 - i * 34
            folds.append(f'<path d="M{x} -10 Q{x + (17 if side == 0 else -17)} 250 {x + (8 if side == 0 else -8)} 510" stroke="#5a0f1c" stroke-width="10" fill="none" opacity=".5"/>')
        if side == 0:
            out.append('<path d="M0 0 L175 0 Q120 220 95 510 L0 510 Z" fill="#b3122e"/>' + "".join(folds))
        else:
            out.append('<path d="M800 0 L625 0 Q680 220 705 510 L800 510 Z" fill="#b3122e"/>' + "".join(folds))
    out.append('<path d="M0 0 L800 0 L800 46 Q700 70 600 46 Q500 70 400 46 Q300 70 200 46 Q100 70 0 46 Z" fill="#8e0e24"/>')
    out.append('<path d="M0 46 Q100 70 200 46 Q300 70 400 46 Q500 70 600 46 Q700 70 800 46" stroke="#f5c242" stroke-width="4" fill="none"/>')
    return "".join(out)


def scene_sylwester():
    out = [stars(70, 6, 330), firework(150, 120, 80, "#f5c242"), firework(640, 100, 95, "#ff8a65"),
           firework(720, 300, 45, "#f48fb1"), firework(70, 300, 40, "#bad0ff"),
           '<rect x="0" y="455" width="800" height="45" fill="#0b1a40"/>', panorama(470, "#030716", 1, windows="#f5c242")]
    return "".join(out)


def scene_esport():
    out = ['<rect x="0" y="300" width="800" height="200" fill="#0b0420" opacity=".55"/>',
           '<ellipse cx="400" cy="300" rx="420" ry="30" fill="#ff8a3d" opacity=".55" filter="url(#blur)"/>']
    for i in range(-10, 11):                        # siatka w perspektywie
        out.append(f'<line x1="{400 + i * 18}" y1="300" x2="{400 + i * 110}" y2="500" stroke="#43e6ff" stroke-width="1.5" opacity=".45"/>')
    for k, y in enumerate([308, 322, 342, 370, 410, 465]):
        out.append(f'<line x1="0" y1="{y}" x2="800" y2="{y}" stroke="#43e6ff" stroke-width="1.5" opacity="{.25 + k * .06:.2f}"/>')
    for x, y, shape in [(90, 90, "tri"), (710, 90, "circ"), (70, 250, "x"), (730, 250, "sq")]:
        style = 'stroke="#43e6ff" stroke-width="5" fill="none" opacity=".75"'
        if shape == "tri": out.append(f'<path d="M{x} {y - 22} L{x + 22} {y + 16} L{x - 22} {y + 16} Z" {style}/>')
        if shape == "circ": out.append(f'<circle cx="{x}" cy="{y}" r="20" {style}/>')
        if shape == "x": out.append(f'<path d="M{x - 16} {y - 16} L{x + 16} {y + 16} M{x + 16} {y - 16} L{x - 16} {y + 16}" {style}/>')
        if shape == "sq": out.append(f'<rect x="{x - 18}" y="{y - 18}" width="36" height="36" rx="4" {style}/>')
    return "".join(out)


def scene_planszowki():
    out = []
    for row in range(3):                            # heksagonalne pola planszy
        for col in range(12):
            cx, cy = col * 78 + (39 if row % 2 else 0) - 20, 420 + row * 45
            pts = " ".join(f"{cx + 44 * math.cos(math.pi / 3 * k + math.pi / 6):.0f},{cy + 44 * math.sin(math.pi / 3 * k + math.pi / 6):.0f}" for k in range(6))
            fill = ["#d98b3a", "#7aa35a", "#c9a227", "#8c5a3c"][(row * 3 + col) % 4]
            out.append(f'<polygon points="{pts}" fill="{fill}" stroke="#3d2b1f" stroke-width="4" opacity=".75"/>')
    out += [die(110, 150, 1.3, -14, 5), die(700, 160, 1.1, 18, 3), die(640, 400, 1.0, -8, 6, "#f5c242"),
            meeple(160, 400, 1.3, "#e53935"), meeple(250, 420, 1.0, "#1e88e5"), meeple(560, 410, 1.1, "#fff3e0")]
    return "".join(out)


def scene_pierwsza_pomoc():
    out = ['<g opacity=".12" fill="#fff"><rect x="560" y="20" width="70" height="210"/><rect x="490" y="90" width="210" height="70"/></g>',
           '<path d="M0 430 L230 430 L260 430 L285 380 L315 480 L345 360 L370 450 L392 430 L800 430" stroke="#fff" stroke-width="6" fill="none" stroke-linejoin="round"/>',
           '<path d="M0 430 L230 430 L260 430 L285 380 L315 480 L345 360 L370 450 L392 430 L800 430" stroke="#fff" stroke-width="18" fill="none" opacity=".25" filter="url(#soft)"/>',
           heart(120, 130, 2.4, "#fff", .25), heart(690, 400, 1.6, "#fff", .3)]
    out.append('<g transform="translate(120 400)" filter="url(#shadow)"><rect x="-50" y="-34" width="100" height="72" rx="12" fill="#fff"/>'
               '<rect x="-20" y="-48" width="40" height="18" rx="6" fill="none" stroke="#fff" stroke-width="6"/>'
               '<rect x="-7" y="-20" width="14" height="44" fill="#c62828"/><rect x="-22" y="-5" width="44" height="14" fill="#c62828"/></g>')
    return "".join(out)


def scene_rock():
    out = []
    for x, c in [(150, "#ef702f"), (400, "#9c27b0"), (650, "#ef702f")]:
        out.append(f'<path d="M{x} -10 L{x - 170} 500 L{x + 170} 500 Z" fill="{c}" opacity=".16"/>')
        out.append(f'<circle cx="{x}" cy="0" r="40" fill="{c}" opacity=".6" filter="url(#soft)"/>')
    for x in (30, 650):                             # kolumny głośnikowe
        out.append(f'<rect x="{x}" y="300" width="120" height="200" rx="8" fill="#111" stroke="#2c2c2c" stroke-width="4"/>'
                   f'<circle cx="{x + 60}" cy="350" r="26" fill="#2b2b2b" stroke="#444" stroke-width="5"/>'
                   f'<circle cx="{x + 60}" cy="435" r="40" fill="#2b2b2b" stroke="#444" stroke-width="6"/>')
    rnd = random.Random(8)
    crowd = "M150 500 " + " ".join(f"Q{150 + i * 25 + 12} {rnd.uniform(420, 455):.0f} {150 + (i + 1) * 25} {rnd.uniform(460, 475):.0f}" for i in range(20)) + " L650 500 Z"
    out.append(f'<path d="{crowd}" fill="#050505"/>')
    for x in (230, 330, 470, 560):                  # ręce w górze
        out.append(f'<path d="M{x} 470 L{x + 8} 410" stroke="#050505" stroke-width="12" stroke-linecap="round"/>')
    out.append('<path transform="translate(330 -20) scale(.6)" d="M690 60 L650 150 L680 150 L655 230 L730 120 L698 120 L725 60 Z" fill="#f5c242" filter="url(#shadow)"/>')
    return "".join(out)


def scene_placeholder():
    return ('<g transform="translate(400 210)" opacity=".16" fill="none" stroke="#fff" stroke-width="14" stroke-linejoin="round">'
            '<rect x="-120" y="-100" width="240" height="210" rx="26"/><path d="M-120 -40 L120 -40 M-60 -130 L-60 -80 M60 -130 L60 -80"/></g>'
            + stars(40, 9, 240) + panorama(500, "#0f1e3f", .9))


# ---------------------------------------------------------------- tekst
def text_block(kicker, lines, pill, pill_color, kicker_color):
    longest = max(len(l) for l in lines)
    size = min(64, int(700 / (longest * .74)))
    gap = size * 1.08
    total = gap * (len(lines) - 1)
    first_y = 238 - total / 2
    out = [f'<ellipse cx="400" cy="{238 - size * .3:.0f}" rx="380" ry="{120 + total / 2:.0f}" fill="url(#scrim)"/>']
    out.append(f'<text x="400" y="{first_y - size - 6:.0f}" text-anchor="middle" font-family="{FONT_TEXT}" font-weight="700" '
               f'font-size="19" letter-spacing="5" fill="{kicker_color}" filter="url(#shadow)">{kicker}</text>')
    for i, line in enumerate(lines):
        out.append(f'<text x="400" y="{first_y + i * gap:.0f}" text-anchor="middle" font-family="{FONT_TITLE}" font-weight="900" '
                   f'font-size="{size}" fill="#fff" filter="url(#shadow)">{line}</text>')
    pill_w = max(220, len(pill) * 13 + 70)
    py = first_y + total + 46
    text_color = "#1a3060" if pill_color.lower() in ("#f5c242", "#ffffff") else "#fff"
    out.append(f'<g filter="url(#shadow)"><rect x="{400 - pill_w / 2:.0f}" y="{py:.0f}" width="{pill_w}" height="46" rx="23" fill="{pill_color}"/>'
               f'<text x="400" y="{py + 31:.0f}" text-anchor="middle" font-family="{FONT_TEXT}" font-weight="700" font-size="22" fill="{text_color}">{pill}</text></g>')
    return "".join(out)


POSTERS = [
    # plik, gradient, światło, scena, nadtytuł, tytuł, podtytuł, kolor pigułki, kolor nadtytułu
    ("posters/jarmark.svg", "#4a0712", "#c2412f", "#ffd54f", scene_jarmark, "KULTURA · PŁOCK", ["JARMARK", "BOŻONARODZENIOWY"], "Stary Rynek", "#f5c242", "#ffe08a"),
    ("posters/bieg.svg", "#08436a", "#3fb0e0", "#fff6c8", scene_bieg, "SPORT · PŁOCK", ["BIEG", "MIKOŁAJKOWY"], "5 km nad Wisłą", "#c0561f", "#fff6c8"),
    ("posters/robotyka.svg", "#1b5e43", "#7fd0a0", "#e8fff2", scene_robotyka, "DLA DZIECI · PŁOCK", ["WARSZTATY", "ROBOTYKI"], "dla dzieci 7–12 lat", "#1a3060", "#e8fff2"),
    ("posters/schronisko.svg", "#7d1230", "#f07c8a", "#ffe0e6", scene_schronisko, "CHARYTATYWNE · PŁOCK", ["ZBIÓRKA DLA", "SCHRONISKA"], "pomóż zwierzakom", "#1a3060", "#ffe0e6"),
    ("posters/mecz.svg", "#072e16", "#2f9e4f", "#fffde0", scene_mecz, "SPORT · PŁOCK", ["MECZ", "CHARYTATYWNY"], "Gramy dla Hospicjum", "#e53935", "#fffde0"),
    ("posters/wyklad.svg", "#0f1838", "#465e94", "#bad0ff", scene_wyklad, "NAUKA · PŁOCK", ["AI W MEDYCYNIE"], "wykład otwarty", "#c0561f", "#bad0ff"),
    ("posters/koledy.svg", "#160a38", "#5b2a86", "#fff4cf", scene_koledy, "KULTURA · PŁOCK", ["KONCERT KOLĘD"], "Bazylika Katedralna", "#f5c242", "#ffe08a"),
    ("posters/spektakl.svg", "#2e0f4a", "#a24dbb", "#ffe9a8", scene_spektakl, "DLA DZIECI · PŁOCK", ["OPOWIEŚĆ", "WIGILIJNA"], "spektakl rodzinny", "#f5c242", "#ffe9a8"),
    ("posters/sylwester.svg", "#030716", "#1a3060", "#bad0ff", scene_sylwester, "KULTURA · PŁOCK", ["SYLWESTER POD", "GWIAZDAMI"], "Wzgórze Tumskie", "#f5c242", "#ffe08a"),
    ("posters/esport.svg", "#160c33", "#6a1f7a", "#ff8a3d", scene_esport, "STUDENCKIE · PŁOCK", ["TURNIEJ", "E-SPORTOWY"], "drużyny 5 na 5", "#c0561f", "#9ff3ff"),
    ("posters/planszowki.svg", "#3d2b1f", "#b5652f", "#ffe0a3", scene_planszowki, "STUDENCKIE · PŁOCK", ["WIECZÓR", "PLANSZÓWEK"], "klub studencki", "#f5c242", "#ffe0a3"),
    ("posters/pierwsza-pomoc.svg", "#6e0000", "#e53935", "#ffffff", scene_pierwsza_pomoc, "NAUKA · PŁOCK", ["PIERWSZA POMOC"], "warsztaty z ratownikami", "#ffffff", "#ffe0e0"),
    ("posters/rock.svg", "#0a0a0a", "#3a3a3a", "#ef702f", scene_rock, "KULTURA · PŁOCK", ["KONCERT ROCKOWY"], "zespoły z Mazowsza", "#c0561f", "#ffb380"),
    ("img/posters/placeholder.svg", "#1a3060", "#5f78b0", "#bad0ff", scene_placeholder, "WYDARZENIE W PŁOCKU", ["COGDZIEPŁOCK"], "plakat wkrótce", "#c0561f", "#bad0ff"),
]


def build(entry):
    path, c1, c2, glow, scene, kicker, lines, pill, pill_color, kicker_color = entry
    svg = (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} {H}" width="{W}" height="{H}">'
           + defs(c1, c2, glow) + background() + scene() + finish()
           + text_block(kicker, lines, pill, pill_color, kicker_color) + "</svg>\n")
    with open(os.path.join(ROOT, path), "w", encoding="utf-8") as f:
        f.write(svg)
    return path


if __name__ == "__main__":
    for e in POSTERS:
        print("zapisano", build(e))
