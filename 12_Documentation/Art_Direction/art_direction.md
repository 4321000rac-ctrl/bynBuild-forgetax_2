# Art Direction — Working title: EMBERTITHE

Style: Dark Fantasy + Medieval Blacksmith + Roguelite. Realistic PBR, stylised-realism proportions. Never mix cartoon with realistic.

## 1. Palette (see palette.json)
**Primary**
| Name | Hex | Use |
|---|---|---|
| Soot Black | #14110F | Backgrounds, deepest shadow |
| Charcoal | #1F1A17 | Panels, ceiling |
| Cave Brown | #3B2E25 | Stone, wood |
| Iron Grey | #5E5A57 | Metal base |
| Furnace Orange | #E8782A | Key light, primary accent |
| Ember | #FF9A3C | Sparks, highlights |
| Old Gold | #D9A441 | Value, currency, titles |
| Parchment | #D8C7A5 | Body text |
**Secondary**
| Name | Hex | Use |
|---|---|---|
| Blood Red | #B3262E | Damage, break, danger |
| Arcane Blue | #3E7BC4 | Relics, runes |
| Rune Cyan | #5FD0E0 | Rune glow, rare |
| Verdant | #6FA05A | Success |
| Bone | #E9E1CF | Dragon teeth, highlights |

Rule: 70% neutrals (browns/charcoal), 20% orange firelight, 10% red/blue magic accents.

## 2. Materials (URP Lit, metallic/smoothness workflow)
| Material | Albedo | Metallic | Smoothness | Notes |
|---|---|---|---|---|
| Worn iron | 0.30-0.38 grey | 1.0 | 0.35-0.55 | Scratches via roughness map |
| Polished blade steel | 0.55-0.65 | 1.0 | 0.75-0.9 | Edge highlight |
| Stone | brown-grey | 0 | 0.15-0.3 | Normal-heavy |
| Wood | dark brown | 0 | 0.2-0.35 | Soot darkened |
| Leather/cloth | dark | 0 | 0.1-0.25 | |
| Gold | 0.8, 0.6, 0.2 | 1.0 | 0.6-0.8 | |
| Dragon skin | desaturated dark green/brown | 0 | 0.3-0.5 | Subsurface faked by tint |
| Rune emission | blue/cyan HDR | - | - | Intensity 2-4 (bloom) |

## 3. Lighting
- Mixed lighting: baked lightmaps + 1 real-time directional (dim) + 2 max real-time points (furnace flicker).
- Key: furnace orange (#E8782A, ~2200K feel) from camera-left/back. Fill: cold blue-grey ambient, very low.
- Light flicker: noise 6-10 Hz, +-15% intensity.
- Reflection probes: 1 baked per room. Light probes around anvil/sword.
- Post (URP Volume, mobile-light): Bloom (threshold 1.0, intensity 0.6), Vignette 0.3, Color adjust (contrast +10), no SSAO/DoF on low tier.
- Fog: exponential, dark brown (#1A1411), dragon room denser.

## 4. Typography
- Titles/logo: a blackletter-leaning serif, e.g. **Cinzel Decorative** or **Uncial Antiqua** (OFL licence).
- Headings: **Cinzel** (OFL).
- Body/numbers: **Alegreya Sans** or **Roboto Condensed** (OFL/Apache) for legible stats.
- Arabic UI (if Arabic language is added): **Amiri** / **Noto Naskh Arabic** (OFL).
- Min text size on mobile: 14 sp body, 18 sp key numbers.

## 5. UI style
Forged-iron panels with riveted edges, subtle parchment/dark-leather inner fill, gold 1-2px trim, ember glow on active elements. Corner radius 4-6 px (hard-edged feel). Buttons: 48dp minimum touch target (prefer 56dp). Safe area margin 24dp. Keep the center of the screen free for the anvil/sword.
States: normal (iron) / pressed (darker + inset) / disabled (desaturated 50%) / active (orange glow).

## 6. Icon style
64x64 grid, 4px rounded strokes, single-colour glyphs (Parchment default, Ember when active), no gradients, optical padding 6px. See 06_UI/Icons.

## 7. Model quality standards (mobile)
| Asset | LOD0 tris | LOD1 | LOD2 | Texture |
|---|---|---|---|---|
| Hero sword | 6,000 | 3,000 | 1,200 | 1024 (BC, N, MRO packed) |
| Hammer | 3,000 | 1,500 | - | 1024 |
| Anvil | 5,000 | 2,500 | - | 1024 |
| Relic (hero) | 3,000 | 1,500 | 600 | 512-1024 |
| Relic machine | 20,000 | 10,000 | - | 2048 atlas |
| Dragon | 30,000 | 15,000 | 6,000 | 2048 |
| Props | 300-2,000 | - | - | shared 1024 atlas |
| Room shell | 15,000 total | - | - | tileable 512-1024 |
Pack Metallic (R) / Occlusion (G) / Smoothness (A) per Unity convention. Compress ASTC 6x6 (Android). Pivots: swords at grip centre; hammer at handle base; props at base centre.

## 7b. Animation standards
30 fps, root at origin, clip names `Category_Name` (e.g. `Hammer_Swing`). Hammer swing: anticipation 8f, strike 3f, hold/impact 2f, recovery 10f. UI transitions 0.15-0.3s ease-out. Hit-stop 40-60ms on impact.

## 8. Readability on mobile
Sparks/emission should read at 6-inch screens; limit simultaneous particles to <= 300 total, overdraw-safe additive sprites small.
