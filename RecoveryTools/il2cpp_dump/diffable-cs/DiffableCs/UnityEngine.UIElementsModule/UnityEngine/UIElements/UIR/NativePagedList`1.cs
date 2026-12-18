namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200053F")]
internal class NativePagedList : IDisposable
{
	[Token(Token = "0x2000540")]
	internal struct Enumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011E8")]
		private NativePagedList<T> m_NativePagedList; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011E9")]
		private NativeArray<T> m_CurrentPage; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011EA")]
		private int m_IndexInCurrentPage; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011EB")]
		private int m_IndexOfCurrentPage; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011EC")]
		private int m_CountInCurrentPage; //Field offset: 0x0

		[Address(RVA = "0xFD64CC", Offset = "0xFD64CC", Length = "0x184")]
		[Token(Token = "0x600256E")]
		public Enumerator(NativePagedList<T> nativePagedList, int offset) { }

		[Address(RVA = "0xFD6664", Offset = "0xFD6664", Length = "0x2EC")]
		[Token(Token = "0x6002570")]
		public T GetNext() { }

		[Address(RVA = "0xFD6650", Offset = "0xFD6650", Length = "0x14")]
		[Token(Token = "0x600256F")]
		public bool HasNext() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011E0")]
	private readonly int k_PoolCapacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011E1")]
	private List<NativeArray`1<T>> m_Pages; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011E2")]
	private NativeArray<T> m_LastPage; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011E3")]
	private int m_CountInLastPage; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011E4")]
	private Allocator m_FirstPageAllocator; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011E5")]
	private Allocator m_OtherPagesAllocator; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011E6")]
	private List<NativeSlice`1<T>> m_Enumerator; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011E7")]
	private bool <disposed>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000991")]
	protected private bool disposed
	{
		[Address(RVA = "0x1020E28", Offset = "0x1020E28", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600256A")]
		 get { } //Length: 8
		[Address(RVA = "0x1020E30", Offset = "0x1020E30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600256B")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x102085C", Offset = "0x102085C", Length = "0x128")]
	[Token(Token = "0x6002564")]
	public NativePagedList`1(int poolCapacity, Allocator firstPageAllocator = 4, Allocator otherPagesAllocator = 4) { }

	[Address(RVA = "0x1020984", Offset = "0x1020984", Length = "0x184")]
	[Token(Token = "0x6002565")]
	public void Add(ref T data) { }

	[Address(RVA = "0x1020B08", Offset = "0x1020B08", Length = "0x10")]
	[Token(Token = "0x6002566")]
	public void Add(T data) { }

	[Address(RVA = "0x1020E38", Offset = "0x1020E38", Length = "0x7C")]
	[Token(Token = "0x600256C")]
	public override void Dispose() { }

	[Address(RVA = "0x1020EB4", Offset = "0x1020EB4", Length = "0xF4")]
	[Token(Token = "0x600256D")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x1020E28", Offset = "0x1020E28", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600256A")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1020C70", Offset = "0x1020C70", Length = "0x80")]
	[Token(Token = "0x6002568")]
	public int GetCount() { }

	[Address(RVA = "0x1020B18", Offset = "0x1020B18", Length = "0x158")]
	[Token(Token = "0x6002567")]
	public List<NativeSlice`1<T>> GetPages() { }

	[Address(RVA = "0x1020CF0", Offset = "0x1020CF0", Length = "0x138")]
	[Token(Token = "0x6002569")]
	public void Reset() { }

	[Address(RVA = "0x1020E30", Offset = "0x1020E30", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600256B")]
	private void set_disposed(bool value) { }

}

