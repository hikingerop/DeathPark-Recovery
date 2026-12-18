namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001F5")]
public class MinIntParameter : IntParameter
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000950")]
	public int min; //Field offset: 0x18

	[Token(Token = "0x170001D1")]
	public virtual int value
	{
		[Address(RVA = "0x1959B30", Offset = "0x1959B30", Length = "0x8")]
		[Token(Token = "0x6000E2E")]
		 get { } //Length: 8
		[Address(RVA = "0x1959B38", Offset = "0x1959B38", Length = "0x14")]
		[Token(Token = "0x6000E2F")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x1959B4C", Offset = "0x1959B4C", Length = "0x28")]
	[Token(Token = "0x6000E30")]
	public MinIntParameter(int value, int min, bool overrideState = false) { }

	[Address(RVA = "0x1959B30", Offset = "0x1959B30", Length = "0x8")]
	[Token(Token = "0x6000E2E")]
	public virtual int get_value() { }

	[Address(RVA = "0x1959B38", Offset = "0x1959B38", Length = "0x14")]
	[Token(Token = "0x6000E2F")]
	public virtual void set_value(int value) { }

}

