namespace UnityEngine.ProBuilder;

[Token(Token = "0x200007B")]
public sealed class UnwrapParameters
{
	[Token(Token = "0x4000254")]
	internal const float k_HardAngle = 88; //Field offset: 0x0
	[Token(Token = "0x4000255")]
	internal const float k_PackMargin = 20; //Field offset: 0x0
	[Token(Token = "0x4000256")]
	internal const float k_AngleError = 8; //Field offset: 0x0
	[Token(Token = "0x4000257")]
	internal const float k_AreaError = 15; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("hardAngle")]
	[Range(1, 180)]
	[SerializeField]
	[Token(Token = "0x4000258")]
	[Tooltip("Angle between neighbor triangles that will generate seam.")]
	private float m_HardAngle; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[FormerlySerializedAs("packMargin")]
	[Range(1, 64)]
	[SerializeField]
	[Token(Token = "0x4000259")]
	[Tooltip("Measured in pixels, assuming mesh will cover an entire 1024x1024 lightmap.")]
	private float m_PackMargin; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[FormerlySerializedAs("angleError")]
	[Range(1, 75)]
	[SerializeField]
	[Token(Token = "0x400025A")]
	[Tooltip("Measured in percents. Angle error measures deviation of UV angles from geometry angles. Area error measures deviation of UV triangles area from geometry triangles if they were uniformly scaled.")]
	private float m_AngleError; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[FormerlySerializedAs("areaError")]
	[Range(1, 75)]
	[SerializeField]
	[Token(Token = "0x400025B")]
	private float m_AreaError; //Field offset: 0x1C

	[Token(Token = "0x1700009F")]
	public float angleError
	{
		[Address(RVA = "0x1833E50", Offset = "0x1833E50", Length = "0x8")]
		[Token(Token = "0x60003C2")]
		 get { } //Length: 8
		[Address(RVA = "0x1833E58", Offset = "0x1833E58", Length = "0x8")]
		[Token(Token = "0x60003C3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000A0")]
	public float areaError
	{
		[Address(RVA = "0x1833E60", Offset = "0x1833E60", Length = "0x8")]
		[Token(Token = "0x60003C4")]
		 get { } //Length: 8
		[Address(RVA = "0x1833E68", Offset = "0x1833E68", Length = "0x8")]
		[Token(Token = "0x60003C5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700009D")]
	public float hardAngle
	{
		[Address(RVA = "0x1833E30", Offset = "0x1833E30", Length = "0x8")]
		[Token(Token = "0x60003BE")]
		 get { } //Length: 8
		[Address(RVA = "0x1833E38", Offset = "0x1833E38", Length = "0x8")]
		[Token(Token = "0x60003BF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700009E")]
	public float packMargin
	{
		[Address(RVA = "0x1833E40", Offset = "0x1833E40", Length = "0x8")]
		[Token(Token = "0x60003C0")]
		 get { } //Length: 8
		[Address(RVA = "0x1833E48", Offset = "0x1833E48", Length = "0x8")]
		[Token(Token = "0x60003C1")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x182C6BC", Offset = "0x182C6BC", Length = "0x38")]
	[Token(Token = "0x60003C6")]
	public UnwrapParameters() { }

	[Address(RVA = "0x1833E80", Offset = "0x1833E80", Length = "0x84")]
	[Token(Token = "0x60003C7")]
	public UnwrapParameters(UnwrapParameters other) { }

	[Address(RVA = "0x1833E50", Offset = "0x1833E50", Length = "0x8")]
	[Token(Token = "0x60003C2")]
	public float get_angleError() { }

	[Address(RVA = "0x1833E60", Offset = "0x1833E60", Length = "0x8")]
	[Token(Token = "0x60003C4")]
	public float get_areaError() { }

	[Address(RVA = "0x1833E30", Offset = "0x1833E30", Length = "0x8")]
	[Token(Token = "0x60003BE")]
	public float get_hardAngle() { }

	[Address(RVA = "0x1833E40", Offset = "0x1833E40", Length = "0x8")]
	[Token(Token = "0x60003C0")]
	public float get_packMargin() { }

	[Address(RVA = "0x1833E70", Offset = "0x1833E70", Length = "0x10")]
	[Token(Token = "0x60003C8")]
	public void Reset() { }

	[Address(RVA = "0x1833E58", Offset = "0x1833E58", Length = "0x8")]
	[Token(Token = "0x60003C3")]
	public void set_angleError(float value) { }

	[Address(RVA = "0x1833E68", Offset = "0x1833E68", Length = "0x8")]
	[Token(Token = "0x60003C5")]
	public void set_areaError(float value) { }

	[Address(RVA = "0x1833E38", Offset = "0x1833E38", Length = "0x8")]
	[Token(Token = "0x60003BF")]
	public void set_hardAngle(float value) { }

	[Address(RVA = "0x1833E48", Offset = "0x1833E48", Length = "0x8")]
	[Token(Token = "0x60003C1")]
	public void set_packMargin(float value) { }

	[Address(RVA = "0x1833F04", Offset = "0x1833F04", Length = "0x1A0")]
	[Token(Token = "0x60003C9")]
	public virtual string ToString() { }

}

