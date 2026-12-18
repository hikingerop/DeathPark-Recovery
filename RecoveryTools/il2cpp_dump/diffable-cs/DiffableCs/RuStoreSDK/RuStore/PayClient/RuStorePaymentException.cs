namespace RuStore.PayClient;

[Token(Token = "0x200002D")]
public class RuStorePaymentException : RuStoreError
{
	[Token(Token = "0x200002E")]
	internal sealed class ApplicationSchemeWasNotProvided : RuStorePaymentException
	{

		[Address(RVA = "0x13A05B0", Offset = "0x13A05B0", Length = "0x3C")]
		[NullableContext(1)]
		[Token(Token = "0x6000084")]
		public ApplicationSchemeWasNotProvided(string name, string description, RuStoreError cause) { }

	}

	[Token(Token = "0x200002F")]
	internal sealed class EmptyPaymentTokenException : RuStorePaymentException
	{

		[Address(RVA = "0x13A05EC", Offset = "0x13A05EC", Length = "0x3C")]
		[NullableContext(1)]
		[Token(Token = "0x6000085")]
		public EmptyPaymentTokenException(string name, string description, RuStoreError cause) { }

	}

	[Token(Token = "0x2000039")]
	internal class InvalidCardBindingIdException : RuStorePaymentException
	{

		[Address(RVA = "0x13A092C", Offset = "0x13A092C", Length = "0x3C")]
		[NullableContext(1)]
		[Token(Token = "0x600009C")]
		public InvalidCardBindingIdException(string name, string description, RuStoreError cause) { }

	}

	[Nullable(0)]
	[NullableContext(2)]
	[Token(Token = "0x2000030")]
	internal sealed class ProductPurchaseCancelled : RuStorePaymentException
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400007E")]
		private readonly Nullable<ProductType> <productType>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400007F")]
		private readonly PurchaseId <purchaseId>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000080")]
		private readonly Nullable<PurchaseType> <purchaseType>k__BackingField; //Field offset: 0x38

