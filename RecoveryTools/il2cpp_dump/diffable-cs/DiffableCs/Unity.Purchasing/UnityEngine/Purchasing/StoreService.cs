namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x20000A8")]
internal class StoreService : IStoreService
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x4000109")]
	private readonly IStoreConnectUseCase m_StoreConnectUseCase; //Field offset: 0x10

	[Token(Token = "0x1400001E")]
	public override event Action OnStoreConnected
	{
		[Address(RVA = "0x188FF6C", Offset = "0x188FF6C", Length = "0xAC")]
		[Token(Token = "0x60001FD")]
		 add { } //Length: 172
		[Address(RVA = "0x1890018", Offset = "0x1890018", Length = "0xAC")]
		[Token(Token = "0x60001FE")]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x1400001D")]
	public override event Action<StoreConnectionFailureDescription> OnStoreDisconnected
	{
		[Address(RVA = "0x188FE14", Offset = "0x188FE14", Length = "0xAC")]
		[Token(Token = "0x60001FB")]
		 add { } //Length: 172
		[Address(RVA = "0x188FEC0", Offset = "0x188FEC0", Length = "0xAC")]
		[Token(Token = "0x60001FC")]
		 remove { } //Length: 172
	}

	[Address(RVA = "0x188F87C", Offset = "0x188F87C", Length = "0x28")]
	[NullableContext(1)]
	[Token(Token = "0x60001F9")]
	internal StoreService(IStoreConnectUseCase connectUseCase) { }

	[Address(RVA = "0x188FF6C", Offset = "0x188FF6C", Length = "0xAC")]
	[Token(Token = "0x60001FD")]
	public override void add_OnStoreConnected(Action value) { }

	[Address(RVA = "0x188FE14", Offset = "0x188FE14", Length = "0xAC")]
	[Token(Token = "0x60001FB")]
	public override void add_OnStoreDisconnected(Action<StoreConnectionFailureDescription> value) { }

	[Address(RVA = "0x188FD74", Offset = "0x188FD74", Length = "0xA0")]
	[NullableContext(1)]
	[Token(Token = "0x60001FA")]
	public override Task Connect() { }

	[Address(RVA = "0x1890018", Offset = "0x1890018", Length = "0xAC")]
	[Token(Token = "0x60001FE")]
	public override void remove_OnStoreConnected(Action value) { }

	[Address(RVA = "0x188FEC0", Offset = "0x188FEC0", Length = "0xAC")]
	[Token(Token = "0x60001FC")]
	public override void remove_OnStoreDisconnected(Action<StoreConnectionFailureDescription> value) { }

}

