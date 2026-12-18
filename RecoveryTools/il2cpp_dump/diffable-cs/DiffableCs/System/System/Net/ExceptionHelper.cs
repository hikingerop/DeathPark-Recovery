namespace System.Net;

[Token(Token = "0x20001F8")]
internal static class ExceptionHelper
{

	[Token(Token = "0x170002BC")]
	internal static NotImplementedException MethodNotImplementedException
	{
		[Address(RVA = "0x175E778", Offset = "0x175E778", Length = "0x80")]
		[Token(Token = "0x6000D09")]
		internal get { } //Length: 128
	}

	[Token(Token = "0x170002BD")]
	internal static NotImplementedException PropertyNotImplementedException
	{
		[Address(RVA = "0x175E6D4", Offset = "0x175E6D4", Length = "0x80")]
		[Token(Token = "0x6000D0A")]
		internal get { } //Length: 128
	}

	[Token(Token = "0x170002BF")]
	internal static NotSupportedException PropertyNotSupportedException
	{
		[Address(RVA = "0x175D560", Offset = "0x175D560", Length = "0x80")]
		[Token(Token = "0x6000D0C")]
		internal get { } //Length: 128
	}

	[Token(Token = "0x170002C0")]
	internal static WebException RequestAbortedException
	{
		[Address(RVA = "0x1756874", Offset = "0x1756874", Length = "0x90")]
		[Token(Token = "0x6000D0D")]
		internal get { } //Length: 144
	}

	[Token(Token = "0x170002BE")]
	internal static WebException TimeoutException
	{
		[Address(RVA = "0x1759AC0", Offset = "0x1759AC0", Length = "0x78")]
		[Token(Token = "0x6000D0B")]
		internal get { } //Length: 120
	}

	[Address(RVA = "0x175E778", Offset = "0x175E778", Length = "0x80")]
	[Token(Token = "0x6000D09")]
	internal static NotImplementedException get_MethodNotImplementedException() { }

	[Address(RVA = "0x175E6D4", Offset = "0x175E6D4", Length = "0x80")]
	[Token(Token = "0x6000D0A")]
	internal static NotImplementedException get_PropertyNotImplementedException() { }

	[Address(RVA = "0x175D560", Offset = "0x175D560", Length = "0x80")]
	[Token(Token = "0x6000D0C")]
	internal static NotSupportedException get_PropertyNotSupportedException() { }

	[Address(RVA = "0x1756874", Offset = "0x1756874", Length = "0x90")]
	[Token(Token = "0x6000D0D")]
	internal static WebException get_RequestAbortedException() { }

	[Address(RVA = "0x1759AC0", Offset = "0x1759AC0", Length = "0x78")]
	[Token(Token = "0x6000D0B")]
	internal static WebException get_TimeoutException() { }

}

