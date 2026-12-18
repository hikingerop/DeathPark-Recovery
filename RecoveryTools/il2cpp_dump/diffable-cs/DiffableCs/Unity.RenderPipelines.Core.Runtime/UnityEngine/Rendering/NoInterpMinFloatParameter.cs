namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001FE")]
public class NoInterpMinFloatParameter : VolumeParameter<Single>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000959")]
	public float min; //Field offset: 0x18

	[Token(Token = "0x170001D8")]
	public virtual float value
	{
		[Address(RVA = "0x1959F1C", Offset = "0x1959F1C", Length = "0x8")]
		[Token(Token = "0x6000E46")]
		 get { } //Length: 8
		[Address(RVA = "0x1959F24", Offset = "0x1959F24", Length = "0x14")]
		[Token(Token = "0x6000E47")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x1959F38", Offset = "0x1959F38", Length = "0x78")]
	[Token(Token = "0x6000E48")]
	public NoInterpMinFloatParameter(float value, float min, bool overrideState = false) { }

	[Address(RVA = "0x1959F1C", Offset = "0x1959F1C", Length = "0x8")]
	[Token(Token = "0x6000E46")]
	public virtual float get_value() { }

	[Address(RVA = "0x1959F24", Offset = "0x1959F24", Length = "0x14")]
	[Token(Token = "0x6000E47")]
	public virtual void set_value(float value) { }

}

