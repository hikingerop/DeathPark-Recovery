namespace System.Net;

[Token(Token = "0x2000232")]
internal class AutoWebProxyScriptEngine
{

	[Address(RVA = "0x177531C", Offset = "0x177531C", Length = "0xC")]
	[Token(Token = "0x6000E9A")]
	public bool GetProxies(Uri destination, out IList<String>& proxyList) { }

	[Address(RVA = "0x1775690", Offset = "0x1775690", Length = "0xC")]
	[Token(Token = "0x6000E9B")]
	public bool GetProxies(Uri destination, out IList<String>& proxyList, ref int syncStatus) { }

}

