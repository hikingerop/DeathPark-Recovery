namespace RuStore.PayClient;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000026")]
public sealed class ProductPurchaseResult : BaseFields
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400005F")]
	private readonly InvoiceId <invoiceId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Nullable(2)]
	[Token(Token = "0x4000060")]
	private readonly OrderId <orderId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000061")]
	private readonly ProductId <productId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000062")]
	private readonly ProductType <productType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000063")]
	private readonly PurchaseId <purchaseId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000064")]
	private readonly PurchaseType <purchaseType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000065")]
	private readonly Quantity <quantity>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000066")]
	private readonly bool <sandbox>k__BackingField; //Field offset: 0x48

	[Token(Token = "0x17000034")]
	public InvoiceId invoiceId
	{
		[Address(RVA = "0x13A03F8", Offset = "0x13A03F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000076")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000035")]
	public OrderId orderId
	{
		[Address(RVA = "0x13A0400", Offset = "0x13A0400", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000077")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000036")]
	public ProductId productId
	{
		[Address(RVA = "0x13A0408", Offset = "0x13A0408", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000078")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000037")]
	public ProductType productType
	{
		[Address(RVA = "0x13A0410", Offset = "0x13A0410", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000079")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000038")]
	public PurchaseId purchaseId
	{
		[Address(RVA = "0x13A0418", Offset = "0x13A0418", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600007A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000039")]
	public PurchaseType purchaseType
	{
		[Address(RVA = "0x13A0420", Offset = "0x13A0420", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600007B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003A")]
	public Quantity quantity
	{
		[Address(RVA = "0x13A0428", Offset = "0x13A0428", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600007C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003B")]
	public bool sandbox
	{
		[Address(RVA = "0x13A0430", Offset = "0x13A0430", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600007D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A0438", Offset = "0x13A0438", Length = "0x74")]
	[Token(Token = "0x600007E")]
	public ProductPurchaseResult(InvoiceId invoiceId, OrderId orderId, ProductId productId, ProductType productType, PurchaseId purchaseId, PurchaseType purchaseType, Quantity quantity, bool sandbox) { }

	[Address(RVA = "0x13A03F8", Offset = "0x13A03F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000076")]
	public InvoiceId get_invoiceId() { }

	[Address(RVA = "0x13A0400", Offset = "0x13A0400", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000077")]
	public OrderId get_orderId() { }

	[Address(RVA = "0x13A0408", Offset = "0x13A0408", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000078")]
	public ProductId get_productId() { }

	[Address(RVA = "0x13A0410", Offset = "0x13A0410", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000079")]
	public ProductType get_productType() { }

	[Address(RVA = "0x13A0418", Offset = "0x13A0418", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600007A")]
	public PurchaseId get_purchaseId() { }

	[Address(RVA = "0x13A0420", Offset = "0x13A0420", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600007B")]
	public PurchaseType get_purchaseType() { }

	[Address(RVA = "0x13A0428", Offset = "0x13A0428", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600007C")]
	public Quantity get_quantity() { }

	[Address(RVA = "0x13A0430", Offset = "0x13A0430", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600007D")]
	public bool get_sandbox() { }

}

