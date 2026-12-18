namespace Microsoft.Win32.SafeHandles;

[Token(Token = "0x2000058")]
internal static class SafeHandleCache
{
	[Token(Token = "0x400018E")]
	private static T s_invalidHandle; //Field offset: 0x0

	[Address(RVA = "0x10487C0", Offset = "0x10487C0", Length = "0x60")]
	[Token(Token = "0x60001DF")]
	internal static bool IsCachedInvalidHandle(SafeHandle handle) { }

}

