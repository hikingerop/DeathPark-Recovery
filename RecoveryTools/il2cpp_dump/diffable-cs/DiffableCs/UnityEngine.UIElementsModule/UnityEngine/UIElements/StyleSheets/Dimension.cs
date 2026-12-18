namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005C2")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct Dimension : IEquatable<Dimension>
{
	[Token(Token = "0x20005C3")]
	internal enum Unit
	{
		Unitless = 0,
		Pixel = 1,
		Percent = 2,
		Second = 3,
		Millisecond = 4,
		Degree = 5,
		Gradian = 6,
		Radian = 7,
		Turn = 8,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001544")]
	public Unit unit; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4001545")]
	public float value; //Field offset: 0x4

	[Address(RVA = "0x1C004F8", Offset = "0x1C004F8", Length = "0xC")]
	[Token(Token = "0x6002843")]
	public Dimension(float value, Unit unit) { }

	[Address(RVA = "0x1C00600", Offset = "0x1C00600", Length = "0x20")]
	[Token(Token = "0x6002848")]
	public override bool Equals(Dimension other) { }

	[Address(RVA = "0x1C00620", Offset = "0x1C00620", Length = "0x88")]
	[Token(Token = "0x6002849")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1C006A8", Offset = "0x1C006A8", Length = "0x48")]
	[Token(Token = "0x600284A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1C005E0", Offset = "0x1C005E0", Length = "0x20")]
	[Token(Token = "0x6002847")]
	public static bool op_Equality(Dimension lhs, Dimension rhs) { }

	[Address(RVA = "0x1C0055C", Offset = "0x1C0055C", Length = "0x84")]
	[Token(Token = "0x6002846")]
	public Angle ToAngle() { }

	[Address(RVA = "0x1C00504", Offset = "0x1C00504", Length = "0x2C")]
	[Token(Token = "0x6002844")]
	public Length ToLength() { }

	[Address(RVA = "0x1C006F0", Offset = "0x1C006F0", Length = "0x11C")]
	[Token(Token = "0x600284B")]
	public virtual string ToString() { }

	[Address(RVA = "0x1C00530", Offset = "0x1C00530", Length = "0x2C")]
	[Token(Token = "0x6002845")]
	public TimeValue ToTime() { }

}

