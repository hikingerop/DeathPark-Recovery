namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000013")]
internal abstract class TriangulationContext
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000030")]
	private TriangulationDebugContext <DebugContext>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000031")]
	public readonly List<DelaunayTriangle> Triangles; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000032")]
	public readonly List<TriangulationPoint> Points; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000033")]
	private TriangulationMode <TriangulationMode>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000034")]
	private Triangulatable <Triangulatable>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000035")]
	private int <StepCount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000036")]
	private bool <IsDebugEnabled>k__BackingField; //Field offset: 0x3C

	[Token(Token = "0x17000013")]
	public TriangulationDebugContext DebugContext
	{
		[Address(RVA = "0x17EFE54", Offset = "0x17EFE54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600007E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	public DTSweepDebugContext DTDebugContext
	{
		[Address(RVA = "0x17EC264", Offset = "0x17EC264", Length = "0x7C")]
		[Token(Token = "0x600008B")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000017")]
	public override bool IsDebugEnabled
	{
		[Address(RVA = "0x17EFE8C", Offset = "0x17EFE8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public private int StepCount
	{
		[Address(RVA = "0x17EFE7C", Offset = "0x17EFE7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000083")]
		 get { } //Length: 8
		[Address(RVA = "0x17EFE84", Offset = "0x17EFE84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000084")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public private Triangulatable Triangulatable
	{
		[Address(RVA = "0x17EFE6C", Offset = "0x17EFE6C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000081")]
		 get { } //Length: 8
		[Address(RVA = "0x17EFE74", Offset = "0x17EFE74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000082")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public TriangulationMode TriangulationMode
	{
		[Address(RVA = "0x17EFE5C", Offset = "0x17EFE5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600007F")]
		 get { } //Length: 8
		[Address(RVA = "0x17EFE64", Offset = "0x17EFE64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000080")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17EEFA0", Offset = "0x17EEFA0", Length = "0xC4")]
	[Token(Token = "0x600008C")]
	protected TriangulationContext() { }

	[Address(RVA = "0x17EF22C", Offset = "0x17EF22C", Length = "0xB0")]
	[Token(Token = "0x6000089")]
	public override void Clear() { }

	[Address(RVA = "0x17EC138", Offset = "0x17EC138", Length = "0x10")]
	[Token(Token = "0x6000085")]
	public void Done() { }

	[Address(RVA = "0x17EFE54", Offset = "0x17EFE54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600007E")]
	public TriangulationDebugContext get_DebugContext() { }

	[Address(RVA = "0x17EC264", Offset = "0x17EC264", Length = "0x7C")]
	[Token(Token = "0x600008B")]
	public DTSweepDebugContext get_DTDebugContext() { }

	[Address(RVA = "0x17EFE8C", Offset = "0x17EFE8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008A")]
	public override bool get_IsDebugEnabled() { }

	[Address(RVA = "0x17EFE7C", Offset = "0x17EFE7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000083")]
	public int get_StepCount() { }

	[Address(RVA = "0x17EFE6C", Offset = "0x17EFE6C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000081")]
	public Triangulatable get_Triangulatable() { }

	[Address(RVA = "0x17EFE5C", Offset = "0x17EFE5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600007F")]
	public TriangulationMode get_TriangulationMode() { }

	[Token(Token = "0x6000087")]
	public abstract TriangulationConstraint NewConstraint(TriangulationPoint a, TriangulationPoint b) { }

	[Address(RVA = "0x17EF5DC", Offset = "0x17EF5DC", Length = "0x108")]
	[Token(Token = "0x6000086")]
	public override void PrepareTriangulation(Triangulatable t) { }

	[Address(RVA = "0x17EFE84", Offset = "0x17EFE84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000084")]
	private void set_StepCount(int value) { }

	[Address(RVA = "0x17EFE74", Offset = "0x17EFE74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000082")]
	private void set_Triangulatable(Triangulatable value) { }

	[Address(RVA = "0x17EFE64", Offset = "0x17EFE64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000080")]
	protected void set_TriangulationMode(TriangulationMode value) { }

	[Address(RVA = "0x17EC4B0", Offset = "0x17EC4B0", Length = "0x4")]
	[Token(Token = "0x6000088")]
	public void Update(string message) { }

}

