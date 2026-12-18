namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001F9")]
public class ClampedIntParameter : IntParameter
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000954")]
	public int min; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000955")]
	public int max; //Field offset: 0x1C

	[Token(Token = "0x170001D5")]
	public virtual int value
	{
		[Address(RVA = "0x1959CE0", Offset = "0x1959CE0", Length = "0x8")]
		[Token(Token = "0x6000E3A")]
		 get { } //Length: 8
		[Address(RVA = "0x1959CE8", Offset = "0x1959CE8", Length = "0x1C")]
		[Token(Token = "0x6000E3B")]
		 set { } //Length: 28
	}

	[Address(RVA = "0x1959D04", Offset = "0x1959D04", Length = "0x2C")]
	[Token(Token = "0x6000E3C")]
	public ClampedIntParameter(int value, int min, int max, bool overrideState = false) { }

	[Address(RVA = "0x1959CE0", Offset = "0x1959CE0", Length = "0x8")]
	[Token(Token = "0x6000E3A")]
	public virtual int get_value() { }

	[Address(RVA = "0x1959CE8", Offset = "0x1959CE8", Length = "0x1C")]
	[Token(Token = "0x6000E3B")]
	public virtual void set_value(int value) { }

}

