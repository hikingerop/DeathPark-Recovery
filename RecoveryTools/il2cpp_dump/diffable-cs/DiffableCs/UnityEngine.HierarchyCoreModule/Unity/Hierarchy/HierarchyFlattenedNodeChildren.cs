namespace Unity.Hierarchy;

[DefaultMember("Item")]
[IsReadOnly]
[Token(Token = "0x2000004")]
public struct HierarchyFlattenedNodeChildren
{
	[Token(Token = "0x2000005")]
	internal struct Enumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000005")]
		private readonly HierarchyFlattenedNodeChildren m_Enumerable; //Field offset: 0x0
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000006")]
		private readonly HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000007")]
		private readonly HierarchyNode m_Node; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000008")]
		private int m_CurrentIndex; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000009")]
		private int m_ChildrenIndex; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400000A")]
		private int m_ChildrenCount; //Field offset: 0x30

		[IsReadOnly]
		[Token(Token = "0x17000001")]
		public HierarchyNode Current
		{
			[Address(RVA = "0x1A73394", Offset = "0x1A73394", Length = "0xDC")]
			[Token(Token = "0x6000007")]
			 get { } //Length: 220
		}

		[Address(RVA = "0x1A732FC", Offset = "0x1A732FC", Length = "0x28")]
		[Token(Token = "0x6000006")]
		internal Enumerator(HierarchyFlattenedNodeChildren enumerable, HierarchyNode node) { }

		[Address(RVA = "0x1A73394", Offset = "0x1A73394", Length = "0xDC")]
		[Token(Token = "0x6000007")]
		public HierarchyNode get_Current() { }

		[Address(RVA = "0x1A73470", Offset = "0x1A73470", Length = "0x1E4")]
		[Token(Token = "0x6000008")]
		public bool MoveNext() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000001")]
	private readonly HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000002")]
	private readonly HierarchyNode m_Node; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000003")]
	private readonly int m_Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000004")]
	private readonly int m_Count; //Field offset: 0x14

	[Address(RVA = "0x1A72FF8", Offset = "0x1A72FF8", Length = "0x1B0")]
	[Token(Token = "0x6000003")]
	internal HierarchyFlattenedNodeChildren(HierarchyFlattened hierarchyFlattened, in HierarchyNode node) { }

	[Address(RVA = "0x1A732C8", Offset = "0x1A732C8", Length = "0x34")]
	[Token(Token = "0x6000004")]
	public Enumerator GetEnumerator() { }

	[Address(RVA = "0x1A73324", Offset = "0x1A73324", Length = "0x70")]
	[Token(Token = "0x6000005")]
	private void ThrowIfVersionChanged() { }

}

