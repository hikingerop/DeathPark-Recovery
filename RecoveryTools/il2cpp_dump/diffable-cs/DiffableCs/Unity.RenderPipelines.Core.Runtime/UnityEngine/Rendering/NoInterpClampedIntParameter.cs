namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001FA")]
public class NoInterpClampedIntParameter : VolumeParameter<Int32>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000956")]
	public int min; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000957")]
	public int max; //Field offset: 0x1C

	[Token(Token = "0x170001D6")]
	public virtual int value
	{
		[Address(RVA = "0x1959D30", Offset = "0x1959D30", Length = "0x8")]
		[Token(Token = "0x6000E3D")]
		 get { } //Length: 8
		[Address(RVA = "0x1959D38", Offset = "0x1959D38", Length = "0x1C")]
		[Token(Token = "0x6000E3E")]
		 set { } //Length: 28
	}

	[Address(RVA = "0x1959D54", Offset = "0x1959D54", Length = "0x84")]
	[Token(Token = "0x6000E3F")]
	public NoInterpClampedIntParameter(int value, int min, int max, bool overrideState = false) { }

	[Address(RVA = "0x1959D30", Offset = "0x1959D30", Length = "0x8")]
	[Token(Token = "0x6000E3D")]
	public virtual int get_value() { }

	[Address(RVA = "0x1959D38", Offset = "0x1959D38", Length = "0x1C")]
	[Token(Token = "0x6000E3E")]
	public virtual void set_value(int value) { }

}

