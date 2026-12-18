namespace UnityEngine.UIElements;

[Token(Token = "0x2000221")]
public static class PointerType
{
	[Token(Token = "0x40008B6")]
	public static readonly string mouse; //Field offset: 0x0
	[Token(Token = "0x40008B7")]
	public static readonly string touch; //Field offset: 0x8
	[Token(Token = "0x40008B8")]
	public static readonly string pen; //Field offset: 0x10
	[Token(Token = "0x40008B9")]
	public static readonly string unknown; //Field offset: 0x18

	[Address(RVA = "0x1C8F428", Offset = "0x1C8F428", Length = "0xC8")]
	[Token(Token = "0x6000EF5")]
	private static PointerType() { }

	[Address(RVA = "0x1C8F2B0", Offset = "0x1C8F2B0", Length = "0xEC")]
	[Token(Token = "0x6000EF3")]
	internal static string GetPointerType(int pointerId) { }

	[Address(RVA = "0x1C8F39C", Offset = "0x1C8F39C", Length = "0x8C")]
	[Token(Token = "0x6000EF4")]
	internal static bool IsDirectManipulationDevice(string pointerType) { }

}

