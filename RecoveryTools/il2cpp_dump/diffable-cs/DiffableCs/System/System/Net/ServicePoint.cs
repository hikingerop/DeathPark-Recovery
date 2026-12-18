namespace System.Net;

[Token(Token = "0x200025C")]
public class ServicePoint
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009B1")]
	private readonly Uri uri; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009B2")]
	private DateTime lastDnsResolve; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40009B3")]
	private Version protocolVersion; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40009B4")]
	private IPHostEntry host; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40009B5")]
	private bool usesProxy; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x40009B6")]
	private bool sendContinue; //Field offset: 0x31
	[FieldOffset(Offset = "0x32")]
	[Token(Token = "0x40009B7")]
	private bool useConnect; //Field offset: 0x32
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40009B8")]
	private object hostE; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40009B9")]
	private bool useNagle; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40009BA")]
	private BindIPEndPoint endPointCallback; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40009BB")]
	private bool tcp_keepalive; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40009BC")]
	private int tcp_keepalive_time; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40009BD")]
	private int tcp_keepalive_interval; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40009BE")]
	private bool disposed; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40009BF")]
	private int connectionLeaseTimeout; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40009C0")]
	private int receiveBufferSize; //Field offset: 0x64
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40009C1")]
	private readonly SPKey <Key>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40009C2")]
	private ServicePointScheduler <Scheduler>k__BackingField; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40009C3")]
	private int connectionLimit; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40009C4")]
	private int maxIdleTime; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40009C5")]
	private object m_ServerCertificateOrBytes; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40009C6")]
	private object m_ClientCertificateOrBytes; //Field offset: 0x88

	[Token(Token = "0x1700036B")]
	public Uri Address
	{
		[Address(RVA = "0x1784100", Offset = "0x1784100", Length = "0x8")]
		[Token(Token = "0x6000F88")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700036C")]
	public int ConnectionLimit
	{
		[Address(RVA = "0x1784108", Offset = "0x1784108", Length = "0x8")]
		[Token(Token = "0x6000F89")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700036E")]
	public bool Expect100Continue
	{
		[Address(RVA = "0x1784118", Offset = "0x1784118", Length = "0x8")]
		[Token(Token = "0x6000F8B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000373")]
	private bool HasTimedOut
	{
		[Address(RVA = "0x17843D8", Offset = "0x17843D8", Length = "0x12C")]
		[Token(Token = "0x6000F97")]
		private get { } //Length: 300
	}

	[Token(Token = "0x17000374")]
	internal IPHostEntry HostEntry
	{
		[Address(RVA = "0x1784504", Offset = "0x1784504", Length = "0x394")]
		[Token(Token = "0x6000F98")]
		internal get { } //Length: 916
	}

	[Token(Token = "0x17000369")]
	internal SPKey Key
	{
		[Address(RVA = "0x17840E8", Offset = "0x17840E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F85")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700036D")]
	public override Version ProtocolVersion
	{
		[Address(RVA = "0x1784110", Offset = "0x1784110", Length = "0x8")]
		[Token(Token = "0x6000F8A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700036A")]
	private ServicePointScheduler Scheduler
	{
		[Address(RVA = "0x17840F0", Offset = "0x17840F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F86")]
		private get { } //Length: 8
		[Address(RVA = "0x17840F8", Offset = "0x17840F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F87")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000370")]
	internal bool SendContinue
	{
		[Address(RVA = "0x1784130", Offset = "0x1784130", Length = "0x9C")]
		[Token(Token = "0x6000F8E")]
		internal get { } //Length: 156
		[Address(RVA = "0x17841CC", Offset = "0x17841CC", Length = "0x8")]
		[Token(Token = "0x6000F8F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000372")]
	internal bool UseConnect
	{
		[Address(RVA = "0x17843C8", Offset = "0x17843C8", Length = "0x8")]
		[Token(Token = "0x6000F95")]
		internal get { } //Length: 8
		[Address(RVA = "0x17843D0", Offset = "0x17843D0", Length = "0x8")]
		[Token(Token = "0x6000F96")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700036F")]
	public bool UseNagleAlgorithm
	{
		[Address(RVA = "0x1784120", Offset = "0x1784120", Length = "0x8")]
		[Token(Token = "0x6000F8C")]
		 get { } //Length: 8
		[Address(RVA = "0x1784128", Offset = "0x1784128", Length = "0x8")]
		[Token(Token = "0x6000F8D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000371")]
	internal bool UsesProxy
	{
		[Address(RVA = "0x17843B8", Offset = "0x17843B8", Length = "0x8")]
		[Token(Token = "0x6000F93")]
		internal get { } //Length: 8
		[Address(RVA = "0x17843C0", Offset = "0x17843C0", Length = "0x8")]
		[Token(Token = "0x6000F94")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1783E44", Offset = "0x1783E44", Length = "0xDC")]
	[Token(Token = "0x6000F84")]
	internal ServicePoint(SPKey key, Uri uri, int connectionLimit, int maxIdleTime) { }

	[Address(RVA = "0x1784B7C", Offset = "0x1784B7C", Length = "0x1A4")]
	[Token(Token = "0x6000F9E")]
	internal bool CallEndPointDelegate(Socket sock, IPEndPoint remote) { }

	[Address(RVA = "0x1784B04", Offset = "0x1784B04", Length = "0x10")]
	[Token(Token = "0x6000F9B")]
	internal void FreeServicePoint() { }

	[Address(RVA = "0x1784100", Offset = "0x1784100", Length = "0x8")]
	[Token(Token = "0x6000F88")]
	public Uri get_Address() { }

	[Address(RVA = "0x1784108", Offset = "0x1784108", Length = "0x8")]
	[Token(Token = "0x6000F89")]
	public int get_ConnectionLimit() { }

	[Address(RVA = "0x17843D8", Offset = "0x17843D8", Length = "0x12C")]
	[Token(Token = "0x6000F97")]
	private bool get_HasTimedOut() { }

	[Address(RVA = "0x1784504", Offset = "0x1784504", Length = "0x394")]
	[Token(Token = "0x6000F98")]
	internal IPHostEntry get_HostEntry() { }

	[Address(RVA = "0x17840E8", Offset = "0x17840E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F85")]
	internal SPKey get_Key() { }

	[Address(RVA = "0x1784110", Offset = "0x1784110", Length = "0x8")]
	[Token(Token = "0x6000F8A")]
	public override Version get_ProtocolVersion() { }

	[Address(RVA = "0x17840F0", Offset = "0x17840F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F86")]
	private ServicePointScheduler get_Scheduler() { }

	[Address(RVA = "0x1784130", Offset = "0x1784130", Length = "0x9C")]
	[Token(Token = "0x6000F8E")]
	internal bool get_SendContinue() { }

	[Address(RVA = "0x17843C8", Offset = "0x17843C8", Length = "0x8")]
	[Token(Token = "0x6000F95")]
	internal bool get_UseConnect() { }

	[Address(RVA = "0x1784120", Offset = "0x1784120", Length = "0x8")]
	[Token(Token = "0x6000F8C")]
	public bool get_UseNagleAlgorithm() { }

	[Address(RVA = "0x17843B8", Offset = "0x17843B8", Length = "0x8")]
	[Token(Token = "0x6000F93")]
	internal bool get_UsesProxy() { }

	[Address(RVA = "0x1784284", Offset = "0x1784284", Length = "0xB4")]
	[Token(Token = "0x6000F91")]
	internal void KeepAliveSetup(Socket socket) { }

	[Address(RVA = "0x1784338", Offset = "0x1784338", Length = "0x80")]
	[Token(Token = "0x6000F92")]
	private static void PutBytes(Byte[] bytes, uint v, int offset) { }

	[Address(RVA = "0x17848A0", Offset = "0x17848A0", Length = "0x178")]
	[Token(Token = "0x6000F9A")]
	internal void SendRequest(WebOperation operation, string groupName) { }

	[Address(RVA = "0x1784118", Offset = "0x1784118", Length = "0x8")]
	[Token(Token = "0x6000F8B")]
	public void set_Expect100Continue(bool value) { }

	[Address(RVA = "0x17840F8", Offset = "0x17840F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F87")]
	private void set_Scheduler(ServicePointScheduler value) { }

	[Address(RVA = "0x17841CC", Offset = "0x17841CC", Length = "0x8")]
	[Token(Token = "0x6000F8F")]
	internal void set_SendContinue(bool value) { }

	[Address(RVA = "0x17843D0", Offset = "0x17843D0", Length = "0x8")]
	[Token(Token = "0x6000F96")]
	internal void set_UseConnect(bool value) { }

	[Address(RVA = "0x1784128", Offset = "0x1784128", Length = "0x8")]
	[Token(Token = "0x6000F8D")]
	public void set_UseNagleAlgorithm(bool value) { }

	[Address(RVA = "0x17843C0", Offset = "0x17843C0", Length = "0x8")]
	[Token(Token = "0x6000F94")]
	internal void set_UsesProxy(bool value) { }

	[Address(RVA = "0x17841D4", Offset = "0x17841D4", Length = "0xB0")]
	[Token(Token = "0x6000F90")]
	public void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval) { }

	[Address(RVA = "0x1784898", Offset = "0x1784898", Length = "0x8")]
	[Token(Token = "0x6000F99")]
	internal void SetVersion(Version version) { }

	[Address(RVA = "0x1784B48", Offset = "0x1784B48", Length = "0x34")]
	[Token(Token = "0x6000F9D")]
	internal void UpdateClientCertificate(X509Certificate certificate) { }

	[Address(RVA = "0x1784B14", Offset = "0x1784B14", Length = "0x34")]
	[Token(Token = "0x6000F9C")]
	internal void UpdateServerCertificate(X509Certificate certificate) { }

}

