namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000200")]
public class NoInterpMaxFloatParameter : VolumeParameter<Single>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400095B")]
	public float max; //Field offset: 0x18

	[Token(Token = "0x170001DA")]
	public virtual float value
	{
		[Address(RVA = "0x1959FF0", Offset = "0x1959FF0", Length = "0x8")]
		[Token(Token = "0x6000E4C")]
		 get { } //Length: 8
		[Address(RVA = "0x1959FF8", Offset = "0x1959FF8", Length = "0x14")]
		[Token(Token = "0x6000E4D")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x195A00C", Offset = "0x195A00C", Length = "0x78")]
	[Token(Token = "0x6000E4E")]
	public NoInterpMaxFloatParameter(float value, float max, bool overrideState = false) { }

	[Address(RVA = "0x1959FF0", Offset = "0x1959FF0", Length = "0x8")]
	[Token(Token = "0x6000E4C")]
	public virtual float get_value() { }

	[Address(RVA = "0x1959FF8", Offset = "0x1959FF8", Length = "0x14")]
	[Token(Token = "0x6000E4D")]
	public virtual void set_value(float value) { }

}

