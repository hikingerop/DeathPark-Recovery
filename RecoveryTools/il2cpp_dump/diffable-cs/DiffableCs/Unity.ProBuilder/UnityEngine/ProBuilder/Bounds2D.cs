namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000011")]
internal sealed class Bounds2D
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400003F")]
	public Vector2 center; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000040")]
	private Vector2 m_Size; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000041")]
	private Vector2 m_Extents; //Field offset: 0x20

	[Token(Token = "0x17000017")]
	public Vector2[] corners
	{
		[Address(RVA = "0x17F1EA8", Offset = "0x17F1EA8", Length = "0xC8")]
		[Token(Token = "0x6000059")]
		 get { } //Length: 200
	}

	[Token(Token = "0x17000016")]
	public Vector2 extents
	{
		[Address(RVA = "0x17F1EA0", Offset = "0x17F1EA0", Length = "0x8")]
		[Token(Token = "0x6000058")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public Vector2 size
	{
		[Address(RVA = "0x17F1E80", Offset = "0x17F1E80", Length = "0x8")]
		[Token(Token = "0x6000056")]
		 get { } //Length: 8
		[Address(RVA = "0x17F1E88", Offset = "0x17F1E88", Length = "0x18")]
		[Token(Token = "0x6000057")]
		 set { } //Length: 24
	}

	[Address(RVA = "0x17F1F70", Offset = "0x17F1F70", Length = "0x70")]
	[Token(Token = "0x600005A")]
	public Bounds2D() { }

	[Address(RVA = "0x17F1FE0", Offset = "0x17F1FE0", Length = "0xB0")]
	[Token(Token = "0x600005B")]
	public Bounds2D(Vector2 center, Vector2 size) { }

	[Address(RVA = "0x17F2090", Offset = "0x17F2090", Length = "0x80")]
	[Token(Token = "0x600005C")]
	public Bounds2D(IList<Vector2> points) { }

	[Address(RVA = "0x17F240C", Offset = "0x17F240C", Length = "0x90")]
	[Token(Token = "0x600005D")]
	public Bounds2D(IList<Vector2> points, IList<Int32> indexes) { }

	[Address(RVA = "0x17F29FC", Offset = "0x17F29FC", Length = "0x160")]
	[Token(Token = "0x600005E")]
	internal Bounds2D(Vector3[] points, Edge[] edges) { }

	[Address(RVA = "0x17F2B5C", Offset = "0x17F2B5C", Length = "0x110")]
	[Token(Token = "0x600005F")]
	public Bounds2D(Vector2[] points, int length) { }

	[Address(RVA = "0x17F31C4", Offset = "0x17F31C4", Length = "0x444")]
	[Token(Token = "0x6000067")]
	public static Vector2 Center(IList<Vector2> points, IList<Int32> indexes) { }

	[Address(RVA = "0x17F3A54", Offset = "0x17F3A54", Length = "0x4DC")]
	[Token(Token = "0x6000069")]
	internal static Vector2 Center(IList<Vector4> points, IEnumerable<Int32> indexes) { }

	[Address(RVA = "0x17F2F24", Offset = "0x17F2F24", Length = "0x2A0")]
	[Token(Token = "0x6000066")]
	public static Vector2 Center(IList<Vector2> points) { }

	[Address(RVA = "0x17F2C6C", Offset = "0x17F2C6C", Length = "0x48")]
	[Token(Token = "0x6000060")]
	public bool ContainsPoint(Vector2 point) { }

	[Address(RVA = "0x17F1EA8", Offset = "0x17F1EA8", Length = "0xC8")]
	[Token(Token = "0x6000059")]
	public Vector2[] get_corners() { }

	[Address(RVA = "0x17F1EA0", Offset = "0x17F1EA0", Length = "0x8")]
	[Token(Token = "0x6000058")]
	public Vector2 get_extents() { }

	[Address(RVA = "0x17F1E80", Offset = "0x17F1E80", Length = "0x8")]
	[Token(Token = "0x6000056")]
	public Vector2 get_size() { }

	[Address(RVA = "0x17F2EE8", Offset = "0x17F2EE8", Length = "0x3C")]
	[Token(Token = "0x6000063")]
	public bool Intersects(Rect rect) { }

	[Address(RVA = "0x17F2EB0", Offset = "0x17F2EB0", Length = "0x38")]
	[Token(Token = "0x6000062")]
	public bool Intersects(Bounds2D bounds) { }

	[Address(RVA = "0x17F2CB4", Offset = "0x17F2CB4", Length = "0x188")]
	[Token(Token = "0x6000061")]
	public bool IntersectsLineSegment(Vector2 lineStart, Vector2 lineEnd) { }

	[Address(RVA = "0x17F1E88", Offset = "0x17F1E88", Length = "0x18")]
	[Token(Token = "0x6000057")]
	public void set_size(Vector2 value) { }

	[Address(RVA = "0x17F2110", Offset = "0x17F2110", Length = "0x2FC")]
	[Token(Token = "0x6000064")]
	public void SetWithPoints(IList<Vector2> points) { }

	[Address(RVA = "0x17F249C", Offset = "0x17F249C", Length = "0x560")]
	[Token(Token = "0x6000065")]
	public void SetWithPoints(IList<Vector2> points, IList<Int32> indexes) { }

	[Address(RVA = "0x17F3608", Offset = "0x17F3608", Length = "0x44C")]
	[Token(Token = "0x6000068")]
	public static Vector2 Size(IList<Vector2> points, IList<Int32> indexes) { }

	[Address(RVA = "0x17F3F30", Offset = "0x17F3F30", Length = "0x138")]
	[Token(Token = "0x600006A")]
	public virtual string ToString() { }

}

