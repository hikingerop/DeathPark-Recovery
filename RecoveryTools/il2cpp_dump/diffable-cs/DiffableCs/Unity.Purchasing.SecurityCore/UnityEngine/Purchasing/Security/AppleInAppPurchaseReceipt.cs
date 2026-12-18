namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000003")]
public class AppleInAppPurchaseReceipt
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000008")]
	private int <quantity>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000009")]
	private string <productID>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000A")]
	private string <transactionID>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000B")]
	private string <originalTransactionIdentifier>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400000C")]
	private DateTime <purchaseDate>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400000D")]
	private DateTime <originalPurchaseDate>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400000E")]
	private DateTime <subscriptionExpirationDate>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400000F")]
	private DateTime <cancellationDate>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000010")]
	private int <isFreeTrial>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000011")]
	private int <productType>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000012")]
	private int <isIntroductoryPricePeriod>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x1700000E")]
	public internal DateTime cancellationDate
	{
		[Address(RVA = "0x18A43C4", Offset = "0x18A43C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000014")]
		 get { } //Length: 8
		[Address(RVA = "0x18A43CC", Offset = "0x18A43CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000015")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public internal int isFreeTrial
	{
		[Address(RVA = "0x18A43D4", Offset = "0x18A43D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000016")]
		 get { } //Length: 8
		[Address(RVA = "0x18A43DC", Offset = "0x18A43DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000017")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public internal int isIntroductoryPricePeriod
	{
		[Address(RVA = "0x18A43F4", Offset = "0x18A43F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001A")]
		 get { } //Length: 8
		[Address(RVA = "0x18A43FC", Offset = "0x18A43FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	internal DateTime originalPurchaseDate
	{
		[Address(RVA = "0x18A43AC", Offset = "0x18A43AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000011")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000A")]
	public internal string originalTransactionIdentifier
	{
		[Address(RVA = "0x18A438C", Offset = "0x18A438C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000D")]
		 get { } //Length: 8
		[Address(RVA = "0x18A4394", Offset = "0x18A4394", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000E")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	public internal override string productID
	{
		[Address(RVA = "0x18A436C", Offset = "0x18A436C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000009")]
		 get { } //Length: 8
		[Address(RVA = "0x18A4374", Offset = "0x18A4374", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public internal int productType
	{
		[Address(RVA = "0x18A43E4", Offset = "0x18A43E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000018")]
		 get { } //Length: 8
		[Address(RVA = "0x18A43EC", Offset = "0x18A43EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000019")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	public internal override DateTime purchaseDate
	{
		[Address(RVA = "0x18A439C", Offset = "0x18A439C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000F")]
		 get { } //Length: 8
		[Address(RVA = "0x18A43A4", Offset = "0x18A43A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000010")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	internal int quantity
	{
		[Address(RVA = "0x18A4364", Offset = "0x18A4364", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000008")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public internal DateTime subscriptionExpirationDate
	{
		[Address(RVA = "0x18A43B4", Offset = "0x18A43B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000012")]
		 get { } //Length: 8
		[Address(RVA = "0x18A43BC", Offset = "0x18A43BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000013")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public internal override string transactionID
	{
		[Address(RVA = "0x18A437C", Offset = "0x18A437C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000B")]
		 get { } //Length: 8
		[Address(RVA = "0x18A4384", Offset = "0x18A4384", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000C")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x18A4404", Offset = "0x18A4404", Length = "0x8")]
	[Token(Token = "0x600001C")]
	public AppleInAppPurchaseReceipt() { }

	[Address(RVA = "0x18A43C4", Offset = "0x18A43C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000014")]
	public DateTime get_cancellationDate() { }

	[Address(RVA = "0x18A43D4", Offset = "0x18A43D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000016")]
	public int get_isFreeTrial() { }

	[Address(RVA = "0x18A43F4", Offset = "0x18A43F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001A")]
	public int get_isIntroductoryPricePeriod() { }

	[Address(RVA = "0x18A438C", Offset = "0x18A438C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000D")]
	public string get_originalTransactionIdentifier() { }

	[Address(RVA = "0x18A436C", Offset = "0x18A436C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000009")]
	public override string get_productID() { }

	[Address(RVA = "0x18A43E4", Offset = "0x18A43E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000018")]
	public int get_productType() { }

	[Address(RVA = "0x18A439C", Offset = "0x18A439C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000F")]
	public override DateTime get_purchaseDate() { }

	[Address(RVA = "0x18A43B4", Offset = "0x18A43B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000012")]
	public DateTime get_subscriptionExpirationDate() { }

	[Address(RVA = "0x18A437C", Offset = "0x18A437C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000B")]
	public override string get_transactionID() { }

	[Address(RVA = "0x18A43CC", Offset = "0x18A43CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000015")]
	internal void set_cancellationDate(DateTime value) { }

	[Address(RVA = "0x18A43DC", Offset = "0x18A43DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000017")]
	internal void set_isFreeTrial(int value) { }

	[Address(RVA = "0x18A43FC", Offset = "0x18A43FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001B")]
	internal void set_isIntroductoryPricePeriod(int value) { }

	[Address(RVA = "0x18A43AC", Offset = "0x18A43AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000011")]
	internal void set_originalPurchaseDate(DateTime value) { }

	[Address(RVA = "0x18A4394", Offset = "0x18A4394", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000E")]
	internal void set_originalTransactionIdentifier(string value) { }

	[Address(RVA = "0x18A4374", Offset = "0x18A4374", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000A")]
	internal void set_productID(string value) { }

	[Address(RVA = "0x18A43EC", Offset = "0x18A43EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000019")]
	internal void set_productType(int value) { }

	[Address(RVA = "0x18A43A4", Offset = "0x18A43A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000010")]
	internal void set_purchaseDate(DateTime value) { }

	[Address(RVA = "0x18A4364", Offset = "0x18A4364", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000008")]
	internal void set_quantity(int value) { }

	[Address(RVA = "0x18A43BC", Offset = "0x18A43BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000013")]
	internal void set_subscriptionExpirationDate(DateTime value) { }

	[Address(RVA = "0x18A4384", Offset = "0x18A4384", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000C")]
	internal void set_transactionID(string value) { }

}

