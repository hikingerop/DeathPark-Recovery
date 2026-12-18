namespace Unity.Hierarchy;

[IsReadOnly]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyNode.h")]
[Token(Token = "0x200001E")]
public struct HierarchyNode : IEquatable<HierarchyNode>
{
	[Token(Token = "0x4000047")]
	private static readonly HierarchyNode s_Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000048")]
	private readonly int m_Id; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000049")]
	private readonly int m_Version; //Field offset: 0x4

	[Token(Token = "0x17000019")]
	public int Id
	{
		[Address(RVA = "0x1A774F0", Offset = "0x1A774F0", Length = "0x8")]
		[Token(Token = "0x60000B2")]
		 get { } //Length: 8
	}

	[IsReadOnly]
	[Token(Token = "0x17000018")]
	public static HierarchyNode Null
	{
		[Address(RVA = "0x1A731A8", Offset = "0x1A731A8", Length = "0x44")]
		[Token(Token = "0x60000B1")]
		 get { } //Length: 68
	}

	[Token(Token = "0x1700001A")]
	public int Version
	{
		[Address(RVA = "0x1A774F8", Offset = "0x1A774F8", Length = "0x8")]
		[Token(Token = "0x60000B3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A77500", Offset = "0x1A77500", Length = "0x8")]
	[Token(Token = "0x60000B4")]
	public HierarchyNode() { }

	[Address(RVA = "0x1A77508", Offset = "0x1A77508", Length = "0x28")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000B7")]
	public override bool Equals(HierarchyNode other) { }

	[Address(RVA = "0x1A77678", Offset = "0x1A77678", Length = "0x88")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000B9")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A774F0", Offset = "0x1A774F0", Length = "0x8")]
	[Token(Token = "0x60000B2")]
	public int get_Id() { }

	[Address(RVA = "0x1A731A8", Offset = "0x1A731A8", Length = "0x44")]
	[Token(Token = "0x60000B1")]
	public static HierarchyNode get_Null() { }

	[Address(RVA = "0x1A774F8", Offset = "0x1A774F8", Length = "0x8")]
	[Token(Token = "0x60000B3")]
	public int get_Version() { }

	[Address(RVA = "0x1A77468", Offset = "0x1A77468", Length = "0x84")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000BA")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A731EC", Offset = "0x1A731EC", Length = "0x2C")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000B5")]
	public static bool op_Equality(in HierarchyNode lhs, in HierarchyNode rhs) { }

	[Address(RVA = "0x1A73868", Offset = "0x1A73868", Length = "0x2C")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000B6")]
	public static bool op_Inequality(in HierarchyNode lhs, in HierarchyNode rhs) { }

	[Address(RVA = "0x1A77530", Offset = "0x1A77530", Length = "0x148")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000B8")]
	public virtual string ToString() { }

}

