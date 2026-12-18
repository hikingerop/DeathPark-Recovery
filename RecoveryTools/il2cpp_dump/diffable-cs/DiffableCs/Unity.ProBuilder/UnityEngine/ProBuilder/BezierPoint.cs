namespace UnityEngine.ProBuilder;

[Token(Token = "0x200000F")]
internal struct BezierPoint
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000032")]
	public Vector3 position; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000033")]
	public Vector3 tangentIn; //Field offset: 0xC
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000034")]
	public Vector3 tangentOut; //Field offset: 0x18
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000035")]
	public Quaternion rotation; //Field offset: 0x24

	[Address(RVA = "0x17F0C70", Offset = "0x17F0C70", Length = "0x2C")]
	[Token(Token = "0x6000047")]
	public BezierPoint(Vector3 position, Vector3 tangentIn, Vector3 tangentOut, Quaternion rotation) { }

	[Address(RVA = "0x17F1050", Offset = "0x17F1050", Length = "0xA4")]
	[Token(Token = "0x600004D")]
	public static Vector3 CubicPosition(BezierPoint a, BezierPoint b, float t) { }

	[Address(RVA = "0x17F0C9C", Offset = "0x17F0C9C", Length = "0x2E4")]
	[Token(Token = "0x6000048")]
	public void EnforceTangentMode(BezierTangentDirection master, BezierTangentMode mode) { }

	[Address(RVA = "0x17F10F4", Offset = "0x17F10F4", Length = "0xA0C")]
	[Token(Token = "0x600004E")]
	public static Vector3 GetLookDirection(IList<BezierPoint> points, int index, int previous, int next) { }

	[Address(RVA = "0x17F0FF0", Offset = "0x17F0FF0", Length = "0x60")]
	[Token(Token = "0x600004C")]
	public static Vector3 QuadraticPosition(BezierPoint a, BezierPoint b, float t) { }

	[Address(RVA = "0x17F0F80", Offset = "0x17F0F80", Length = "0x48")]
	[Token(Token = "0x6000049")]
	public void SetPosition(Vector3 position) { }

	[Address(RVA = "0x17F0FC8", Offset = "0x17F0FC8", Length = "0x14")]
	[Token(Token = "0x600004A")]
	public void SetTangentIn(Vector3 tangent, BezierTangentMode mode) { }

	[Address(RVA = "0x17F0FDC", Offset = "0x17F0FDC", Length = "0x14")]
	[Token(Token = "0x600004B")]
	public void SetTangentOut(Vector3 tangent, BezierTangentMode mode) { }

}

