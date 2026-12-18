namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000207")]
public class Vector2Parameter : VolumeParameter<Vector2>
{

	[Address(RVA = "0x195A628", Offset = "0x195A628", Length = "0x74")]
	[Token(Token = "0x6000E61")]
	public Vector2Parameter(Vector2 value, bool overrideState = false) { }

	[Address(RVA = "0x195A69C", Offset = "0x195A69C", Length = "0x20")]
	[Token(Token = "0x6000E62")]
	public virtual void Interp(Vector2 from, Vector2 to, float t) { }

}

