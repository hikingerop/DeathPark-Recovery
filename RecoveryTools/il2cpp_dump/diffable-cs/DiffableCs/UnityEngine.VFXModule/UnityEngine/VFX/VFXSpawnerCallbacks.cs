namespace UnityEngine.VFX;

[RequiredByNativeCode]
[Token(Token = "0x2000009")]
public abstract class VFXSpawnerCallbacks : ScriptableObject
{

	[Address(RVA = "0x1D17CE0", Offset = "0x1D17CE0", Length = "0x8")]
	[Token(Token = "0x6000016")]
	protected VFXSpawnerCallbacks() { }

	[Token(Token = "0x6000013")]
	public abstract void OnPlay(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

	[Token(Token = "0x6000015")]
	public abstract void OnStop(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

	[Token(Token = "0x6000014")]
	public abstract void OnUpdate(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

}

