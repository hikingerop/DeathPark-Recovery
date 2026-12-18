namespace RuStore.PayClient;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000022")]
public class Product : BaseFields
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000040")]
	private readonly AmountLabel <amountLabel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000041")]
	private readonly Currency <currency>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x4000042")]
	private readonly Description <description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000043")]
	private readonly Url <imageUrl>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Nullable(2)]
	[Token(Token = "0x4000044")]
	private readonly Price <price>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000045")]
	private readonly ProductId <productId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Nullable(2)]
	[Token(Token = "0x4000046")]
	private readonly Url <promoImageUrl>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Nullable(2)]
	[Token(Token = "0x4000047")]
	private readonly SubscriptionInfo <subscriptionInfo>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000048")]
	private readonly Title <title>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000049")]
	private readonly ProductType <type>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x17000014")]
	public AmountLabel amountLabel
	{
		[Address(RVA = "0x13A00A8", Offset = "0x13A00A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000052")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public Currency currency
	{
		[Address(RVA = "0x13A00B0", Offset = "0x13A00B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000053")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000016")]
	public Description description
	{
		[Address(RVA = "0x13A00B8", Offset = "0x13A00B8", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000054")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000017")]
	public Url imageUrl
	{
		[Address(RVA = "0x13A00C0", Offset = "0x13A00C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000055")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000018")]
	public Price price
	{
		[Address(RVA = "0x13A00C8", Offset = "0x13A00C8", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000056")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public ProductId productId
	{
		[Address(RVA = "0x13A00D0", Offset = "0x13A00D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000057")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x1700001A")]
	public Url promoImageUrl
	{
		[Address(RVA = "0x13A00D8", Offset = "0x13A00D8", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000058")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x1700001B")]
	public SubscriptionInfo subscriptionInfo
	{
		[Address(RVA = "0x13A00E0", Offset = "0x13A00E0", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000059")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001C")]
	public Title title
	{
		[Address(RVA = "0x13A00E8", Offset = "0x13A00E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public ProductType type
	{
		[Address(RVA = "0x13A00F0", Offset = "0x13A00F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13A00F8", Offset = "0x13A00F8", Length = "0x7C")]
	[Token(Token = "0x600005C")]
	public Product(AmountLabel amountLabel, Currency currency, Description description, Url imageUrl, Price price, ProductId productId, Url promoImageUrl, SubscriptionInfo subscriptionInfo, Title title, ProductType type) { }

	[Address(RVA = "0x13A00A8", Offset = "0x13A00A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000052")]
	public AmountLabel get_amountLabel() { }

	[Address(RVA = "0x13A00B0", Offset = "0x13A00B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000053")]
	public Currency get_currency() { }

	[Address(RVA = "0x13A00B8", Offset = "0x13A00B8", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000054")]
	public Description get_description() { }

	[Address(RVA = "0x13A00C0", Offset = "0x13A00C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000055")]
	public Url get_imageUrl() { }

	[Address(RVA = "0x13A00C8", Offset = "0x13A00C8", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000056")]
	public Price get_price() { }

	[Address(RVA = "0x13A00D0", Offset = "0x13A00D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000057")]
	public ProductId get_productId() { }

	[Address(RVA = "0x13A00D8", Offset = "0x13A00D8", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000058")]
	public Url get_promoImageUrl() { }

	[Address(RVA = "0x13A00E0", Offset = "0x13A00E0", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000059")]
	public SubscriptionInfo get_subscriptionInfo() { }

	[Address(RVA = "0x13A00E8", Offset = "0x13A00E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005A")]
	public Title get_title() { }

	[Address(RVA = "0x13A00F0", Offset = "0x13A00F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005B")]
	public ProductType get_type() { }

}

