namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000204")]
public class NoInterpFloatRangeParameter : VolumeParameter<Vector2>
{
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000962")]
	public float min; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000963")]
	public float max; //Field offset: 0x20

	[Token(Token = "0x170001DE")]
	public virtual Vector2 value
	{
		[Address(RVA = "0x195A25C", Offset = "0x195A25C", Length = "0x8")]
		[Token(Token = "0x6000E59")]
		 get { } //Length: 8
		[Address(RVA = "0x195A264", Offset = "0x195A264", Length = "0x2C")]
		[Token(Token = "0x6000E5A")]
		 set { } //Length: 44
	}

	[Address(RVA = "0x195A290", Offset = "0x195A290", Length = "0x88")]
	[Token(Token = "0x6000E5B")]
	public NoInterpFloatRangeParameter(Vector2 value, float min, float max, bool overrideState = false) { }

	[Address(RVA = "0x195A25C", Offset = "0x195A25C", Length = "0x8")]
	[Token(Token = "0x6000E59")]
	public virtual Vector2 get_value() { }

	[Address(RVA = "0x195A264", Offset = "0x195A264", Length = "0x2C")]
	[Token(Token = "0x6000E5A")]
	public virtual void set_value(Vector2 value) { }

}

