namespace System.Net;

[Token(Token = "0x20001E0")]
internal class FtpMethodInfo
{
	[Token(Token = "0x4000731")]
	private static readonly FtpMethodInfo[] s_knownMethodInfo; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400072D")]
	internal string Method; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400072E")]
	internal FtpOperation Operation; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400072F")]
	internal FtpMethodFlags Flags; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000730")]
	internal string HttpCommand; //Field offset: 0x20

	[Token(Token = "0x17000289")]
	internal bool IsCommandOnly
	{
		[Address(RVA = "0x175610C", Offset = "0x175610C", Length = "0x10")]
		[Token(Token = "0x6000C84")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x1700028B")]
	internal bool IsDownload
	{
		[Address(RVA = "0x1756F50", Offset = "0x1756F50", Length = "0xC")]
		[Token(Token = "0x6000C86")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x1700028A")]
	internal bool IsUpload
	{
		[Address(RVA = "0x1756F44", Offset = "0x1756F44", Length = "0xC")]
		[Token(Token = "0x6000C85")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x1700028C")]
	internal bool ShouldParseForResponseUri
	{
		[Address(RVA = "0x17547E0", Offset = "0x17547E0", Length = "0xC")]
		[Token(Token = "0x6000C87")]
		internal get { } //Length: 12
	}

	[Address(RVA = "0x175849C", Offset = "0x175849C", Length = "0x5C8")]
	[Token(Token = "0x6000C89")]
	private static FtpMethodInfo() { }

	[Address(RVA = "0x17582F8", Offset = "0x17582F8", Length = "0x44")]
	[Token(Token = "0x6000C82")]
	internal FtpMethodInfo(string method, FtpOperation operation, FtpMethodFlags flags, string httpCommand) { }

	[Address(RVA = "0x175610C", Offset = "0x175610C", Length = "0x10")]
	[Token(Token = "0x6000C84")]
	internal bool get_IsCommandOnly() { }

	[Address(RVA = "0x1756F50", Offset = "0x1756F50", Length = "0xC")]
	[Token(Token = "0x6000C86")]
	internal bool get_IsDownload() { }

	[Address(RVA = "0x1756F44", Offset = "0x1756F44", Length = "0xC")]
	[Token(Token = "0x6000C85")]
	internal bool get_IsUpload() { }

	[Address(RVA = "0x17547E0", Offset = "0x17547E0", Length = "0xC")]
	[Token(Token = "0x6000C87")]
	internal bool get_ShouldParseForResponseUri() { }

	[Address(RVA = "0x175833C", Offset = "0x175833C", Length = "0x160")]
	[Token(Token = "0x6000C88")]
	internal static FtpMethodInfo GetMethodInfo(string method) { }

	[Address(RVA = "0x1755F90", Offset = "0x1755F90", Length = "0x10")]
	[Token(Token = "0x6000C83")]
	internal bool HasFlag(FtpMethodFlags flags) { }

}

