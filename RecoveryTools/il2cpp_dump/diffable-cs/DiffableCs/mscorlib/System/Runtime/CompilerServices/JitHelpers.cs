namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000481")]
internal static class JitHelpers
{

	[Address(RVA = "0xF2BABC", Offset = "0xF2BABC", Length = "0x44")]
	[Token(Token = "0x6002094")]
	internal static T UnsafeCast(object o) { }

	[Address(RVA = "0xF2BB00", Offset = "0xF2BB00", Length = "0xA0")]
	[Token(Token = "0x6002095")]
	internal static int UnsafeEnumCast(T val) { }

	[Address(RVA = "0xF2BBA0", Offset = "0xF2BBA0", Length = "0xA0")]
	[Token(Token = "0x6002096")]
	internal static long UnsafeEnumCastLong(T val) { }

}

