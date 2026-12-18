namespace UnityEngine.ProBuilder;

[Token(Token = "0x200001D")]
public struct Edge : IEquatable<Edge>
{
	[Token(Token = "0x4000072")]
	public static readonly Edge Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000070")]
	public int a; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000071")]
	public int b; //Field offset: 0x4

	[Address(RVA = "0x17F7D70", Offset = "0x17F7D70", Length = "0x4C")]
	[Token(Token = "0x60000BB")]
	private static Edge() { }

	[Address(RVA = "0x17F7320", Offset = "0x17F7320", Length = "0x8")]
	[Token(Token = "0x60000A8")]
	public Edge(int a, int b) { }

	[Address(RVA = "0x17F76DC", Offset = "0x17F76DC", Length = "0x70")]
	[Token(Token = "0x60000B4")]
	public static Edge Add(Edge a, Edge b) { }

	[Address(RVA = "0x17F7960", Offset = "0x17F7960", Length = "0xCC")]
	[Token(Token = "0x60000B9")]
	internal bool Contains(int index, Dictionary<Int32, Int32> lookup) { }

	[Address(RVA = "0x17F7934", Offset = "0x17F7934", Length = "0x2C")]
	[Token(Token = "0x60000B8")]
	public bool Contains(Edge other) { }

	[Address(RVA = "0x17F7910", Offset = "0x17F7910", Length = "0x24")]
	[Token(Token = "0x60000B7")]
	public bool Contains(int index) { }

	[Address(RVA = "0x17F7454", Offset = "0x17F7454", Length = "0x44")]
	[Token(Token = "0x60000AB")]
	public override bool Equals(Edge other) { }

	[Address(RVA = "0x17F7498", Offset = "0x17F7498", Length = "0xD0")]
	[Token(Token = "0x60000AC")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x17F77BC", Offset = "0x17F77BC", Length = "0x154")]
	[Token(Token = "0x60000B6")]
	public bool Equals(Edge other, Dictionary<Int32, Int32> lookup) { }

	[Address(RVA = "0x17F7568", Offset = "0x17F7568", Length = "0x24")]
	[Token(Token = "0x60000AD")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17F7A2C", Offset = "0x17F7A2C", Length = "0x344")]
	[Token(Token = "0x60000BA")]
	internal static void GetIndices(IEnumerable<Edge> edges, List<Int32> indices) { }

	[Address(RVA = "0x17F7328", Offset = "0x17F7328", Length = "0x24")]
	[Token(Token = "0x60000A9")]
	public bool IsValid() { }

	[Address(RVA = "0x17F758C", Offset = "0x17F758C", Length = "0x18")]
	[Token(Token = "0x60000AE")]
	public static Edge op_Addition(Edge a, Edge b) { }

	[Address(RVA = "0x17F75BC", Offset = "0x17F75BC", Length = "0x14")]
	[Token(Token = "0x60000B0")]
	public static Edge op_Addition(Edge a, int b) { }

	[Address(RVA = "0x17F75E4", Offset = "0x17F75E4", Length = "0x88")]
	[Token(Token = "0x60000B2")]
	public static bool op_Equality(Edge a, Edge b) { }

	[Address(RVA = "0x17F766C", Offset = "0x17F766C", Length = "0x70")]
	[Token(Token = "0x60000B3")]
	public static bool op_Inequality(Edge a, Edge b) { }

	[Address(RVA = "0x17F75D0", Offset = "0x17F75D0", Length = "0x14")]
	[Token(Token = "0x60000B1")]
	public static Edge op_Subtraction(Edge a, int b) { }

	[Address(RVA = "0x17F75A4", Offset = "0x17F75A4", Length = "0x18")]
	[Token(Token = "0x60000AF")]
	public static Edge op_Subtraction(Edge a, Edge b) { }

	[Address(RVA = "0x17F774C", Offset = "0x17F774C", Length = "0x70")]
	[Token(Token = "0x60000B5")]
	public static Edge Subtract(Edge a, Edge b) { }

	[Address(RVA = "0x17F734C", Offset = "0x17F734C", Length = "0x108")]
	[Token(Token = "0x60000AA")]
	public virtual string ToString() { }

}

