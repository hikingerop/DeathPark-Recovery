namespace Unity.Hierarchy;

[IsReadOnly]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyPropertyId.h")]
[Token(Token = "0x2000022")]
internal struct HierarchyPropertyId : IEquatable<HierarchyPropertyId>
{
	[Token(Token = "0x4000054")]
	private static readonly HierarchyPropertyId s_Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000055")]
	private readonly int m_Id; //Field offset: 0x0

	[Token(Token = "0x17000020")]
	public int Id
	{
		[Address(RVA = "0x1A77950", Offset = "0x1A77950", Length = "0x8")]
		[Token(Token = "0x60000C5")]
		 get { } //Length: 8
	}

	[IsReadOnly]
	[Token(Token = "0x1700001F")]
	public static HierarchyPropertyId Null
	{
		[Address(RVA = "0x1A7790C", Offset = "0x1A7790C", Length = "0x44")]
		[Token(Token = "0x60000C4")]
		 get { } //Length: 68
	}

	[Address(RVA = "0x1A77958", Offset = "0x1A77958", Length = "0x8")]
	[Token(Token = "0x60000C6")]
	public HierarchyPropertyId() { }

	[Address(RVA = "0x1A77974", Offset = "0x1A77974", Length = "0x10")]
	[Token(Token = "0x60000C8")]
	public override bool Equals(HierarchyPropertyId other) { }

	[Address(RVA = "0x1A77A78", Offset = "0x1A77A78", Length = "0x78")]
	[Token(Token = "0x60000CA")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A77950", Offset = "0x1A77950", Length = "0x8")]
	[Token(Token = "0x60000C5")]
	public int get_Id() { }

	[Address(RVA = "0x1A7790C", Offset = "0x1A7790C", Length = "0x44")]
	[Token(Token = "0x60000C4")]
	public static HierarchyPropertyId get_Null() { }

	[Address(RVA = "0x1A77AF0", Offset = "0x1A77AF0", Length = "0x20")]
	[Token(Token = "0x60000CB")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A77960", Offset = "0x1A77960", Length = "0x14")]
	[Token(Token = "0x60000C7")]
	public static bool op_Equality(in HierarchyPropertyId lhs, in HierarchyPropertyId rhs) { }

	[Address(RVA = "0x1A77984", Offset = "0x1A77984", Length = "0xF4")]
	[Token(Token = "0x60000C9")]
	public virtual string ToString() { }

}

