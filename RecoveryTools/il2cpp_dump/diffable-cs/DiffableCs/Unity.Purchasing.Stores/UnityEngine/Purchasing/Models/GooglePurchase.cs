namespace UnityEngine.Purchasing.Models;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000084")]
internal class GooglePurchase : IGooglePurchase
{
	[CompilerGenerated]
	[Token(Token = "0x2000085")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x400018D")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x400018E")]
		public static Func<AndroidJavaObject, ProductDescription> <>9__35_0; //Field offset: 0x8
		[Nullable(0)]
		[Token(Token = "0x400018F")]
		public static Func<ProductDescription, String> <>9__35_1; //Field offset: 0x10

		[Address(RVA = "0x18CE210", Offset = "0x18CE210", Length = "0x5C")]
		[Token(Token = "0x6000247")]
		private static <>c() { }

		[Address(RVA = "0x18CE26C", Offset = "0x18CE26C", Length = "0x8")]
		[Token(Token = "0x6000248")]
		public <>c() { }

		[Address(RVA = "0x18CE274", Offset = "0x18CE274", Length = "0xC")]
		[NullableContext(0)]
		[Token(Token = "0x6000249")]
		internal ProductDescription <.ctor>b__35_0(AndroidJavaObject productDetails) { }

		[Address(RVA = "0x18CE280", Offset = "0x18CE280", Length = "0x28")]
		[NullableContext(0)]
		[Token(Token = "0x600024A")]
		internal string <.ctor>b__35_1(ProductDescription productDescription) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000182")]
	private readonly bool <isAcknowledged>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000183")]
	private readonly int <purchaseState>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000184")]
	private readonly List<String> <skus>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000185")]
	private readonly string <orderId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000186")]
	private readonly string <receipt>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000187")]
	private readonly string <signature>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000188")]
	private readonly string <originalJson>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000189")]
	private readonly string <purchaseToken>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Nullable(2)]
	[Token(Token = "0x400018A")]
	private readonly string <obfuscatedAccountId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Nullable(2)]
	[Token(Token = "0x400018B")]
	private readonly string <obfuscatedProfileId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400018C")]
	private readonly IEnumerable<ProductDescription> <productDescriptions>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x17000008")]
	public bool isAcknowledged
	{
		[Address(RVA = "0x18CDCD8", Offset = "0x18CDCD8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000238")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x1700000F")]
	public override string obfuscatedAccountId
	{
		[Address(RVA = "0x18CDD10", Offset = "0x18CDD10", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x600023F")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000010")]
	public override string obfuscatedProfileId
	{
		[Address(RVA = "0x18CDD18", Offset = "0x18CDD18", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000240")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public override string originalJson
	{
		[Address(RVA = "0x18CDD00", Offset = "0x18CDD00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public override IEnumerable<ProductDescription> productDescriptions
	{
		[Address(RVA = "0x18CDD20", Offset = "0x18CDD20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000241")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public override int purchaseState
	{
		[Address(RVA = "0x18CDCE0", Offset = "0x18CDCE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000239")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public override string purchaseToken
	{
		[Address(RVA = "0x18CDD08", Offset = "0x18CDD08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	public override string receipt
	{
		[Address(RVA = "0x18CDCF0", Offset = "0x18CDCF0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public override string signature
	{
		[Address(RVA = "0x18CDCF8", Offset = "0x18CDCF8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023C")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000012")]
	public override string sku
	{
		[Address(RVA = "0x18CDD28", Offset = "0x18CDD28", Length = "0x5C")]
		[NullableContext(2)]
		[Token(Token = "0x6000242")]
		 get { } //Length: 92
	}

	[Token(Token = "0x1700000A")]
	public override List<String> skus
	{
		[Address(RVA = "0x18CDCE8", Offset = "0x18CDCE8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x18CA600", Offset = "0x18CA600", Length = "0x9F4")]
	[Token(Token = "0x6000243")]
	internal GooglePurchase(AndroidJavaObject purchase, IEnumerable<AndroidJavaObject> productDetailsEnum) { }

	[Address(RVA = "0x18CDCD8", Offset = "0x18CDCD8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000238")]
	public bool get_isAcknowledged() { }

	[Address(RVA = "0x18CDD10", Offset = "0x18CDD10", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x600023F")]
	public override string get_obfuscatedAccountId() { }

	[Address(RVA = "0x18CDD18", Offset = "0x18CDD18", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000240")]
	public override string get_obfuscatedProfileId() { }

	[Address(RVA = "0x18CDD00", Offset = "0x18CDD00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023D")]
	public override string get_originalJson() { }

	[Address(RVA = "0x18CDD20", Offset = "0x18CDD20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000241")]
	public override IEnumerable<ProductDescription> get_productDescriptions() { }

	[Address(RVA = "0x18CDCE0", Offset = "0x18CDCE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000239")]
	public override int get_purchaseState() { }

	[Address(RVA = "0x18CDD08", Offset = "0x18CDD08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023E")]
	public override string get_purchaseToken() { }

	[Address(RVA = "0x18CDCF0", Offset = "0x18CDCF0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023B")]
	public override string get_receipt() { }

	[Address(RVA = "0x18CDCF8", Offset = "0x18CDCF8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023C")]
	public override string get_signature() { }

	[Address(RVA = "0x18CDD28", Offset = "0x18CDD28", Length = "0x5C")]
	[NullableContext(2)]
	[Token(Token = "0x6000242")]
	public override string get_sku() { }

	[Address(RVA = "0x18CDCE8", Offset = "0x18CDCE8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023A")]
	public override List<String> get_skus() { }

	[Address(RVA = "0x18CDD84", Offset = "0x18CDD84", Length = "0x8")]
	[Token(Token = "0x6000244")]
	public override bool IsAcknowledged() { }

	[Address(RVA = "0x18CDFCC", Offset = "0x18CDFCC", Length = "0x1C")]
	[Token(Token = "0x6000246")]
	public override bool IsPending() { }

	[Address(RVA = "0x18CDD8C", Offset = "0x18CDD8C", Length = "0x1C")]
	[Token(Token = "0x6000245")]
	public override bool IsPurchased() { }

}

