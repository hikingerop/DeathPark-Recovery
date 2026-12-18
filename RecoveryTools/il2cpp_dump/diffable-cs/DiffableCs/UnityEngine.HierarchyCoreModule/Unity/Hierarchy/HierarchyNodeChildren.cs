namespace Unity.Hierarchy;

[DefaultMember("Item")]
[IsReadOnly]
[Token(Token = "0x2000006")]
public struct HierarchyNodeChildren
{
	[Token(Token = "0x2000007")]
	internal struct Enumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000F")]
		private readonly HierarchyNodeChildren m_Enumerable; //Field offset: 0x0
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000010")]
		private int m_Index; //Field offset: 0x18

		[IsReadOnly]
		[Token(Token = "0x17000002")]
		public HierarchyNode Current
		{
			[Address(RVA = "0x1A73948", Offset = "0x1A73948", Length = "0x94")]
			[Token(Token = "0x600000D")]
			 get { } //Length: 148
		}

		[Address(RVA = "0x1A738B0", Offset = "0x1A738B0", Length = "0x1C")]
		[Token(Token = "0x600000C")]
		internal Enumerator(in HierarchyNodeChildren enumerable) { }

		[Address(RVA = "0x1A73948", Offset = "0x1A73948", Length = "0x94")]
		[Token(Token = "0x600000D")]
		public HierarchyNode get_Current() { }

		[Address(RVA = "0x1A739DC", Offset = "0x1A739DC", Length = "0x1C")]
		[Token(Token = "0x600000E")]
		public bool MoveNext() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000B")]
	private readonly Hierarchy m_Hierarchy; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400000C")]
	private readonly HierarchyNode* m_Ptr; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000D")]
	private readonly int m_Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400000E")]
	private readonly int m_Count; //Field offset: 0x14

	[Address(RVA = "0x1A73704", Offset = "0x1A73704", Length = "0x164")]
	[Token(Token = "0x6000009")]
	internal HierarchyNodeChildren(Hierarchy hierarchy, IntPtr nodeChildrenPtr) { }

	[Address(RVA = "0x1A73894", Offset = "0x1A73894", Length = "0x1C")]
	[Token(Token = "0x600000A")]
	public Enumerator GetEnumerator() { }

	[Address(RVA = "0x1A738CC", Offset = "0x1A738CC", Length = "0x7C")]
	[Token(Token = "0x600000B")]
	private void ThrowIfVersionChanged() { }

}

