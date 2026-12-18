namespace UnityEngine.Purchasing;

[Token(Token = "0x20000D9")]
public class GoogleProductMetadata : ProductMetadata
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001D8")]
	private string <originalJson>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001D9")]
	private string <subscriptionPeriod>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001DA")]
	private string <freeTrialPeriod>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40001DB")]
	private string <introductoryPrice>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40001DC")]
	private string <introductoryPricePeriod>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40001DD")]
	private int <introductoryPriceCycles>k__BackingField; //Field offset: 0x68

	[Token(Token = "0x17000067")]
	internal string freeTrialPeriod
	{
		[Address(RVA = "0x1896808", Offset = "0x1896808", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002CB")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000068")]
	internal string introductoryPrice
	{
		[Address(RVA = "0x1896810", Offset = "0x1896810", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002CC")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700006A")]
	internal int introductoryPriceCycles
	{
		[Address(RVA = "0x1896820", Offset = "0x1896820", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002CE")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000069")]
	internal string introductoryPricePeriod
	{
		[Address(RVA = "0x1896818", Offset = "0x1896818", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002CD")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000065")]
	public internal string originalJson
	{
		[Address(RVA = "0x18967F0", Offset = "0x18967F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002C8")]
		 get { } //Length: 8
		[Address(RVA = "0x18967F8", Offset = "0x18967F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002C9")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000066")]
	internal string subscriptionPeriod
	{
		[Address(RVA = "0x1896800", Offset = "0x1896800", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002CA")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1896828", Offset = "0x1896828", Length = "0x54")]
	[Token(Token = "0x60002CF")]
	internal GoogleProductMetadata(string priceString, string title, string description, string currencyCode, decimal localizedPrice) { }

	[Address(RVA = "0x18967F0", Offset = "0x18967F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002C8")]
	public string get_originalJson() { }

	[Address(RVA = "0x1896808", Offset = "0x1896808", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002CB")]
	internal void set_freeTrialPeriod(string value) { }

	[Address(RVA = "0x1896810", Offset = "0x1896810", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002CC")]
	internal void set_introductoryPrice(string value) { }

	[Address(RVA = "0x1896820", Offset = "0x1896820", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002CE")]
	internal void set_introductoryPriceCycles(int value) { }

	[Address(RVA = "0x1896818", Offset = "0x1896818", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002CD")]
	internal void set_introductoryPricePeriod(string value) { }

	[Address(RVA = "0x18967F8", Offset = "0x18967F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002C9")]
	internal void set_originalJson(string value) { }

	[Address(RVA = "0x1896800", Offset = "0x1896800", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002CA")]
	internal void set_subscriptionPeriod(string value) { }

}

