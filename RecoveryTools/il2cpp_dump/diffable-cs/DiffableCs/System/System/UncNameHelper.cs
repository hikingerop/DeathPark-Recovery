namespace System;

[Token(Token = "0x200008B")]
internal class UncNameHelper
{

	[Address(RVA = "0x16DDCE8", Offset = "0x16DDCE8", Length = "0x2B0")]
	[Token(Token = "0x600026F")]
	internal static bool IsValid(Char* name, ushort start, ref int returnedEnd, bool notImplicitFile) { }

	[Address(RVA = "0x16DDCE4", Offset = "0x16DDCE4", Length = "0x4")]
	[Token(Token = "0x600026E")]
	internal static string ParseCanonicalName(string str, int start, int end, ref bool loopback) { }

}

