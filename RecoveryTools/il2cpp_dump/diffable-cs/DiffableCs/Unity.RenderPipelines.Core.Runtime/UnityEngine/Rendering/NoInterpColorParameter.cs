namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000206")]
public class NoInterpColorParameter : VolumeParameter<Color>
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000967")]
	public bool hdr; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x4000968")]
	public bool showAlpha; //Field offset: 0x25
	[FieldOffset(Offset = "0x26")]
	[Token(Token = "0x4000969")]
	public bool showEyeDropper; //Field offset: 0x26

	[Address(RVA = "0x195A4B8", Offset = "0x195A4B8", Length = "0x98")]
	[Token(Token = "0x6000E5F")]
	public NoInterpColorParameter(Color value, bool overrideState = false) { }

	[Address(RVA = "0x195A550", Offset = "0x195A550", Length = "0xD8")]
	[Token(Token = "0x6000E60")]
	public NoInterpColorParameter(Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState = false) { }

}

