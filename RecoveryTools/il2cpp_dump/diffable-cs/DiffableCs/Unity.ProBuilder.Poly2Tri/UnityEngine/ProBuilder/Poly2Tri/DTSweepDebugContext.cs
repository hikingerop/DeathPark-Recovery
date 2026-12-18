namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x200000B")]
internal class DTSweepDebugContext : TriangulationDebugContext
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001E")]
	private DelaunayTriangle _primaryTriangle; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001F")]
	private DelaunayTriangle _secondaryTriangle; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000020")]
	private TriangulationPoint _activePoint; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000021")]
	private AdvancingFrontNode _activeNode; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000022")]
	private DTSweepConstraint _activeConstraint; //Field offset: 0x38

	[Token(Token = "0x1700000D")]
	public DTSweepConstraint ActiveConstraint
	{
		[Address(RVA = "0x17EC2E0", Offset = "0x17EC2E0", Length = "0x4C")]
		[Token(Token = "0x6000069")]
		 set { } //Length: 76
	}

	[Token(Token = "0x1700000C")]
	public AdvancingFrontNode ActiveNode
	{
		[Address(RVA = "0x17ECCF0", Offset = "0x17ECCF0", Length = "0x4C")]
		[Token(Token = "0x6000068")]
		 set { } //Length: 76
	}

	[Token(Token = "0x1700000B")]
	public TriangulationPoint ActivePoint
	{
		[Address(RVA = "0x17EF74C", Offset = "0x17EF74C", Length = "0x4C")]
		[Token(Token = "0x6000067")]
		 set { } //Length: 76
	}

	[Token(Token = "0x17000009")]
	public DelaunayTriangle PrimaryTriangle
	{
		[Address(RVA = "0x17ED424", Offset = "0x17ED424", Length = "0x4C")]
		[Token(Token = "0x6000065")]
		 set { } //Length: 76
	}

	[Token(Token = "0x1700000A")]
	public DelaunayTriangle SecondaryTriangle
	{
		[Address(RVA = "0x17EE374", Offset = "0x17EE374", Length = "0x4C")]
		[Token(Token = "0x6000066")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x17EF798", Offset = "0x17EF798", Length = "0x44")]
	[Token(Token = "0x600006A")]
	public virtual void Clear() { }

	[Address(RVA = "0x17EC2E0", Offset = "0x17EC2E0", Length = "0x4C")]
	[Token(Token = "0x6000069")]
	public void set_ActiveConstraint(DTSweepConstraint value) { }

	[Address(RVA = "0x17ECCF0", Offset = "0x17ECCF0", Length = "0x4C")]
	[Token(Token = "0x6000068")]
	public void set_ActiveNode(AdvancingFrontNode value) { }

	[Address(RVA = "0x17EF74C", Offset = "0x17EF74C", Length = "0x4C")]
	[Token(Token = "0x6000067")]
	public void set_ActivePoint(TriangulationPoint value) { }

	[Address(RVA = "0x17ED424", Offset = "0x17ED424", Length = "0x4C")]
	[Token(Token = "0x6000065")]
	public void set_PrimaryTriangle(DelaunayTriangle value) { }

	[Address(RVA = "0x17EE374", Offset = "0x17EE374", Length = "0x4C")]
	[Token(Token = "0x6000066")]
	public void set_SecondaryTriangle(DelaunayTriangle value) { }

}

