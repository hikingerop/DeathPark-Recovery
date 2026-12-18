namespace UnityEngine.ProBuilder;

[Token(Token = "0x200007F")]
internal static class VectorHash
{
	[Token(Token = "0x4000264")]
	public const float FltCompareResolution = 1000; //Field offset: 0x0

	[Address(RVA = "0x18364BC", Offset = "0x18364BC", Length = "0x7C")]
	[Token(Token = "0x60003DE")]
	public static int GetHashCode(Vector2 v) { }

	[Address(RVA = "0x1822234", Offset = "0x1822234", Length = "0xAC")]
	[Token(Token = "0x60003DF")]
	public static int GetHashCode(Vector3 v) { }

	[Address(RVA = "0x1836538", Offset = "0x1836538", Length = "0xE0")]
	[Token(Token = "0x60003E0")]
	public static int GetHashCode(Vector4 v) { }

	[Address(RVA = "0x183647C", Offset = "0x183647C", Length = "0x40")]
	[Token(Token = "0x60003DD")]
	private static int HashFloat(float f) { }

}

