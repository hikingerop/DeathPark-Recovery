namespace UnityEngine.Purchasing;

[Token(Token = "0x20000CE")]
public class Product
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001AB")]
	private ProductDefinition <definition>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001AC")]
	private ProductMetadata <metadata>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001AD")]
	private bool <availableToPurchase>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001AE")]
	private string <transactionID>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001AF")]
	private string <appleOriginalTransactionID>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001B0")]
	private bool <appleProductIsRestored>k__BackingField; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001B1")]
	private string m_Receipt; //Field offset: 0x40

	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	[Token(Token = "0x17000054")]
	internal string appleOriginalTransactionID
	{
		[Address(RVA = "0x1895978", Offset = "0x1895978", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600028F")]
		internal set { } //Length: 8
	}

	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	[Token(Token = "0x17000055")]
	internal bool appleProductIsRestored
	{
		[Address(RVA = "0x1895980", Offset = "0x1895980", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000290")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000052")]
	public internal bool availableToPurchase
	{
		[Address(RVA = "0x1895958", Offset = "0x1895958", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600028B")]
		 get { } //Length: 8
		[Address(RVA = "0x1895960", Offset = "0x1895960", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600028C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000050")]
	public private ProductDefinition definition
	{
		[Address(RVA = "0x1895938", Offset = "0x1895938", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000287")]
		 get { } //Length: 8
		[Address(RVA = "0x1895940", Offset = "0x1895940", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000288")]
		private set { } //Length: 8
	}

	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	[Token(Token = "0x17000056")]
	public bool hasReceipt
	{
		[Address(RVA = "0x1895988", Offset = "0x1895988", Length = "0x40")]
		[Token(Token = "0x6000291")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000051")]
	public internal ProductMetadata metadata
	{
		[Address(RVA = "0x1895948", Offset = "0x1895948", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000289")]
		 get { } //Length: 8
		[Address(RVA = "0x1895950", Offset = "0x1895950", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600028A")]
		internal set { } //Length: 8
	}

	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	[Token(Token = "0x17000057")]
	public internal string receipt
	{
		[Address(RVA = "0x1887B30", Offset = "0x1887B30", Length = "0x4")]
		[Token(Token = "0x6000292")]
		 get { } //Length: 4
		[Address(RVA = "0x1895B74", Offset = "0x1895B74", Length = "0x4")]
		[Token(Token = "0x6000293")]
		internal set { } //Length: 4
	}

	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	[Token(Token = "0x17000053")]
	public internal string transactionID
	{
		[Address(RVA = "0x1895968", Offset = "0x1895968", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600028D")]
		 get { } //Length: 8
		[Address(RVA = "0x1895970", Offset = "0x1895970", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600028E")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1881118", Offset = "0x1881118", Length = "0x2C")]
	[Token(Token = "0x6000285")]
	internal Product(ProductDefinition definition, ProductMetadata metadata) { }

	[Address(RVA = "0x1895CA8", Offset = "0x1895CA8", Length = "0x4")]
	[Token(Token = "0x6000295")]
	private static string CreateUnifiedReceipt(string rawReceipt, string transactionId, string storeName) { }

	[Address(RVA = "0x188944C", Offset = "0x188944C", Length = "0xC4")]
	[Token(Token = "0x6000286")]
	internal static Product CreateUnknownProduct(string productId) { }

	[Address(RVA = "0x1895CAC", Offset = "0x1895CAC", Length = "0x9C")]
	[Token(Token = "0x6000297")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1895958", Offset = "0x1895958", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600028B")]
	public bool get_availableToPurchase() { }

	[Address(RVA = "0x1895938", Offset = "0x1895938", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000287")]
	public ProductDefinition get_definition() { }

	[Address(RVA = "0x1895988", Offset = "0x1895988", Length = "0x40")]
	[Token(Token = "0x6000291")]
	public bool get_hasReceipt() { }

	[Address(RVA = "0x1895948", Offset = "0x1895948", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000289")]
	public ProductMetadata get_metadata() { }

	[Address(RVA = "0x1887B30", Offset = "0x1887B30", Length = "0x4")]
	[Token(Token = "0x6000292")]
	public string get_receipt() { }

	[Address(RVA = "0x1895968", Offset = "0x1895968", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600028D")]
	public string get_transactionID() { }

	[Address(RVA = "0x1895D48", Offset = "0x1895D48", Length = "0x1C")]
	[Token(Token = "0x6000298")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x18959C8", Offset = "0x18959C8", Length = "0x1AC")]
	[Token(Token = "0x6000294")]
	private string GetReceipt() { }

	[Address(RVA = "0x1895978", Offset = "0x1895978", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600028F")]
	internal void set_appleOriginalTransactionID(string value) { }

	[Address(RVA = "0x1895980", Offset = "0x1895980", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000290")]
	internal void set_appleProductIsRestored(bool value) { }

	[Address(RVA = "0x1895960", Offset = "0x1895960", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600028C")]
	internal void set_availableToPurchase(bool value) { }

	[Address(RVA = "0x1895940", Offset = "0x1895940", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000288")]
	private void set_definition(ProductDefinition value) { }

	[Address(RVA = "0x1895950", Offset = "0x1895950", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600028A")]
	internal void set_metadata(ProductMetadata value) { }

	[Address(RVA = "0x1895B74", Offset = "0x1895B74", Length = "0x4")]
	[Token(Token = "0x6000293")]
	internal void set_receipt(string value) { }

	[Address(RVA = "0x1895970", Offset = "0x1895970", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600028E")]
	internal void set_transactionID(string value) { }

	[Address(RVA = "0x1895B78", Offset = "0x1895B78", Length = "0x70")]
	[Token(Token = "0x6000296")]
	private void SetReceipt(string curReceipt) { }

	[Address(RVA = "0x1895D64", Offset = "0x1895D64", Length = "0x6C")]
	[Token(Token = "0x6000299")]
	public virtual string ToString() { }

}

