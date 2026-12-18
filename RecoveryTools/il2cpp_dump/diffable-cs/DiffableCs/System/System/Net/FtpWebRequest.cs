namespace System.Net;

[Token(Token = "0x20001E1")]
public sealed class FtpWebRequest : WebRequest
{
	[CompilerGenerated]
	[Token(Token = "0x20001E4")]
	private sealed class <>c
	{
		[Token(Token = "0x400075F")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000760")]
		public static Func<X509CertificateCollection> <>9__114_0; //Field offset: 0x8

		[Address(RVA = "0x175DCC0", Offset = "0x175DCC0", Length = "0x5C")]
		[Token(Token = "0x6000CBA")]
		private static <>c() { }

		[Address(RVA = "0x175DD1C", Offset = "0x175DD1C", Length = "0x8")]
		[Token(Token = "0x6000CBB")]
		public <>c() { }

		[Address(RVA = "0x175DD24", Offset = "0x175DD24", Length = "0x54")]
		[Token(Token = "0x6000CBC")]
		internal X509CertificateCollection <get_ClientCertificates>b__114_0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001E3")]
	private struct <CreateConnectionAsync>d__86 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400075A")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400075B")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400075C")]
		public FtpWebRequest <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400075D")]
		private TcpClient <client>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400075E")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		[Address(RVA = "0x175D980", Offset = "0x175D980", Length = "0x334")]
		[Token(Token = "0x6000CB8")]
		private override void MoveNext() { }

		[Address(RVA = "0x175DCB4", Offset = "0x175DCB4", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000CB9")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x20001E2")]
	private enum RequestStage
	{
		CheckForError = 0,
		RequestStarted = 1,
		WriteReady = 2,
		ReadReady = 3,
		ReleaseConnection = 4,
	}

	[Token(Token = "0x4000752")]
	private static readonly NetworkCredential s_defaultFtpNetworkCredential; //Field offset: 0x0
	[Token(Token = "0x4000753")]
	private static readonly Queue s_DefaultTimerQueue; //Field offset: 0x8
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000732")]
	private object _syncObject; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000733")]
	private ICredentials _authInfo; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000734")]
	private readonly Uri _uri; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000735")]
	private FtpMethodInfo _methodInfo; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000736")]
	private string _renameTo; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000737")]
	private bool _getRequestStreamStarted; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4000738")]
	private bool _getResponseStarted; //Field offset: 0x61
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000739")]
	private DateTime _startTime; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400073A")]
	private int _timeout; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x400073B")]
	private int _remainingTimeout; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400073C")]
	private long _contentLength; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400073D")]
	private long _contentOffset; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400073E")]
	private X509CertificateCollection _clientCertificates; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400073F")]
	private bool _passive; //Field offset: 0x90
	[FieldOffset(Offset = "0x91")]
	[Token(Token = "0x4000740")]
	private bool _binary; //Field offset: 0x91
	[FieldOffset(Offset = "0x92")]
	[Token(Token = "0x4000741")]
	private bool _async; //Field offset: 0x92
	[FieldOffset(Offset = "0x93")]
	[Token(Token = "0x4000742")]
	private bool _aborted; //Field offset: 0x93
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000743")]
	private bool _timedOut; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000744")]
	private Exception _exception; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000745")]
	private Queue _timerQueue; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000746")]
	private Callback _timerCallback; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000747")]
	private bool _enableSsl; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000748")]
	private FtpControlStream _connection; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000749")]
	private Stream _stream; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400074A")]
	private RequestStage _requestStage; //Field offset: 0xC8
	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x400074B")]
	private bool _onceFailed; //Field offset: 0xCC
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400074C")]
	private WebHeaderCollection _ftpRequestHeaders; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x400074D")]
	private FtpWebResponse _ftpWebResponse; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x400074E")]
	private int _readWriteTimeout; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x400074F")]
	private ContextAwareResult _writeAsyncResult; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000750")]
	private LazyAsyncResult _readAsyncResult; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000751")]
	private LazyAsyncResult _requestCompleteAsyncResult; //Field offset: 0xF8

