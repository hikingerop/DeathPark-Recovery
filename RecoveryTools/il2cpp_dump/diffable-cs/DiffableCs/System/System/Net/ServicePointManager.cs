namespace System.Net;

[Token(Token = "0x200025D")]
public class ServicePointManager
{
	[Token(Token = "0x200025E")]
	public class SPKey
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009D5")]
		private Uri uri; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009D6")]
		private Uri proxy; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009D7")]
		private bool use_connect; //Field offset: 0x20

		[Token(Token = "0x1700037A")]
		public bool UsesProxy
		{
			[Address(RVA = "0x1785748", Offset = "0x1785748", Length = "0x60")]
			[Token(Token = "0x6000FA9")]
			 get { } //Length: 96
		}

		[Address(RVA = "0x1785674", Offset = "0x1785674", Length = "0x3C")]
		[Token(Token = "0x6000FA8")]
		public SPKey(Uri uri, Uri proxy, bool use_connect) { }

		[Address(RVA = "0x1785870", Offset = "0x1785870", Length = "0xF4")]
		[Token(Token = "0x6000FAB")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x1785748", Offset = "0x1785748", Length = "0x60")]
		[Token(Token = "0x6000FA9")]
		public bool get_UsesProxy() { }

		[Address(RVA = "0x17857A8", Offset = "0x17857A8", Length = "0xC8")]
		[Token(Token = "0x6000FAA")]
		public virtual int GetHashCode() { }

	}

	[Token(Token = "0x40009C7")]
	private static ConcurrentDictionary<SPKey, ServicePoint> servicePoints; //Field offset: 0x0
	[Token(Token = "0x40009C8")]
	private static ICertificatePolicy policy; //Field offset: 0x8
	[Token(Token = "0x40009C9")]
	private static int defaultConnectionLimit; //Field offset: 0x10
	[Token(Token = "0x40009CA")]
	private static int maxServicePointIdleTime; //Field offset: 0x14
	[Token(Token = "0x40009CB")]
	private static int maxServicePoints; //Field offset: 0x18
	[Token(Token = "0x40009CC")]
	private static int dnsRefreshTimeout; //Field offset: 0x1C
	[Token(Token = "0x40009CD")]
	private static bool _checkCRL; //Field offset: 0x20
	[Token(Token = "0x40009CE")]
	private static SecurityProtocolType _securityProtocol; //Field offset: 0x24
	[Token(Token = "0x40009CF")]
	private static bool expectContinue; //Field offset: 0x28
	[Token(Token = "0x40009D0")]
	private static bool useNagle; //Field offset: 0x29
	[Token(Token = "0x40009D1")]
	private static ServerCertValidationCallback server_cert_cb; //Field offset: 0x30
	[Token(Token = "0x40009D2")]
	private static bool tcp_keepalive; //Field offset: 0x38
	[Token(Token = "0x40009D3")]
	private static int tcp_keepalive_time; //Field offset: 0x3C
	[Token(Token = "0x40009D4")]
	private static int tcp_keepalive_interval; //Field offset: 0x40

	[MonoTODO("CRL checks not implemented")]
	[Token(Token = "0x17000375")]
	public static bool CheckCertificateRevocationList
	{
		[Address(RVA = "0x1784E28", Offset = "0x1784E28", Length = "0x58")]
		[Token(Token = "0x6000FA1")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000376")]
	public static int DnsRefreshTimeout
	{
		[Address(RVA = "0x1784E80", Offset = "0x1784E80", Length = "0x58")]
		[Token(Token = "0x6000FA2")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000377")]
	public static SecurityProtocolType SecurityProtocol
	{
		[Address(RVA = "0x1784ED8", Offset = "0x1784ED8", Length = "0x58")]
		[Token(Token = "0x6000FA3")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000379")]
	public static RemoteCertificateValidationCallback ServerCertificateValidationCallback
	{
		[Address(RVA = "0x1784F88", Offset = "0x1784F88", Length = "0x88")]
		[Token(Token = "0x6000FA5")]
		 get { } //Length: 136
	}

	[Token(Token = "0x17000378")]
	internal static ServerCertValidationCallback ServerCertValidationCallback
	{
		[Address(RVA = "0x1784F30", Offset = "0x1784F30", Length = "0x58")]
		[Token(Token = "0x6000FA4")]
		internal get { } //Length: 88
	}

	[Address(RVA = "0x1784D20", Offset = "0x1784D20", Length = "0xB0")]
	[Token(Token = "0x6000F9F")]
	private static ServicePointManager() { }

	[Address(RVA = "0x1785010", Offset = "0x1785010", Length = "0x664")]
	[Token(Token = "0x6000FA6")]
	public static ServicePoint FindServicePoint(Uri address, IWebProxy proxy) { }

	[Address(RVA = "0x1784E28", Offset = "0x1784E28", Length = "0x58")]
	[Token(Token = "0x6000FA1")]
	public static bool get_CheckCertificateRevocationList() { }

	[Address(RVA = "0x1784E80", Offset = "0x1784E80", Length = "0x58")]
	[Token(Token = "0x6000FA2")]
	public static int get_DnsRefreshTimeout() { }

	[Address(RVA = "0x1784ED8", Offset = "0x1784ED8", Length = "0x58")]
	[Token(Token = "0x6000FA3")]
	public static SecurityProtocolType get_SecurityProtocol() { }

	[Address(RVA = "0x1784F88", Offset = "0x1784F88", Length = "0x88")]
	[Token(Token = "0x6000FA5")]
	public static RemoteCertificateValidationCallback get_ServerCertificateValidationCallback() { }

	[Address(RVA = "0x1784F30", Offset = "0x1784F30", Length = "0x58")]
	[Token(Token = "0x6000FA4")]
	internal static ServerCertValidationCallback get_ServerCertValidationCallback() { }

	[Address(RVA = "0x1784DD0", Offset = "0x1784DD0", Length = "0x58")]
	[Token(Token = "0x6000FA0")]
	internal static ICertificatePolicy GetLegacyCertificatePolicy() { }

	[Address(RVA = "0x17856B0", Offset = "0x17856B0", Length = "0x98")]
	[Token(Token = "0x6000FA7")]
	internal static void RemoveServicePoint(ServicePoint sp) { }

}

