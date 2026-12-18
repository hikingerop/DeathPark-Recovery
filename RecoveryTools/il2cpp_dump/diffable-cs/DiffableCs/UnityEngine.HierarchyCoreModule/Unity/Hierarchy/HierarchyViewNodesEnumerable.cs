namespace Unity.Hierarchy;

[IsReadOnly]
[Token(Token = "0x2000012")]
public struct HierarchyViewNodesEnumerable
{
	[Token(Token = "0x2000014")]
	internal struct Enumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000028")]
		private readonly HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000029")]
		private readonly Predicate m_Predicate; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002A")]
		private readonly HierarchyNodeFlags m_Flags; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400002B")]
		private readonly HierarchyFlattenedNode* m_NodesPtr; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400002C")]
		private readonly int m_NodesCount; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400002D")]
		private readonly int m_Version; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400002E")]
		private int m_Index; //Field offset: 0x28

		[IsReadOnly]
		[Token(Token = "0x17000007")]
		public HierarchyNode Current
		{
			[Address(RVA = "0x1A753D0", Offset = "0x1A753D0", Length = "0x84")]
			[Token(Token = "0x6000048")]
			 get { } //Length: 132
		}

		[Address(RVA = "0x1A752B4", Offset = "0x1A752B4", Length = "0x5C")]
		[Token(Token = "0x6000047")]
		internal Enumerator(HierarchyViewNodesEnumerable enumerable) { }

		[Address(RVA = "0x1A753D0", Offset = "0x1A753D0", Length = "0x84")]
		[Token(Token = "0x6000048")]
		public HierarchyNode get_Current() { }

		[Address(RVA = "0x1A75454", Offset = "0x1A75454", Length = "0xD4")]
		[Token(Token = "0x6000049")]
		public bool MoveNext() { }

		[Address(RVA = "0x1A75528", Offset = "0x1A75528", Length = "0x70")]
		[Token(Token = "0x600004A")]
		private void ThrowIfVersionChanged() { }

	}

	[Token(Token = "0x2000013")]
	public sealed class Predicate : MulticastDelegate
	{

		[Address(RVA = "0x1A75310", Offset = "0x1A75310", Length = "0xA0")]
		[Token(Token = "0x6000045")]
		public Predicate(object object, IntPtr method) { }

		[Address(RVA = "0x1A753B0", Offset = "0x1A753B0", Length = "0x14")]
		[Token(Token = "0x6000046")]
		public override bool Invoke(in HierarchyNode node, HierarchyNodeFlags flags) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000025")]
	private readonly HierarchyViewModel m_HierarchyViewModel; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000026")]
	private readonly Predicate m_Predicate; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000027")]
	private readonly HierarchyNodeFlags m_Flags; //Field offset: 0x10

	[Address(RVA = "0x1A751F0", Offset = "0x1A751F0", Length = "0x88")]
	[Token(Token = "0x6000043")]
	internal HierarchyViewNodesEnumerable(HierarchyViewModel viewModel, HierarchyNodeFlags flags, Predicate predicate) { }

	[Address(RVA = "0x1A75278", Offset = "0x1A75278", Length = "0x3C")]
	[Token(Token = "0x6000044")]
	public Enumerator GetEnumerator() { }

}

