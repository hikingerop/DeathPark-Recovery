namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000079")]
internal struct Triangle : IEquatable<Triangle>
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000251")]
	private int m_A; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[SerializeField]
	[Token(Token = "0x4000252")]
	private int m_B; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[SerializeField]
	[Token(Token = "0x4000253")]
	private int m_C; //Field offset: 0x8

	[Token(Token = "0x17000099")]
	public int a
	{
		[Address(RVA = "0x183386C", Offset = "0x183386C", Length = "0x8")]
		[Token(Token = "0x60003B0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700009A")]
	public int b
	{
		[Address(RVA = "0x1833874", Offset = "0x1833874", Length = "0x8")]
		[Token(Token = "0x60003B1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700009B")]
	public int c
	{
		[Address(RVA = "0x183387C", Offset = "0x183387C", Length = "0x8")]
		[Token(Token = "0x60003B2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700009C")]
	public IEnumerable<Int32> indices
	{
		[Address(RVA = "0x1833884", Offset = "0x1833884", Length = "0x88")]
		[Token(Token = "0x60003B3")]
		 get { } //Length: 136
	}

	[Address(RVA = "0x183390C", Offset = "0x183390C", Length = "0xC")]
	[Token(Token = "0x60003B4")]
	public Triangle(int a, int b, int c) { }

	[Address(RVA = "0x1833A98", Offset = "0x1833A98", Length = "0x100")]
	[Token(Token = "0x60003B9")]
	private bool ContainsEdge(Edge edge) { }

	[Address(RVA = "0x1833918", Offset = "0x1833918", Length = "0x34")]
	[Token(Token = "0x60003B5")]
	public override bool Equals(Triangle other) { }

	[Address(RVA = "0x183394C", Offset = "0x183394C", Length = "0x98")]
	[Token(Token = "0x60003B6")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x183386C", Offset = "0x183386C", Length = "0x8")]
	[Token(Token = "0x60003B0")]
	public int get_a() { }

	[Address(RVA = "0x1833874", Offset = "0x1833874", Length = "0x8")]
	[Token(Token = "0x60003B1")]
	public int get_b() { }

	[Address(RVA = "0x183387C", Offset = "0x183387C", Length = "0x8")]
	[Token(Token = "0x60003B2")]
	public int get_c() { }

	[Address(RVA = "0x1833884", Offset = "0x1833884", Length = "0x88")]
	[Token(Token = "0x60003B3")]
	public IEnumerable<Int32> get_indices() { }

	[Address(RVA = "0x18339E4", Offset = "0x18339E4", Length = "0x20")]
	[Token(Token = "0x60003B7")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1833A04", Offset = "0x1833A04", Length = "0x94")]
	[Token(Token = "0x60003B8")]
	public bool IsAdjacent(Triangle other) { }

}

