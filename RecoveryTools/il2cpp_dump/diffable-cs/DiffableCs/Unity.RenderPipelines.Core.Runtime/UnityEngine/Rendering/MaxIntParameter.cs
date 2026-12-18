namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001F7")]
public class MaxIntParameter : IntParameter
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000952")]
	public int max; //Field offset: 0x18

	[Token(Token = "0x170001D3")]
	public virtual int value
	{
		[Address(RVA = "0x1959C08", Offset = "0x1959C08", Length = "0x8")]
		[Token(Token = "0x6000E34")]
		 get { } //Length: 8
		[Address(RVA = "0x1959C10", Offset = "0x1959C10", Length = "0x14")]
		[Token(Token = "0x6000E35")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x1959C24", Offset = "0x1959C24", Length = "0x28")]
	[Token(Token = "0x6000E36")]
	public MaxIntParameter(int value, int max, bool overrideState = false) { }

	[Address(RVA = "0x1959C08", Offset = "0x1959C08", Length = "0x8")]
	[Token(Token = "0x6000E34")]
	public virtual int get_value() { }

	[Address(RVA = "0x1959C10", Offset = "0x1959C10", Length = "0x14")]
	[Token(Token = "0x6000E35")]
	public virtual void set_value(int value) { }

}

