namespace System;

[Token(Token = "0x2000096")]
public static class BitConverter
{
	[CompilerGenerated]
	[Token(Token = "0x2000097")]
	private sealed class <>c
	{
		[Token(Token = "0x40001FE")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40001FF")]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"value", "startIndex", "length"})]
		public static SpanAction<Char, ValueTuple`3<Byte[], Int32, Int32>> <>9__38_0; //Field offset: 0x8

		[Address(RVA = "0x122749C", Offset = "0x122749C", Length = "0x5C")]
		[Token(Token = "0x60003FF")]
		private static <>c() { }

		[Address(RVA = "0x12274F8", Offset = "0x12274F8", Length = "0x8")]
		[Token(Token = "0x6000400")]
		public <>c() { }

		[Address(RVA = "0x1227500", Offset = "0x1227500", Length = "0x1C0")]
		[Token(Token = "0x6000401")]
		internal void <ToString>b__38_0(Span<Char> dst, ValueTuple<Byte[], Int32, Int32> state) { }

	}

	[Intrinsic]
	[Token(Token = "0x40001FD")]
	public static readonly bool IsLittleEndian; //Field offset: 0x0

	[Address(RVA = "0x1227450", Offset = "0x1227450", Length = "0x4C")]
	[Token(Token = "0x60003FE")]
	private static BitConverter() { }

	[Address(RVA = "0x1227438", Offset = "0x1227438", Length = "0x8")]
	[Token(Token = "0x60003FB")]
	public static long DoubleToInt64Bits(double value) { }

	[Address(RVA = "0x12270D0", Offset = "0x12270D0", Length = "0x6C")]
	[Token(Token = "0x60003F8")]
	public static Byte[] GetBytes(double value) { }

	[Address(RVA = "0x1227064", Offset = "0x1227064", Length = "0x6C")]
	[Token(Token = "0x60003F7")]
	public static Byte[] GetBytes(float value) { }

	[Address(RVA = "0x1226F1C", Offset = "0x1226F1C", Length = "0x64")]
	[CLSCompliant(False)]
	[Token(Token = "0x60003F4")]
	public static Byte[] GetBytes(uint value) { }

	[Address(RVA = "0x1227000", Offset = "0x1227000", Length = "0x64")]
	[CLSCompliant(False)]
	[Token(Token = "0x60003F6")]
	public static Byte[] GetBytes(ulong value) { }

	[Address(RVA = "0x1226E54", Offset = "0x1226E54", Length = "0x64")]
	[Token(Token = "0x60003F2")]
	public static Byte[] GetBytes(long value) { }

	[Address(RVA = "0x1226DF0", Offset = "0x1226DF0", Length = "0x64")]
	[Token(Token = "0x60003F1")]
	public static Byte[] GetBytes(int value) { }

	[Address(RVA = "0x1226D8C", Offset = "0x1226D8C", Length = "0x64")]
	[Token(Token = "0x60003F0")]
	public static Byte[] GetBytes(short value) { }

	[Address(RVA = "0x1226D28", Offset = "0x1226D28", Length = "0x64")]
	[Token(Token = "0x60003EF")]
	public static Byte[] GetBytes(char value) { }

	[Address(RVA = "0x1226EB8", Offset = "0x1226EB8", Length = "0x64")]
	[CLSCompliant(False)]
	[Token(Token = "0x60003F3")]
	public static Byte[] GetBytes(ushort value) { }

	[Address(RVA = "0x1226CC0", Offset = "0x1226CC0", Length = "0x68")]
	[Token(Token = "0x60003EE")]
	public static Byte[] GetBytes(bool value) { }

	[Address(RVA = "0x1227448", Offset = "0x1227448", Length = "0x8")]
	[Token(Token = "0x60003FD")]
	public static float Int32BitsToSingle(int value) { }

	[Address(RVA = "0x1227440", Offset = "0x1227440", Length = "0x8")]
	[Token(Token = "0x60003FC")]
	public static int SingleToInt32Bits(float value) { }

	[Address(RVA = "0x122713C", Offset = "0x122713C", Length = "0x2D8")]
	[Token(Token = "0x60003F9")]
	public static string ToString(Byte[] value, int startIndex, int length) { }

	[Address(RVA = "0x1227414", Offset = "0x1227414", Length = "0x24")]
	[Token(Token = "0x60003FA")]
	public static string ToString(Byte[] value) { }

	[Address(RVA = "0x1226F80", Offset = "0x1226F80", Length = "0x80")]
	[CLSCompliant(False)]
	[Token(Token = "0x60003F5")]
	public static bool TryWriteBytes(Span<Byte> destination, uint value) { }

}

