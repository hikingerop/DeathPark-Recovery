namespace RuStore.PayClient;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000025")]
public class ProductPurchaseParams : BaseFields
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000059")]
	private readonly AppUserEmail <appUserEmail>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400005A")]
	private readonly AppUserId <appUserId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400005B")]
	private readonly DeveloperPayload <developerPayload>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400005C")]
	private readonly OrderId <orderId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Nullable(1)]
	[Token(Token = "0x400005D")]
	private readonly ProductId <productId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400005E")]
	private readonly Quantity <quantity>k__BackingField; //Field offset: 0x38

	[Token(Token = "0x1700002E")]
	public AppUserEmail appUserEmail
	{
		[Address(RVA = "0x13A0374", Offset = "0x13A0374", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600006F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002F")]
	public AppUserId appUserId
	{
		[Address(RVA = "0x13A037C", Offset = "0x13A037C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000070")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000030")]
	public DeveloperPayload developerPayload
	{
		[Address(RVA = "0x13A0384", Offset = "0x13A0384", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000071")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000031")]
	public OrderId orderId
	{
		[Address(RVA = "0x13A038C", Offset = "0x13A038C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000072")]
		 get { } //Length: 8
	}

	[Nullable(1)]
	[Token(Token = "0x17000032")]
	public ProductId productId
	{
		[Address(RVA = "0x13A0394", Offset = "0x13A0394", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(1)]
		[Token(Token = "0x6000073")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000033")]
	public Quantity quantity
	{
		[Address(RVA = "0x13A039C", Offset = "0x13A039C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000074")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A03A4", Offset = "0x13A03A4", Length = "0x54")]
	[Token(Token = "0x6000075")]
	public ProductPurchaseParams(ProductId productId, AppUserEmail appUserEmail = null, AppUserId appUserId = null, DeveloperPayload developerPayload = null, OrderId orderId = null, Quantity quantity = null) { }

	[Address(RVA = "0x13A0374", Offset = "0x13A0374", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600006F")]
	public AppUserEmail get_appUserEmail() { }

	[Address(RVA = "0x13A037C", Offset = "0x13A037C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000070")]
	public AppUserId get_appUserId() { }

	[Address(RVA = "0x13A0384", Offset = "0x13A0384", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000071")]
	public DeveloperPayload get_developerPayload() { }

	[Address(RVA = "0x13A038C", Offset = "0x13A038C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000072")]
	public OrderId get_orderId() { }

	[Address(RVA = "0x13A0394", Offset = "0x13A0394", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(1)]
	[Token(Token = "0x6000073")]
	public ProductId get_productId() { }

	[Address(RVA = "0x13A039C", Offset = "0x13A039C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000074")]
	public Quantity get_quantity() { }

}

