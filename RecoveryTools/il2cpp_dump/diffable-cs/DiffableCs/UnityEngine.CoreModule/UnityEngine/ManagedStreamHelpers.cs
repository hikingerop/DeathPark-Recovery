namespace UnityEngine;

[Token(Token = "0x200017F")]
internal static class ManagedStreamHelpers
{

	[Address(RVA = "0x1A33184", Offset = "0x1A33184", Length = "0xAC")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000A83")]
	internal static void ManagedStreamLength(Stream stream, IntPtr returnValueAddress) { }

	[Address(RVA = "0x1A32FE4", Offset = "0x1A32FE4", Length = "0xD4")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000A81")]
	internal static void ManagedStreamRead(Byte[] buffer, int offset, int count, Stream stream, IntPtr returnValueAddress) { }

	[Address(RVA = "0x1A330B8", Offset = "0x1A330B8", Length = "0xCC")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000A82")]
	internal static void ManagedStreamSeek(long offset, uint origin, Stream stream, IntPtr returnValueAddress) { }

	[Address(RVA = "0x1A32EE0", Offset = "0x1A32EE0", Length = "0x104")]
	[Token(Token = "0x6000A80")]
	internal static void ValidateLoadFromStream(Stream stream) { }

}

