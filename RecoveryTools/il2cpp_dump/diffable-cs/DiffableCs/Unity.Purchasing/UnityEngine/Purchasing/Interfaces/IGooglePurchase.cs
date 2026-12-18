namespace UnityEngine.Purchasing.Interfaces;

[NullableContext(1)]
[Token(Token = "0x200011F")]
internal interface IGooglePurchase
{

	[Nullable(2)]
	[Token(Token = "0x17000074")]
	public string obfuscatedAccountId
	{
		[NullableContext(2)]
		[Token(Token = "0x600035D")]
		 get { } //Length: 0
	}

	[Nullable(2)]
	[Token(Token = "0x17000075")]
	public string obfuscatedProfileId
	{
		[NullableContext(2)]
		[Token(Token = "0x600035E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000077")]
	public IEnumerable<ProductDescription> productDescriptions
	{
		[Token(Token = "0x6000360")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000071")]
	public int purchaseState
	{
		[Token(Token = "0x600035A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000076")]
	public string purchaseToken
	{
		[Token(Token = "0x600035F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000073")]
	public string receipt
	{
		[Token(Token = "0x600035C")]
		 get { } //Length: 0
	}

	[Nullable(2)]
	[Token(Token = "0x17000078")]
	public string sku
	{
		[NullableContext(2)]
		[Token(Token = "0x6000361")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000072")]
	public List<String> skus
	{
		[Token(Token = "0x600035B")]
		 get { } //Length: 0
	}

	[NullableContext(2)]
	[Token(Token = "0x600035D")]
	public string get_obfuscatedAccountId() { }

	[NullableContext(2)]
	[Token(Token = "0x600035E")]
	public string get_obfuscatedProfileId() { }

	[Token(Token = "0x6000360")]
	public IEnumerable<ProductDescription> get_productDescriptions() { }

	[Token(Token = "0x600035A")]
	public int get_purchaseState() { }

	[Token(Token = "0x600035F")]
	public string get_purchaseToken() { }

	[Token(Token = "0x600035C")]
	public string get_receipt() { }

	[NullableContext(2)]
	[Token(Token = "0x6000361")]
	public string get_sku() { }

	[Token(Token = "0x600035B")]
	public List<String> get_skus() { }

	[Token(Token = "0x6000362")]
	public bool IsAcknowledged() { }

	[Token(Token = "0x6000364")]
	public bool IsPending() { }

	[Token(Token = "0x6000363")]
	public bool IsPurchased() { }

}

