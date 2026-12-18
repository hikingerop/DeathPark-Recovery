namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000097")]
internal class AppleTransactionSubscriptionInfo : IAppleTransactionSubscriptionInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000F5")]
	private readonly OfferType <OfferType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000F6")]
	private readonly string <OfferId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000F7")]
	private readonly Nullable<Boolean> <IsFree>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000F8")]
	private readonly Nullable<DateTime> <ExpirationDate>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000F9")]
	private readonly Nullable<DateTime> <RevocationDate>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000FA")]
	private readonly Nullable<DateTime> <PurchaseDate>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000FB")]
	private readonly AppleStoreProductType <ProductType>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000FC")]
	private readonly string <RenewalProductId>k__BackingField; //Field offset: 0x60

	[Token(Token = "0x1700003A")]
	public override Nullable<DateTime> ExpirationDate
	{
		[Address(RVA = "0x188F8B4", Offset = "0x188F8B4", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60001C9")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000039")]
	public override Nullable<Boolean> IsFree
	{
		[Address(RVA = "0x188F8AC", Offset = "0x188F8AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001C8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000038")]
	public override OfferType OfferType
	{
		[Address(RVA = "0x188F8A4", Offset = "0x188F8A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001C7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003D")]
	public override AppleStoreProductType ProductType
	{
		[Address(RVA = "0x188F8D8", Offset = "0x188F8D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001CC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003C")]
	public override Nullable<DateTime> PurchaseDate
	{
		[Address(RVA = "0x188F8CC", Offset = "0x188F8CC", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60001CB")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700003E")]
	public override string RenewalProductId
	{
		[Address(RVA = "0x188F8E0", Offset = "0x188F8E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001CD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003B")]
	public override Nullable<DateTime> RevocationDate
	{
		[Address(RVA = "0x188F8C0", Offset = "0x188F8C0", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60001CA")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x188F8E8", Offset = "0x188F8E8", Length = "0x94")]
	[NullableContext(1)]
	[Token(Token = "0x60001CE")]
	internal AppleTransactionSubscriptionInfo(OfferType offerType, string offerId, Nullable<Boolean> isFree, Nullable<DateTime> expirationDate, Nullable<DateTime> revocationDate, Nullable<DateTime> purchaseDate, AppleStoreProductType productType, string renewalProductId) { }

	[Address(RVA = "0x188F8B4", Offset = "0x188F8B4", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x60001C9")]
	public override Nullable<DateTime> get_ExpirationDate() { }

	[Address(RVA = "0x188F8AC", Offset = "0x188F8AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001C8")]
	public override Nullable<Boolean> get_IsFree() { }

	[Address(RVA = "0x188F8A4", Offset = "0x188F8A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001C7")]
	public override OfferType get_OfferType() { }

	[Address(RVA = "0x188F8D8", Offset = "0x188F8D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001CC")]
	public override AppleStoreProductType get_ProductType() { }

	[Address(RVA = "0x188F8CC", Offset = "0x188F8CC", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x60001CB")]
	public override Nullable<DateTime> get_PurchaseDate() { }

	[Address(RVA = "0x188F8E0", Offset = "0x188F8E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001CD")]
	public override string get_RenewalProductId() { }

	[Address(RVA = "0x188F8C0", Offset = "0x188F8C0", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x60001CA")]
	public override Nullable<DateTime> get_RevocationDate() { }

}

