namespace System;

[ComVisible(True)]
[Token(Token = "0x2000154")]
public static class Buffer
{

	[Address(RVA = "0x12C4078", Offset = "0x12C4078", Length = "0x4")]
	[Token(Token = "0x6000D25")]
	private static int _ByteLength(Array array) { }

	[Address(RVA = "0x12C4268", Offset = "0x12C4268", Length = "0x1A8")]
	[Token(Token = "0x6000D2A")]
	public static void BlockCopy(Array src, int srcOffset, Array dst, int dstOffset, int count) { }

	[Address(RVA = "0x12C41D4", Offset = "0x12C41D4", Length = "0x94")]
	[Token(Token = "0x6000D29")]
	public static int ByteLength(Array array) { }

	[Address(RVA = "0x12C3F54", Offset = "0x12C3F54", Length = "0x124")]
	[Token(Token = "0x6000D24")]
	internal static int IndexOfByte(Byte* src, byte value, int index, int count) { }

	[Address(RVA = "0x12C3F50", Offset = "0x12C3F50", Length = "0x4")]
	[Token(Token = "0x6000D23")]
	internal static bool InternalBlockCopy(Array src, int srcOffsetBytes, Array dst, int dstOffsetBytes, int byteCount) { }

	[Address(RVA = "0x12C41D0", Offset = "0x12C41D0", Length = "0x4")]
	[Token(Token = "0x6000D28")]
	internal static void InternalMemcpy(Byte* dest, Byte* src, int count) { }

	[Address(RVA = "0x12C40A0", Offset = "0x12C40A0", Length = "0x34")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000D27")]
	internal static void Memcpy(Byte* pDest, int destIndex, Byte[] src, int srcIndex, int len) { }

	[Address(RVA = "0x12C40D4", Offset = "0x12C40D4", Length = "0xFC")]
	[Token(Token = "0x6000D2F")]
	internal static void Memcpy(Byte* dest, Byte* src, int len) { }

	[Address(RVA = "0x12C45D8", Offset = "0x12C45D8", Length = "0xB4")]
	[Token(Token = "0x6000D2E")]
	private static void memcpy1(Byte* dest, Byte* src, int size) { }

	[Address(RVA = "0x12C4554", Offset = "0x12C4554", Length = "0x84")]
	[Token(Token = "0x6000D2D")]
	internal static void memcpy2(Byte* dest, Byte* src, int size) { }

	[Address(RVA = "0x12C44C0", Offset = "0x12C44C0", Length = "0x94")]
	[Token(Token = "0x6000D2C")]
	internal static void memcpy4(Byte* dest, Byte* src, int size) { }

	[Address(RVA = "0x12C4498", Offset = "0x12C4498", Length = "0x28")]
	[Token(Token = "0x6000D30")]
	internal static void Memmove(Byte* dest, Byte* src, uint len) { }

	[Address(RVA = "0xF0389C", Offset = "0xF0389C", Length = "0xCC")]
	[Token(Token = "0x6000D31")]
	internal static void Memmove(ref T destination, ref T source, ulong elementCount) { }

	[Address(RVA = "0x12C4410", Offset = "0x12C4410", Length = "0x88")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000D2B")]
	public static void MemoryCopy(Void* source, Void* destination, long destinationSizeInBytes, long sourceBytesToCopy) { }

	[Address(RVA = "0x12C407C", Offset = "0x12C407C", Length = "0x24")]
	[Token(Token = "0x6000D26")]
	internal static void ZeroMemory(Byte* src, long len) { }

}

