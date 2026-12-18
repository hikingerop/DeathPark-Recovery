namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000209")]
public class Vector3Parameter : VolumeParameter<Vector3>
{

	[Address(RVA = "0x195A730", Offset = "0x195A730", Length = "0x8C")]
	[Token(Token = "0x6000E64")]
	public Vector3Parameter(Vector3 value, bool overrideState = false) { }

	[Address(RVA = "0x195A7BC", Offset = "0x195A7BC", Length = "0x30")]
	[Token(Token = "0x6000E65")]
	public virtual void Interp(Vector3 from, Vector3 to, float t) { }

}

