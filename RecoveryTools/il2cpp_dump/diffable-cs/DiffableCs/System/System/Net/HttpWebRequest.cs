namespace System.Net;

[Token(Token = "0x200024B")]
public class HttpWebRequest : WebRequest, ISerializable
{
	[CompilerGenerated]
	[Token(Token = "0x2000252")]
	private struct <<GetRewriteHandler>b__271_0>d : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400097B")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400097C")]
		public AsyncTaskMethodBuilder<BufferOffsetSize> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400097D")]
		public HttpWebRequest <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400097E")]
		private MemoryStream <ms>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400097F")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0x17810CC", Offset = "0x17810CC", Length = "0x44C")]
		[Token(Token = "0x6000F54")]
		private override void MoveNext() { }

		[Address(RVA = "0x1781518", Offset = "0x1781518", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000F55")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200024E")]
	private sealed class <>c__241
	{
		[Token(Token = "0x4000955")]
		public static readonly <>c__241<T> <>9; //Field offset: 0x0
		[Token(Token = "0x4000956")]
		public static Func<Task`1<T>, Nullable`1<Int32>> <>9__241_0; //Field offset: 0x0

		[Address(RVA = "0xF6AB6C", Offset = "0xF6AB6C", Length = "0xD8")]
		[Token(Token = "0x6000F4B")]
		private static <>c__241`1() { }

		[Address(RVA = "0xF6AC44", Offset = "0xF6AC44", Length = "0x8")]
		[Token(Token = "0x6000F4C")]
		public <>c__241`1() { }

		[Address(RVA = "0xF6AC4C", Offset = "0xF6AC4C", Length = "0x90")]
		[Token(Token = "0x6000F4D")]
		internal Nullable<Int32> <RunWithTimeoutWorker>b__241_0(Task<T> t) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000251")]
	private struct <GetResponseFromData>d__244 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000970")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000971")]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"response", "redirect", "mustReadAll", "writeBuffer", "ntlm"})]
		public AsyncTaskMethodBuilder<ValueTuple`5<HttpWebResponse, Boolean, Boolean, BufferOffsetSize, WebOperation>> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000972")]
		public HttpWebRequest <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000973")]
		public WebResponseStream stream; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000974")]
		public CancellationToken cancellationToken; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000975")]
		private HttpWebResponse <response>5__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000976")]
		private WebException <throwMe>5__3; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000977")]
		private bool <redirect>5__4; //Field offset: 0x48
		[FieldOffset(Offset = "0x49")]
		[Token(Token = "0x4000978")]
		private bool <mustReadAll>5__5; //Field offset: 0x49
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000979")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400097A")]
		private ConfiguredTaskAwaiter<BufferOffsetSize> <>u__2; //Field offset: 0x60

		[Address(RVA = "0x178051C", Offset = "0x178051C", Length = "0x814")]
		[Token(Token = "0x6000F52")]
		private override void MoveNext() { }

		[Address(RVA = "0x1781050", Offset = "0x1781050", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000F53")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000250")]
	private struct <MyGetResponseAsync>d__243 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400095F")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000960")]
		public AsyncTaskMethodBuilder<HttpWebResponse> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000961")]
		public HttpWebRequest <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000962")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000963")]
		private WebCompletionSource <completion>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000964")]
		private WebOperation <operation>5__3; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000965")]
		private WebException <throwMe>5__4; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000966")]
		private HttpWebResponse <response>5__5; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000967")]
		private WebResponseStream <stream>5__6; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000968")]
		private bool <redirect>5__7; //Field offset: 0x58
		[FieldOffset(Offset = "0x59")]
		[Token(Token = "0x4000969")]
		private bool <mustReadAll>5__8; //Field offset: 0x59
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400096A")]
		private WebOperation <ntlm>5__9; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400096B")]
		private BufferOffsetSize <writeBuffer>5__10; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400096C")]
		private ConfiguredTaskAwaiter<WebRequestStream> <>u__1; //Field offset: 0x70
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400096D")]
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x80
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400096E")]
		private TaskAwaiter<WebResponseStream> <>u__3; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400096F")]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"response", "redirect", "mustReadAll", "writeBuffer", "ntlm"})]
		private ConfiguredTaskAwaiter<ValueTuple<HttpWebResponse, Boolean, Boolean, BufferOffsetSize, WebOperation>> <>u__4; //Field offset: 0x98

		[Address(RVA = "0x177F1BC", Offset = "0x177F1BC", Length = "0xEBC")]
		[Token(Token = "0x6000F50")]
		private override void MoveNext() { }

		[Address(RVA = "0x17804A0", Offset = "0x17804A0", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000F51")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200024F")]
	private struct <RunWithTimeoutWorker>d__241 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000957")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000958")]
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000959")]
		public Task<T> workerTask; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400095A")]
		public int timeout; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400095B")]
		public CancellationTokenSource cts; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400095C")]
		public Action abort; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400095D")]
		public Func<Boolean> aborted; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400095E")]
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x0

		[Address(RVA = "0xF7C490", Offset = "0xF7C490", Length = "0xA00")]
		[Token(Token = "0x6000F4E")]
		private override void MoveNext() { }

		[Address(RVA = "0xF7CE90", Offset = "0xF7CE90", Length = "0x80")]
		[DebuggerHidden]
		[Token(Token = "0x6000F4F")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x200024D")]
	private struct AuthorizationState
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000951")]
		private readonly HttpWebRequest request; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000952")]
		private readonly bool isProxy; //Field offset: 0x8
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000953")]
		private bool isCompleted; //Field offset: 0x9
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000954")]
		private NtlmAuthState ntlm_auth_state; //Field offset: 0xC

		[Token(Token = "0x1700035D")]
		public bool IsCompleted
		{
			[Address(RVA = "0x177ECE8", Offset = "0x177ECE8", Length = "0x8")]
			[Token(Token = "0x6000F44")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700035F")]
		public bool IsNtlmAuthenticated
		{
			[Address(RVA = "0x177ECF8", Offset = "0x177ECF8", Length = "0x20")]
			[Token(Token = "0x6000F46")]
			 get { } //Length: 32
		}

		[Token(Token = "0x1700035E")]
		public NtlmAuthState NtlmAuthState
		{
			[Address(RVA = "0x177ECF0", Offset = "0x177ECF0", Length = "0x8")]
			[Token(Token = "0x6000F45")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x177ED18", Offset = "0x177ED18", Length = "0x14")]
		[Token(Token = "0x6000F47")]
		public AuthorizationState(HttpWebRequest request, bool isProxy) { }

		[Address(RVA = "0x177ED2C", Offset = "0x177ED2C", Length = "0x320")]
		[Token(Token = "0x6000F48")]
		public bool CheckAuthorization(WebResponse response, HttpStatusCode code) { }

		[Address(RVA = "0x177ECE8", Offset = "0x177ECE8", Length = "0x8")]
		[Token(Token = "0x6000F44")]
		public bool get_IsCompleted() { }

		[Address(RVA = "0x177ECF8", Offset = "0x177ECF8", Length = "0x20")]
		[Token(Token = "0x6000F46")]
		public bool get_IsNtlmAuthenticated() { }

		[Address(RVA = "0x177ECF0", Offset = "0x177ECF0", Length = "0x8")]
		[Token(Token = "0x6000F45")]
		public NtlmAuthState get_NtlmAuthState() { }

		[Address(RVA = "0x177F04C", Offset = "0x177F04C", Length = "0x84")]
		[Token(Token = "0x6000F49")]
		public void Reset() { }

		[Address(RVA = "0x177F0D0", Offset = "0x177F0D0", Length = "0xEC")]
		[Token(Token = "0x6000F4A")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x200024C")]
	private enum NtlmAuthState
	{
		None = 0,
		Challenge = 1,
		Response = 2,
	}

	[Token(Token = "0x400093F")]
	private static int defaultMaxResponseHeadersLength; //Field offset: 0x0
	[Token(Token = "0x4000940")]
	private static int defaultMaximumErrorResponseLength; //Field offset: 0x4
	[Token(Token = "0x4000941")]
	private static RequestCachePolicy defaultCachePolicy; //Field offset: 0x8
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000914")]
	private Uri requestUri; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000915")]
	private Uri actualUri; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000916")]
	private bool hostChanged; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x4000917")]
	private bool allowAutoRedirect; //Field offset: 0x49
	[FieldOffset(Offset = "0x4A")]
	[Token(Token = "0x4000918")]
	private bool allowBuffering; //Field offset: 0x4A
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000919")]
	private X509CertificateCollection certificates; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400091A")]
	private string connectionGroup; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400091B")]
	private bool haveContentLength; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400091C")]
	private long contentLength; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400091D")]
	private HttpContinueDelegate continueDelegate; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400091E")]
	private CookieContainer cookieContainer; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400091F")]
	private ICredentials credentials; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000920")]
	private bool haveResponse; //Field offset: 0x88
	[FieldOffset(Offset = "0x89")]
	[Token(Token = "0x4000921")]
	private bool requestSent; //Field offset: 0x89
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000922")]
	private WebHeaderCollection webHeaders; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000923")]
	private bool keepAlive; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000924")]
	private int maxAutoRedirect; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000925")]
	private string mediaType; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000926")]
	private string method; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000927")]
	private string initialMethod; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000928")]
	private bool pipelined; //Field offset: 0xB8
	[FieldOffset(Offset = "0xB9")]
	[Token(Token = "0x4000929")]
	private bool preAuthenticate; //Field offset: 0xB9
	[FieldOffset(Offset = "0xBA")]
	[Token(Token = "0x400092A")]
	private bool usedPreAuth; //Field offset: 0xBA
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x400092B")]
	private Version version; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400092C")]
	private bool force_version; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400092D")]
	private Version actualVersion; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x400092E")]
	private IWebProxy proxy; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x400092F")]
	private bool sendChunked; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000930")]
	private ServicePoint servicePoint; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000931")]
	private int timeout; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x4000932")]
	private int continueTimeout; //Field offset: 0xF4
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000933")]
	private WebRequestStream writeStream; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000934")]
	private HttpWebResponse webResponse; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000935")]
	private WebCompletionSource responseTask; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4000936")]
	private WebOperation currentOperation; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000937")]
	private int aborted; //Field offset: 0x118
	[FieldOffset(Offset = "0x11C")]
	[Token(Token = "0x4000938")]
	private bool gotRequestStream; //Field offset: 0x11C
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000939")]
	private int redirects; //Field offset: 0x120
	[FieldOffset(Offset = "0x124")]
	[Token(Token = "0x400093A")]
	private bool expectContinue; //Field offset: 0x124
	[FieldOffset(Offset = "0x125")]
	[Token(Token = "0x400093B")]
	private bool getResponseCalled; //Field offset: 0x125
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x400093C")]
	private object locker; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x400093D")]
	private bool finished_reading; //Field offset: 0x130
	[FieldOffset(Offset = "0x134")]
	[Token(Token = "0x400093E")]
	private DecompressionMethods auto_decomp; //Field offset: 0x134
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000942")]
	private int readWriteTimeout; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x4000943")]
	private MobileTlsProvider tlsProvider; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x4000944")]
	private MonoTlsSettings tlsSettings; //Field offset: 0x148
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x4000945")]
	private ServerCertValidationCallback certValidationCallback; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x4000946")]
	private bool hostHasPort; //Field offset: 0x158
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x4000947")]
	private Uri hostUri; //Field offset: 0x160
	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x4000948")]
	private AuthorizationState auth_state; //Field offset: 0x168
	[FieldOffset(Offset = "0x178")]
	[Token(Token = "0x4000949")]
	private AuthorizationState proxy_auth_state; //Field offset: 0x178
	[FieldOffset(Offset = "0x188")]
	[Token(Token = "0x400094A")]
	internal Func<Stream, Task> ResendContentFactory; //Field offset: 0x188
	[CompilerGenerated]
	[FieldOffset(Offset = "0x190")]
	[Token(Token = "0x400094B")]
	private bool <ThrowOnError>k__BackingField; //Field offset: 0x190
	[FieldOffset(Offset = "0x191")]
	[Token(Token = "0x400094C")]
	private bool unsafe_auth_blah; //Field offset: 0x191

	[Token(Token = "0x1700035C")]
	internal bool Aborted
	{
		[Address(RVA = "0x177C938", Offset = "0x177C938", Length = "0x28")]
		[Token(Token = "0x6000F32")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x1700033A")]
	public Uri Address
	{
		[Address(RVA = "0x177BABC", Offset = "0x177BABC", Length = "0x8")]
		[Token(Token = "0x6000EFC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700033B")]
	public override bool AllowWriteStreamBuffering
	{
		[Address(RVA = "0x177BAC4", Offset = "0x177BAC4", Length = "0x8")]
		[Token(Token = "0x6000EFD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000357")]
	internal Uri AuthUri
	{
		[Address(RVA = "0x177C36C", Offset = "0x177C36C", Length = "0x8")]
		[Token(Token = "0x6000F1F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700033C")]
	public DecompressionMethods AutomaticDecompression
	{
		[Address(RVA = "0x177BACC", Offset = "0x177BACC", Length = "0x8")]
		[Token(Token = "0x6000EFE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000341")]
	public X509CertificateCollection ClientCertificates
	{
		[Address(RVA = "0x177BBF4", Offset = "0x177BBF4", Length = "0x64")]
		[Token(Token = "0x6000F03")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000342")]
	public virtual long ContentLength
	{
		[Address(RVA = "0x177BC58", Offset = "0x177BC58", Length = "0x8")]
		[Token(Token = "0x6000F04")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000345")]
	public virtual ICredentials Credentials
	{
		[Address(RVA = "0x177BC78", Offset = "0x177BC78", Length = "0x8")]
		[Token(Token = "0x6000F08")]
		 get { } //Length: 8
		[Address(RVA = "0x177BC80", Offset = "0x177BC80", Length = "0x8")]
		[Token(Token = "0x6000F09")]
		 set { } //Length: 8
	}

	[MonoTODO]
	[Token(Token = "0x17000346")]
	public static int DefaultMaximumErrorResponseLength
	{
		[Address(RVA = "0x177BC88", Offset = "0x177BC88", Length = "0x58")]
		[Token(Token = "0x6000F0A")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000356")]
	internal bool ExpectContinue
	{
		[Address(RVA = "0x177C35C", Offset = "0x177C35C", Length = "0x8")]
		[Token(Token = "0x6000F1D")]
		internal get { } //Length: 8
		[Address(RVA = "0x177C364", Offset = "0x177C364", Length = "0x8")]
		[Token(Token = "0x6000F1E")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700035B")]
	internal bool FinishedReading
	{
		[Address(RVA = "0x177CFA4", Offset = "0x177CFA4", Length = "0x8")]
		[Token(Token = "0x6000F31")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000347")]
	public virtual WebHeaderCollection Headers
	{
		[Address(RVA = "0x177BCE0", Offset = "0x177BCE0", Length = "0x8")]
		[Token(Token = "0x6000F0B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000348")]
	public string Host
	{
		[Address(RVA = "0x177BCE8", Offset = "0x177BCE8", Length = "0x114")]
		[Token(Token = "0x6000F0C")]
		 get { } //Length: 276
	}

	[Token(Token = "0x1700033D")]
	internal bool InternalAllowBuffering
	{
		[Address(RVA = "0x177BAD4", Offset = "0x177BAD4", Length = "0x14")]
		[Token(Token = "0x6000EFF")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x17000343")]
	internal long InternalContentLength
	{
		[Address(RVA = "0x177BC60", Offset = "0x177BC60", Length = "0x8")]
		[Token(Token = "0x6000F05")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000349")]
	public bool KeepAlive
	{
		[Address(RVA = "0x177BDFC", Offset = "0x177BDFC", Length = "0x8")]
		[Token(Token = "0x6000F0D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700034B")]
	public virtual string Method
	{
		[Address(RVA = "0x177BE0C", Offset = "0x177BE0C", Length = "0x8")]
		[Token(Token = "0x6000F0F")]
		 get { } //Length: 8
		[Address(RVA = "0x177BE14", Offset = "0x177BE14", Length = "0x228")]
		[Token(Token = "0x6000F10")]
		 set { } //Length: 552
	}

	[Token(Token = "0x1700033E")]
	private bool MethodWithBuffer
	{
		[Address(RVA = "0x177BAE8", Offset = "0x177BAE8", Length = "0xFC")]
		[Token(Token = "0x6000F00")]
		private get { } //Length: 252
	}

	[Token(Token = "0x1700034C")]
	public Version ProtocolVersion
	{
		[Address(RVA = "0x177C03C", Offset = "0x177C03C", Length = "0x8")]
		[Token(Token = "0x6000F11")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700034D")]
	public virtual IWebProxy Proxy
	{
		[Address(RVA = "0x177C044", Offset = "0x177C044", Length = "0x8")]
		[Token(Token = "0x6000F12")]
		 get { } //Length: 8
		[Address(RVA = "0x177C04C", Offset = "0x177C04C", Length = "0x2C")]
		[Token(Token = "0x6000F13")]
		 set { } //Length: 44
	}

	[Token(Token = "0x17000358")]
	internal bool ProxyQuery
	{
		[Address(RVA = "0x177C374", Offset = "0x177C374", Length = "0x30")]
		[Token(Token = "0x6000F20")]
		internal get { } //Length: 48
	}

	[Token(Token = "0x1700034A")]
	public int ReadWriteTimeout
	{
		[Address(RVA = "0x177BE04", Offset = "0x177BE04", Length = "0x8")]
		[Token(Token = "0x6000F0E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700034E")]
	public virtual Uri RequestUri
	{
		[Address(RVA = "0x177C208", Offset = "0x177C208", Length = "0x8")]
		[Token(Token = "0x6000F14")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700034F")]
	public bool SendChunked
	{
		[Address(RVA = "0x177C210", Offset = "0x177C210", Length = "0x8")]
		[Token(Token = "0x6000F15")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700035A")]
	public RemoteCertificateValidationCallback ServerCertificateValidationCallback
	{
		[Address(RVA = "0x177C3AC", Offset = "0x177C3AC", Length = "0x18")]
		[Token(Token = "0x6000F22")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000359")]
	internal ServerCertValidationCallback ServerCertValidationCallback
	{
		[Address(RVA = "0x177C3A4", Offset = "0x177C3A4", Length = "0x8")]
		[Token(Token = "0x6000F21")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000350")]
	public ServicePoint ServicePoint
	{
		[Address(RVA = "0x177C218", Offset = "0x177C218", Length = "0x4")]
		[Token(Token = "0x6000F16")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000351")]
	internal ServicePoint ServicePointNoLock
	{
		[Address(RVA = "0x177C21C", Offset = "0x177C21C", Length = "0x8")]
		[Token(Token = "0x6000F17")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000344")]
	internal bool ThrowOnError
	{
		[Address(RVA = "0x177BC68", Offset = "0x177BC68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F06")]
		internal get { } //Length: 8
		[Address(RVA = "0x177BC70", Offset = "0x177BC70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F07")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000352")]
	public virtual int Timeout
	{
		[Address(RVA = "0x177C224", Offset = "0x177C224", Length = "0x8")]
		[Token(Token = "0x6000F18")]
		 get { } //Length: 8
		[Address(RVA = "0x177C22C", Offset = "0x177C22C", Length = "0x5C")]
		[Token(Token = "0x6000F19")]
		 set { } //Length: 92
	}

	[Token(Token = "0x1700033F")]
	internal MobileTlsProvider TlsProvider
	{
		[Address(RVA = "0x177BBE4", Offset = "0x177BBE4", Length = "0x8")]
		[Token(Token = "0x6000F01")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000340")]
	internal MonoTlsSettings TlsSettings
	{
		[Address(RVA = "0x177BBEC", Offset = "0x177BBEC", Length = "0x8")]
		[Token(Token = "0x6000F02")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000353")]
	public string TransferEncoding
	{
		[Address(RVA = "0x177C288", Offset = "0x177C288", Length = "0x54")]
		[Token(Token = "0x6000F1A")]
		 get { } //Length: 84
	}

	[Token(Token = "0x17000355")]
	public bool UnsafeAuthenticatedConnectionSharing
	{
		[Address(RVA = "0x177C354", Offset = "0x177C354", Length = "0x8")]
		[Token(Token = "0x6000F1C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000354")]
	public virtual bool UseDefaultCredentials
	{
		[Address(RVA = "0x177C2DC", Offset = "0x177C2DC", Length = "0x78")]
		[Token(Token = "0x6000F1B")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x177B8B0", Offset = "0x177B8B0", Length = "0x84")]
	[Token(Token = "0x6000EF8")]
	private static HttpWebRequest() { }

	[Address(RVA = "0x177B994", Offset = "0x177B994", Length = "0x128")]
	[Obsolete("Serialization is obsoleted for this type.  http://go.microsoft.com/fwlink/?linkid=14202")]
	[Token(Token = "0x6000EFA")]
	protected HttpWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x177ECB0", Offset = "0x177ECB0", Length = "0x38")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", True)]
	[Token(Token = "0x6000F43")]
	public HttpWebRequest() { }

	[Address(RVA = "0x177B71C", Offset = "0x177B71C", Length = "0x194")]
	[Token(Token = "0x6000EF9")]
	public HttpWebRequest(Uri uri) { }

	[Address(RVA = "0x177EBB8", Offset = "0x177EBB8", Length = "0xF8")]
	[AsyncStateMachine(typeof(<<GetRewriteHandler>b__271_0>d))]
	[CompilerGenerated]
	[Token(Token = "0x6000F42")]
	private Task<BufferOffsetSize> <GetRewriteHandler>b__271_0() { }

	[Address(RVA = "0xF2A354", Offset = "0xF2A354", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F41")]
	private bool <RunWithTimeout>b__242_0() { }

	[Address(RVA = "0x177CFAC", Offset = "0x177CFAC", Length = "0x110")]
	[Token(Token = "0x6000F33")]
	public virtual void Abort() { }

	[Address(RVA = "0x177CBBC", Offset = "0x177CBBC", Length = "0x170")]
	[Token(Token = "0x6000F2E")]
	public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	[Address(RVA = "0x177E4D8", Offset = "0x177E4D8", Length = "0x20")]
	[Token(Token = "0x6000F3E")]
	private bool CheckAuthorization(WebResponse response, HttpStatusCode code) { }

	[Address(RVA = "0x177E70C", Offset = "0x177E70C", Length = "0x4AC")]
	[Token(Token = "0x6000F40")]
	private ValueTuple<Boolean, Boolean, Task`1<BufferOffsetSize>, WebException> CheckFinalStatus(HttpWebResponse response) { }

	[Address(RVA = "0x177C078", Offset = "0x177C078", Length = "0x58")]
	[Token(Token = "0x6000F36")]
	private void CheckRequestStarted() { }

	[Address(RVA = "0x177CB00", Offset = "0x177CB00", Length = "0xBC")]
	[Token(Token = "0x6000F2D")]
	internal static WebException CreateRequestAbortedException() { }

	[Address(RVA = "0x177D12C", Offset = "0x177D12C", Length = "0x1C")]
	[Token(Token = "0x6000F37")]
	internal void DoContinueDelegate(int statusCode, WebHeaderCollection headers) { }

	[Address(RVA = "0x177DD40", Offset = "0x177DD40", Length = "0x1FC")]
	[Token(Token = "0x6000F3B")]
	private void DoPreAuthenticate() { }

	[Address(RVA = "0x177CD2C", Offset = "0x177CD2C", Length = "0x14C")]
	[Token(Token = "0x6000F2F")]
	public virtual WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	[Address(RVA = "0x177C7F8", Offset = "0x177C7F8", Length = "0xBC")]
	[Token(Token = "0x6000F2A")]
	internal static Exception FlattenException(Exception e) { }

	[Address(RVA = "0x177C938", Offset = "0x177C938", Length = "0x28")]
	[Token(Token = "0x6000F32")]
	internal bool get_Aborted() { }

	[Address(RVA = "0x177BABC", Offset = "0x177BABC", Length = "0x8")]
	[Token(Token = "0x6000EFC")]
	public Uri get_Address() { }

	[Address(RVA = "0x177BAC4", Offset = "0x177BAC4", Length = "0x8")]
	[Token(Token = "0x6000EFD")]
	public override bool get_AllowWriteStreamBuffering() { }

	[Address(RVA = "0x177C36C", Offset = "0x177C36C", Length = "0x8")]
	[Token(Token = "0x6000F1F")]
	internal Uri get_AuthUri() { }

	[Address(RVA = "0x177BACC", Offset = "0x177BACC", Length = "0x8")]
	[Token(Token = "0x6000EFE")]
	public DecompressionMethods get_AutomaticDecompression() { }

	[Address(RVA = "0x177BBF4", Offset = "0x177BBF4", Length = "0x64")]
	[Token(Token = "0x6000F03")]
	public X509CertificateCollection get_ClientCertificates() { }

	[Address(RVA = "0x177BC58", Offset = "0x177BC58", Length = "0x8")]
	[Token(Token = "0x6000F04")]
	public virtual long get_ContentLength() { }

	[Address(RVA = "0x177BC78", Offset = "0x177BC78", Length = "0x8")]
	[Token(Token = "0x6000F08")]
	public virtual ICredentials get_Credentials() { }

	[Address(RVA = "0x177BC88", Offset = "0x177BC88", Length = "0x58")]
	[Token(Token = "0x6000F0A")]
	public static int get_DefaultMaximumErrorResponseLength() { }

	[Address(RVA = "0x177C35C", Offset = "0x177C35C", Length = "0x8")]
	[Token(Token = "0x6000F1D")]
	internal bool get_ExpectContinue() { }

	[Address(RVA = "0x177BCE0", Offset = "0x177BCE0", Length = "0x8")]
	[Token(Token = "0x6000F0B")]
	public virtual WebHeaderCollection get_Headers() { }

	[Address(RVA = "0x177BCE8", Offset = "0x177BCE8", Length = "0x114")]
	[Token(Token = "0x6000F0C")]
	public string get_Host() { }

	[Address(RVA = "0x177BAD4", Offset = "0x177BAD4", Length = "0x14")]
	[Token(Token = "0x6000EFF")]
	internal bool get_InternalAllowBuffering() { }

	[Address(RVA = "0x177BDFC", Offset = "0x177BDFC", Length = "0x8")]
	[Token(Token = "0x6000F0D")]
	public bool get_KeepAlive() { }

	[Address(RVA = "0x177BE0C", Offset = "0x177BE0C", Length = "0x8")]
	[Token(Token = "0x6000F0F")]
	public virtual string get_Method() { }

	[Address(RVA = "0x177BAE8", Offset = "0x177BAE8", Length = "0xFC")]
	[Token(Token = "0x6000F00")]
	private bool get_MethodWithBuffer() { }

	[Address(RVA = "0x177C03C", Offset = "0x177C03C", Length = "0x8")]
	[Token(Token = "0x6000F11")]
	public Version get_ProtocolVersion() { }

	[Address(RVA = "0x177C044", Offset = "0x177C044", Length = "0x8")]
	[Token(Token = "0x6000F12")]
	public virtual IWebProxy get_Proxy() { }

	[Address(RVA = "0x177C374", Offset = "0x177C374", Length = "0x30")]
	[Token(Token = "0x6000F20")]
	internal bool get_ProxyQuery() { }

	[Address(RVA = "0x177BE04", Offset = "0x177BE04", Length = "0x8")]
	[Token(Token = "0x6000F0E")]
	public int get_ReadWriteTimeout() { }

	[Address(RVA = "0x177C208", Offset = "0x177C208", Length = "0x8")]
	[Token(Token = "0x6000F14")]
	public virtual Uri get_RequestUri() { }

	[Address(RVA = "0x177C210", Offset = "0x177C210", Length = "0x8")]
	[Token(Token = "0x6000F15")]
	public bool get_SendChunked() { }

	[Address(RVA = "0x177C3AC", Offset = "0x177C3AC", Length = "0x18")]
	[Token(Token = "0x6000F22")]
	public RemoteCertificateValidationCallback get_ServerCertificateValidationCallback() { }

	[Address(RVA = "0x177C3A4", Offset = "0x177C3A4", Length = "0x8")]
	[Token(Token = "0x6000F21")]
	internal ServerCertValidationCallback get_ServerCertValidationCallback() { }

	[Address(RVA = "0x177C218", Offset = "0x177C218", Length = "0x4")]
	[Token(Token = "0x6000F16")]
	public ServicePoint get_ServicePoint() { }

	[Address(RVA = "0x177C21C", Offset = "0x177C21C", Length = "0x8")]
	[Token(Token = "0x6000F17")]
	internal ServicePoint get_ServicePointNoLock() { }

	[Address(RVA = "0x177BC68", Offset = "0x177BC68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F06")]
	internal bool get_ThrowOnError() { }

	[Address(RVA = "0x177C224", Offset = "0x177C224", Length = "0x8")]
	[Token(Token = "0x6000F18")]
	public virtual int get_Timeout() { }

	[Address(RVA = "0x177BBE4", Offset = "0x177BBE4", Length = "0x8")]
	[Token(Token = "0x6000F01")]
	internal MobileTlsProvider get_TlsProvider() { }

	[Address(RVA = "0x177BBEC", Offset = "0x177BBEC", Length = "0x8")]
	[Token(Token = "0x6000F02")]
	internal MonoTlsSettings get_TlsSettings() { }

	[Address(RVA = "0x177C288", Offset = "0x177C288", Length = "0x54")]
	[Token(Token = "0x6000F1A")]
	public string get_TransferEncoding() { }

	[Address(RVA = "0x177C354", Offset = "0x177C354", Length = "0x8")]
	[Token(Token = "0x6000F1C")]
	public bool get_UnsafeAuthenticatedConnectionSharing() { }

	[Address(RVA = "0x177C2DC", Offset = "0x177C2DC", Length = "0x78")]
	[Token(Token = "0x6000F1B")]
	public virtual bool get_UseDefaultCredentials() { }

	[Address(RVA = "0x177D6F4", Offset = "0x177D6F4", Length = "0x64C")]
	[Token(Token = "0x6000F3A")]
	private string GetHeaders() { }

	[Address(RVA = "0x177D0F4", Offset = "0x177D0F4", Length = "0x38")]
	[Token(Token = "0x6000F35")]
	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x177DF3C", Offset = "0x177DF3C", Length = "0x308")]
	[Token(Token = "0x6000F3C")]
	internal Byte[] GetRequestHeaders() { }

	[Address(RVA = "0x177CE78", Offset = "0x177CE78", Length = "0x12C")]
	[Token(Token = "0x6000F30")]
	public virtual WebResponse GetResponse() { }

	[Address(RVA = "0x177C6F0", Offset = "0x177C6F0", Length = "0x108")]
	[AsyncStateMachine(typeof(<GetResponseFromData>d__244))]
	[Token(Token = "0x6000F29")]
	private Task<ValueTuple`5<HttpWebResponse, Boolean, Boolean, BufferOffsetSize, WebOperation>> GetResponseFromData(WebResponseStream stream, CancellationToken cancellationToken) { }

	[Address(RVA = "0x177E4F8", Offset = "0x177E4F8", Length = "0x214")]
	[Token(Token = "0x6000F3F")]
	private ValueTuple<Task`1<BufferOffsetSize>, WebException> GetRewriteHandler(HttpWebResponse response, bool redirect) { }

	[Address(RVA = "0x177C0D0", Offset = "0x177C0D0", Length = "0x138")]
	[Token(Token = "0x6000F23")]
	internal ServicePoint GetServicePoint() { }

	[Address(RVA = "0x177C8B4", Offset = "0x177C8B4", Length = "0x84")]
	[Token(Token = "0x6000F2B")]
	private WebException GetWebException(Exception e) { }

	[Address(RVA = "0x177C960", Offset = "0x177C960", Length = "0x1A0")]
	[Token(Token = "0x6000F2C")]
	private static WebException GetWebException(Exception e, bool aborted) { }

	[Address(RVA = "0x177E244", Offset = "0x177E244", Length = "0x294")]
	[Token(Token = "0x6000F3D")]
	private ValueTuple<WebOperation, Boolean> HandleNtlmAuth(WebResponseStream stream, HttpWebResponse response, BufferOffsetSize writeBuffer, CancellationToken cancellationToken) { }

	[Address(RVA = "0x177C5E8", Offset = "0x177C5E8", Length = "0x108")]
	[AsyncStateMachine(typeof(<MyGetResponseAsync>d__243))]
	[Token(Token = "0x6000F28")]
	private Task<HttpWebResponse> MyGetResponseAsync(CancellationToken cancellationToken) { }

	[Address(RVA = "0x177D1C0", Offset = "0x177D1C0", Length = "0x534")]
	[Token(Token = "0x6000F39")]
	private bool Redirect(HttpStatusCode code, WebResponse response) { }

	[Address(RVA = "0x177B934", Offset = "0x177B934", Length = "0x60")]
	[Token(Token = "0x6000EFB")]
	private void ResetAuthorization() { }

	[Address(RVA = "0x177D148", Offset = "0x177D148", Length = "0x78")]
	[Token(Token = "0x6000F38")]
	private void RewriteRedirectToGet() { }

	[Address(RVA = "0xF2A35C", Offset = "0xF2A35C", Length = "0x164")]
	[Token(Token = "0x6000F27")]
	private Task<T> RunWithTimeout(Func<CancellationToken, Task`1<T>> func) { }

	[Address(RVA = "0xF2A4C0", Offset = "0xF2A4C0", Length = "0x10C")]
	[Token(Token = "0x6000F25")]
	internal static Task<T> RunWithTimeout(Func<CancellationToken, Task`1<T>> func, int timeout, Action abort, Func<Boolean> aborted, CancellationToken cancellationToken) { }

	[Address(RVA = "0xF2A5CC", Offset = "0xF2A5CC", Length = "0xEC")]
	[AsyncStateMachine(typeof(<RunWithTimeoutWorker>d__241`1))]
	[Token(Token = "0x6000F26")]
	private static Task<T> RunWithTimeoutWorker(Task<T> workerTask, int timeout, Action abort, Func<Boolean> aborted, CancellationTokenSource cts) { }

	[Address(RVA = "0x177C3C4", Offset = "0x177C3C4", Length = "0x224")]
	[Token(Token = "0x6000F24")]
	private WebOperation SendRequest(bool redirecting, BufferOffsetSize writeBuffer, CancellationToken cancellationToken) { }

	[Address(RVA = "0x177BC80", Offset = "0x177BC80", Length = "0x8")]
	[Token(Token = "0x6000F09")]
	public virtual void set_Credentials(ICredentials value) { }

	[Address(RVA = "0x177C364", Offset = "0x177C364", Length = "0x8")]
	[Token(Token = "0x6000F1E")]
	internal void set_ExpectContinue(bool value) { }

	[Address(RVA = "0x177CFA4", Offset = "0x177CFA4", Length = "0x8")]
	[Token(Token = "0x6000F31")]
	internal void set_FinishedReading(bool value) { }

	[Address(RVA = "0x177BC60", Offset = "0x177BC60", Length = "0x8")]
	[Token(Token = "0x6000F05")]
	internal void set_InternalContentLength(long value) { }

	[Address(RVA = "0x177BE14", Offset = "0x177BE14", Length = "0x228")]
	[Token(Token = "0x6000F10")]
	public virtual void set_Method(string value) { }

	[Address(RVA = "0x177C04C", Offset = "0x177C04C", Length = "0x2C")]
	[Token(Token = "0x6000F13")]
	public virtual void set_Proxy(IWebProxy value) { }

	[Address(RVA = "0x177BC70", Offset = "0x177BC70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F07")]
	internal void set_ThrowOnError(bool value) { }

	[Address(RVA = "0x177C22C", Offset = "0x177C22C", Length = "0x5C")]
	[Token(Token = "0x6000F19")]
	public virtual void set_Timeout(int value) { }

	[Address(RVA = "0x177D0BC", Offset = "0x177D0BC", Length = "0x38")]
	[Token(Token = "0x6000F34")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

