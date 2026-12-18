namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000487")]
internal static class Unsafe
{

	[Address(RVA = "0xF5D0B0", Offset = "0xF5D0B0", Length = "0x48")]
	[Token(Token = "0x60020B5")]
	public static T Add(ref T source, int elementOffset) { }

	[Address(RVA = "0xF5D0F8", Offset = "0xF5D0F8", Length = "0x44")]
	[Token(Token = "0x60020B6")]
	public static T Add(ref T source, IntPtr elementOffset) { }

	[Address(RVA = "0xF5D13C", Offset = "0xF5D13C", Length = "0x48")]
	[Token(Token = "0x60020B7")]
	public static Void* Add(Void* source, int elementOffset) { }

	[Address(RVA = "0xF5D18C", Offset = "0xF5D18C", Length = "0x3C")]
	[Token(Token = "0x60020C5")]
	internal static T AddByteOffset(ref T source, ulong byteOffset) { }

	[Address(RVA = "0xF5D184", Offset = "0xF5D184", Length = "0x8")]
	[Token(Token = "0x60020B8")]
	public static T AddByteOffset(ref T source, IntPtr byteOffset) { }

	[Address(RVA = "0xF5D1C8", Offset = "0xF5D1C8", Length = "0xC")]
	[Token(Token = "0x60020B9")]
	public static bool AreSame(ref T left, ref T right) { }

	[Address(RVA = "0xF5D1D4", Offset = "0xF5D1D4", Length = "0x4")]
	[Token(Token = "0x60020BA")]
	public static T As(object o) { }

	[Address(RVA = "0xF5D1D8", Offset = "0xF5D1D8", Length = "0x4")]
	[Token(Token = "0x60020BB")]
	public static TTo As(ref TFrom source) { }

	[Address(RVA = "0xF5D1DC", Offset = "0xF5D1DC", Length = "0x4")]
	[Token(Token = "0x60020BC")]
	public static Void* AsPointer(ref T value) { }

	[Address(RVA = "0xF5D1E0", Offset = "0xF5D1E0", Length = "0x4")]
	[Token(Token = "0x60020BE")]
	public static T AsRef(in T source) { }

	[Address(RVA = "0xF5D1E4", Offset = "0xF5D1E4", Length = "0x4")]
	[Token(Token = "0x60020BD")]
	public static T AsRef(Void* source) { }

	[Address(RVA = "0x11DD15C", Offset = "0x11DD15C", Length = "0x8")]
	[Token(Token = "0x60020BF")]
	public static void InitBlockUnaligned(ref byte startAddress, byte value, uint byteCount) { }

	[Address(RVA = "0xF5D1E8", Offset = "0xF5D1E8", Length = "0xC")]
	[Token(Token = "0x60020C4")]
	public static bool IsAddressLessThan(ref T left, ref T right) { }

	[Address(RVA = "0xF5D1F4", Offset = "0xF5D1F4", Length = "0x44")]
	[Token(Token = "0x60020C0")]
	public static T Read(Void* source) { }

	[Address(RVA = "0xF5D238", Offset = "0xF5D238", Length = "0x44")]
	[Token(Token = "0x60020C1")]
	public static T ReadUnaligned(ref byte source) { }

	[Address(RVA = "0xF5D27C", Offset = "0xF5D27C", Length = "0x28")]
	[Token(Token = "0x60020C2")]
	public static int SizeOf() { }

	[Address(RVA = "0xF5D2A4", Offset = "0xF5D2A4", Length = "0x84")]
	[Token(Token = "0x60020C3")]
	public static void WriteUnaligned(ref byte destination, T value) { }

}

