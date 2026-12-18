namespace UnityEngine.Purchasing;

[Token(Token = "0x2000046")]
internal interface IOnEntitlementRevokedUseCase
{

	[Token(Token = "0x1400000B")]
	public event Action<String> OnEntitlementRevoked
	{
		[CompilerGenerated]
		[Token(Token = "0x60000B8")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000B9")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x60000B8")]
	public void add_OnEntitlementRevoked(Action<String> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000B9")]
	public void remove_OnEntitlementRevoked(Action<String> value) { }

}

