# Export settings
**Blender -> FBX**: Apply Transform, Forward -Z, Up Y, Scale 1.0, Selected Objects, Mesh: Triangulate, Armature: only deform bones, Bake Animation (Key All Bones off), NLA strips off, one action per clip.
**Naming**: `SM_` static mesh, `SK_` skeletal, `T_<asset>_BC/N/MRO/E` textures, `M_` materials, `A_<Category>_<Name>` animation, `VFX_`, `SFX_`, `MUS_`, `UI_`, `ICN_`. LODs `_LOD0/1/2`.
**Textures**: PNG (source) 8-bit; Normal = OpenGL (Y+); Emission as separate sRGB.
**Audio**: WAV 44.1 kHz 16-bit mono SFX, stereo music; Unity import: Compressed In Memory (Vorbis q0.5) for SFX, Streaming for music.
**UI**: SVG source + PNG at 1x/2x/3x (64/128/192 px for icons).
