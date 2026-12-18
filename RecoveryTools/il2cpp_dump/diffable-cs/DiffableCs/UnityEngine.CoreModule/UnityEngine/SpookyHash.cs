namespace UnityEngine;

[Token(Token = "0x2000114")]
internal static class SpookyHash
{
	[Token(Token = "0x2000115")]
	private struct U
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400038C")]
		public Byte* p8; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400038D")]
		public UInt32* p32; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400038E")]
		public UInt64* p64; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400038F")]
		public ulong i; //Field offset: 0x0

		[Address(RVA = "0x1A1C634", Offset = "0x1A1C634", Length = "0x8")]
		[Token(Token = "0x6000752")]
		public U(UInt16* p8) { }

	}


	[Address(RVA = "0x1A1C9E4", Offset = "0x1A1C9E4", Length = "0x1B8")]
	[Token(Token = "0x600074B")]
	private static void End(UInt64* data, ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3, ref ulong h4, ref ulong h5, ref ulong h6, ref ulong h7, ref ulong h8, ref ulong h9, ref ulong h10, ref ulong h11) { }

	[Address(RVA = "0x1A1CB9C", Offset = "0x1A1CB9C", Length = "0x1F4")]
	[Token(Token = "0x600074C")]
	private static void EndPartial(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3, ref ulong h4, ref ulong h5, ref ulong h6, ref ulong h7, ref ulong h8, ref ulong h9, ref ulong h10, ref ulong h11) { }

	[Address(RVA = "0x1A1C0DC", Offset = "0x1A1C0DC", Length = "0x2A4")]
	[Token(Token = "0x600074A")]
	public static void Hash(Void* message, ulong length, UInt64* hash1, UInt64* hash2) { }

	[Address(RVA = "0x1A1C63C", Offset = "0x1A1C63C", Length = "0x3A8")]
	[Token(Token = "0x6000751")]
	private static void Mix(UInt64* data, ref ulong s0, ref ulong s1, ref ulong s2, ref ulong s3, ref ulong s4, ref ulong s5, ref ulong s6, ref ulong s7, ref ulong s8, ref ulong s9, ref ulong s10, ref ulong s11) { }

	[Address(RVA = "0x1A1CD90", Offset = "0x1A1CD90", Length = "0x14")]
	[Token(Token = "0x600074D")]
	private static void Rot64(ref ulong x, int k) { }

	[Address(RVA = "0x1A1C380", Offset = "0x1A1C380", Length = "0x2B4")]
	[Token(Token = "0x600074E")]
	private static void Short(Void* message, ulong length, UInt64* hash1, UInt64* hash2) { }

	[Address(RVA = "0x1A1CF58", Offset = "0x1A1CF58", Length = "0x194")]
	[Token(Token = "0x6000750")]
	private static void ShortEnd(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3) { }

	[Address(RVA = "0x1A1CDA4", Offset = "0x1A1CDA4", Length = "0x1B4")]
	[Token(Token = "0x600074F")]
	private static void ShortMix(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3) { }

}

