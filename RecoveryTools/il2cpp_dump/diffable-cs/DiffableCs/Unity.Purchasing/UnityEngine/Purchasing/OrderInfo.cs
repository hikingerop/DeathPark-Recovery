namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200005A")]
internal class OrderInfo : IOrderInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000066")]
	private List<IPurchasedProductInfo> <PurchasedProductInfo>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000067")]
	private readonly string <TransactionID>k__BackingField; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000068")]
	private string m_Receipt; //Field offset: 0x20

	[Nullable(2)]
	[Token(Token = "0x17000026")]
	public override IAppleOrderInfo Apple
	{
		[Address(RVA = "0x1884C88", Offset = "0x1884C88", Length = "0x48")]
		[NullableContext(2)]
		[Token(Token = "0x60000F4")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000027")]
	public override List<IPurchasedProductInfo> PurchasedProductInfo
	{
		[Address(RVA = "0x1884CD0", Offset = "0x1884CD0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F5")]
		 get { } //Length: 8
		[Address(RVA = "0x1884CD8", Offset = "0x1884CD8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000029")]
	public private override string Receipt
	{
		[Address(RVA = "0x1884CE8", Offset = "0x1884CE8", Length = "0x4")]
		[Token(Token = "0x60000F8")]
		 get { } //Length: 4
		[Address(RVA = "0x1884E5C", Offset = "0x1884E5C", Length = "0x28")]
		[Token(Token = "0x60000F9")]
		private set { } //Length: 40
	}

	[Token(Token = "0x17000028")]
	public override string TransactionID
	{
		[Address(RVA = "0x1884CE0", Offset = "0x1884CE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F7")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1883D14", Offset = "0x1883D14", Length = "0xEC")]
	[Token(Token = "0x60000FC")]
	public OrderInfo(string receipt, string transactionID, string storeName) { }

	[Address(RVA = "0x1884EAC", Offset = "0x1884EAC", Length = "0x4")]
	[Token(Token = "0x60000FD")]
	private static string CreateUnifiedReceipt(string rawReceipt, string transactionId, string storeName) { }

	[Address(RVA = "0x1884C88", Offset = "0x1884C88", Length = "0x48")]
	[NullableContext(2)]
	[Token(Token = "0x60000F4")]
	public override IAppleOrderInfo get_Apple() { }

	[Address(RVA = "0x1884CD0", Offset = "0x1884CD0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F5")]
	public override List<IPurchasedProductInfo> get_PurchasedProductInfo() { }

	[Address(RVA = "0x1884CE8", Offset = "0x1884CE8", Length = "0x4")]
	[Token(Token = "0x60000F8")]
	public override string get_Receipt() { }

	[Address(RVA = "0x1884CE0", Offset = "0x1884CE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F7")]
	public override string get_TransactionID() { }

	[Address(RVA = "0x1884CEC", Offset = "0x1884CEC", Length = "0x170")]
	[Token(Token = "0x60000FA")]
	private string GetReceipt() { }

	[Address(RVA = "0x1884CD8", Offset = "0x1884CD8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F6")]
	public override void set_PurchasedProductInfo(List<IPurchasedProductInfo> value) { }

	[Address(RVA = "0x1884E5C", Offset = "0x1884E5C", Length = "0x28")]
	[Token(Token = "0x60000F9")]
	private void set_Receipt(string value) { }

	[Address(RVA = "0x1884E84", Offset = "0x1884E84", Length = "0x28")]
	[Token(Token = "0x60000FB")]
	private void SetReceipt(string receipt) { }

}

