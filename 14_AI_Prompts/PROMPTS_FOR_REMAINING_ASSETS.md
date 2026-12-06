# Prompts for everything that was NOT produced here
Use with: Meshy / Tripo / Rodin (3D), Blender (rig/animation), Midjourney / Firefly / SDXL (concept & UI), ElevenLabs SFX / Suno / Stable Audio (audio), Figma (UI), Mixamo/Cascadeur (animation).
Always paste the STYLE HEADER first. Working title: EMBERTITHE (do not use "ForgeTax").

## STYLE HEADER
Dark fantasy medieval blacksmith roguelite, realistic PBR, stylised-realism proportions, worn scratched metal, ancient stone, warm orange furnace key light (#E8782A), deep soot shadows, muted brown/charcoal palette (#14110F #3B2E25 #5E5A57), subtle red (#B3262E) and blue (#3E7BC4) magic accents. Mobile Unity URP game asset. No cartoon look, no text, no watermark, no copyrighted characters.

## 3D MODEL PROMPT TEMPLATE
"[STYLE HEADER] Game-ready 3D model of [ASSET]. [SILHOUETTE/DETAILS]. Clean quad topology, target [TRIS] triangles LOD0, single 1024 texture set (Base Color, Normal OpenGL, Metallic/Roughness/AO), centered pivot at [PIVOT], neutral A/T-pose or rest pose, separate materials for [ZONES]. Export FBX, 1 unit = 1 metre."

## 01 ENVIRONMENT (Blender modular kit, 1024 tileable textures)
Pieces: stone wall (3 variants, 2m modules), stone floor, vaulted ceiling, wooden beam (2 lengths), arched entrance, furnace wall with large open hearth, weapon display wall, relic-machine alcove, dragon carvings (relief panels), storage nook, background arches.
Prompt: "[STYLE HEADER] Modular dungeon-forge kit, 2m wall/floor/ceiling modules, hand-chiselled dark stone, soot stains, iron brackets, wooden beams charred at the edges, ember-lit. Trim sheet + 2 tileable materials, <=15k tris for the whole room shell."
Props (each <=2k tris, one shared 1024 atlas): secondary anvil, tongs, small tools, metal buckets, coal baskets, firewood stack, water trough, iron barrels, wooden crates, shelves, chains (modular link), hooks, hanging tools, weapon racks, iron wall decorations, small clutter (rags, whetstone, bellows, gloves).
Atmosphere (Unity, not modelled): furnace flame flipbook, smoke, embers, dust motes, heat-distortion quad (use sparingly on mobile), baked fire reflection probe.

## 04 CAMERA REFERENCE (render in Blender/Unity)
Six views: gameplay (anvil lower-center, furnace left-back), close-up forging, sword presentation, relic machine, dragon presentation, cinematic menu. FOV 60 gameplay / 40 close-up. Keep bottom 25% and sides 12% UI-safe.

## 05 ANVIL + HAMMER
Anvil: "[STYLE HEADER] Heavy medieval iron anvil on a charred oak stump, chipped edges, hammer-impact dents on the face, horn and hardy hole, 5k tris, zones: face / body / stump."
Hammer: "[STYLE HEADER] First-person blacksmith forging hammer, square iron head with worn faces, oak handle with leather wrap, 3k tris, pivot at handle base, head and handle separate meshes."
Animation clips (Blender, 30fps, names): Hammer_Idle, Hammer_Prepare, Hammer_Swing, Hammer_Impact, Hammer_Recovery, Hammer_RepeatLoop, Hammer_Fast, Hammer_Frenzy.
Sword reaction clips: Sword_ImpactSmall, Sword_ImpactStrong, Sword_Vibrate, Sword_Damage, Sword_Crack, Sword_Break, Sword_Special.

## 06 NINE SWORDS (original designs; each its own mesh, 6k/3k/1.2k tris, 1024 texture, pivot at grip centre, length ~1.0 m)
1. SPLITBLADE: "Single-edge broadsword whose blade is split lengthwise into two parallel prongs with a gap that widens toward the tip, riveted bridge at the base, plain iron cross-guard, leather grip, disc pommel."
2. HOLY SWORD: "Straight longsword, polished white steel with gold inlay along the fuller, winged cross-guard, faint white-gold emissive line, round pommel with a small cross relief."
3. RUNEBLADE: "Dark blackened steel blade with carved rune channels filled with blue emissive material (emission map), angular guard, wire-wrapped grip, rune-engraved pommel."
4. DRAGONFANG: "Curved fang-shaped blade made of ivory-bone and dark steel, serrated spine, red glowing vein at the base, guard shaped like clawed talons, scaly leather grip."
5. SAWBLADE: "Heavy cleaver-like blade with a large saw-tooth edge on one side, rough industrial forged iron, bolted spine reinforcements, thick grip with rope wrap, ring pommel."
6. CITADEL SWORD: "Massive blade with a crenellated (castle battlement) cross-guard, miniature tower as pommel, stone-grey steel with masonry-like engravings, arrow-slit fuller."
7. FISHBLADE: "Blade shaped like a stylised fish: engraved scales, fin-shaped guard, tail-shaped pommel, teal-tinted steel, wet-metal smoothness."
8. WORLD TREE: "Blade of dark forged metal grown with wood-like branching ridges, root-like cross-guard wrapping around the base, leaf-shaped tip, soft green-teal emissive veins."
9. FUNERARY SWORD: "Ceremonial tarnished bronze sword, bandage-wrapped grip, ankh/skull-shaped pommel, engraved burial inscriptions (non-readable symbols), dull jade inlay."
Per sword also request: front/side/back/3-4 renders (turntable 2048px), icon 256px (transparent PNG), texture maps (BC, N, MRO, E), UVs, 10 condition textures (see SwordCondition.cs) or one crack-mask + one emission-mask.

## 07 CONDITION TEXTURES (Substance Painter or Photoshop)
Provide per sword: crack mask (R), edge-wear mask (G), heat-glow mask (B); Unity shader multiplies tint by state. Broken state: pre-cut two-piece model `_BrokenA/_BrokenB` with jagged break plane.

## 08 RELIC MACHINE
"[STYLE HEADER] Ancient mechanical offering machine: stone foundation block, iron frame arches, large rotating ring with engraved runes (separate mesh), central offering platform with claw-like clamps, gear cluster (3 separate gears), hanging chains (modular), glowing crystal core (emission), engraved symbols; 20k tris, 2048 atlas, every moving part a separate object with its pivot on its axis."
Clips: Machine_Idle (slow ring rotation + core pulse), Machine_Activate, Machine_Mechanical (gears), Machine_AcceptOffering (clamps close), Machine_Reward (core flash + platform rises), Machine_Shutdown.

## 09 RELICS (original designs; create 10 per category as needed)
Categories: ancient metal artifact, magical crystal, cursed object, dragon artifact, religious artifact, rune stone, enchanted jewelry, forgotten mechanical device, mysterious medieval object, rare magical object.
Prompt: "[STYLE HEADER] Small fantasy relic: [CATEGORY], unique silhouette readable at 128px, 3k tris, 512-1024 texture, floating-display pose, rarity glow [COMMON none / UNCOMMON green / RARE blue / EPIC purple / LEGENDARY gold]." Fill RelicData assets with your own names; do not copy original relic names.
Reward animation: Relic_Appear (scale 0->1 with overshoot, 0.6s), Relic_Idle (slow bob + rotate), Relic_Rarity_Burst.

## 10 DRAGON
"[STYLE HEADER] Ancient dark-fantasy dragon, massive muscular body, large head with swept horns, detailed scales (normal map), torn leathery wings, long tail, claws, sharp teeth with detailed mouth interior, glowing amber eyes, desaturated dark green-brown skin with ember-lit underside. 30k tris LOD0 /15k /6k, 2048 textures. Rig: spine, tail (6+ bones), wings (3 segments), jaw, eyes (look-at), fire emitter bone at mouth."
Clips: Dragon_IdleBreathe, Dragon_HeadMove, Dragon_LookAtPlayer, Dragon_EyeMove, Dragon_MouthOpen, Dragon_Roar, Dragon_FireBreath, Dragon_ReactAccept, Dragon_ReactReject, Dragon_Intro, Dragon_Special.
Environment: "Colossal ruined stone hall, broken pillars, gold hoard glints, lava glow, volumetric fog, dragon resting platform; cinematic wide composition for portrait/landscape phone."
Tribute/encounter UI-3D: offering plinth, requirement tablet, progress rune ring. Do NOT add combat systems unless you decide to.

## 14 FRENZY (visual only; VFX presets in Unity)
Particle recipes: charge = orange motes streaming into hammer head (20 particles, 1.2s); full = pulsing ring + red-orange rim glow; active = hammer head emissive 3.0, heat shimmer plane, screen-edge vignette orange (0.25), spark rate x2.

## 15 UI SCREENS (Figma, 1920x1080 landscape, 8px grid)
Prompt: "[STYLE HEADER] Mobile game UI kit: forged-iron panels with rivets, gold trim, parchment text, ember glow on active buttons. Screens: main menu (logo, New Game, Continue, Endless, Collection, Settings, Credits), HUD (sword name, value, condition, outcome-chance bar, Hammer button right, Stop button right-lower, Frenzy meter bottom-center, resources top-left, objective top-center), relic machine, relic selection/description/collection/reward, tribute requirement/progress/success/failure, pause, settings (audio/graphics/language), collection, victory, defeat, endless stats, loading. Min touch target 56dp. Use icons from 06_UI/Icons."
Fonts: Cinzel Decorative, Cinzel, Alegreya Sans (+ Amiri for Arabic).

## 17 UI ANIMATIONS (DOTween or Animator)
Button_Press (scale 0.94, 0.08s), Menu_Transition (slide+fade 0.25s), Screen_Transition (iron shutters, 0.4s), Reward_Popup (scale overshoot + glow), Notification (slide-down 0.3s), Progress_Fill (ease-out 0.5s).

## 18 VFX (Unity Particle System; build from these specs)
Sparks small: 12 particles, burst, lifetime 0.4s, speed 3-6, gravity 1, additive, orange. Sparks large: 30 particles, lifetime 0.8s, trails on. Metal impact: flash quad 0.08s + 8 shards. Smoke: 20 particles, alpha-blended, 3s, rising. Embers: 40 ambient, upward drift, noise module. Crack effect: dust puff + 6 chips. Break effect: 40 shards + shockwave ring + red flash. Relic activation: rune circle flipbook + cyan motes spiral. Rare reward: gold god-rays quad + 60 particles. Dragon fire: 80 particles cone, 1.5s, orange->red->black smoke. Keep total <= 300 live particles.

## 19 AUDIO (generate 44.1k WAV; names `SFX_Category_Name_##`)
Forge: hammer strike (heavy iron on iron, short ring-off), heavy strike (+ low thud), metal impact, metal vibration (sustained shimmer 1.5s), sword damage (crunch), sword break (snap + clatter), furnace loop (roaring low fire, loopable 8s), burning coal loop, sparks (crackle).
Relics: machine activation (stone grinding + chains), mechanical loop (gears), magical energy (rising shimmer), reward (bell chime + choir swell 2s), relic presentation (soft glassy chime).
Dragon: breathing loop (deep slow, 6s), roar (huge, reverb), fire (whoosh + crackle), movement (heavy scrape/wing flap), reaction (low growl).
UI: click (short metal tick), confirm (anvil tap + chime), cancel (dull thud), success, failure (low gong), reward (coins + chime).
Music (loopable, 90-120s): main menu (solo cello + low drone), blacksmith ambience (sparse percussion, anvil rhythm), dragon (choir drone + deep brass), special encounter (tense strings, taiko), endless (driving rhythm).
Prompt example: "Heavy medieval blacksmith hammer striking steel on an iron anvil, close mic, dry, 0.8 seconds, with short metallic ring-off, no music."

## 20 BRANDING
Logo: "[STYLE HEADER] Logo for dark fantasy game 'EMBERTITHE': glowing ember hammer crossed with a sword inside a broken dragon-claw ring, forged-iron lettering, gold edge highlight, transparent background, vector-style, readable at 48px." Also: Android adaptive icon (foreground 432px with safe zone 66%, background #14110F), splash screen, loading screen illustration, menu background, promo art 1920x1080, store feature graphic 1024x500.
