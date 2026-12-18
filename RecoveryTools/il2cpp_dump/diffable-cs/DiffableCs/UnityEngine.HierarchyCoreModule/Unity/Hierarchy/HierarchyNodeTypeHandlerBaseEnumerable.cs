namespace Unity.Hierarchy;

[IsReadOnly]
[Token(Token = "0x200000D")]
public struct HierarchyNodeTypeHandlerBaseEnumerable
{
	[Token(Token = "0x200000E")]
	internal struct Enumerator : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001F")]
		private readonly IMemoryOwner<IntPtr> m_Handlers; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000020")]
		private readonly int m_Count; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000021")]
		private int m_Index; //Field offset: 0xC

		[Token(Token = "0x17000006")]
		public HierarchyNodeTypeHandlerBase Current
		{
			[Address(RVA = "0x1A75018", Offset = "0x1A75018", Length = "0x120")]
			[Token(Token = "0x6000036")]
			 get { } //Length: 288
		}

		[Address(RVA = "0x1A74C7C", Offset = "0x1A74C7C", Length = "0x1D4")]
		[Token(Token = "0x6000034")]
		internal Enumerator(Hierarchy hierarchy) { }

		[Address(RVA = "0x1A74F78", Offset = "0x1A74F78", Length = "0xA0")]
		[Token(Token = "0x6000035")]
		public override void Dispose() { }

		[Address(RVA = "0x1A75018", Offset = "0x1A75018", Length = "0x120")]
		[Token(Token = "0x6000036")]
		public HierarchyNodeTypeHandlerBase get_Current() { }

		[Address(RVA = "0x1A75138", Offset = "0x1A75138", Length = "0x1C")]
		[Token(Token = "0x6000037")]
		public bool MoveNext() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001E")]
	private readonly Hierarchy m_Hierarchy; //Field offset: 0x0

	[Address(RVA = "0x1A74C4C", Offset = "0x1A74C4C", Length = "0x8")]
	[Token(Token = "0x6000032")]
	internal HierarchyNodeTypeHandlerBaseEnumerable(Hierarchy hierarchy) { }

	[Address(RVA = "0x1A74C54", Offset = "0x1A74C54", Length = "0x28")]
	[Token(Token = "0x6000033")]
	public Enumerator GetEnumerator() { }

}

