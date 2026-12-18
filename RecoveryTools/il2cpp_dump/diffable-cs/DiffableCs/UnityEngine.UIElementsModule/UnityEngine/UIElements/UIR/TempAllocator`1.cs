namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000559")]
internal class TempAllocator : IDisposable
{
	[Token(Token = "0x200055A")]
	private struct Page
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40012B8")]
		public NativeArray<T> array; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40012B9")]
		public int used; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012B2")]
	private readonly int m_ExcessMinCapacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012B3")]
	private readonly int m_ExcessMaxCapacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012B4")]
	private Page<T> m_Pool; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012B5")]
	private List<Page<T>> m_Excess; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012B6")]
	private int m_NextExcessSize; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012B7")]
	private bool <disposed>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170009B4")]
	protected private bool disposed
	{
		[Address(RVA = "0x1063328", Offset = "0x1063328", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002617")]
		 get { } //Length: 8
		[Address(RVA = "0x1063330", Offset = "0x1063330", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002618")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x10631FC", Offset = "0x10631FC", Length = "0x12C")]
	[Token(Token = "0x6002616")]
	public TempAllocator`1(int poolCapacity, int excessMinCapacity, int excessMaxCapacity) { }

	[Address(RVA = "0x106342C", Offset = "0x106342C", Length = "0x30")]
	[Token(Token = "0x600261B")]
	public NativeSlice<T> Alloc(int count) { }

	[Address(RVA = "0x1063338", Offset = "0x1063338", Length = "0x7C")]
	[Token(Token = "0x6002619")]
	public override void Dispose() { }

	[Address(RVA = "0x10633B4", Offset = "0x10633B4", Length = "0x78")]
	[Token(Token = "0x600261A")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x106345C", Offset = "0x106345C", Length = "0x278")]
	[Token(Token = "0x600261C")]
	private NativeSlice<T> DoAlloc(int count) { }

	[Address(RVA = "0x1063328", Offset = "0x1063328", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002617")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1063700", Offset = "0x1063700", Length = "0x1F8")]
	[Token(Token = "0x600261E")]
	private void ReleaseExcess() { }

	[Address(RVA = "0x10636D4", Offset = "0x10636D4", Length = "0x2C")]
	[Token(Token = "0x600261D")]
	public void Reset() { }

	[Address(RVA = "0x1063330", Offset = "0x1063330", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002618")]
	private void set_disposed(bool value) { }

}

