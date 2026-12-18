namespace System.Net;

[Token(Token = "0x20001DA")]
internal class FtpControlStream : CommandStream
{
	[CompilerGenerated]
	[Token(Token = "0x20001DC")]
	private sealed class <>c__DisplayClass31_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400070B")]
		public FtpControlStream <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400070C")]
		public TlsStream tlsStream; //Field offset: 0x18

		[Address(RVA = "0x1754080", Offset = "0x1754080", Length = "0x8")]
		[Token(Token = "0x6000C67")]
		public <>c__DisplayClass31_0() { }

		[Address(RVA = "0x1757070", Offset = "0x1757070", Length = "0xF4")]
		[Token(Token = "0x6000C68")]
		internal void <PipelineCallback>b__0(IAsyncResult ar) { }

	}

	[Token(Token = "0x20001DB")]
	private enum GetPathOption
	{
		Normal = 0,
		AssumeFilename = 1,
		AssumeNoFilename = 2,
	}

	[Token(Token = "0x4000704")]
	private static readonly AsyncCallback s_acceptCallbackDelegate; //Field offset: 0x0
	[Token(Token = "0x4000705")]
	private static readonly AsyncCallback s_connectCallbackDelegate; //Field offset: 0x8
	[Token(Token = "0x4000706")]
	private static readonly AsyncCallback s_SSLHandshakeCallback; //Field offset: 0x10
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40006F2")]
	private Socket _dataSocket; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40006F3")]
	private IPEndPoint _passiveEndPoint; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40006F4")]
	private TlsStream _tlsStream; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40006F5")]
	private StringBuilder _bannerMessage; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40006F6")]
	private StringBuilder _welcomeMessage; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40006F7")]
	private StringBuilder _exitMessage; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40006F8")]
	private WeakReference _credentials; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40006F9")]
	private string _currentTypeSetting; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40006FA")]
	private long _contentLength; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40006FB")]
	private DateTime _lastModified; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40006FC")]
	private bool _dataHandshakeStarted; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40006FD")]
	private string _loginDirectory; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40006FE")]
	private string _establishedServerDirectory; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40006FF")]
	private string _requestedServerDirectory; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000700")]
	private Uri _responseUri; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000701")]
	private FtpLoginState _loginState; //Field offset: 0x100
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x4000702")]
	internal FtpStatusCode StatusCode; //Field offset: 0x104
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000703")]
	internal string StatusLine; //Field offset: 0x108

	[Token(Token = "0x1700027E")]
	internal string BannerMessage
	{
		[Address(RVA = "0x1756B54", Offset = "0x1756B54", Length = "0x18")]
		[Token(Token = "0x6000C56")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x1700027B")]
	internal long ContentLength
	{
		[Address(RVA = "0x1756B3C", Offset = "0x1756B3C", Length = "0x8")]
		[Token(Token = "0x6000C53")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700027A")]
	internal NetworkCredential Credentials
	{
		[Address(RVA = "0x1752850", Offset = "0x1752850", Length = "0xA8")]
		[Token(Token = "0x6000C44")]
		internal get { } //Length: 168
		[Address(RVA = "0x17528F8", Offset = "0x17528F8", Length = "0x80")]
		[Token(Token = "0x6000C45")]
		internal set { } //Length: 128
	}

	[Token(Token = "0x17000280")]
	internal string ExitMessage
	{
		[Address(RVA = "0x1756B84", Offset = "0x1756B84", Length = "0x18")]
		[Token(Token = "0x6000C58")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x1700027C")]
	internal DateTime LastModified
	{
		[Address(RVA = "0x1756B44", Offset = "0x1756B44", Length = "0x8")]
		[Token(Token = "0x6000C54")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700027D")]
	internal Uri ResponseUri
	{
		[Address(RVA = "0x1756B4C", Offset = "0x1756B4C", Length = "0x8")]
		[Token(Token = "0x6000C55")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700027F")]
	internal string WelcomeMessage
	{
		[Address(RVA = "0x1756B6C", Offset = "0x1756B6C", Length = "0x18")]
		[Token(Token = "0x6000C57")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x1756F5C", Offset = "0x1756F5C", Length = "0x114")]
	[Token(Token = "0x6000C66")]
	private static FtpControlStream() { }

	[Address(RVA = "0x1752978", Offset = "0x1752978", Length = "0x80")]
	[Token(Token = "0x6000C46")]
	internal FtpControlStream(TcpClient client) { }

	[Address(RVA = "0x17529F8", Offset = "0x17529F8", Length = "0x8C")]
	[Token(Token = "0x6000C47")]
	internal void AbortConnect() { }

	[Address(RVA = "0x1752A84", Offset = "0x1752A84", Length = "0x358")]
	[Token(Token = "0x6000C48")]
	private static void AcceptCallback(IAsyncResult asyncResult) { }

	[Address(RVA = "0x17550AC", Offset = "0x17550AC", Length = "0xDD0")]
	[Token(Token = "0x6000C4E")]
	protected virtual PipelineEntry[] BuildCommandsList(WebRequest req) { }

	[Address(RVA = "0x1756B9C", Offset = "0x1756B9C", Length = "0x3A8")]
	[Token(Token = "0x6000C64")]
	protected virtual bool CheckValid(ResponseDescription response, ref int validThrough, ref int completeLength) { }

	[Address(RVA = "0x1753770", Offset = "0x1753770", Length = "0xB4")]
	[Token(Token = "0x6000C4C")]
	protected virtual void ClearState() { }

	[Address(RVA = "0x1752E84", Offset = "0x1752E84", Length = "0x1B0")]
	[Token(Token = "0x6000C49")]
	private static void ConnectCallback(IAsyncResult asyncResult) { }

	[Address(RVA = "0x17567F8", Offset = "0x17567F8", Length = "0x7C")]
	[Token(Token = "0x6000C63")]
	protected Socket CreateFtpDataSocket(FtpWebRequest request, Socket templateSocket) { }

	[Address(RVA = "0x175611C", Offset = "0x175611C", Length = "0x174")]
	[Token(Token = "0x6000C60")]
	private void CreateFtpListenerSocket(FtpWebRequest request) { }

	[Address(RVA = "0x1756904", Offset = "0x1756904", Length = "0x128")]
	[Token(Token = "0x6000C51")]
	private string FormatAddress(IPAddress address, int Port) { }

	[Address(RVA = "0x1756A2C", Offset = "0x1756A2C", Length = "0x110")]
	[Token(Token = "0x6000C52")]
	private string FormatAddressV6(IPAddress address, int port) { }

	[Address(RVA = "0x1755E7C", Offset = "0x1755E7C", Length = "0xF8")]
	[Token(Token = "0x6000C62")]
	private string FormatFtpCommand(string command, string parameter) { }

	[Address(RVA = "0x1756B54", Offset = "0x1756B54", Length = "0x18")]
	[Token(Token = "0x6000C56")]
	internal string get_BannerMessage() { }

	[Address(RVA = "0x1756B3C", Offset = "0x1756B3C", Length = "0x8")]
	[Token(Token = "0x6000C53")]
	internal long get_ContentLength() { }

	[Address(RVA = "0x1752850", Offset = "0x1752850", Length = "0xA8")]
	[Token(Token = "0x6000C44")]
	internal NetworkCredential get_Credentials() { }

	[Address(RVA = "0x1756B84", Offset = "0x1756B84", Length = "0x18")]
	[Token(Token = "0x6000C58")]
	internal string get_ExitMessage() { }

	[Address(RVA = "0x1756B44", Offset = "0x1756B44", Length = "0x8")]
	[Token(Token = "0x6000C54")]
	internal DateTime get_LastModified() { }

	[Address(RVA = "0x1756B4C", Offset = "0x1756B4C", Length = "0x8")]
	[Token(Token = "0x6000C55")]
	internal Uri get_ResponseUri() { }

	[Address(RVA = "0x1756B6C", Offset = "0x1756B6C", Length = "0x18")]
	[Token(Token = "0x6000C57")]
	internal string get_WelcomeMessage() { }

	[Address(RVA = "0x1754B4C", Offset = "0x1754B4C", Length = "0x12C")]
	[Token(Token = "0x6000C59")]
	private long GetContentLengthFrom213Response(string responseString) { }

	[Address(RVA = "0x1754C78", Offset = "0x1754C78", Length = "0x3A4")]
	[Token(Token = "0x6000C5A")]
	private DateTime GetLastModifiedFrom213Response(string str) { }

	[Address(RVA = "0x175501C", Offset = "0x175501C", Length = "0x90")]
	[Token(Token = "0x6000C5D")]
	private string GetLoginDirectory(string str) { }

	[Address(RVA = "0x1755FA0", Offset = "0x1755FA0", Length = "0x16C")]
	[Token(Token = "0x6000C50")]
	private static void GetPathInfo(GetPathOption pathOption, Uri uri, out string path, out string directory, out string filename) { }

	[Address(RVA = "0x1756290", Offset = "0x1756290", Length = "0x1E8")]
	[Token(Token = "0x6000C61")]
	private string GetPortCommandLine(FtpWebRequest request) { }

	[Address(RVA = "0x1756478", Offset = "0x1756478", Length = "0x1D4")]
	[Token(Token = "0x6000C5E")]
	private int GetPortV4(string responseString) { }

	[Address(RVA = "0x175664C", Offset = "0x175664C", Length = "0x1AC")]
	[Token(Token = "0x6000C5F")]
	private int GetPortV6(string responseString) { }

	[Address(RVA = "0x1753480", Offset = "0x1753480", Length = "0x84")]
	[Token(Token = "0x6000C65")]
	private TriState IsFtpDataStreamWriteable() { }

	[Address(RVA = "0x1753824", Offset = "0x1753824", Length = "0x85C")]
	[Token(Token = "0x6000C4D")]
	protected virtual PipelineInstruction PipelineCallback(PipelineEntry entry, ResponseDescription response, bool timeout, ref Stream stream) { }

	[Address(RVA = "0x1754088", Offset = "0x1754088", Length = "0x66C")]
	[Token(Token = "0x6000C4F")]
	private PipelineInstruction QueueOrCreateDataConection(PipelineEntry entry, ResponseDescription response, bool timeout, ref Stream stream, out bool isSocketReady) { }

	[Address(RVA = "0x17531F4", Offset = "0x17531F4", Length = "0x28C")]
	[Token(Token = "0x6000C4B")]
	private PipelineInstruction QueueOrCreateFtpDataStream(ref Stream stream) { }

	[Address(RVA = "0x17528F8", Offset = "0x17528F8", Length = "0x80")]
	[Token(Token = "0x6000C45")]
	internal void set_Credentials(NetworkCredential value) { }

	[Address(RVA = "0x1753034", Offset = "0x1753034", Length = "0x1C0")]
	[Token(Token = "0x6000C4A")]
	private static void SSLHandshakeCallback(IAsyncResult asyncResult) { }

	[Address(RVA = "0x17546F4", Offset = "0x17546F4", Length = "0xEC")]
	[Token(Token = "0x6000C5C")]
	private void TryUpdateContentLength(string str) { }

	[Address(RVA = "0x17547EC", Offset = "0x17547EC", Length = "0x348")]
	[Token(Token = "0x6000C5B")]
	private void TryUpdateResponseUri(string str, FtpWebRequest request) { }

}

