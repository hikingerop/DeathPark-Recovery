namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x200020B")]
public class Vector4Parameter : VolumeParameter<Vector4>
{

	[Address(RVA = "0x195A878", Offset = "0x195A878", Length = "0x90")]
	[Token(Token = "0x6000E67")]
	public Vector4Parameter(Vector4 value, bool overrideState = false) { }

	[Address(RVA = "0x195A908", Offset = "0x195A908", Length = "0x30")]
	[Token(Token = "0x6000E68")]
	public virtual void Interp(Vector4 from, Vector4 to, float t) { }

}

