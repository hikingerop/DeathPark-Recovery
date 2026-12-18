namespace UnityEngine.Purchasing;

[NullableContext(2)]
[Token(Token = "0x20000A3")]
internal interface IStoreConnectUseCase
{

	[Token(Token = "0x1400001C")]
	public event Action OnStoreConnection
	{
		[CompilerGenerated]
		[Token(Token = "0x60001EC")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60001ED")]
		 remove { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x1400001B")]
	public event Action<StoreConnectionFailureDescription> OnStoreDisconnection
	{
		[CompilerGenerated]
		[Token(Token = "0x60001EA")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60001EB")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x60001EC")]
	public void add_OnStoreConnection(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x60001EA")]
	public void add_OnStoreDisconnection(Action<StoreConnectionFailureDescription> value) { }

	[NullableContext(1)]
	[Token(Token = "0x60001E9")]
	public Task Connect() { }

	[CompilerGenerated]
	[Token(Token = "0x60001ED")]
	public void remove_OnStoreConnection(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x60001EB")]
	public void remove_OnStoreDisconnection(Action<StoreConnectionFailureDescription> value) { }

}

