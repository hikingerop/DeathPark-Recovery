namespace UnityEngine.Purchasing;

[NullableContext(2)]
[Token(Token = "0x200009E")]
public interface IStoreService
{

	[Token(Token = "0x1400001A")]
	public event Action OnStoreConnected
	{
		[CompilerGenerated]
		[Token(Token = "0x60001E1")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60001E2")]
		 remove { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000019")]
	public event Action<StoreConnectionFailureDescription> OnStoreDisconnected
	{
		[CompilerGenerated]
		[Token(Token = "0x60001DF")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60001E0")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x60001E1")]
	public void add_OnStoreConnected(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x60001DF")]
	public void add_OnStoreDisconnected(Action<StoreConnectionFailureDescription> value) { }

	[NullableContext(1)]
	[Token(Token = "0x60001DE")]
	public Task Connect() { }

	[CompilerGenerated]
	[Token(Token = "0x60001E2")]
	public void remove_OnStoreConnected(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x60001E0")]
	public void remove_OnStoreDisconnected(Action<StoreConnectionFailureDescription> value) { }

}

