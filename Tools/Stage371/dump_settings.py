import sys, json, UnityPy
env = UnityPy.load(sys.argv[1])
out = {}
for obj in env.objects:
    t = obj.type.name
    if t in ("PlayerSettings","TagManager","PhysicsManager","QualitySettings","GraphicsSettings","TimeManager","AudioManager","InputManager","BuildSettings","RenderSettings","LightmapSettings","NavMeshProjectSettings","Physics2DSettings"):
        try:
            out[t] = obj.read_typetree()
        except Exception as e:
            out[t] = {"error": str(e)}
json.dump(out, open(sys.argv[2], "w"), indent=1, default=str, ensure_ascii=False)
print({k: (len(v) if isinstance(v, dict) else v) for k, v in out.items()})
