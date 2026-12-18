namespace System.Net;

[Token(Token = "0x2000231")]
public class WebProxy : IWebProxy, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008D8")]
	private bool _UseRegistry; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40008D9")]
	private bool _BypassOnLocal; //Field offset: 0x11
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x40008DA")]
	private bool m_EnableAutoproxy; //Field offset: 0x12
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008DB")]
	private Uri _ProxyAddress; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008DC")]
	private ArrayList _BypassList; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008DD")]
	private ICredentials _Credentials; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008DE")]
	private Regex[] _RegExBypassList; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008DF")]
	private Hashtable _ProxyHostAddresses; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008E0")]
	private AutoWebProxyScriptEngine m_ScriptEngine; //Field offset: 0x40

	[Token(Token = "0x17000324")]
	public override ICredentials Credentials
	{
		[Address(RVA = "0x1774548", Offset = "0x1774548", Length = "0x8")]
		[Token(Token = "0x6000E85")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000326")]
	internal AutoWebProxyScriptEngine ScriptEngine
	{
		[Address(RVA = "0x1775284", Offset = "0x1775284", Length = "0x8")]
		[Token(Token = "0x6000E92")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000325")]
	public bool UseDefaultCredentials
	{
		[Address(RVA = "0x1774550", Offset = "0x1774550", Length = "0x7C")]
		[Token(Token = "0x6000E86")]
		 get { } //Length: 124
		[Address(RVA = "0x17745CC", Offset = "0x17745CC", Length = "0x74")]
		[Token(Token = "0x6000E87")]
		 set { } //Length: 116
	}

	[Address(RVA = "0x1774268", Offset = "0x1774268", Length = "0x14")]
	[Token(Token = "0x6000E83")]
	public WebProxy() { }

	[Address(RVA = "0x177427C", Offset = "0x177427C", Length = "0xAC")]
	[Token(Token = "0x6000E84")]
	public WebProxy(Uri Address, bool BypassOnLocal, String[] BypassList, ICredentials Credentials) { }

	[Address(RVA = "0x17752EC", Offset = "0x17752EC", Length = "0x30")]
	[Token(Token = "0x6000E94")]
	internal WebProxy(bool enableAutoproxy) { }

	[Address(RVA = "0x1774DF4", Offset = "0x1774DF4", Length = "0x354")]
	[Token(Token = "0x6000E8F")]
	protected WebProxy(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1775328", Offset = "0x1775328", Length = "0x2CC")]
	[Token(Token = "0x6000E98")]
	private static bool AreAllBypassed(IEnumerable<String> proxies, bool checkFirstOnly) { }

	[Address(RVA = "0x177528C", Offset = "0x177528C", Length = "0x60")]
	[Token(Token = "0x6000E93")]
	public static IWebProxy CreateDefaultProxy() { }

	[Address(RVA = "0x1774548", Offset = "0x1774548", Length = "0x8")]
	[Token(Token = "0x6000E85")]
	public override ICredentials get_Credentials() { }

	[Address(RVA = "0x1775284", Offset = "0x1775284", Length = "0x8")]
	[Token(Token = "0x6000E92")]
	internal AutoWebProxyScriptEngine get_ScriptEngine() { }

	[Address(RVA = "0x1774550", Offset = "0x1774550", Length = "0x7C")]
	[Token(Token = "0x6000E86")]
	public bool get_UseDefaultCredentials() { }

	[Address(RVA = "0x1775160", Offset = "0x1775160", Length = "0x124")]
	[Token(Token = "0x6000E91")]
	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1774640", Offset = "0x1774640", Length = "0x198")]
	[Token(Token = "0x6000E88")]
	public override Uri GetProxy(Uri destination) { }

	[Address(RVA = "0x17747D8", Offset = "0x17747D8", Length = "0x4C")]
	[Token(Token = "0x6000E96")]
	private bool GetProxyAuto(Uri destination, out Uri proxyUri) { }

	[Address(RVA = "0x1774CD0", Offset = "0x1774CD0", Length = "0xE0")]
	[Token(Token = "0x6000E8D")]
	public override bool IsBypassed(Uri host) { }

	[Address(RVA = "0x1774DB0", Offset = "0x1774DB0", Length = "0x44")]
	[Token(Token = "0x6000E97")]
	private bool IsBypassedAuto(Uri destination, out bool isBypassed) { }

	[Address(RVA = "0x1774824", Offset = "0x1774824", Length = "0xC8")]
	[Token(Token = "0x6000E8E")]
	private bool IsBypassedManual(Uri host) { }

	[Address(RVA = "0x1774A84", Offset = "0x1774A84", Length = "0x15C")]
	[Token(Token = "0x6000E8B")]
	private bool IsLocal(Uri host) { }

	[Address(RVA = "0x1774BE0", Offset = "0x1774BE0", Length = "0xF0")]
	[Token(Token = "0x6000E8C")]
	private bool IsLocalInProxyHash(Uri host) { }

	[Address(RVA = "0x17748EC", Offset = "0x17748EC", Length = "0x198")]
	[Token(Token = "0x6000E8A")]
	private bool IsMatchInBypassList(Uri input) { }

	[Address(RVA = "0x17755F4", Offset = "0x17755F4", Length = "0x9C")]
	[Token(Token = "0x6000E99")]
	private static Uri ProxyUri(string proxyName) { }

	[Address(RVA = "0x17745CC", Offset = "0x17745CC", Length = "0x74")]
	[Token(Token = "0x6000E87")]
	public void set_UseDefaultCredentials(bool value) { }

	[Address(RVA = "0x1775154", Offset = "0x1775154", Length = "0xC")]
	[Token(Token = "0x6000E90")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1775148", Offset = "0x1775148", Length = "0xC")]
	[Token(Token = "0x6000E95")]
	internal void UnsafeUpdateFromRegistry() { }

	[Address(RVA = "0x1774328", Offset = "0x1774328", Length = "0x220")]
	[Token(Token = "0x6000E89")]
	private void UpdateRegExList(bool canThrow) { }

}

