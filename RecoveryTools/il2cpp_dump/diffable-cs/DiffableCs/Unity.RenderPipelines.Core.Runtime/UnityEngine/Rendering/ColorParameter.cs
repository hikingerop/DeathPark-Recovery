namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000205")]
public class ColorParameter : VolumeParameter<Color>
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000964")]
	public bool hdr; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x4000965")]
	public bool showAlpha; //Field offset: 0x25
	[FieldOffset(Offset = "0x26")]
	[Token(Token = "0x4000966")]
	public bool showEyeDropper; //Field offset: 0x26

	[Address(RVA = "0x195A318", Offset = "0x195A318", Length = "0x98")]
	[Token(Token = "0x6000E5C")]
	public ColorParameter(Color value, bool overrideState = false) { }

	[Address(RVA = "0x195A3B0", Offset = "0x195A3B0", Length = "0xD8")]
	[Token(Token = "0x6000E5D")]
	public ColorParameter(Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState = false) { }

	[Address(RVA = "0x195A488", Offset = "0x195A488", Length = "0x30")]
	[Token(Token = "0x6000E5E")]
	public virtual void Interp(Color from, Color to, float t) { }

}

