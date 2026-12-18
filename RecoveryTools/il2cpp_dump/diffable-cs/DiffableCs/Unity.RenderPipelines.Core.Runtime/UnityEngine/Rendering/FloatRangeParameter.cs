namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000203")]
public class FloatRangeParameter : VolumeParameter<Vector2>
{
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000960")]
	public float min; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000961")]
	public float max; //Field offset: 0x20

	[Token(Token = "0x170001DD")]
	public virtual Vector2 value
	{
		[Address(RVA = "0x195A180", Offset = "0x195A180", Length = "0x8")]
		[Token(Token = "0x6000E55")]
		 get { } //Length: 8
		[Address(RVA = "0x195A188", Offset = "0x195A188", Length = "0x2C")]
		[Token(Token = "0x6000E56")]
		 set { } //Length: 44
	}

	[Address(RVA = "0x195A1B4", Offset = "0x195A1B4", Length = "0x88")]
	[Token(Token = "0x6000E57")]
	public FloatRangeParameter(Vector2 value, float min, float max, bool overrideState = false) { }

	[Address(RVA = "0x195A180", Offset = "0x195A180", Length = "0x8")]
	[Token(Token = "0x6000E55")]
	public virtual Vector2 get_value() { }

	[Address(RVA = "0x195A23C", Offset = "0x195A23C", Length = "0x20")]
	[Token(Token = "0x6000E58")]
	public virtual void Interp(Vector2 from, Vector2 to, float t) { }

	[Address(RVA = "0x195A188", Offset = "0x195A188", Length = "0x2C")]
	[Token(Token = "0x6000E56")]
	public virtual void set_value(Vector2 value) { }

}

