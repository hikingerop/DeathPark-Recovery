namespace UnityEngine.Purchasing;

[Token(Token = "0x20000D0")]
public class ProductMetadata
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001B7")]
	private string <localizedPriceString>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001B8")]
	private string <localizedTitle>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B9")]
	private string <localizedDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001BA")]
	private string <isoCurrencyCode>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001BB")]
	private decimal <localizedPrice>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x17000060")]
	public internal string isoCurrencyCode
	{
		[Address(RVA = "0x1896258", Offset = "0x1896258", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002B4")]
		 get { } //Length: 8
		[Address(RVA = "0x1896260", Offset = "0x1896260", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002B5")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700005F")]
	public internal string localizedDescription
	{
		[Address(RVA = "0x1896248", Offset = "0x1896248", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002B2")]
		 get { } //Length: 8
		[Address(RVA = "0x1896250", Offset = "0x1896250", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002B3")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000061")]
	public internal decimal localizedPrice
	{
		[Address(RVA = "0x1896268", Offset = "0x1896268", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60002B6")]
		 get { } //Length: 12
		[Address(RVA = "0x1896274", Offset = "0x1896274", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002B7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700005D")]
	public internal string localizedPriceString
	{
		[Address(RVA = "0x1896228", Offset = "0x1896228", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002AE")]
		 get { } //Length: 8
		[Address(RVA = "0x1896230", Offset = "0x1896230", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002AF")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700005E")]
	public internal string localizedTitle
	{
		[Address(RVA = "0x1896238", Offset = "0x1896238", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002B0")]
		 get { } //Length: 8
		[Address(RVA = "0x1896240", Offset = "0x1896240", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002B1")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x187CA38", Offset = "0x187CA38", Length = "0x54")]
	[Token(Token = "0x60002AB")]
	public ProductMetadata(string priceString, string title, string description, string currencyCode, decimal localizedPrice) { }

	[Address(RVA = "0x18961E4", Offset = "0x18961E4", Length = "0x44")]
	[Token(Token = "0x60002AC")]
	public ProductMetadata(ProductMetadata productMetadata) { }

	[Address(RVA = "0x1895930", Offset = "0x1895930", Length = "0x8")]
	[Token(Token = "0x60002AD")]
	public ProductMetadata() { }

	[Address(RVA = "0x1896258", Offset = "0x1896258", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002B4")]
	public string get_isoCurrencyCode() { }

	[Address(RVA = "0x1896248", Offset = "0x1896248", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002B2")]
	public string get_localizedDescription() { }

	[Address(RVA = "0x1896268", Offset = "0x1896268", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x60002B6")]
	public decimal get_localizedPrice() { }

	[Address(RVA = "0x1896228", Offset = "0x1896228", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002AE")]
	public string get_localizedPriceString() { }

	[Address(RVA = "0x1896238", Offset = "0x1896238", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002B0")]
	public string get_localizedTitle() { }

	[Address(RVA = "0x1896260", Offset = "0x1896260", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002B5")]
	internal void set_isoCurrencyCode(string value) { }

	[Address(RVA = "0x1896250", Offset = "0x1896250", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002B3")]
	internal void set_localizedDescription(string value) { }

	[Address(RVA = "0x1896274", Offset = "0x1896274", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002B7")]
	internal void set_localizedPrice(decimal value) { }

	[Address(RVA = "0x1896230", Offset = "0x1896230", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002AF")]
	internal void set_localizedPriceString(string value) { }

	[Address(RVA = "0x1896240", Offset = "0x1896240", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002B1")]
	internal void set_localizedTitle(string value) { }

	[Address(RVA = "0x189627C", Offset = "0x189627C", Length = "0x200")]
	[Token(Token = "0x60002B8")]
	public virtual string ToString() { }

}

