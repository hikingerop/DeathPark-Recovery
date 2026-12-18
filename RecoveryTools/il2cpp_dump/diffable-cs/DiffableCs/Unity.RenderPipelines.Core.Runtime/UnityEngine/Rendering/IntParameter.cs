namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001F3")]
public class IntParameter : VolumeParameter<Int32>
{

	[Address(RVA = "0x1959A1C", Offset = "0x1959A1C", Length = "0x70")]
	[Token(Token = "0x6000E2B")]
	public IntParameter(int value, bool overrideState = false) { }

	[Address(RVA = "0x1959A8C", Offset = "0x1959A8C", Length = "0x34")]
	[Token(Token = "0x6000E2C")]
	public virtual void Interp(int from, int to, float t) { }

}

