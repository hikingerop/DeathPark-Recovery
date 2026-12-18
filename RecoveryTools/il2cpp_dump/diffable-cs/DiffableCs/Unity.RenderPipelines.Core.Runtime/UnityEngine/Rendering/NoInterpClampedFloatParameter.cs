namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000202")]
public class NoInterpClampedFloatParameter : VolumeParameter<Single>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400095E")]
	public float min; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400095F")]
	public float max; //Field offset: 0x1C

	[Token(Token = "0x170001DC")]
	public virtual float value
	{
		[Address(RVA = "0x195A0D0", Offset = "0x195A0D0", Length = "0x8")]
		[Token(Token = "0x6000E52")]
		 get { } //Length: 8
		[Address(RVA = "0x195A0D8", Offset = "0x195A0D8", Length = "0x1C")]
		[Token(Token = "0x6000E53")]
		 set { } //Length: 28
	}

	[Address(RVA = "0x195A0F4", Offset = "0x195A0F4", Length = "0x8C")]
	[Token(Token = "0x6000E54")]
	public NoInterpClampedFloatParameter(float value, float min, float max, bool overrideState = false) { }

	[Address(RVA = "0x195A0D0", Offset = "0x195A0D0", Length = "0x8")]
	[Token(Token = "0x6000E52")]
	public virtual float get_value() { }

	[Address(RVA = "0x195A0D8", Offset = "0x195A0D8", Length = "0x1C")]
	[Token(Token = "0x6000E53")]
	public virtual void set_value(float value) { }

}

