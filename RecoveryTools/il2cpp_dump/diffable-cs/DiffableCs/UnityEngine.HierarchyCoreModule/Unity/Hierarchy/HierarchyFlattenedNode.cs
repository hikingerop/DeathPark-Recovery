namespace Unity.Hierarchy;

[IsReadOnly]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyFlattenedNode.h")]
[Token(Token = "0x200001D")]
public struct HierarchyFlattenedNode : IEquatable<HierarchyFlattenedNode>
{
	[Token(Token = "0x4000040")]
	private static readonly HierarchyFlattenedNode s_Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000041")]
	private readonly HierarchyNode m_Node; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000042")]
	private readonly HierarchyNodeType m_Type; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000043")]
	private readonly int m_ParentOffset; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000044")]
	private readonly int m_NextSiblingOffset; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000045")]
	private readonly int m_ChildrenCount; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000046")]
	private readonly int m_Depth; //Field offset: 0x18

	[Token(Token = "0x17000017")]
	public int ChildrenCount
	{
		[Address(RVA = "0x1A77288", Offset = "0x1A77288", Length = "0x8")]
		[Token(Token = "0x60000AA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public int NextSiblingOffset
	{
		[Address(RVA = "0x1A77280", Offset = "0x1A77280", Length = "0x8")]
		[Token(Token = "0x60000A9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public HierarchyNode Node
	{
		[Address(RVA = "0x1A77278", Offset = "0x1A77278", Length = "0x8")]
		[Token(Token = "0x60000A8")]
		 get { } //Length: 8
	}

	[IsReadOnly]
	[Token(Token = "0x17000014")]
	public static HierarchyFlattenedNode Null
	{
		[Address(RVA = "0x1A736AC", Offset = "0x1A736AC", Length = "0x44")]
		[Token(Token = "0x60000A7")]
		 get { } //Length: 68
	}

	[Address(RVA = "0x1A77290", Offset = "0x1A77290", Length = "0x14")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000AC")]
	public override bool Equals(HierarchyFlattenedNode other) { }

	[Address(RVA = "0x1A773D8", Offset = "0x1A773D8", Length = "0x78")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000AE")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A77288", Offset = "0x1A77288", Length = "0x8")]
	[Token(Token = "0x60000AA")]
	public int get_ChildrenCount() { }

	[Address(RVA = "0x1A77280", Offset = "0x1A77280", Length = "0x8")]
	[Token(Token = "0x60000A9")]
	public int get_NextSiblingOffset() { }

	[Address(RVA = "0x1A77278", Offset = "0x1A77278", Length = "0x8")]
	[Token(Token = "0x60000A8")]
	public HierarchyNode get_Node() { }

	[Address(RVA = "0x1A736AC", Offset = "0x1A736AC", Length = "0x44")]
	[Token(Token = "0x60000A7")]
	public static HierarchyFlattenedNode get_Null() { }

	[Address(RVA = "0x1A77450", Offset = "0x1A77450", Length = "0x18")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000AF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A774EC", Offset = "0x1A774EC", Length = "0x4")]
	[Token(Token = "0x60000B0")]
	internal static HierarchyNode GetNodeByRef(in HierarchyFlattenedNode hierarchyFlattenedNode) { }

	[Address(RVA = "0x1A736F0", Offset = "0x1A736F0", Length = "0x14")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000AB")]
	public static bool op_Equality(in HierarchyFlattenedNode lhs, in HierarchyFlattenedNode rhs) { }

	[Address(RVA = "0x1A772A4", Offset = "0x1A772A4", Length = "0x134")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000AD")]
	public virtual string ToString() { }

}

