namespace RuStore.PayClient;

[NullableContext(1)]
[Token(Token = "0x200001D")]
public interface IPurchase
{

	[Token(Token = "0x1700000F")]
	public AmountLabel amountLabel
	{
		[Token(Token = "0x600004B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000010")]
	public Currency currency
	{
		[Token(Token = "0x600004C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700000C")]
	public Description description
	{
		[Token(Token = "0x6000048")]
		 get { } //Length: 0
	}

	[Nullable(2)]
	[Token(Token = "0x17000011")]
	public DeveloperPayload developerPayload
	{
		[NullableContext(2)]
		[Token(Token = "0x600004D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000008")]
	public InvoiceId invoiceId
	{
		[Token(Token = "0x6000044")]
		 get { } //Length: 0
	}

	[Nullable(2)]
	[Token(Token = "0x17000009")]
	public OrderId orderId
	{
		[NullableContext(2)]
		[Token(Token = "0x6000045")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700000E")]
	public Price price
	{
		[Token(Token = "0x600004A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000007")]
	public PurchaseId purchaseId
	{
		[Token(Token = "0x6000043")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700000D")]
	public Nullable<DateTime> purchaseTime
	{
		[Token(Token = "0x6000049")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700000A")]
	public PurchaseType purchaseType
	{
		[Token(Token = "0x6000046")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000012")]
	public bool sandbox
	{
		[Token(Token = "0x600004E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700000B")]
	public Enum status
	{
		[Token(Token = "0x6000047")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600004B")]
	public AmountLabel get_amountLabel() { }

	[Token(Token = "0x600004C")]
	public Currency get_currency() { }

	[Token(Token = "0x6000048")]
	public Description get_description() { }

	[NullableContext(2)]
	[Token(Token = "0x600004D")]
	public DeveloperPayload get_developerPayload() { }

	[Token(Token = "0x6000044")]
	public InvoiceId get_invoiceId() { }

	[NullableContext(2)]
	[Token(Token = "0x6000045")]
	public OrderId get_orderId() { }

	[Token(Token = "0x600004A")]
	public Price get_price() { }

	[Token(Token = "0x6000043")]
	public PurchaseId get_purchaseId() { }

	[Token(Token = "0x6000049")]
	public Nullable<DateTime> get_purchaseTime() { }

	[Token(Token = "0x6000046")]
	public PurchaseType get_purchaseType() { }

	[Token(Token = "0x600004E")]
	public bool get_sandbox() { }

	[Token(Token = "0x6000047")]
	public Enum get_status() { }

}

