namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001F6")]
public class NoInterpMinIntParameter : VolumeParameter<Int32>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000951")]
	public int min; //Field offset: 0x18

	[Token(Token = "0x170001D2")]
	public virtual int value
	{
		[Address(RVA = "0x1959B74", Offset = "0x1959B74", Length = "0x8")]
		[Token(Token = "0x6000E31")]
		 get { } //Length: 8
		[Address(RVA = "0x1959B7C", Offset = "0x1959B7C", Length = "0x14")]
		[Token(Token = "0x6000E32")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x1959B90", Offset = "0x1959B90", Length = "0x78")]
	[Token(Token = "0x6000E33")]
	public NoInterpMinIntParameter(int value, int min, bool overrideState = false) { }

	[Address(RVA = "0x1959B74", Offset = "0x1959B74", Length = "0x8")]
	[Token(Token = "0x6000E31")]
	public virtual int get_value() { }

	[Address(RVA = "0x1959B7C", Offset = "0x1959B7C", Length = "0x14")]
	[Token(Token = "0x6000E32")]
	public virtual void set_value(int value) { }

}

