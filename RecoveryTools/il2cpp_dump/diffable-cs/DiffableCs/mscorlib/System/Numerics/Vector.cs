namespace System.Numerics;

[Intrinsic]
[Token(Token = "0x200050D")]
public static class Vector
{

	[Token(Token = "0x1700052B")]
	public static bool IsHardwareAccelerated
	{
		[Address(RVA = "0x11F83A4", Offset = "0x11F83A4", Length = "0x8")]
		[Intrinsic]
		[Token(Token = "0x600250D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xF5E650", Offset = "0xF5E650", Length = "0x64")]
	[CLSCompliant(False)]
	[Token(Token = "0x600250E")]
	public static Vector<UInt64> AsVectorUInt64(Vector<T> value) { }

	[Address(RVA = "0xF5E6B4", Offset = "0xF5E6B4", Length = "0x7C")]
	[Token(Token = "0x600250C")]
	public static Vector<T> Equals(Vector<T> left, Vector<T> right) { }

	[Address(RVA = "0x11F83A4", Offset = "0x11F83A4", Length = "0x8")]
	[Intrinsic]
	[Token(Token = "0x600250D")]
	public static bool get_IsHardwareAccelerated() { }

}

