namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200051F")]
internal class EntryPreProcessor
{
	[Token(Token = "0x2000520")]
	internal struct AllocSize
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40010E3")]
		public int vertexCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40010E4")]
		public int indexCount; //Field offset: 0x4

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010DB")]
	private int m_ChildrenIndex; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010DC")]
	private List<AllocSize> m_Allocs; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010DD")]
	private List<AllocSize> m_HeadAllocs; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40010DE")]
	private List<AllocSize> m_TailAllocs; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40010DF")]
	private List<Entry> m_FlattenedEntries; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40010E0")]
	private AllocSize m_Pending; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40010E1")]
	private Stack<AllocSize> m_Mask; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40010E2")]
	private bool m_IsPushingMask; //Field offset: 0x48

	[Token(Token = "0x1700097A")]
	public int childrenIndex
	{
		[Address(RVA = "0x1BCA204", Offset = "0x1BCA204", Length = "0x8")]
		[Token(Token = "0x60024AF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700097D")]
	public List<Entry> flattenedEntries
	{
		[Address(RVA = "0x1BCA21C", Offset = "0x1BCA21C", Length = "0x8")]
		[Token(Token = "0x60024B2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700097B")]
	public List<AllocSize> headAllocs
	{
		[Address(RVA = "0x1BCA20C", Offset = "0x1BCA20C", Length = "0x8")]
		[Token(Token = "0x60024B0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700097C")]
	public List<AllocSize> tailAllocs
	{
		[Address(RVA = "0x1BCA214", Offset = "0x1BCA214", Length = "0x8")]
		[Token(Token = "0x60024B1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1BCA9E8", Offset = "0x1BCA9E8", Length = "0x134")]
	[Token(Token = "0x60024B8")]
	public EntryPreProcessor() { }

	[Address(RVA = "0x1BCA84C", Offset = "0x1BCA84C", Length = "0x12C")]
	[Token(Token = "0x60024B6")]
	private void Add(int vertexCount, int indexCount) { }

	[Address(RVA = "0x1BCA7B0", Offset = "0x1BCA7B0", Length = "0x9C")]
	[Token(Token = "0x60024B4")]
	public void ClearReferences() { }

	[Address(RVA = "0x1BCA454", Offset = "0x1BCA454", Length = "0x35C")]
	[Token(Token = "0x60024B5")]
	private void DoEvaluate(Entry entry) { }

	[Address(RVA = "0x1BCA978", Offset = "0x1BCA978", Length = "0x70")]
	[Token(Token = "0x60024B7")]
	private void Flush() { }

	[Address(RVA = "0x1BCA204", Offset = "0x1BCA204", Length = "0x8")]
	[Token(Token = "0x60024AF")]
	public int get_childrenIndex() { }

	[Address(RVA = "0x1BCA21C", Offset = "0x1BCA21C", Length = "0x8")]
	[Token(Token = "0x60024B2")]
	public List<Entry> get_flattenedEntries() { }

	[Address(RVA = "0x1BCA20C", Offset = "0x1BCA20C", Length = "0x8")]
	[Token(Token = "0x60024B0")]
	public List<AllocSize> get_headAllocs() { }

	[Address(RVA = "0x1BCA214", Offset = "0x1BCA214", Length = "0x8")]
	[Token(Token = "0x60024B1")]
	public List<AllocSize> get_tailAllocs() { }

	[Address(RVA = "0x1BCA224", Offset = "0x1BCA224", Length = "0x230")]
	[Token(Token = "0x60024B3")]
	public void PreProcess(Entry root) { }

}

