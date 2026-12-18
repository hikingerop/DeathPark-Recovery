namespace System.Net;

[Token(Token = "0x200026B")]
internal class WebConnection : IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x200026C")]
	private sealed class <>c
	{
		[Token(Token = "0x4000A1D")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000A1E")]
		public static Func<IPEndPoint, AsyncCallback, Object, IAsyncResult> <>9__16_0; //Field offset: 0x8
		[Token(Token = "0x4000A1F")]
		public static Action<IAsyncResult> <>9__16_1; //Field offset: 0x10

		[Address(RVA = "0x178A240", Offset = "0x178A240", Length = "0x5C")]
		[Token(Token = "0x6001002")]
		private static <>c() { }

		[Address(RVA = "0x178A29C", Offset = "0x178A29C", Length = "0x8")]
		[Token(Token = "0x6001003")]
		public <>c() { }

		[Address(RVA = "0x178A2A4", Offset = "0x178A2A4", Length = "0xA0")]
		[Token(Token = "0x6001004")]
		internal IAsyncResult <Connect>b__16_0(IPEndPoint targetEndPoint, AsyncCallback callback, object state) { }

		[Address(RVA = "0x178A344", Offset = "0x178A344", Length = "0xF4")]
		[Token(Token = "0x6001005")]
		internal void <Connect>b__16_1(IAsyncResult asyncResult) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200026D")]
	private struct <Connect>d__16 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A20")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A21")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A22")]
		public WebConnection <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A23")]
		public WebOperation operation; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A24")]
		public CancellationToken cancellationToken; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A25")]
		private Exception <connectException>5__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000A26")]
		private IPAddress[] <>7__wrap2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000A27")]
		private int <>7__wrap3; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000A28")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		[Address(RVA = "0x178A438", Offset = "0x178A438", Length = "0x8EC")]
		[Token(Token = "0x6001006")]
		private override void MoveNext() { }

		[Address(RVA = "0x178ADA4", Offset = "0x178ADA4", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001007")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200026E")]
	private struct <CreateStream>d__18 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A29")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A2A")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A2B")]
		public WebConnection <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A2C")]
		public WebOperation operation; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A2D")]
		public bool reused; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A2E")]
		public CancellationToken cancellationToken; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000A2F")]
		private NetworkStream <stream>5__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000A30")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000A31")]
		private ConfiguredTaskAwaiter<Stream> <>u__2; //Field offset: 0x58

		[Address(RVA = "0x178AE0C", Offset = "0x178AE0C", Length = "0x6D0")]
		[Token(Token = "0x6001008")]
		private override void MoveNext() { }

		[Address(RVA = "0x178B5E0", Offset = "0x178B5E0", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6001009")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200026F")]
	private struct <InitConnection>d__19 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A32")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A33")]
		public AsyncTaskMethodBuilder<WebRequestStream> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A34")]
		public WebOperation operation; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A35")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A36")]
		public WebConnection <>4__this; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A37")]
		private bool <reused>5__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000A38")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000A39")]
		private ConfiguredTaskAwaiter<Boolean> <>u__2; //Field offset: 0x50

		[Address(RVA = "0x178B65C", Offset = "0x178B65C", Length = "0x568")]
		[Token(Token = "0x600100A")]
		private override void MoveNext() { }

		[Address(RVA = "0x178BDB4", Offset = "0x178BDB4", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x600100B")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A12")]
	private NetworkCredential ntlm_credentials; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A13")]
	private bool ntlm_authenticated; //Field offset: 0x18
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x4000A14")]
	private bool unsafe_sharing; //Field offset: 0x19
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A15")]
	private Stream networkStream; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A16")]
	private Socket socket; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A17")]
	private MonoTlsStream monoTlsStream; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A18")]
	private WebConnectionTunnel tunnel; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A19")]
	private int disposed; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A1A")]
	private readonly ServicePoint <ServicePoint>k__BackingField; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A1B")]
	private DateTime idleSince; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000A1C")]
	private WebOperation currentOperation; //Field offset: 0x58

	[Token(Token = "0x17000385")]
	public bool Closed
	{
		[Address(RVA = "0x17873F8", Offset = "0x17873F8", Length = "0x10")]
		[Token(Token = "0x6000FF5")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000386")]
	public DateTime IdleSince
	{
		[Address(RVA = "0x1789ED4", Offset = "0x1789ED4", Length = "0x8")]
		[Token(Token = "0x6000FF6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000387")]
	internal bool NtlmAuthenticated
	{
		[Address(RVA = "0x178A210", Offset = "0x178A210", Length = "0x8")]
		[Token(Token = "0x6000FFC")]
		internal get { } //Length: 8
		[Address(RVA = "0x178A218", Offset = "0x178A218", Length = "0x8")]
		[Token(Token = "0x6000FFD")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000388")]
	internal NetworkCredential NtlmCredential
	{
		[Address(RVA = "0x178A220", Offset = "0x178A220", Length = "0x8")]
		[Token(Token = "0x6000FFE")]
		internal get { } //Length: 8
		[Address(RVA = "0x178A228", Offset = "0x178A228", Length = "0x8")]
		[Token(Token = "0x6000FFF")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000384")]
	public ServicePoint ServicePoint
	{
		[Address(RVA = "0x1789068", Offset = "0x1789068", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000FE7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000389")]
	internal bool UnsafeAuthenticatedConnectionSharing
	{
		[Address(RVA = "0x178A230", Offset = "0x178A230", Length = "0x8")]
		[Token(Token = "0x6001000")]
		internal get { } //Length: 8
		[Address(RVA = "0x178A238", Offset = "0x178A238", Length = "0x8")]
		[Token(Token = "0x6001001")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1787E80", Offset = "0x1787E80", Length = "0x28")]
	[Token(Token = "0x6000FE8")]
	public WebConnection(ServicePoint sPoint) { }

	[Address(RVA = "0x1789070", Offset = "0x1789070", Length = "0x30")]
	[Token(Token = "0x6000FE9")]
	private bool CanReuse() { }

	[Address(RVA = "0x178783C", Offset = "0x178783C", Length = "0x440")]
	[Token(Token = "0x6000FF0")]
	internal bool CanReuseConnection(WebOperation operation) { }

	[Address(RVA = "0x17890A0", Offset = "0x17890A0", Length = "0x9C")]
	[Token(Token = "0x6000FEA")]
	private bool CheckReusable() { }

	[Address(RVA = "0x1789B5C", Offset = "0x1789B5C", Length = "0xCC")]
	[Token(Token = "0x6000FF3")]
	private void Close(bool reset) { }

	[Address(RVA = "0x1789C28", Offset = "0x1789C28", Length = "0x2AC")]
	[Token(Token = "0x6000FF4")]
	private void CloseSocket() { }

	[Address(RVA = "0x178913C", Offset = "0x178913C", Length = "0xD8")]
	[AsyncStateMachine(typeof(<Connect>d__16))]
	[Token(Token = "0x6000FEB")]
	private Task Connect(WebOperation operation, CancellationToken cancellationToken) { }

	[Address(RVA = "0x17867A4", Offset = "0x17867A4", Length = "0x164")]
	[Token(Token = "0x6000FF8")]
	public bool Continue(WebOperation next) { }

	[Address(RVA = "0x1789214", Offset = "0x1789214", Length = "0x118")]
	[AsyncStateMachine(typeof(<CreateStream>d__18))]
	[Token(Token = "0x6000FEC")]
	private Task<Boolean> CreateStream(WebOperation operation, bool reused, CancellationToken cancellationToken) { }

	[Address(RVA = "0x17873F0", Offset = "0x17873F0", Length = "0x8")]
	[Token(Token = "0x6000FFA")]
	public override void Dispose() { }

	[Address(RVA = "0x178A1D8", Offset = "0x178A1D8", Length = "0x38")]
	[Token(Token = "0x6000FF9")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x17873F8", Offset = "0x17873F8", Length = "0x10")]
	[Token(Token = "0x6000FF5")]
	public bool get_Closed() { }

	[Address(RVA = "0x1789ED4", Offset = "0x1789ED4", Length = "0x8")]
	[Token(Token = "0x6000FF6")]
	public DateTime get_IdleSince() { }

	[Address(RVA = "0x178A210", Offset = "0x178A210", Length = "0x8")]
	[Token(Token = "0x6000FFC")]
	internal bool get_NtlmAuthenticated() { }

	[Address(RVA = "0x178A220", Offset = "0x178A220", Length = "0x8")]
	[Token(Token = "0x6000FFE")]
	internal NetworkCredential get_NtlmCredential() { }

	[Address(RVA = "0x1789068", Offset = "0x1789068", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000FE7")]
	public ServicePoint get_ServicePoint() { }

	[Address(RVA = "0x178A230", Offset = "0x178A230", Length = "0x8")]
	[Token(Token = "0x6001000")]
	internal bool get_UnsafeAuthenticatedConnectionSharing() { }

	[Address(RVA = "0x1789434", Offset = "0x1789434", Length = "0x17C")]
	[Token(Token = "0x6000FEE")]
	internal static WebException GetException(WebExceptionStatus status, Exception error) { }

	[Address(RVA = "0x178932C", Offset = "0x178932C", Length = "0x108")]
	[AsyncStateMachine(typeof(<InitConnection>d__19))]
	[Token(Token = "0x6000FED")]
	internal Task<WebRequestStream> InitConnection(WebOperation operation, CancellationToken cancellationToken) { }

	[Address(RVA = "0x1789784", Offset = "0x1789784", Length = "0x310")]
	[Token(Token = "0x6000FF1")]
	private bool PrepareSharingNtlm(WebOperation operation) { }

	[Address(RVA = "0x17895B0", Offset = "0x17895B0", Length = "0x1D4")]
	[Token(Token = "0x6000FEF")]
	internal static bool ReadLine(Byte[] buffer, ref int start, int max, ref string output) { }

	[Address(RVA = "0x1789A94", Offset = "0x1789A94", Length = "0xBC")]
	[Token(Token = "0x6000FF2")]
	private void Reset() { }

	[Address(RVA = "0x1789B50", Offset = "0x1789B50", Length = "0xC")]
	[Token(Token = "0x6000FFB")]
	private void ResetNtlm() { }

	[Address(RVA = "0x178A218", Offset = "0x178A218", Length = "0x8")]
	[Token(Token = "0x6000FFD")]
	internal void set_NtlmAuthenticated(bool value) { }

	[Address(RVA = "0x178A228", Offset = "0x178A228", Length = "0x8")]
	[Token(Token = "0x6000FFF")]
	internal void set_NtlmCredential(NetworkCredential value) { }

	[Address(RVA = "0x178A238", Offset = "0x178A238", Length = "0x8")]
	[Token(Token = "0x6001001")]
	internal void set_UnsafeAuthenticatedConnectionSharing(bool value) { }

	[Address(RVA = "0x1787C7C", Offset = "0x1787C7C", Length = "0x204")]
	[Token(Token = "0x6000FF7")]
	public bool StartOperation(WebOperation operation, bool reused) { }

}

