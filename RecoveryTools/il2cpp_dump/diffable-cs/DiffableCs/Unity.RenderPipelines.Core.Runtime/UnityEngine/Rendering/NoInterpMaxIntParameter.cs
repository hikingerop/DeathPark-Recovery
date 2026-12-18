namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001F8")]
public class NoInterpMaxIntParameter : VolumeParameter<Int32>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000953")]
	public int max; //Field offset: 0x18

	[Token(Token = "0x170001D4")]
	public virtual int value
	{
		[Address(RVA = "0x1959C4C", Offset = "0x1959C4C", Length = "0x8")]
		[Token(Token = "0x6000E37")]
		 get { } //Length: 8
		[Address(RVA = "0x1959C54", Offset = "0x1959C54", Length = "0x14")]
		[Token(Token = "0x6000E38")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x1959C68", Offset = "0x1959C68", Length = "0x78")]
	[Token(Token = "0x6000E39")]
	public NoInterpMaxIntParameter(int value, int max, bool overrideState = false) { }

	[Address(RVA = "0x1959C4C", Offset = "0x1959C4C", Length = "0x8")]
	[Token(Token = "0x6000E37")]
	public virtual int get_value() { }

	[Address(RVA = "0x1959C54", Offset = "0x1959C54", Length = "0x14")]
	[Token(Token = "0x6000E38")]
	public virtual void set_value(int value) { }

}

