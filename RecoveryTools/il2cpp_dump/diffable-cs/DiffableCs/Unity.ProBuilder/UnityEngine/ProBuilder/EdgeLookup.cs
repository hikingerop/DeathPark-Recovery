namespace UnityEngine.ProBuilder;

[Token(Token = "0x200001E")]
public struct EdgeLookup : IEquatable<EdgeLookup>
{
	[CompilerGenerated]
	[Token(Token = "0x200001F")]
	private sealed class <>c__DisplayClass16_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000075")]
		public Dictionary<Int32, Int32> lookup; //Field offset: 0x10

		[Address(RVA = "0x17F8330", Offset = "0x17F8330", Length = "0x8")]
		[Token(Token = "0x60000CA")]
		public <>c__DisplayClass16_0() { }

		[Address(RVA = "0x17F86B8", Offset = "0x17F86B8", Length = "0x9C")]
		[Token(Token = "0x60000CB")]
		internal EdgeLookup <GetEdgeLookup>b__0(Edge x) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000073")]
	private Edge m_Local; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000074")]
	private Edge m_Common; //Field offset: 0x8

	[Token(Token = "0x17000029")]
	public Edge common
	{
		[Address(RVA = "0x17F7DCC", Offset = "0x17F7DCC", Length = "0x8")]
		[Token(Token = "0x60000BE")]
		 get { } //Length: 8
		[Address(RVA = "0x17F7DD4", Offset = "0x17F7DD4", Length = "0x8")]
		[Token(Token = "0x60000BF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000028")]
	public Edge local
	{
		[Address(RVA = "0x17F7DBC", Offset = "0x17F7DBC", Length = "0x8")]
		[Token(Token = "0x60000BC")]
		 get { } //Length: 8
		[Address(RVA = "0x17F7DC4", Offset = "0x17F7DC4", Length = "0x8")]
		[Token(Token = "0x60000BD")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17F7DDC", Offset = "0x17F7DDC", Length = "0x8")]
	[Token(Token = "0x60000C0")]
	public EdgeLookup(Edge common, Edge local) { }

	[Address(RVA = "0x17F7DE4", Offset = "0x17F7DE4", Length = "0x18")]
	[Token(Token = "0x60000C1")]
	public EdgeLookup(int cx, int cy, int x, int y) { }

	[Address(RVA = "0x17F7DFC", Offset = "0x17F7DFC", Length = "0x8C")]
	[Token(Token = "0x60000C2")]
	public override bool Equals(EdgeLookup other) { }

	[Address(RVA = "0x17F7E88", Offset = "0x17F7E88", Length = "0x88")]
	[Token(Token = "0x60000C3")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x17F7DCC", Offset = "0x17F7DCC", Length = "0x8")]
	[Token(Token = "0x60000BE")]
	public Edge get_common() { }

	[Address(RVA = "0x17F7DBC", Offset = "0x17F7DBC", Length = "0x8")]
	[Token(Token = "0x60000BC")]
	public Edge get_local() { }

	[Address(RVA = "0x17F8260", Offset = "0x17F8260", Length = "0xD0")]
	[Token(Token = "0x60000C8")]
	public static IEnumerable<EdgeLookup> GetEdgeLookup(IEnumerable<Edge> edges, Dictionary<Int32, Int32> lookup) { }

	[Address(RVA = "0x17F8338", Offset = "0x17F8338", Length = "0x380")]
	[Token(Token = "0x60000C9")]
	public static HashSet<EdgeLookup> GetEdgeLookupHashSet(IEnumerable<Edge> edges, Dictionary<Int32, Int32> lookup) { }

	[Address(RVA = "0x17F7F10", Offset = "0x17F7F10", Length = "0x74")]
	[Token(Token = "0x60000C4")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17F7F84", Offset = "0x17F7F84", Length = "0x9C")]
	[Token(Token = "0x60000C5")]
	public static bool op_Equality(EdgeLookup a, EdgeLookup b) { }

	[Address(RVA = "0x17F8020", Offset = "0x17F8020", Length = "0xA0")]
	[Token(Token = "0x60000C6")]
	public static bool op_Inequality(EdgeLookup a, EdgeLookup b) { }

	[Address(RVA = "0x17F7DD4", Offset = "0x17F7DD4", Length = "0x8")]
	[Token(Token = "0x60000BF")]
	public void set_common(Edge value) { }

	[Address(RVA = "0x17F7DC4", Offset = "0x17F7DC4", Length = "0x8")]
	[Token(Token = "0x60000BD")]
	public void set_local(Edge value) { }

	[Address(RVA = "0x17F80C0", Offset = "0x17F80C0", Length = "0x1A0")]
	[Token(Token = "0x60000C7")]
	public virtual string ToString() { }

}

