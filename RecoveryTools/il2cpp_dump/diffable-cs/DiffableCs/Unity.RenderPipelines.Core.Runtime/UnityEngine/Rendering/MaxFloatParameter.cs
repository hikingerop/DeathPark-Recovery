namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001FF")]
public class MaxFloatParameter : FloatParameter
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400095A")]
	public float max; //Field offset: 0x18

	[Token(Token = "0x170001D9")]
	public virtual float value
	{
		[Address(RVA = "0x1959FB0", Offset = "0x1959FB0", Length = "0x8")]
		[Token(Token = "0x6000E49")]
		 get { } //Length: 8
		[Address(RVA = "0x1959FB8", Offset = "0x1959FB8", Length = "0x14")]
		[Token(Token = "0x6000E4A")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x1959FCC", Offset = "0x1959FCC", Length = "0x24")]
	[Token(Token = "0x6000E4B")]
	public MaxFloatParameter(float value, float max, bool overrideState = false) { }

	[Address(RVA = "0x1959FB0", Offset = "0x1959FB0", Length = "0x8")]
	[Token(Token = "0x6000E49")]
	public virtual float get_value() { }

	[Address(RVA = "0x1959FB8", Offset = "0x1959FB8", Length = "0x14")]
	[Token(Token = "0x6000E4A")]
	public virtual void set_value(float value) { }

}

