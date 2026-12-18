namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x200000A")]
internal class DTSweepContext : TriangulationContext
{
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000017")]
	private readonly float ALPHA; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000018")]
	public AdvancingFront Front; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000019")]
	private TriangulationPoint <Head>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400001A")]
	private TriangulationPoint <Tail>k__BackingField; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400001B")]
	public DTSweepBasin Basin; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400001C")]
	public DTSweepEdgeEvent EdgeEvent; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400001D")]
	private DTSweepPointComparator _comparator; //Field offset: 0x70

	[Token(Token = "0x17000006")]
	public TriangulationPoint Head
	{
		[Address(RVA = "0x17EEE98", Offset = "0x17EEE98", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000053")]
		 get { } //Length: 8
		[Address(RVA = "0x17EEEA0", Offset = "0x17EEEA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000054")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	public virtual bool IsDebugEnabled
	{
		[Address(RVA = "0x17EF064", Offset = "0x17EF064", Length = "0x8")]
		[Token(Token = "0x6000058")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	public TriangulationPoint Tail
	{
		[Address(RVA = "0x17EEEA8", Offset = "0x17EEEA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000055")]
		 get { } //Length: 8
		[Address(RVA = "0x17EEEB0", Offset = "0x17EEEB0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000056")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17EEEB8", Offset = "0x17EEEB8", Length = "0xD8")]
	[Token(Token = "0x6000057")]
	public DTSweepContext() { }

	[Address(RVA = "0x17ED0D0", Offset = "0x17ED0D0", Length = "0x14")]
	[Token(Token = "0x600005D")]
	public void AddNode(AdvancingFrontNode node) { }

	[Address(RVA = "0x17EF188", Offset = "0x17EF188", Length = "0xA4")]
	[Token(Token = "0x600005C")]
	public virtual void Clear() { }

	[Address(RVA = "0x17EB9AC", Offset = "0x17EB9AC", Length = "0x1D8")]
	[Token(Token = "0x6000060")]
	public void CreateAdvancingFront() { }

	[Address(RVA = "0x17ECBD4", Offset = "0x17ECBD4", Length = "0x11C")]
	[Token(Token = "0x6000063")]
	public void FinalizeTriangulation() { }

	[Address(RVA = "0x17EEE98", Offset = "0x17EEE98", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000053")]
	public TriangulationPoint get_Head() { }

	[Address(RVA = "0x17EF064", Offset = "0x17EF064", Length = "0x8")]
	[Token(Token = "0x6000058")]
	public virtual bool get_IsDebugEnabled() { }

	[Address(RVA = "0x17EEEA8", Offset = "0x17EEEA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000055")]
	public TriangulationPoint get_Tail() { }

	[Address(RVA = "0x17ECF58", Offset = "0x17ECF58", Length = "0x20")]
	[Token(Token = "0x600005F")]
	public AdvancingFrontNode LocateNode(TriangulationPoint point) { }

	[Address(RVA = "0x17ECAB0", Offset = "0x17ECAB0", Length = "0xCC")]
	[Token(Token = "0x6000061")]
	public void MapTriangleToNodes(DelaunayTriangle t) { }

	[Address(RVA = "0x17ECF54", Offset = "0x17ECF54", Length = "0x4")]
	[Token(Token = "0x600005A")]
	public void MeshClean(DelaunayTriangle triangle) { }

	[Address(RVA = "0x17EF06C", Offset = "0x17EF06C", Length = "0x11C")]
	[Token(Token = "0x600005B")]
	private void MeshCleanReq(DelaunayTriangle triangle) { }

	[Address(RVA = "0x17EF6E4", Offset = "0x17EF6E4", Length = "0x68")]
	[Token(Token = "0x6000064")]
	public virtual TriangulationConstraint NewConstraint(TriangulationPoint a, TriangulationPoint b) { }

	[Address(RVA = "0x17EF2DC", Offset = "0x17EF2DC", Length = "0x300")]
	[Token(Token = "0x6000062")]
	public virtual void PrepareTriangulation(Triangulatable t) { }

	[Address(RVA = "0x17ECB7C", Offset = "0x17ECB7C", Length = "0x58")]
	[Token(Token = "0x6000059")]
	public void RemoveFromList(DelaunayTriangle triangle) { }

	[Address(RVA = "0x17EECA0", Offset = "0x17EECA0", Length = "0x14")]
	[Token(Token = "0x600005E")]
	public void RemoveNode(AdvancingFrontNode node) { }

	[Address(RVA = "0x17EEEA0", Offset = "0x17EEEA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000054")]
	public void set_Head(TriangulationPoint value) { }

	[Address(RVA = "0x17EEEB0", Offset = "0x17EEEB0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000056")]
	public void set_Tail(TriangulationPoint value) { }

}