		[Token(Token = "0x1700003D")]
		public Nullable<ProductType> productType
		{
			[Address(RVA = "0x13A0628", Offset = "0x13A0628", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000086")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700003E")]
		public PurchaseId purchaseId
		{
			[Address(RVA = "0x13A0630", Offset = "0x13A0630", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000087")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700003F")]
		public Nullable<PurchaseType> purchaseType
		{
			[Address(RVA = "0x13A0638", Offset = "0x13A0638", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000088")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x13A0640", Offset = "0x13A0640", Length = "0x54")]
		[NullableContext(1)]
		[Token(Token = "0x6000089")]
		public ProductPurchaseCancelled(string name, string description, RuStoreError cause, Nullable<ProductType> productType, PurchaseId purchaseId, Nullable<PurchaseType> purchaseType) { }

		[Address(RVA = "0x13A0628", Offset = "0x13A0628", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000086")]
		public Nullable<ProductType> get_productType() { }

		[Address(RVA = "0x13A0630", Offset = "0x13A0630", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000087")]
		public PurchaseId get_purchaseId() { }

		[Address(RVA = "0x13A0638", Offset = "0x13A0638", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000088")]
		public Nullable<PurchaseType> get_purchaseType() { }

	}

	[Nullable(0)]
	[NullableContext(2)]
	[Token(Token = "0x2000031")]
	internal sealed class ProductPurchaseException : RuStorePaymentException
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000081")]
		private readonly InvoiceId <invoiceId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000082")]
		private readonly OrderId <orderId>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000083")]
		private readonly ProductId <productId>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000084")]
		private readonly Nullable<ProductType> <productType>k__BackingField; //Field offset: 0x40
		[CompilerGenerated]
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000085")]
		private readonly PurchaseId <purchaseId>k__BackingField; //Field offset: 0x48
		[CompilerGenerated]
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000086")]
		private readonly Nullable<PurchaseType> <purchaseType>k__BackingField; //Field offset: 0x50
		[CompilerGenerated]
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000087")]
		private readonly Quantity <quantity>k__BackingField; //Field offset: 0x58
		[CompilerGenerated]
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000088")]
		private readonly Nullable<Boolean> <sandbox>k__BackingField; //Field offset: 0x60

		[Token(Token = "0x17000040")]
		public InvoiceId invoiceId
		{
			[Address(RVA = "0x13A0694", Offset = "0x13A0694", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600008A")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000041")]
		public OrderId orderId
		{
			[Address(RVA = "0x13A069C", Offset = "0x13A069C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600008B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000042")]
		public ProductId productId
		{
			[Address(RVA = "0x13A06A4", Offset = "0x13A06A4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600008C")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000043")]
		public Nullable<ProductType> productType
		{
			[Address(RVA = "0x13A06AC", Offset = "0x13A06AC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600008D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000044")]
		public PurchaseId purchaseId
		{
			[Address(RVA = "0x13A06B4", Offset = "0x13A06B4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600008E")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000045")]
		public Nullable<PurchaseType> purchaseType
		{
			[Address(RVA = "0x13A06BC", Offset = "0x13A06BC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600008F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000046")]
		public Quantity quantity
		{
			[Address(RVA = "0x13A06C4", Offset = "0x13A06C4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000090")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000047")]
		public Nullable<Boolean> sandbox
		{
			[Address(RVA = "0x13A06CC", Offset = "0x13A06CC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000091")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x13A06D4", Offset = "0x13A06D4", Length = "0x90")]
		[Token(Token = "0x6000092")]
		public ProductPurchaseException(string name, string description, RuStoreError cause, InvoiceId invoiceId, OrderId orderId, ProductId productId, Nullable<ProductType> productType, PurchaseId purchaseId, Nullable<PurchaseType> purchaseType, Quantity quantity, Nullable<Boolean> sandbox) { }

		[Address(RVA = "0x13A0694", Offset = "0x13A0694", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008A")]
		public InvoiceId get_invoiceId() { }

		[Address(RVA = "0x13A069C", Offset = "0x13A069C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008B")]
		public OrderId get_orderId() { }

		[Address(RVA = "0x13A06A4", Offset = "0x13A06A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008C")]
		public ProductId get_productId() { }

		[Address(RVA = "0x13A06AC", Offset = "0x13A06AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008D")]
		public Nullable<ProductType> get_productType() { }

		[Address(RVA = "0x13A06B4", Offset = "0x13A06B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008E")]
		public PurchaseId get_purchaseId() { }

		[Address(RVA = "0x13A06BC", Offset = "0x13A06BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008F")]
		public Nullable<PurchaseType> get_purchaseType() { }

		[Address(RVA = "0x13A06C4", Offset = "0x13A06C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000090")]
		public Quantity get_quantity() { }

		[Address(RVA = "0x13A06CC", Offset = "0x13A06CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000091")]
		public Nullable<Boolean> get_sandbox() { }

	}

	[Token(Token = "0x2000032")]
	internal class RuStorePayClientAlreadyExist : RuStorePaymentException
	{

		[Address(RVA = "0x13A0764", Offset = "0x13A0764", Length = "0x3C")]
		[NullableContext(1)]
		[Token(Token = "0x6000093")]
		public RuStorePayClientAlreadyExist(string name, string description, RuStoreError cause) { }

	}

	[Token(Token = "0x2000033")]
	internal sealed class RuStorePayClientNotCreated : RuStorePaymentException
	{

		[Address(RVA = "0x13A07A0", Offset = "0x13A07A0", Length = "0x3C")]
		[NullableContext(1)]
		[Token(Token = "0x6000094")]
		public RuStorePayClientNotCreated(string name, string description, RuStoreError cause) { }

	}

	[Token(Token = "0x2000034")]
	internal sealed class RuStorePayInvalidActivePurchase : RuStorePaymentException
	{

		[Address(RVA = "0x13A07DC", Offset = "0x13A07DC", Length = "0x3C")]
		[NullableContext(1)]
		[Token(Token = "0x6000095")]
		public RuStorePayInvalidActivePurchase(string name, string description, RuStoreError cause) { }

	}

	[Token(Token = "0x2000035")]
	internal sealed class RuStorePayInvalidConsoleAppId : RuStorePaymentException
	{

		[Address(RVA = "0x13A0818", Offset = "0x13A0818", Length = "0x3C")]
		[NullableContext(1)]
		[Token(Token = "0x6000096")]
		public RuStorePayInvalidConsoleAppId(string name, string description, RuStoreError cause) { }

	}

	[Token(Token = "0x2000037")]
	internal sealed class RuStorePaymentCommonException : RuStorePaymentException
	{

		[Address(RVA = "0x13A0890", Offset = "0x13A0890", Length = "0x3C")]
		[NullableContext(1)]
		[Token(Token = "0x6000098")]
		public RuStorePaymentCommonException(string name, string description, RuStoreError cause) { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	[Token(Token = "0x2000038")]
	internal class RuStorePaymentNetworkException : RuStorePaymentException
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x28")]
		[Nullable(2)]
		[Token(Token = "0x4000089")]
		private readonly string <code>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400008A")]
		private readonly string <id>k__BackingField; //Field offset: 0x30

		[Nullable(2)]
		[Token(Token = "0x17000048")]
		public string code
		{
			[Address(RVA = "0x13A08CC", Offset = "0x13A08CC", Length = "0x8")]
			[CompilerGenerated]
			[NullableContext(2)]
			[Token(Token = "0x6000099")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000049")]
		public string id
		{
			[Address(RVA = "0x13A08D4", Offset = "0x13A08D4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600009A")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x13A08DC", Offset = "0x13A08DC", Length = "0x50")]
		[Token(Token = "0x600009B")]
		public RuStorePaymentNetworkException(string code, string id, string name, string description, RuStoreError cause) { }

		[Address(RVA = "0x13A08CC", Offset = "0x13A08CC", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000099")]
		public string get_code() { }

		[Address(RVA = "0x13A08D4", Offset = "0x13A08D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600009A")]
		public string get_id() { }

	}

	[Token(Token = "0x2000036")]
	internal sealed class RuStorePaySignatureException : RuStorePaymentException
	{

		[Address(RVA = "0x13A0854", Offset = "0x13A0854", Length = "0x3C")]
		[NullableContext(1)]
		[Token(Token = "0x6000097")]
		public RuStorePaySignatureException(string name, string description, RuStoreError cause) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x400007D")]
	private readonly RuStoreError <cause>k__BackingField; //Field offset: 0x20

	[Nullable(2)]
	[Token(Token = "0x1700003C")]
	public override RuStoreError cause
	{
		[Address(RVA = "0x13A056C", Offset = "0x13A056C", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000082")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A0574", Offset = "0x13A0574", Length = "0x3C")]
	[NullableContext(1)]
	[Token(Token = "0x6000083")]
	public RuStorePaymentException(string name, string description, RuStoreError cause) { }

	[Address(RVA = "0x13A056C", Offset = "0x13A056C", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000082")]
	public override RuStoreError get_cause() { }

}

