namespace System.Threading;

[Token(Token = "0x2000221")]
public static class Volatile
{
	[Token(Token = "0x2000222")]
	private struct VolatileBoolean
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009F4")]
		public bool Value; //Field offset: 0x0

	}

	[Token(Token = "0x2000223")]
	private struct VolatileInt32
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009F5")]
		public int Value; //Field offset: 0x0

	}

	[Token(Token = "0x2000224")]
	private struct VolatileObject
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009F6")]
		public object Value; //Field offset: 0x0

	}


	[Address(RVA = "0x13079EC", Offset = "0x13079EC", Length = "0x18")]
	[Intrinsic]
	[Token(Token = "0x60012E7")]
	public static bool Read(ref bool location) { }

	[Address(RVA = "0x1307A28", Offset = "0x1307A28", Length = "0x18")]
	[Intrinsic]
	[Token(Token = "0x60012E9")]
	public static int Read(ref int location) { }

	[Address(RVA = "0xF5F458", Offset = "0xF5F458", Length = "0x18")]
	[Intrinsic]
	[Token(Token = "0x60012EB")]
	public static T Read(ref T location) { }

	[Address(RVA = "0x1307A04", Offset = "0x1307A04", Length = "0x24")]
	[Intrinsic]
	[Token(Token = "0x60012E8")]
	public static void Write(ref bool location, bool value) { }

	[Address(RVA = "0x1307A40", Offset = "0x1307A40", Length = "0x24")]
	[Intrinsic]
	[Token(Token = "0x60012EA")]
	public static void Write(ref int location, int value) { }

	[Address(RVA = "0xF5F470", Offset = "0xF5F470", Length = "0x24")]
	[Intrinsic]
	[Token(Token = "0x60012EC")]
	public static void Write(ref T location, T value) { }

}

