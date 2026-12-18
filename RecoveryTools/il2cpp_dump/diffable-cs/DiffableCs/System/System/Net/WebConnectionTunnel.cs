namespace System.Net;

[Token(Token = "0x2000271")]
internal class WebConnectionTunnel
{
	[CompilerGenerated]
	[Token(Token = "0x2000273")]
	private struct <Initialize>d__42 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A52")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A53")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A54")]
		public WebConnectionTunnel <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A55")]
		public Stream stream; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A56")]
		public CancellationToken cancellationToken; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A57")]
		private bool <have_auth>5__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000A58")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000A59")]
		private ConfiguredTaskAwaiter<ValueTuple<WebHeaderCollection, Byte[], Int32>> <>u__2; //Field offset: 0x50

		[Address(RVA = "0x178CF98", Offset = "0x178CF98", Length = "0xCF4")]
		[Token(Token = "0x600103C")]
		private override void MoveNext() { }

		[Address(RVA = "0x178DC8C", Offset = "0x178DC8C", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600103D")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000274")]
	private struct <ReadHeaders>d__43 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A5A")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A5B")]
		public AsyncTaskMethodBuilder<ValueTuple`3<WebHeaderCollection, Byte[], Int32>> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A5C")]
		public CancellationToken cancellationToken; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A5D")]
		public Stream stream; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A5E")]
		public WebConnectionTunnel <>4__this; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A5F")]
		private Byte[] <retBuffer>5__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000A60")]
		private int <status>5__3; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000A61")]
		private Byte[] <buffer>5__4; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000A62")]
		private MemoryStream <ms>5__5; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000A63")]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x58

		[Address(RVA = "0x178DCF4", Offset = "0x178DCF4", Length = "0x860")]
		[Token(Token = "0x600103E")]
		private override void MoveNext() { }

		[Address(RVA = "0x178E554", Offset = "0x178E554", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x600103F")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x2000272")]
	private enum NtlmAuthState
	{
		None = 0,
		Challenge = 1,
		Response = 2,
	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A42")]
	private readonly HttpWebRequest <Request>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A43")]
	private readonly Uri <ConnectUri>k__BackingField; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A44")]
	private HttpWebRequest connectRequest; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A45")]
	private NtlmAuthState ntlmAuthState; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000A46")]
	private bool <Success>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x4000A47")]
	private bool <CloseConnection>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A48")]
	private int <StatusCode>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A49")]
	private string <StatusDescription>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A4A")]
	private String[] <Challenge>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A4B")]
	private WebHeaderCollection <Headers>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A4C")]
	private Version <ProxyVersion>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000A4D")]
	private Byte[] <Data>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x1700039A")]
	public private String[] Challenge
	{
		[Address(RVA = "0x178CDBC", Offset = "0x178CDBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001031")]
		 get { } //Length: 8
		[Address(RVA = "0x178CDC4", Offset = "0x178CDC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001032")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000397")]
	public private bool CloseConnection
	{
		[Address(RVA = "0x178CD94", Offset = "0x178CD94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102C")]
		 get { } //Length: 8
		[Address(RVA = "0x178CD9C", Offset = "0x178CD9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102D")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000395")]
	public Uri ConnectUri
	{
		[Address(RVA = "0x178CD7C", Offset = "0x178CD7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001028")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700039D")]
	public private Byte[] Data
	{
		[Address(RVA = "0x178CDEC", Offset = "0x178CDEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001037")]
		 get { } //Length: 8
		[Address(RVA = "0x178CDF4", Offset = "0x178CDF4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001038")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700039B")]
	public private WebHeaderCollection Headers
	{
		[Address(RVA = "0x178CDCC", Offset = "0x178CDCC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001033")]
		 get { } //Length: 8
		[Address(RVA = "0x178CDD4", Offset = "0x178CDD4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001034")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700039C")]
	public private Version ProxyVersion
	{
		[Address(RVA = "0x178CDDC", Offset = "0x178CDDC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001035")]
		 get { } //Length: 8
		[Address(RVA = "0x178CDE4", Offset = "0x178CDE4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001036")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000394")]
	public HttpWebRequest Request
	{
		[Address(RVA = "0x178CD74", Offset = "0x178CD74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001027")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000398")]
	public private int StatusCode
	{
		[Address(RVA = "0x178CDA4", Offset = "0x178CDA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102E")]
		 get { } //Length: 8
		[Address(RVA = "0x178CDAC", Offset = "0x178CDAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000399")]
	private string StatusDescription
	{
		[Address(RVA = "0x178CDB4", Offset = "0x178CDB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001030")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000396")]
	public private bool Success
	{
		[Address(RVA = "0x178CD84", Offset = "0x178CD84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102A")]
		 get { } //Length: 8
		[Address(RVA = "0x178CD8C", Offset = "0x178CD8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102B")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x178B4DC", Offset = "0x178B4DC", Length = "0x2C")]
	[Token(Token = "0x6001029")]
	public WebConnectionTunnel(HttpWebRequest request, Uri connectUri) { }

	[Address(RVA = "0x178CF08", Offset = "0x178CF08", Length = "0x90")]
	[Token(Token = "0x600103B")]
	private void FlushContents(Stream stream, int contentLength) { }

	[Address(RVA = "0x178CDBC", Offset = "0x178CDBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001031")]
	public String[] get_Challenge() { }

	[Address(RVA = "0x178CD94", Offset = "0x178CD94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102C")]
	public bool get_CloseConnection() { }

	[Address(RVA = "0x178CD7C", Offset = "0x178CD7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001028")]
	public Uri get_ConnectUri() { }

	[Address(RVA = "0x178CDEC", Offset = "0x178CDEC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001037")]
	public Byte[] get_Data() { }

	[Address(RVA = "0x178CDCC", Offset = "0x178CDCC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001033")]
	public WebHeaderCollection get_Headers() { }

	[Address(RVA = "0x178CDDC", Offset = "0x178CDDC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001035")]
	public Version get_ProxyVersion() { }

	[Address(RVA = "0x178CD74", Offset = "0x178CD74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001027")]
	public HttpWebRequest get_Request() { }

	[Address(RVA = "0x178CDA4", Offset = "0x178CDA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102E")]
	public int get_StatusCode() { }

	[Address(RVA = "0x178CD84", Offset = "0x178CD84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102A")]
	public bool get_Success() { }

	[Address(RVA = "0x178B508", Offset = "0x178B508", Length = "0xD8")]
	[AsyncStateMachine(typeof(<Initialize>d__42))]
	[Token(Token = "0x6001039")]
	internal Task Initialize(Stream stream, CancellationToken cancellationToken) { }

	[Address(RVA = "0x178CDFC", Offset = "0x178CDFC", Length = "0x10C")]
	[AsyncStateMachine(typeof(<ReadHeaders>d__43))]
	[Token(Token = "0x600103A")]
	private Task<ValueTuple`3<WebHeaderCollection, Byte[], Int32>> ReadHeaders(Stream stream, CancellationToken cancellationToken) { }

	[Address(RVA = "0x178CDC4", Offset = "0x178CDC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001032")]
	private void set_Challenge(String[] value) { }

	[Address(RVA = "0x178CD9C", Offset = "0x178CD9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102D")]
	private void set_CloseConnection(bool value) { }

	[Address(RVA = "0x178CDF4", Offset = "0x178CDF4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001038")]
	private void set_Data(Byte[] value) { }

	[Address(RVA = "0x178CDD4", Offset = "0x178CDD4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001034")]
	private void set_Headers(WebHeaderCollection value) { }

	[Address(RVA = "0x178CDE4", Offset = "0x178CDE4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001036")]
	private void set_ProxyVersion(Version value) { }

	[Address(RVA = "0x178CDAC", Offset = "0x178CDAC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102F")]
	private void set_StatusCode(int value) { }

	[Address(RVA = "0x178CDB4", Offset = "0x178CDB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001030")]
	private void set_StatusDescription(string value) { }

	[Address(RVA = "0x178CD8C", Offset = "0x178CD8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102B")]
	private void set_Success(bool value) { }

}

