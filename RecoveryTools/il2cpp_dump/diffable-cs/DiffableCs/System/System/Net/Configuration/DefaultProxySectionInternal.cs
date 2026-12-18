namespace System.Net.Configuration;

[Token(Token = "0x2000291")]
internal sealed class DefaultProxySectionInternal
{
	[Token(Token = "0x4000B0F")]
	private static object classSyncObject; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B0E")]
	private IWebProxy webProxy; //Field offset: 0x10

	[Token(Token = "0x170003C2")]
	internal static object ClassSyncObject
	{
		[Address(RVA = "0x16C2360", Offset = "0x16C2360", Length = "0x98")]
		[Token(Token = "0x60010D9")]
		internal get { } //Length: 152
	}

	[Token(Token = "0x170003C3")]
	internal IWebProxy WebProxy
	{
		[Address(RVA = "0x16C2518", Offset = "0x16C2518", Length = "0x8")]
		[Token(Token = "0x60010DB")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x16C2510", Offset = "0x16C2510", Length = "0x8")]
	[Token(Token = "0x60010DC")]
	public DefaultProxySectionInternal() { }

	[Address(RVA = "0x16C2360", Offset = "0x16C2360", Length = "0x98")]
	[Token(Token = "0x60010D9")]
	internal static object get_ClassSyncObject() { }

	[Address(RVA = "0x16C2518", Offset = "0x16C2518", Length = "0x8")]
	[Token(Token = "0x60010DB")]
	internal IWebProxy get_WebProxy() { }

	[Address(RVA = "0x16C2350", Offset = "0x16C2350", Length = "0x8")]
	[Token(Token = "0x60010D7")]
	private static IWebProxy GetDefaultProxy_UsingOldMonoCode() { }

	[Address(RVA = "0x16C23F8", Offset = "0x16C23F8", Length = "0x118")]
	[Token(Token = "0x60010DA")]
	internal static DefaultProxySectionInternal GetSection() { }

	[Address(RVA = "0x16C2358", Offset = "0x16C2358", Length = "0x8")]
	[Token(Token = "0x60010D8")]
	private static IWebProxy GetSystemWebProxy() { }

}