	[Token(Token = "0x17000298")]
	internal bool Aborted
	{
		[Address(RVA = "0x1758F00", Offset = "0x1758F00", Length = "0x8")]
		[Token(Token = "0x6000C99")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700029A")]
	public virtual RequestCachePolicy CachePolicy
	{
		[Address(RVA = "0x175D400", Offset = "0x175D400", Length = "0x60")]
		[Token(Token = "0x6000CAD")]
		 set { } //Length: 96
	}

	[Token(Token = "0x1700029D")]
	public X509CertificateCollection ClientCertificates
	{
		[Address(RVA = "0x175367C", Offset = "0x175367C", Length = "0xF4")]
		[Token(Token = "0x6000CB0")]
		 get { } //Length: 244
	}

	[Token(Token = "0x17000296")]
	public virtual long ContentLength
	{
		[Address(RVA = "0x1758E90", Offset = "0x1758E90", Length = "0x8")]
		[Token(Token = "0x6000C96")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000295")]
	public long ContentOffset
	{
		[Address(RVA = "0x1758E88", Offset = "0x1758E88", Length = "0x8")]
		[Token(Token = "0x6000C95")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000290")]
	public virtual ICredentials Credentials
	{
		[Address(RVA = "0x1758C4C", Offset = "0x1758C4C", Length = "0x8")]
		[Token(Token = "0x6000C8E")]
		 get { } //Length: 8
		[Address(RVA = "0x1758C54", Offset = "0x1758C54", Length = "0x144")]
		[Token(Token = "0x6000C8F")]
		 set { } //Length: 324
	}

	[Token(Token = "0x1700029E")]
	public bool EnableSsl
	{
		[Address(RVA = "0x175D470", Offset = "0x175D470", Length = "0x8")]
		[Token(Token = "0x6000CB1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700029F")]
	public virtual WebHeaderCollection Headers
	{
		[Address(RVA = "0x175D478", Offset = "0x175D478", Length = "0x60")]
		[Token(Token = "0x6000CB2")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170002A1")]
	private bool InUse
	{
		[Address(RVA = "0x1758C24", Offset = "0x1758C24", Length = "0x20")]
		[Token(Token = "0x6000CB4")]
		private get { } //Length: 32
	}

	[Token(Token = "0x1700028E")]
	public virtual string Method
	{
		[Address(RVA = "0x1758A6C", Offset = "0x1758A6C", Length = "0x18")]
		[Token(Token = "0x6000C8B")]
		 get { } //Length: 24
		[Address(RVA = "0x1758A84", Offset = "0x1758A84", Length = "0x1A0")]
		[Token(Token = "0x6000C8C")]
		 set { } //Length: 416
	}

	[Token(Token = "0x1700028D")]
	internal FtpMethodInfo MethodInfo
	{
		[Address(RVA = "0x1758A64", Offset = "0x1758A64", Length = "0x8")]
		[Token(Token = "0x6000C8A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000297")]
	public virtual IWebProxy Proxy
	{
		[Address(RVA = "0x1758E98", Offset = "0x1758E98", Length = "0x8")]
		[Token(Token = "0x6000C97")]
		 get { } //Length: 8
		[Address(RVA = "0x1758EA0", Offset = "0x1758EA0", Length = "0x60")]
		[Token(Token = "0x6000C98")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000294")]
	public int ReadWriteTimeout
	{
		[Address(RVA = "0x1758E80", Offset = "0x1758E80", Length = "0x8")]
		[Token(Token = "0x6000C94")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000293")]
	internal int RemainingTimeout
	{
		[Address(RVA = "0x1758E78", Offset = "0x1758E78", Length = "0x8")]
		[Token(Token = "0x6000C93")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700028F")]
	public string RenameTo
	{
		[Address(RVA = "0x1758C44", Offset = "0x1758C44", Length = "0x8")]
		[Token(Token = "0x6000C8D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000291")]
	public virtual Uri RequestUri
	{
		[Address(RVA = "0x1758D98", Offset = "0x1758D98", Length = "0x8")]
		[Token(Token = "0x6000C90")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000292")]
	public virtual int Timeout
	{
		[Address(RVA = "0x1758DA0", Offset = "0x1758DA0", Length = "0x8")]
		[Token(Token = "0x6000C91")]
		 get { } //Length: 8
		[Address(RVA = "0x1758DA8", Offset = "0x1758DA8", Length = "0xD0")]
		[Token(Token = "0x6000C92")]
		 set { } //Length: 208
	}

	[Token(Token = "0x17000299")]
	private Queue TimerQueue
	{
		[Address(RVA = "0x175C094", Offset = "0x175C094", Length = "0x6C")]
		[Token(Token = "0x6000CA4")]
		private get { } //Length: 108
	}

	[Token(Token = "0x1700029B")]
	public bool UseBinary
	{
		[Address(RVA = "0x175D460", Offset = "0x175D460", Length = "0x8")]
		[Token(Token = "0x6000CAE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002A0")]
	public virtual bool UseDefaultCredentials
	{
		[Address(RVA = "0x175D53C", Offset = "0x175D53C", Length = "0x24")]
		[Token(Token = "0x6000CB3")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700029C")]
	public bool UsePassive
	{
		[Address(RVA = "0x175D468", Offset = "0x175D468", Length = "0x8")]
		[Token(Token = "0x6000CAF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x175D800", Offset = "0x175D800", Length = "0x104")]
	[Token(Token = "0x6000CB7")]
	private static FtpWebRequest() { }

	[Address(RVA = "0x1758F08", Offset = "0x1758F08", Length = "0x3D4")]
	[Token(Token = "0x6000C9A")]
	internal FtpWebRequest(Uri uri) { }

	[Address(RVA = "0x175CF88", Offset = "0x175CF88", Length = "0x478")]
	[Token(Token = "0x6000CAC")]
	public virtual void Abort() { }

	[Address(RVA = "0x175C21C", Offset = "0x175C21C", Length = "0x994")]
	[Token(Token = "0x6000CAA")]
	private void AsyncRequestCallback(object obj) { }

	[Address(RVA = "0x175BD64", Offset = "0x175BD64", Length = "0x238")]
	[Token(Token = "0x6000CA5")]
	private bool AttemptedRecovery(Exception e) { }

	[Address(RVA = "0x175ACFC", Offset = "0x175ACFC", Length = "0x68C")]
	[Token(Token = "0x6000C9C")]
	public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	[Address(RVA = "0x1759AAC", Offset = "0x1759AAC", Length = "0x14")]
	[Token(Token = "0x6000CA7")]
	private void CheckError() { }

	[Address(RVA = "0x175B800", Offset = "0x175B800", Length = "0x164")]
	[Token(Token = "0x6000CA1")]
	private FtpControlStream CreateConnection() { }

	[Address(RVA = "0x175B770", Offset = "0x175B770", Length = "0x90")]
	[AsyncStateMachine(typeof(<CreateConnectionAsync>d__86))]
	[Token(Token = "0x6000CA0")]
	private void CreateConnectionAsync() { }

	[Address(RVA = "0x175D784", Offset = "0x175D784", Length = "0x7C")]
	[Token(Token = "0x6000CB6")]
	internal void DataStreamClosed(CloseExState closeState) { }

	[Address(RVA = "0x175B388", Offset = "0x175B388", Length = "0x3E8")]
	[Token(Token = "0x6000C9D")]
	public virtual WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	[Address(RVA = "0x175A4CC", Offset = "0x175A4CC", Length = "0x4D8")]
	[Token(Token = "0x6000CB5")]
	private void EnsureFtpWebResponse(Exception exception) { }

	[Address(RVA = "0x1759B38", Offset = "0x1759B38", Length = "0x40C")]
	[Token(Token = "0x6000CAB")]
	private RequestStage FinishRequestStage(RequestStage stage) { }

	[Address(RVA = "0x1758F00", Offset = "0x1758F00", Length = "0x8")]
	[Token(Token = "0x6000C99")]
	internal bool get_Aborted() { }

	[Address(RVA = "0x175367C", Offset = "0x175367C", Length = "0xF4")]
	[Token(Token = "0x6000CB0")]
	public X509CertificateCollection get_ClientCertificates() { }

	[Address(RVA = "0x1758E90", Offset = "0x1758E90", Length = "0x8")]
	[Token(Token = "0x6000C96")]
	public virtual long get_ContentLength() { }

	[Address(RVA = "0x1758E88", Offset = "0x1758E88", Length = "0x8")]
	[Token(Token = "0x6000C95")]
	public long get_ContentOffset() { }

	[Address(RVA = "0x1758C4C", Offset = "0x1758C4C", Length = "0x8")]
	[Token(Token = "0x6000C8E")]
	public virtual ICredentials get_Credentials() { }

	[Address(RVA = "0x175D470", Offset = "0x175D470", Length = "0x8")]
	[Token(Token = "0x6000CB1")]
	public bool get_EnableSsl() { }

	[Address(RVA = "0x175D478", Offset = "0x175D478", Length = "0x60")]
	[Token(Token = "0x6000CB2")]
	public virtual WebHeaderCollection get_Headers() { }

	[Address(RVA = "0x1758C24", Offset = "0x1758C24", Length = "0x20")]
	[Token(Token = "0x6000CB4")]
	private bool get_InUse() { }

	[Address(RVA = "0x1758A6C", Offset = "0x1758A6C", Length = "0x18")]
	[Token(Token = "0x6000C8B")]
	public virtual string get_Method() { }

	[Address(RVA = "0x1758A64", Offset = "0x1758A64", Length = "0x8")]
	[Token(Token = "0x6000C8A")]
	internal FtpMethodInfo get_MethodInfo() { }

	[Address(RVA = "0x1758E98", Offset = "0x1758E98", Length = "0x8")]
	[Token(Token = "0x6000C97")]
	public virtual IWebProxy get_Proxy() { }

	[Address(RVA = "0x1758E80", Offset = "0x1758E80", Length = "0x8")]
	[Token(Token = "0x6000C94")]
	public int get_ReadWriteTimeout() { }

	[Address(RVA = "0x1758E78", Offset = "0x1758E78", Length = "0x8")]
	[Token(Token = "0x6000C93")]
	internal int get_RemainingTimeout() { }

	[Address(RVA = "0x1758C44", Offset = "0x1758C44", Length = "0x8")]
	[Token(Token = "0x6000C8D")]
	public string get_RenameTo() { }

	[Address(RVA = "0x1758D98", Offset = "0x1758D98", Length = "0x8")]
	[Token(Token = "0x6000C90")]
	public virtual Uri get_RequestUri() { }

	[Address(RVA = "0x1758DA0", Offset = "0x1758DA0", Length = "0x8")]
	[Token(Token = "0x6000C91")]
	public virtual int get_Timeout() { }

	[Address(RVA = "0x175C094", Offset = "0x175C094", Length = "0x6C")]
	[Token(Token = "0x6000CA4")]
	private Queue get_TimerQueue() { }

	[Address(RVA = "0x175D460", Offset = "0x175D460", Length = "0x8")]
	[Token(Token = "0x6000CAE")]
	public bool get_UseBinary() { }

	[Address(RVA = "0x175D53C", Offset = "0x175D53C", Length = "0x24")]
	[Token(Token = "0x6000CB3")]
	public virtual bool get_UseDefaultCredentials() { }

	[Address(RVA = "0x175D468", Offset = "0x175D468", Length = "0x8")]
	[Token(Token = "0x6000CAF")]
	public bool get_UsePassive() { }

	[Address(RVA = "0x1759318", Offset = "0x1759318", Length = "0x794")]
	[Token(Token = "0x6000C9B")]
	public virtual WebResponse GetResponse() { }

	[Address(RVA = "0x1750B5C", Offset = "0x1750B5C", Length = "0x10")]
	[Token(Token = "0x6000CA8")]
	internal void RequestCallback(object obj) { }

	[Address(RVA = "0x175D400", Offset = "0x175D400", Length = "0x60")]
	[Token(Token = "0x6000CAD")]
	public virtual void set_CachePolicy(RequestCachePolicy value) { }

	[Address(RVA = "0x1758C54", Offset = "0x1758C54", Length = "0x144")]
	[Token(Token = "0x6000C8F")]
	public virtual void set_Credentials(ICredentials value) { }

	[Address(RVA = "0x1758A84", Offset = "0x1758A84", Length = "0x1A0")]
	[Token(Token = "0x6000C8C")]
	public virtual void set_Method(string value) { }

	[Address(RVA = "0x1758EA0", Offset = "0x1758EA0", Length = "0x60")]
	[Token(Token = "0x6000C98")]
	public virtual void set_Proxy(IWebProxy value) { }

	[Address(RVA = "0x1758DA8", Offset = "0x1758DA8", Length = "0xD0")]
	[Token(Token = "0x6000C92")]
	public virtual void set_Timeout(int value) { }

	[Address(RVA = "0x175A9A4", Offset = "0x175A9A4", Length = "0x358")]
	[Token(Token = "0x6000CA6")]
	private void SetException(Exception exception) { }

	[Address(RVA = "0x1759F44", Offset = "0x1759F44", Length = "0x588")]
	[Token(Token = "0x6000C9E")]
	private void SubmitRequest(bool isAsync) { }

	[Address(RVA = "0x175CBB0", Offset = "0x175CBB0", Length = "0x3D8")]
	[Token(Token = "0x6000CA9")]
	private void SyncRequestCallback(object obj) { }

	[Address(RVA = "0x175B9B4", Offset = "0x175B9B4", Length = "0x3B0")]
	[Token(Token = "0x6000CA2")]
	private Stream TimedSubmitRequestHelper(bool isAsync) { }

	[Address(RVA = "0x175C100", Offset = "0x175C100", Length = "0xFC")]
	[Token(Token = "0x6000CA3")]
	private void TimerCallback(Timer timer, int timeNoticed, object context) { }

	[Address(RVA = "0x175BF9C", Offset = "0x175BF9C", Length = "0xF8")]
	[Token(Token = "0x6000C9F")]
	private Exception TranslateConnectException(Exception e) { }

}

