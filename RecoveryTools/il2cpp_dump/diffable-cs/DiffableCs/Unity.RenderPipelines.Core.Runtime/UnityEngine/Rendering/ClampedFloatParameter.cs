namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000201")]
public class ClampedFloatParameter : FloatParameter
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400095C")]
	public float min; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400095D")]
	public float max; //Field offset: 0x1C

	[Token(Token = "0x170001DB")]
	public virtual float value
	{
		[Address(RVA = "0x195A084", Offset = "0x195A084", Length = "0x8")]
		[Token(Token = "0x6000E4F")]
		 get { } //Length: 8
		[Address(RVA = "0x195A08C", Offset = "0x195A08C", Length = "0x1C")]
		[Token(Token = "0x6000E50")]
		 set { } //Length: 28
	}

	[Address(RVA = "0x195A0A8", Offset = "0x195A0A8", Length = "0x28")]
	[Token(Token = "0x6000E51")]
	public ClampedFloatParameter(float value, float min, float max, bool overrideState = false) { }

	[Address(RVA = "0x195A084", Offset = "0x195A084", Length = "0x8")]
	[Token(Token = "0x6000E4F")]
	public virtual float get_value() { }

	[Address(RVA = "0x195A08C", Offset = "0x195A08C", Length = "0x1C")]
	[Token(Token = "0x6000E50")]
	public virtual void set_value(float value) { }

}

