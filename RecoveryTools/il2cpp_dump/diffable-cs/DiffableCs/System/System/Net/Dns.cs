namespace System.Net;

[Token(Token = "0x2000246")]
public static class Dns
{
	[Token(Token = "0x2000247")]
	private sealed class GetHostAddressesCallback : MulticastDelegate
	{

		[Address(RVA = "0x177A548", Offset = "0x177A548", Length = "0x9C")]
		[Token(Token = "0x6000EED")]
		public GetHostAddressesCallback(object object, IntPtr method) { }

		[Address(RVA = "0x177A5E4", Offset = "0x177A5E4", Length = "0x20")]
		[Token(Token = "0x6000EEF")]
		public override IAsyncResult BeginInvoke(string hostName, AsyncCallback callback, object object) { }

		[Address(RVA = "0x177A70C", Offset = "0x177A70C", Length = "0xC")]
		[Token(Token = "0x6000EF0")]
		public override IPAddress[] EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x177B1A0", Offset = "0x177B1A0", Length = "0x14")]
		[Token(Token = "0x6000EEE")]
		public override IPAddress[] Invoke(string hostName) { }

	}


	[Address(RVA = "0x177A3C0", Offset = "0x177A3C0", Length = "0x188")]
	[Token(Token = "0x6000EDF")]
	public static IAsyncResult BeginGetHostAddresses(string hostNameOrAddress, AsyncCallback requestCallback, object state) { }

	[Address(RVA = "0x177A604", Offset = "0x177A604", Length = "0x108")]
	[Token(Token = "0x6000EE0")]
	public static IPAddress[] EndGetHostAddresses(IAsyncResult asyncResult) { }

	[Address(RVA = "0x177A724", Offset = "0x177A724", Length = "0x64")]
	[Token(Token = "0x6000EE4")]
	private static void Error_11001(string hostName) { }

	[Address(RVA = "0x177AE8C", Offset = "0x177AE8C", Length = "0x1D4")]
	[Token(Token = "0x6000EE9")]
	public static IPAddress[] GetHostAddresses(string hostNameOrAddress) { }

	[Address(RVA = "0x177B084", Offset = "0x177B084", Length = "0x11C")]
	[Token(Token = "0x6000EEC")]
	public static Task<IPAddress[]> GetHostAddressesAsync(string hostNameOrAddress) { }

	[Address(RVA = "0x177A71C", Offset = "0x177A71C", Length = "0x4")]
	[Token(Token = "0x6000EE2")]
	private static bool GetHostByAddr_icall(string addr, out string h_name, out String[] h_aliases, out String[] h_addr_list, int hint) { }

	[Address(RVA = "0x177AAA4", Offset = "0x177AAA4", Length = "0x12C")]
	[Token(Token = "0x6000EE6")]
	private static IPHostEntry GetHostByAddressFromString(string address, bool parse) { }

	[Address(RVA = "0x177ADA4", Offset = "0x177ADA4", Length = "0xE8")]
	[Obsolete("Use GetHostEntry instead")]
	[Token(Token = "0x6000EEA")]
	public static IPHostEntry GetHostByName(string hostName) { }

	[Address(RVA = "0x177A718", Offset = "0x177A718", Length = "0x4")]
	[Token(Token = "0x6000EE1")]
	private static bool GetHostByName_icall(string host, out string h_name, out String[] h_aliases, out String[] h_addr_list, int hint) { }

	[Address(RVA = "0x177ABD0", Offset = "0x177ABD0", Length = "0x16C")]
	[Token(Token = "0x6000EE7")]
	public static IPHostEntry GetHostEntry(string hostNameOrAddress) { }

	[Address(RVA = "0x177AD3C", Offset = "0x177AD3C", Length = "0x68")]
	[Token(Token = "0x6000EE8")]
	public static IPHostEntry GetHostEntry(IPAddress address) { }

	[Address(RVA = "0x177B060", Offset = "0x177B060", Length = "0x24")]
	[Token(Token = "0x6000EEB")]
	public static string GetHostName() { }

	[Address(RVA = "0x177A720", Offset = "0x177A720", Length = "0x4")]
	[Token(Token = "0x6000EE3")]
	private static bool GetHostName_icall(out string h_name) { }

	[Address(RVA = "0x177A788", Offset = "0x177A788", Length = "0x31C")]
	[Token(Token = "0x6000EE5")]
	private static IPHostEntry hostent_to_IPHostEntry(string originalHostName, string h_name, String[] h_aliases, String[] h_addrlist) { }

}

