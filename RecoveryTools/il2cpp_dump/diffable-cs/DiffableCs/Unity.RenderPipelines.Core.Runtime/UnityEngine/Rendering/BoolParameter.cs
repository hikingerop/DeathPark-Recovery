namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001EF")]
public class BoolParameter : VolumeParameter<Boolean>
{
	[Token(Token = "0x20001F0")]
	internal enum DisplayType
	{
		Checkbox = 0,
		EnumPopup = 1,
	}

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400094C")]
	public DisplayType displayType; //Field offset: 0x14

	[Address(RVA = "0x195984C", Offset = "0x195984C", Length = "0x74")]
	[Token(Token = "0x6000E27")]
	public BoolParameter(bool value, bool overrideState = false) { }

	[Address(RVA = "0x19598C0", Offset = "0x19598C0", Length = "0x7C")]
	[Token(Token = "0x6000E28")]
	public BoolParameter(bool value, DisplayType displayType, bool overrideState = false) { }

}

