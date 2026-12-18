namespace System.Threading;

[Token(Token = "0x2000219")]
internal static class NativeEventCalls
{

	[Address(RVA = "0x1305C1C", Offset = "0x1305C1C", Length = "0x4")]
	[Token(Token = "0x60012BE")]
	public static void CloseEvent_internal(IntPtr handle) { }

	[Address(RVA = "0x1305A50", Offset = "0x1305A50", Length = "0x4")]
	[Token(Token = "0x60012B9")]
	private static IntPtr CreateEvent_icall(bool manual, bool initial, Char* name, int name_length, out int errorCode) { }

	[Address(RVA = "0x13059FC", Offset = "0x13059FC", Length = "0x54")]
	[Token(Token = "0x60012B8")]
	public static IntPtr CreateEvent_internal(bool manual, bool initial, string name, out int errorCode) { }

	[Address(RVA = "0x1305B38", Offset = "0x1305B38", Length = "0xE0")]
	[Token(Token = "0x60012BC")]
	public static bool ResetEvent(SafeWaitHandle handle) { }

	[Address(RVA = "0x1305C18", Offset = "0x1305C18", Length = "0x4")]
	[Token(Token = "0x60012BD")]
	private static bool ResetEvent_internal(IntPtr handle) { }

	[Address(RVA = "0x1305A54", Offset = "0x1305A54", Length = "0xE0")]
	[Token(Token = "0x60012BA")]
	public static bool SetEvent(SafeWaitHandle handle) { }

	[Address(RVA = "0x1305B34", Offset = "0x1305B34", Length = "0x4")]
	[Token(Token = "0x60012BB")]
	private static bool SetEvent_internal(IntPtr handle) { }

}

