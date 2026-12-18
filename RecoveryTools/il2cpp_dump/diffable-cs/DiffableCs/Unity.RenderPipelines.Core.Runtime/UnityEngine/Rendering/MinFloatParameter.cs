namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001FD")]
public class MinFloatParameter : FloatParameter
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000958")]
	public float min; //Field offset: 0x18

	[Token(Token = "0x170001D7")]
	public virtual float value
	{
		[Address(RVA = "0x1959EDC", Offset = "0x1959EDC", Length = "0x8")]
		[Token(Token = "0x6000E43")]
		 get { } //Length: 8
		[Address(RVA = "0x1959EE4", Offset = "0x1959EE4", Length = "0x14")]
		[Token(Token = "0x6000E44")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x1959EF8", Offset = "0x1959EF8", Length = "0x24")]
	[Token(Token = "0x6000E45")]
	public MinFloatParameter(float value, float min, bool overrideState = false) { }

	[Address(RVA = "0x1959EDC", Offset = "0x1959EDC", Length = "0x8")]
	[Token(Token = "0x6000E43")]
	public virtual float get_value() { }

	[Address(RVA = "0x1959EE4", Offset = "0x1959EE4", Length = "0x14")]
	[Token(Token = "0x6000E44")]
	public virtual void set_value(float value) { }

}

