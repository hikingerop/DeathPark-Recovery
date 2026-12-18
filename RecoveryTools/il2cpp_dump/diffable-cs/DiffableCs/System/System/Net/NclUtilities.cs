namespace System.Net;

[Token(Token = "0x20001F6")]
internal static class NclUtilities
{
	[Token(Token = "0x40007CC")]
	private static IPAddress[] _LocalAddresses; //Field offset: 0x0
	[Token(Token = "0x40007CD")]
	private static object _LocalAddressesLock; //Field offset: 0x8
	[Token(Token = "0x40007CE")]
	internal static string _LocalDomainName; //Field offset: 0x10

	[Token(Token = "0x170002BA")]
	internal static IPAddress[] LocalAddresses
	{
		[Address(RVA = "0x175E9B0", Offset = "0x175E9B0", Length = "0x4F4")]
		[Token(Token = "0x6000D03")]
		internal get { } //Length: 1268
	}

	[Token(Token = "0x170002BB")]
	private static object LocalAddressesLock
	{
		[Address(RVA = "0x175EEBC", Offset = "0x175EEBC", Length = "0x9C")]
		[Token(Token = "0x6000D04")]
		private get { } //Length: 156
	}

	[Address(RVA = "0x175E9B0", Offset = "0x175E9B0", Length = "0x4F4")]
	[Token(Token = "0x6000D03")]
	internal static IPAddress[] get_LocalAddresses() { }

	[Address(RVA = "0x175EEBC", Offset = "0x175EEBC", Length = "0x9C")]
	[Token(Token = "0x6000D04")]
	private static object get_LocalAddressesLock() { }

	[Address(RVA = "0x175EEA4", Offset = "0x175EEA4", Length = "0x18")]
	[Token(Token = "0x6000D02")]
	private static IPHostEntry GetLocalHost() { }

	[Address(RVA = "0x175E924", Offset = "0x175E924", Length = "0x8C")]
	[Token(Token = "0x6000D01")]
	internal static bool IsAddressLocal(IPAddress ipAddress) { }

	[Address(RVA = "0x175E854", Offset = "0x175E854", Length = "0xD0")]
	[Token(Token = "0x6000D00")]
	internal static bool IsFatal(Exception exception) { }

}

