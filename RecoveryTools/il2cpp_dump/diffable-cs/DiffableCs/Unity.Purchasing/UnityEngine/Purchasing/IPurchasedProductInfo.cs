namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000057")]
public interface IPurchasedProductInfo
{

	[Token(Token = "0x17000022")]
	public string productId
	{
		[Token(Token = "0x60000EE")]
		 get { } //Length: 0
	}

	[Nullable(2)]
	[Token(Token = "0x17000023")]
	public SubscriptionInfo subscriptionInfo
	{
		[NullableContext(2)]
		[Token(Token = "0x60000EF")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60000EE")]
	public string get_productId() { }

	[NullableContext(2)]
	[Token(Token = "0x60000EF")]
	public SubscriptionInfo get_subscriptionInfo() { }

}

