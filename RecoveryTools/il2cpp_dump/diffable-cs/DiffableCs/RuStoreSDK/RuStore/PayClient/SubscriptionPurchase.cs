namespace RuStore.PayClient;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000042")]
public class SubscriptionPurchase : BaseFields, IPurchaseStatus<SubscriptionPurchaseStatus>, IPurchase
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400009A")]
	private readonly PurchaseId <purchaseId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400009B")]
	private readonly InvoiceId <invoiceId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x400009C")]
	private readonly OrderId <orderId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400009D")]
	private readonly PurchaseType <purchaseType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400009E")]
	private readonly SubscriptionPurchaseStatus <status>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400009F")]
	private readonly Description <description>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000A0")]
	private readonly Nullable<DateTime> <purchaseTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000A1")]
	private readonly Price <price>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000A2")]
	private readonly AmountLabel <amountLabel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000A3")]
	private readonly Currency <currency>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Nullable(2)]
	[Token(Token = "0x40000A4")]
	private readonly DeveloperPayload <developerPayload>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000A5")]
	private readonly bool <sandbox>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000A6")]
	private readonly ProductId <productId>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000A7")]
	private readonly Nullable<DateTime> <expirationDate>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000A8")]
	private readonly bool <gracePeriodEnabled>k__BackingField; //Field offset: 0x88

	[Token(Token = "0x1700005F")]
	public override AmountLabel amountLabel
	{
		[Address(RVA = "0x13A0B94", Offset = "0x13A0B94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000060")]
	public override Currency currency
	{
		[Address(RVA = "0x13A0B9C", Offset = "0x13A0B9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005C")]
	public override Description description
	{
		[Address(RVA = "0x13A0B78", Offset = "0x13A0B78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B5")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000061")]
	public override DeveloperPayload developerPayload
	{
		[Address(RVA = "0x13A0BA4", Offset = "0x13A0BA4", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x60000BA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000064")]
	public Nullable<DateTime> expirationDate
	{
		[Address(RVA = "0x13A0BBC", Offset = "0x13A0BBC", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60000BD")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000065")]
	public bool gracePeriodEnabled
	{
		[Address(RVA = "0x13A0BC8", Offset = "0x13A0BC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000BE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000057")]
	public override InvoiceId invoiceId
	{
		[Address(RVA = "0x13A0AFC", Offset = "0x13A0AFC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B0")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000058")]
	public override OrderId orderId
	{
		[Address(RVA = "0x13A0B04", Offset = "0x13A0B04", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x60000B1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005E")]
	public override Price price
	{
		[Address(RVA = "0x13A0B8C", Offset = "0x13A0B8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000063")]
	public ProductId productId
	{
		[Address(RVA = "0x13A0BB4", Offset = "0x13A0BB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000BC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000056")]
	public override PurchaseId purchaseId
	{
		[Address(RVA = "0x13A0AF4", Offset = "0x13A0AF4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000AF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005D")]
	public override Nullable<DateTime> purchaseTime
	{
		[Address(RVA = "0x13A0B80", Offset = "0x13A0B80", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60000B6")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000059")]
	public override PurchaseType purchaseType
	{
		[Address(RVA = "0x13A0B0C", Offset = "0x13A0B0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005B")]
	private override Enum RuStore.PayClient.IPurchase.status
	{
		[Address(RVA = "0x13A0B1C", Offset = "0x13A0B1C", Length = "0x5C")]
		[Token(Token = "0x60000B4")]
		private get { } //Length: 92
	}

	[Token(Token = "0x17000062")]
	public override bool sandbox
	{
		[Address(RVA = "0x13A0BAC", Offset = "0x13A0BAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000BB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005A")]
	public override SubscriptionPurchaseStatus status
	{
		[Address(RVA = "0x13A0B14", Offset = "0x13A0B14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A0BD0", Offset = "0x13A0BD0", Length = "0xBC")]
	[Token(Token = "0x60000BF")]
	public SubscriptionPurchase(PurchaseId purchaseId, InvoiceId invoiceId, OrderId orderId, PurchaseType purchaseType, SubscriptionPurchaseStatus status, Description description, Nullable<DateTime> purchaseTime, Price price, AmountLabel amountLabel, Currency currency, DeveloperPayload developerPayload, bool sandbox, ProductId productId, Nullable<DateTime> expirationDate, bool gracePeriodEnabled) { }

	[Address(RVA = "0x13A0B94", Offset = "0x13A0B94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B8")]
	public override AmountLabel get_amountLabel() { }

	[Address(RVA = "0x13A0B9C", Offset = "0x13A0B9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B9")]
	public override Currency get_currency() { }

	[Address(RVA = "0x13A0B78", Offset = "0x13A0B78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B5")]
	public override Description get_description() { }

	[Address(RVA = "0x13A0BA4", Offset = "0x13A0BA4", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x60000BA")]
	public override DeveloperPayload get_developerPayload() { }

	[Address(RVA = "0x13A0BBC", Offset = "0x13A0BBC", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x60000BD")]
	public Nullable<DateTime> get_expirationDate() { }

	[Address(RVA = "0x13A0BC8", Offset = "0x13A0BC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000BE")]
	public bool get_gracePeriodEnabled() { }

	[Address(RVA = "0x13A0AFC", Offset = "0x13A0AFC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B0")]
	public override InvoiceId get_invoiceId() { }

	[Address(RVA = "0x13A0B04", Offset = "0x13A0B04", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x60000B1")]
	public override OrderId get_orderId() { }

	[Address(RVA = "0x13A0B8C", Offset = "0x13A0B8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B7")]
	public override Price get_price() { }

	[Address(RVA = "0x13A0BB4", Offset = "0x13A0BB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000BC")]
	public ProductId get_productId() { }

	[Address(RVA = "0x13A0AF4", Offset = "0x13A0AF4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000AF")]
	public override PurchaseId get_purchaseId() { }

	[Address(RVA = "0x13A0B80", Offset = "0x13A0B80", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x60000B6")]
	public override Nullable<DateTime> get_purchaseTime() { }

	[Address(RVA = "0x13A0B0C", Offset = "0x13A0B0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B2")]
	public override PurchaseType get_purchaseType() { }

	[Address(RVA = "0x13A0BAC", Offset = "0x13A0BAC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000BB")]
	public override bool get_sandbox() { }

	[Address(RVA = "0x13A0B14", Offset = "0x13A0B14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B3")]
	public override SubscriptionPurchaseStatus get_status() { }

	[Address(RVA = "0x13A0B1C", Offset = "0x13A0B1C", Length = "0x5C")]
	[Token(Token = "0x60000B4")]
	private override Enum RuStore.PayClient.IPurchase.get_status() { }

}

