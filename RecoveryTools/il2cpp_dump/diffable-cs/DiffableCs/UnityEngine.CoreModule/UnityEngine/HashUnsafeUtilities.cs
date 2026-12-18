namespace UnityEngine;

[Token(Token = "0x2000113")]
public static class HashUnsafeUtilities
{

	[Address(RVA = "0x1A1C0D8", Offset = "0x1A1C0D8", Length = "0x4")]
	[Token(Token = "0x6000748")]
	public static void ComputeHash128(Void* data, ulong dataSize, UInt64* hash1, UInt64* hash2) { }

	[Address(RVA = "0x1A1C098", Offset = "0x1A1C098", Length = "0x40")]
	[Token(Token = "0x6000749")]
	public static void ComputeHash128(Void* data, ulong dataSize, Hash128* hash) { }

}

