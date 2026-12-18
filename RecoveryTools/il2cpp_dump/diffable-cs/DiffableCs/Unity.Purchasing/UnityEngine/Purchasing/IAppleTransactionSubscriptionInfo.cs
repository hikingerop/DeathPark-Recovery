namespace UnityEngine.Purchasing;

[NullableContext(2)]
[Token(Token = "0x2000098")]
internal interface IAppleTransactionSubscriptionInfo
{

	[Token(Token = "0x17000041")]
	public Nullable<DateTime> ExpirationDate
	{
		[Token(Token = "0x60001D1")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000040")]
	public Nullable<Boolean> IsFree
	{
		[Token(Token = "0x60001D0")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700003F")]
	public OfferType OfferType
	{
		[Token(Token = "0x60001CF")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000044")]
	public AppleStoreProductType ProductType
	{
		[Token(Token = "0x60001D4")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000043")]
	public Nullable<DateTime> PurchaseDate
	{
		[Token(Token = "0x60001D3")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000045")]
	public string RenewalProductId
	{
		[Token(Token = "0x60001D5")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000042")]
	public Nullable<DateTime> RevocationDate
	{
		[Token(Token = "0x60001D2")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60001D1")]
	public Nullable<DateTime> get_ExpirationDate() { }

	[Token(Token = "0x60001D0")]
	public Nullable<Boolean> get_IsFree() { }

	[Token(Token = "0x60001CF")]
	public OfferType get_OfferType() { }

	[Token(Token = "0x60001D4")]
	public AppleStoreProductType get_ProductType() { }

	[Token(Token = "0x60001D3")]
	public Nullable<DateTime> get_PurchaseDate() { }

	[Token(Token = "0x60001D5")]
	public string get_RenewalProductId() { }

	[Token(Token = "0x60001D2")]
	public Nullable<DateTime> get_RevocationDate() { }

}

