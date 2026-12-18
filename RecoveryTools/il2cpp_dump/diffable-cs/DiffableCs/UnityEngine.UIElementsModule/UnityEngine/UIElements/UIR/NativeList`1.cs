namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200053E")]
internal class NativeList : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011DD")]
	private NativeArray<T> m_NativeArray; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011DE")]
	private int m_Count; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011DF")]
	private bool <disposed>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700098F")]
	public int Count
	{
		[Address(RVA = "0x102077C", Offset = "0x102077C", Length = "0x8")]
		[Token(Token = "0x600255F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000990")]
	protected private bool disposed
	{
		[Address(RVA = "0x1020784", Offset = "0x1020784", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002560")]
		 get { } //Length: 8
		[Address(RVA = "0x102078C", Offset = "0x102078C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002561")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1020528", Offset = "0x1020528", Length = "0xB0")]
	[Token(Token = "0x600255A")]
	public NativeList`1(int initialCapacity) { }

	[Address(RVA = "0x102069C", Offset = "0x102069C", Length = "0xB0")]
	[Token(Token = "0x600255C")]
	public void Add(NativeSlice<T> src) { }

	[Address(RVA = "0x102074C", Offset = "0x102074C", Length = "0x8")]
	[Token(Token = "0x600255D")]
	public void Clear() { }

	[Address(RVA = "0x1020794", Offset = "0x1020794", Length = "0x8C")]
	[Token(Token = "0x6002562")]
	public override void Dispose() { }

	[Address(RVA = "0x1020820", Offset = "0x1020820", Length = "0x3C")]
	[Token(Token = "0x6002563")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x10205D8", Offset = "0x10205D8", Length = "0xC4")]
	[Token(Token = "0x600255B")]
	private void Expand(int newLength) { }

	[Address(RVA = "0x102077C", Offset = "0x102077C", Length = "0x8")]
	[Token(Token = "0x600255F")]
	public int get_Count() { }

	[Address(RVA = "0x1020784", Offset = "0x1020784", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002560")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1020754", Offset = "0x1020754", Length = "0x28")]
	[Token(Token = "0x600255E")]
	public NativeSlice<T> GetSlice(int start, int length) { }

	[Address(RVA = "0x102078C", Offset = "0x102078C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002561")]
	private void set_disposed(bool value) { }

}

