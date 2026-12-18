namespace Unity.Hierarchy;

[IsReadOnly]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyNodeType.h")]
[Token(Token = "0x2000020")]
public struct HierarchyNodeType : IEquatable<HierarchyNodeType>
{
	[Token(Token = "0x4000050")]
	private static readonly HierarchyNodeType s_Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000051")]
	private readonly int m_Id; //Field offset: 0x0

	[Token(Token = "0x1700001C")]
	public int Id
	{
		[Address(RVA = "0x1A77744", Offset = "0x1A77744", Length = "0x8")]
		[Token(Token = "0x60000BC")]
		 get { } //Length: 8
	}

	[IsReadOnly]
	[Token(Token = "0x1700001B")]
	public static HierarchyNodeType Null
	{
		[Address(RVA = "0x1A77700", Offset = "0x1A77700", Length = "0x44")]
		[Token(Token = "0x60000BB")]
		 get { } //Length: 68
	}

	[Address(RVA = "0x1A77760", Offset = "0x1A77760", Length = "0x10")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000BE")]
	public override bool Equals(HierarchyNodeType other) { }

	[Address(RVA = "0x1A77864", Offset = "0x1A77864", Length = "0x78")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000C0")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A77744", Offset = "0x1A77744", Length = "0x8")]
	[Token(Token = "0x60000BC")]
	public int get_Id() { }

	[Address(RVA = "0x1A77700", Offset = "0x1A77700", Length = "0x44")]
	[Token(Token = "0x60000BB")]
	public static HierarchyNodeType get_Null() { }

	[Address(RVA = "0x1A778DC", Offset = "0x1A778DC", Length = "0x20")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000C1")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A7774C", Offset = "0x1A7774C", Length = "0x14")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000BD")]
	public static bool op_Equality(in HierarchyNodeType lhs, in HierarchyNodeType rhs) { }

	[Address(RVA = "0x1A77770", Offset = "0x1A77770", Length = "0xF4")]
	[ExcludeFromDocs]
	[Token(Token = "0x60000BF")]
	public virtual string ToString() { }

}

