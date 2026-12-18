namespace Unity.Collections;

[DebuggerDisplay("Length = {m_ListData == null ? default : m_ListData->Length}, Capacity = {m_ListData == null ? default : m_ListData->Capacity}")]
[DebuggerTypeProxy(typeof(NativeListDebugView`1))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
[NativeContainer]
[Token(Token = "0x2000025")]
public struct NativeList : IDisposable, INativeList<T>, IIndexable<T>, IEnumerable<T>, IEnumerable
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x400005F")]
	internal UnsafeList<T>* m_ListData; //Field offset: 0x0

	[Token(Token = "0x1700000F")]
	public bool IsCreated
	{
		[Address(RVA = "0x1020318", Offset = "0x1020318", Length = "0x10")]
		[IsReadOnly]
		[Token(Token = "0x6000050")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700000D")]
	public override T Item
	{
		[Address(RVA = "0x101FFC8", Offset = "0x101FFC8", Length = "0x110")]
		[Token(Token = "0x600004B")]
		 get { } //Length: 272
		[Address(RVA = "0x10200D8", Offset = "0x10200D8", Length = "0x168")]
		[Token(Token = "0x600004C")]
		 set { } //Length: 360
	}

	[Token(Token = "0x1700000E")]
	public override int Length
	{
		[Address(RVA = "0x10202A8", Offset = "0x10202A8", Length = "0x2C")]
		[IsReadOnly]
		[Token(Token = "0x600004E")]
		 get { } //Length: 44
	}

	[Address(RVA = "0x101FF7C", Offset = "0x101FF7C", Length = "0x4C")]
	[Token(Token = "0x6000049")]
	public NativeList`1(int initialCapacity, AllocatorHandle allocator) { }

	[Address(RVA = "0x10202D4", Offset = "0x10202D4", Length = "0x44")]
	[Token(Token = "0x600004F")]
	public void Add(in T value) { }

	[Address(RVA = "0x10203C0", Offset = "0x10203C0", Length = "0x68")]
	[Token(Token = "0x6000053")]
	public NativeArray<T> AsArray() { }

	[Address(RVA = "0x102038C", Offset = "0x102038C", Length = "0x34")]
	[Token(Token = "0x6000052")]
	public override void Clear() { }

	[Address(RVA = "0x1020328", Offset = "0x1020328", Length = "0x64")]
	[Token(Token = "0x6000051")]
	public override void Dispose() { }

	[Address(RVA = "0x1020240", Offset = "0x1020240", Length = "0x68")]
	[Token(Token = "0x600004D")]
	public override T ElementAt(int index) { }

	[Address(RVA = "0x1020318", Offset = "0x1020318", Length = "0x10")]
	[IsReadOnly]
	[Token(Token = "0x6000050")]
	public bool get_IsCreated() { }

	[Address(RVA = "0x101FFC8", Offset = "0x101FFC8", Length = "0x110")]
	[Token(Token = "0x600004B")]
	public override T get_Item(int index) { }

	[Address(RVA = "0x10202A8", Offset = "0x10202A8", Length = "0x2C")]
	[IsReadOnly]
	[Token(Token = "0x600004E")]
	public override int get_Length() { }

	[Address(RVA = "0xEED83C", Offset = "0xEED83C", Length = "0x58")]
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(AllocatorHandle)})]
	[Token(Token = "0x600004A")]
	internal void Initialize(int initialCapacity, ref U allocator) { }

	[Address(RVA = "0x1020490", Offset = "0x1020490", Length = "0x4C")]
	[Token(Token = "0x6000056")]
	public void Resize(int length, NativeArrayOptions options) { }

	[Address(RVA = "0x10204DC", Offset = "0x10204DC", Length = "0x4C")]
	[Token(Token = "0x6000057")]
	public void ResizeUninitialized(int length) { }

	[Address(RVA = "0x10200D8", Offset = "0x10200D8", Length = "0x168")]
	[Token(Token = "0x600004C")]
	public override void set_Item(int index, T value) { }

	[Address(RVA = "0x102045C", Offset = "0x102045C", Length = "0x34")]
	[Token(Token = "0x6000055")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x1020428", Offset = "0x1020428", Length = "0x34")]
	[Token(Token = "0x6000054")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

