namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000016")]
internal class TriangulationPoint
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400003C")]
	private List<DTSweepConstraint> <Edges>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400003D")]
	public double X; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400003E")]
	public double Y; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400003F")]
	public int Index; //Field offset: 0x28

	[Token(Token = "0x17000019")]
	public private List<DTSweepConstraint> Edges
	{
		[Address(RVA = "0x17EFE94", Offset = "0x17EFE94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008E")]
		 get { } //Length: 8
		[Address(RVA = "0x17EFE9C", Offset = "0x17EFE9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public bool HasEdges
	{
		[Address(RVA = "0x17EC254", Offset = "0x17EC254", Length = "0x10")]
		[Token(Token = "0x6000093")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x17EA870", Offset = "0x17EA870", Length = "0x3C")]
	[Token(Token = "0x6000090")]
	public TriangulationPoint(double x, double y, int index = -1) { }

	[Address(RVA = "0x17EEDF8", Offset = "0x17EEDF8", Length = "0xA0")]
	[Token(Token = "0x6000092")]
	public void AddEdge(DTSweepConstraint e) { }

	[Address(RVA = "0x17EFE94", Offset = "0x17EFE94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008E")]
	public List<DTSweepConstraint> get_Edges() { }

	[Address(RVA = "0x17EC254", Offset = "0x17EC254", Length = "0x10")]
	[Token(Token = "0x6000093")]
	public bool get_HasEdges() { }

	[Address(RVA = "0x17EFE9C", Offset = "0x17EFE9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008F")]
	private void set_Edges(List<DTSweepConstraint> value) { }

	[Address(RVA = "0x17EFEA4", Offset = "0x17EFEA4", Length = "0x108")]
	[Token(Token = "0x6000091")]
	public virtual string ToString() { }

}

