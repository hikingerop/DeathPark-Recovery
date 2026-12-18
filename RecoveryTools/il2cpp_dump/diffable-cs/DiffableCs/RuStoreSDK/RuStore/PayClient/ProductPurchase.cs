namespace RuStore.PayClient;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000024")]
public class ProductPurchase : BaseFields, IPurchaseStatus<ProductPurchaseStatus>, IPurchase
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004A")]
	private readonly AmountLabel <amountLabel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004B")]
	private readonly Currency <currency>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400004C")]
	private readonly Description <description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Nullable(2)]
	[Token(Token = "0x400004D")]
	private readonly DeveloperPayload <developerPayload>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400004E")]
	private readonly InvoiceId <invoiceId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Nullable(2)]
	[Token(Token = "0x400004F")]
	private readonly OrderId <orderId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000050")]
	private readonly Price <price>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000051")]
	private readonly ProductId <productId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000052")]
	private readonly ProductType <productType>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000053")]
	private readonly PurchaseId <purchaseId>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000054")]
	private readonly Nullable<DateTime> <purchaseTime>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000055")]
	private readonly PurchaseType <purchaseType>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000056")]
	private readonly Quantity <quantity>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000057")]
	private readonly ProductPurchaseStatus <status>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000058")]
	private readonly bool <sandbox>k__BackingField; //Field offset: 0x84

	[Token(Token = "0x1700001E")]
	public override AmountLabel amountLabel
	{
		[Address(RVA = "0x13A01CC", Offset = "0x13A01CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public override Currency currency
	{
		[Address(RVA = "0x13A01D4", Offset = "0x13A01D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000020")]
	public override Description description
	{
		[Address(RVA = "0x13A01DC", Offset = "0x13A01DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000060")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000021")]
	public override DeveloperPayload developerPayload
	{
		[Address(RVA = "0x13A01E4", Offset = "0x13A01E4", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000061")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000022")]
	public override InvoiceId invoiceId
	{
		[Address(RVA = "0x13A01EC", Offset = "0x13A01EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000062")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000023")]
	public override OrderId orderId
	{
		[Address(RVA = "0x13A01F4", Offset = "0x13A01F4", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000063")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	public override Price price
	{
		[Address(RVA = "0x13A01FC", Offset = "0x13A01FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000064")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public ProductId productId
	{
		[Address(RVA = "0x13A0204", Offset = "0x13A0204", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000065")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000026")]
	public ProductType productType
	{
		[Address(RVA = "0x13A020C", Offset = "0x13A020C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000066")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	public override PurchaseId purchaseId
	{
		[Address(RVA = "0x13A0214", Offset = "0x13A0214", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000067")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000028")]
	public override Nullable<DateTime> purchaseTime
	{
		[Address(RVA = "0x13A021C", Offset = "0x13A021C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000068")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000029")]
	public override PurchaseType purchaseType
	{
		[Address(RVA = "0x13A0228", Offset = "0x13A0228", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000069")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	public Quantity quantity
	{
		[Address(RVA = "0x13A0230", Offset = "0x13A0230", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600006A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002C")]
	private override Enum RuStore.PayClient.IPurchase.status
	{
		[Address(RVA = "0x13A0240", Offset = "0x13A0240", Length = "0x5C")]
		[Token(Token = "0x600006C")]
		private get { } //Length: 92
	}

	[Token(Token = "0x1700002D")]
	public override bool sandbox
	{
		[Address(RVA = "0x13A029C", Offset = "0x13A029C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600006D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	public override ProductPurchaseStatus status
	{
		[Address(RVA = "0x13A0238", Offset = "0x13A0238", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600006B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A02A4", Offset = "0x13A02A4", Length = "0xD0")]
	[Token(Token = "0x600006E")]
	public ProductPurchase(AmountLabel amountLabel, Currency currency, Description description, DeveloperPayload developerPayload, InvoiceId invoiceId, OrderId orderId, Price price, ProductId productId, ProductType productType, PurchaseId purchaseId, Nullable<DateTime> purchaseTime, PurchaseType purchaseType, Quantity quantity, ProductPurchaseStatus status, bool sandbox) { }

	[Address(RVA = "0x13A01CC", Offset = "0x13A01CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005E")]
	public override AmountLabel get_amountLabel() { }

	[Address(RVA = "0x13A01D4", Offset = "0x13A01D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005F")]
	public override Currency get_currency() { }

	[Address(RVA = "0x13A01DC", Offset = "0x13A01DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000060")]
	public override Description get_description() { }

	[Address(RVA = "0x13A01E4", Offset = "0x13A01E4", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000061")]
	public override DeveloperPayload get_developerPayload() { }

	[Address(RVA = "0x13A01EC", Offset = "0x13A01EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000062")]
	public override InvoiceId get_invoiceId() { }

	[Address(RVA = "0x13A01F4", Offset = "0x13A01F4", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000063")]
	public override OrderId get_orderId() { }

	[Address(RVA = "0x13A01FC", Offset = "0x13A01FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000064")]
	public override Price get_price() { }

	[Address(RVA = "0x13A0204", Offset = "0x13A0204", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000065")]
	public ProductId get_productId() { }

	[Address(RVA = "0x13A020C", Offset = "0x13A020C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000066")]
	public ProductType get_productType() { }

	[Address(RVA = "0x13A0214", Offset = "0x13A0214", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000067")]
	public override PurchaseId get_purchaseId() { }

	[Address(RVA = "0x13A021C", Offset = "0x13A021C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000068")]
	public override Nullable<DateTime> get_purchaseTime() { }

	[Address(RVA = "0x13A0228", Offset = "0x13A0228", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000069")]
	public override PurchaseType get_purchaseType() { }

	[Address(RVA = "0x13A0230", Offset = "0x13A0230", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600006A")]
	public Quantity get_quantity() { }

	[Address(RVA = "0x13A029C", Offset = "0x13A029C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600006D")]
	public override bool get_sandbox() { }

	[Address(RVA = "0x13A0238", Offset = "0x13A0238", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600006B")]
	public override ProductPurchaseStatus get_status() { }

	[Address(RVA = "0x13A0240", Offset = "0x13A0240", Length = "0x5C")]
	[Token(Token = "0x600006C")]
	private override Enum RuStore.PayClient.IPurchase.get_status() { }

}

