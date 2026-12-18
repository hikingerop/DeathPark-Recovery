namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000AE")]
internal class StoreConnectUseCase : IStoreConnectUseCase, IStoreConnectCallback
{
	[CompilerGenerated]
	[Token(Token = "0x20000AF")]
	private struct <OnStoreConnectionFailed>d__15 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011A")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400011B")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x400011C")]
		public StoreConnectUseCase <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x400011D")]
		public StoreConnectionFailureDescription failureDescription; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(0)]
		[Token(Token = "0x400011E")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x38

		[Address(RVA = "0x1891310", Offset = "0x1891310", Length = "0x3C4")]
		[Token(Token = "0x600021E")]
		private override void MoveNext() { }

		[Address(RVA = "0x18916D4", Offset = "0x18916D4", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x600021F")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000113")]
	private readonly IStore m_Store; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000114")]
	private readonly IRetryService m_RetryService; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000115")]
	private IRetryPolicy m_RetryPolicyOnDisconnect; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000116")]
	private Action<StoreConnectionFailureDescription> OnStoreDisconnection; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Nullable(2)]
	[Token(Token = "0x4000117")]
	private Action OnStoreConnection; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Nullable(2)]
	[Token(Token = "0x4000118")]
	private TaskCompletionSource<Object> m_CurrentConnectionCompletion; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Nullable(2)]
	[Token(Token = "0x4000119")]
	private IRetryRequest m_CurrentRequest; //Field offset: 0x40

	[Nullable(2)]
	[Token(Token = "0x14000020")]
	public override event Action OnStoreConnection
	{
		[Address(RVA = "0x1890A70", Offset = "0x1890A70", Length = "0x9C")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000216")]
		 add { } //Length: 156
		[Address(RVA = "0x1890B0C", Offset = "0x1890B0C", Length = "0x9C")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000217")]
		 remove { } //Length: 156
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x1400001F")]
	public override event Action<StoreConnectionFailureDescription> OnStoreDisconnection
	{
		[Address(RVA = "0x1890910", Offset = "0x1890910", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000214")]
		 add { } //Length: 176
		[Address(RVA = "0x18909C0", Offset = "0x18909C0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000215")]
		 remove { } //Length: 176
	}

	[Address(RVA = "0x1890BA8", Offset = "0x1890BA8", Length = "0xD0")]
	[Token(Token = "0x6000218")]
	internal StoreConnectUseCase(IStore store, IRetryService retryService, IRetryPolicy retryPolicyOnDisconnect) { }

	[Address(RVA = "0x1890A70", Offset = "0x1890A70", Length = "0x9C")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000216")]
	public override void add_OnStoreConnection(Action value) { }

	[Address(RVA = "0x1890910", Offset = "0x1890910", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000214")]
	public override void add_OnStoreDisconnection(Action<StoreConnectionFailureDescription> value) { }

	[Address(RVA = "0x1890C78", Offset = "0x1890C78", Length = "0x23C")]
	[Token(Token = "0x6000219")]
	public override Task Connect() { }

	[Address(RVA = "0x1890EB4", Offset = "0x1890EB4", Length = "0x1C4")]
	[Token(Token = "0x600021A")]
	private void InitializeRequest() { }

	[Address(RVA = "0x189116C", Offset = "0x189116C", Length = "0x98")]
	[AsyncStateMachine(typeof(<OnStoreConnectionFailed>d__15))]
	[Token(Token = "0x600021C")]
	public override void OnStoreConnectionFailed(StoreConnectionFailureDescription failureDescription) { }

	[Address(RVA = "0x1891078", Offset = "0x1891078", Length = "0xF4")]
	[Token(Token = "0x600021B")]
	public override void OnStoreConnectionSucceeded() { }

	[Address(RVA = "0x1890B0C", Offset = "0x1890B0C", Length = "0x9C")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000217")]
	public override void remove_OnStoreConnection(Action value) { }

	[Address(RVA = "0x18909C0", Offset = "0x18909C0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000215")]
	public override void remove_OnStoreDisconnection(Action<StoreConnectionFailureDescription> value) { }

	[Address(RVA = "0x1891204", Offset = "0x1891204", Length = "0x10C")]
	[Token(Token = "0x600021D")]
	private void SendDisconnectionEvent(StoreConnectionFailureDescription connectionFailureDescription) { }

}

