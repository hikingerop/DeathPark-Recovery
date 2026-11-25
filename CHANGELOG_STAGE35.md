# Stage35.0 Changelog

- Parsed all 12 original Unity scene files (`level0` through `level11`) from APK, with split sections reconstructed in numerical order and scene build paths checked against `globalgamemanagers`.
- Extracted original GameObject names, component references, active flags, Transform/RectTransform local rotations, positions, scale, and scene parent hierarchy. No source scripts or actual mesh component data were decompiled or attached.
- Created separate JSON blueprints and Unity Editor menu to build hierarchy-only reference scenes; did not modify previous scene builder or gameplay logic.
- Added reports with per-scene object/class counts and SHA-256 integrity checks, plus named gameplay-object candidates.
- No Unity Editor runtime tests performed in this environment. The source-only project archive is NOT playable.
