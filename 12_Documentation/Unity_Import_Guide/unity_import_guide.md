# Unity (URP, Android) Import Guide

1. Unity 2022 LTS or Unity 6, 3D (URP) template. Switch platform to Android. Graphics API: Vulkan + OpenGLES3 fallback. IL2CPP, ARM64.
2. Copy `FORGETAX_MOBILE_ART/` into `Assets/`. Copy `13_Unity_Scripts/` into `Assets/Scripts/`; put `Editor/` scripts inside an `Editor` folder.
3. Texture import (the editor script `ForgeImportPostprocessor` does this by folder): Android override ASTC 6x6, max size 1024 (2048 dragon/machine), sRGB on for Base Color only, Normal map type for normals, mipmaps on 3D, off on UI.
4. Models: FBX, scale factor 1 (1 unit = 1 m), Mesh Compression Medium, Read/Write off, Generate Lightmap UVs only for static environment, Optimize Mesh on. Animation: Humanoid not required; use Generic for dragon/machine.
5. Materials: URP/Lit, Workflow Metallic, enable GPU Instancing on props, SRP Batcher compatible (no per-object material instances; use MaterialPropertyBlock, as `SwordConditionController` does).
6. Lighting: bake the room (Progressive GPU), Mixed mode Baked Indirect, 1 Reflection Probe, Light Probe Group around the anvil. Max Additional Lights per object: 2.
7. Particles: use `08_VFX` prefabs, set Max Particles per system <= 60, use a shared 4x4 flipbook atlas, Additive/Alpha materials with Particles/Unlit shader.
8. UI: Canvas Scaler = Scale With Screen Size, 1920x1080 reference, Match 0.5. Use Safe Area script on root panel. Sprite atlas per screen.
9. Build: Player Settings -> Texture Compression ASTC, Managed Stripping Medium, Target API 34+, Target FPS 60 (30 for low tier).
10. QA: Frame Debugger target <= 120 draw calls in the forge scene; Profiler: < 12 ms/frame mid-range device.
