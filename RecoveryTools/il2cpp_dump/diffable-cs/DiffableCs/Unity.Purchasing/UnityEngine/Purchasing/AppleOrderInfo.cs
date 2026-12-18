namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000048")]
internal class AppleOrderInfo : OrderInfo, IAppleOrderInfo
{
	[FieldOffset(Offset = "0x28")]
	[Nullable(1)]
	[Token(Token = "0x400003A")]
	private IAppleAppReceiptViewer m_ReceiptViewer; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400003B")]
	private string <OriginalTransactionID>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400003C")]
	private OwnershipType <OwnershipType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Nullable(1)]
	[Token(Token = "0x400003D")]
	private string <StoreName>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400003E")]
	private Nullable<Guid> <AppAccountToken>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400003F")]
	private string <jwsRepresentation>k__BackingField; //Field offset: 0x60

	[Token(Token = "0x17000010")]
	public override Nullable<Guid> AppAccountToken
	{
		[Address(RVA = "0x1883C60", Offset = "0x1883C60", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x60000C6")]
		 set { } //Length: 20
	}

	[Token(Token = "0x1700000C")]
	public override string AppReceipt
	{
		[Address(RVA = "0x1883BA0", Offset = "0x1883BA0", Length = "0xA0")]
		[Token(Token = "0x60000C1")]
		 get { } //Length: 160
	}

	[Token(Token = "0x17000011")]
	public override string jwsRepresentation
	{
		[Address(RVA = "0x1883C74", Offset = "0x1883C74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public override string OriginalTransactionID
	{
		[Address(RVA = "0x1883C40", Offset = "0x1883C40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public override OwnershipType OwnershipType
	{
		[Address(RVA = "0x1883C48", Offset = "0x1883C48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C3")]
		 set { } //Length: 8
	}

	[Nullable(1)]
	[Token(Token = "0x1700000F")]
	public override string StoreName
	{
		[Address(RVA = "0x1883C50", Offset = "0x1883C50", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(1)]
		[Token(Token = "0x60000C4")]
		 get { } //Length: 8
		[Address(RVA = "0x1883C58", Offset = "0x1883C58", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(1)]
		[Token(Token = "0x60000C5")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1883C7C", Offset = "0x1883C7C", Length = "0x98")]
	[NullableContext(1)]
	[Token(Token = "0x60000C8")]
	public AppleOrderInfo(string transactionID, string storeName, IAppleAppReceiptViewer appReceiptViewer, string originalTransactionID, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws) { }

	[Address(RVA = "0x1883BA0", Offset = "0x1883BA0", Length = "0xA0")]
	[Token(Token = "0x60000C1")]
	public override string get_AppReceipt() { }

	[Address(RVA = "0x1883C50", Offset = "0x1883C50", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(1)]
	[Token(Token = "0x60000C4")]
	public override string get_StoreName() { }

	[Address(RVA = "0x1883C60", Offset = "0x1883C60", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x60000C6")]
	public override void set_AppAccountToken(Nullable<Guid> value) { }

	[Address(RVA = "0x1883C74", Offset = "0x1883C74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000C7")]
	public override void set_jwsRepresentation(string value) { }

	[Address(RVA = "0x1883C40", Offset = "0x1883C40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000C2")]
	public override void set_OriginalTransactionID(string value) { }

	[Address(RVA = "0x1883C48", Offset = "0x1883C48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000C3")]
	public override void set_OwnershipType(OwnershipType value) { }

	[Address(RVA = "0x1883C58", Offset = "0x1883C58", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(1)]
	[Token(Token = "0x60000C5")]
	public override void set_StoreName(string value) { }

}

