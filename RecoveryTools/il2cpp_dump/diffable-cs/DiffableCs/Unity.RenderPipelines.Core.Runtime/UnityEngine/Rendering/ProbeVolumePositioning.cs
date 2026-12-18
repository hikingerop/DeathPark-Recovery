namespace UnityEngine.Rendering;

[Token(Token = "0x2000136")]
internal static class ProbeVolumePositioning
{
	[Token(Token = "0x40005D2")]
	internal static Vector3[] m_Axes; //Field offset: 0x0
	[Token(Token = "0x40005D3")]
	internal static Vector3[] m_AABBCorners; //Field offset: 0x8

	[Address(RVA = "0x1923FE8", Offset = "0x1923FE8", Length = "0x80")]
	[Token(Token = "0x60009FA")]
	private static ProbeVolumePositioning() { }

	[Address(RVA = "0x1923A28", Offset = "0x1923A28", Length = "0x520")]
	[Token(Token = "0x60009F7")]
	public static bool OBBAABBIntersect(in Volume a, in Bounds b, in Bounds aAABB) { }

	[Address(RVA = "0x1923950", Offset = "0x1923950", Length = "0xD8")]
	[Token(Token = "0x60009F6")]
	public static bool OBBContains(in Volume obb, Vector3 point) { }

	[Address(RVA = "0x19231E4", Offset = "0x19231E4", Length = "0x68C")]
	[Token(Token = "0x60009F5")]
	public static bool OBBIntersect(in Volume a, in Volume b) { }

	[Address(RVA = "0x1923F48", Offset = "0x1923F48", Length = "0xA0")]
	[Token(Token = "0x60009F9")]
	private static Vector2 ProjectAABB(in Vector3[] corners, Vector3 axis) { }

	[Address(RVA = "0x1923870", Offset = "0x1923870", Length = "0xE0")]
	[Token(Token = "0x60009F8")]
	private static Vector2 ProjectOBB(in Volume a, Vector3 axis) { }

}

