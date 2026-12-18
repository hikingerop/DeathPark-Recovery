namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000CF")]
public class ProductDefinition
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001B2")]
	private string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001B3")]
	private string <storeSpecificId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B4")]
	private ProductType <type>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40001B5")]
	private bool <enabled>k__BackingField; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001B6")]
	private readonly List<PayoutDefinition> m_Payouts; //Field offset: 0x28

	[Token(Token = "0x1700005B")]
	public private bool enabled
	{
		[Address(RVA = "0x1895FA0", Offset = "0x1895FA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002A4")]
		 get { } //Length: 8
		[Address(RVA = "0x1895FA8", Offset = "0x1895FA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002A5")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000058")]
	public private string id
	{
		[Address(RVA = "0x1895F70", Offset = "0x1895F70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600029E")]
		 get { } //Length: 8
		[Address(RVA = "0x1895F78", Offset = "0x1895F78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600029F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700005C")]
	public IEnumerable<PayoutDefinition> payouts
	{
		[Address(RVA = "0x18961DC", Offset = "0x18961DC", Length = "0x8")]
		[Token(Token = "0x60002A9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000059")]
	public internal string storeSpecificId
	{
		[Address(RVA = "0x1895F80", Offset = "0x1895F80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002A0")]
		 get { } //Length: 8
		[Address(RVA = "0x1895F88", Offset = "0x1895F88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002A1")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700005A")]
	public private ProductType type
	{
		[Address(RVA = "0x1895F90", Offset = "0x1895F90", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002A2")]
		 get { } //Length: 8
		[Address(RVA = "0x1895F98", Offset = "0x1895F98", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002A3")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1895DD0", Offset = "0x1895DD0", Length = "0xC")]
	[Token(Token = "0x600029A")]
	public ProductDefinition(string id, string storeSpecificId, ProductType type) { }

	[Address(RVA = "0x1895DDC", Offset = "0x1895DDC", Length = "0x8")]
	[Token(Token = "0x600029B")]
	public ProductDefinition(string id, string storeSpecificId, ProductType type, bool enabled) { }

	[Address(RVA = "0x1895DE4", Offset = "0x1895DE4", Length = "0xBC")]
	[Token(Token = "0x600029C")]
	public ProductDefinition(string id, string storeSpecificId, ProductType type, bool enabled, IEnumerable<PayoutDefinition> payouts) { }

	[Address(RVA = "0x189591C", Offset = "0x189591C", Length = "0x14")]
	[Token(Token = "0x600029D")]
	public ProductDefinition(string id, ProductType type) { }

	[Address(RVA = "0x1896134", Offset = "0x1896134", Length = "0x90")]
	[NullableContext(2)]
	[Token(Token = "0x60002A7")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1895FA0", Offset = "0x1895FA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002A4")]
	public bool get_enabled() { }

	[Address(RVA = "0x1895F70", Offset = "0x1895F70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600029E")]
	public string get_id() { }

	[Address(RVA = "0x18961DC", Offset = "0x18961DC", Length = "0x8")]
	[Token(Token = "0x60002A9")]
	public IEnumerable<PayoutDefinition> get_payouts() { }

	[Address(RVA = "0x1895F80", Offset = "0x1895F80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002A0")]
	public string get_storeSpecificId() { }

	[Address(RVA = "0x1895F90", Offset = "0x1895F90", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002A2")]
	public ProductType get_type() { }

	[Address(RVA = "0x18961C4", Offset = "0x18961C4", Length = "0x18")]
	[Token(Token = "0x60002A8")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1895FA8", Offset = "0x1895FA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002A5")]
	private void set_enabled(bool value) { }

	[Address(RVA = "0x1895F78", Offset = "0x1895F78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600029F")]
	private void set_id(string value) { }

	[Address(RVA = "0x1895F88", Offset = "0x1895F88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002A1")]
	internal void set_storeSpecificId(string value) { }

	[Address(RVA = "0x1895F98", Offset = "0x1895F98", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002A3")]
	private void set_type(ProductType value) { }

	[Address(RVA = "0x1895EA0", Offset = "0x1895EA0", Length = "0xD0")]
	[Token(Token = "0x60002AA")]
	internal void SetPayouts(IEnumerable<PayoutDefinition> newPayouts) { }

	[Address(RVA = "0x1895FB0", Offset = "0x1895FB0", Length = "0x184")]
	[Token(Token = "0x60002A6")]
	public virtual string ToString() { }

}

