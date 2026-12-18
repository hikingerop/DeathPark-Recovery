namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}, IsEmpty = {IsEmpty}")]
[DebuggerTypeProxy(typeof(UnsafeListTDebugView`1))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
[Token(Token = "0x2000046")]
public struct UnsafeList : IDisposable, INativeList<T>, IIndexable<T>, IEnumerable<T>, IEnumerable
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x400009C")]
	public T* Ptr; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400009D")]
	public int m_length; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400009E")]
	public int m_capacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400009F")]
	public AllocatorHandle Allocator; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A0")]
	private readonly int padding; //Field offset: 0x0

	[Token(Token = "0x17000017")]
	public override int Capacity
	{
		[Address(RVA = "0x107F924", Offset = "0x107F924", Length = "0x8")]
		[IsReadOnly]
		[Token(Token = "0x6000084")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public bool IsCreated
	{
		[Address(RVA = "0x107FC18", Offset = "0x107FC18", Length = "0x10")]
		[IsReadOnly]
		[Token(Token = "0x600008B")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000018")]
	public override T Item
	{
		[Address(RVA = "0x107F92C", Offset = "0x107F92C", Length = "0x5C")]
		[Token(Token = "0x6000085")]
		 get { } //Length: 92
		[Address(RVA = "0x107F988", Offset = "0x107F988", Length = "0xA4")]
		[Token(Token = "0x6000086")]
		 set { } //Length: 164
	}

	[Token(Token = "0x17000016")]
	public override int Length
	{
		[Address(RVA = "0x107F91C", Offset = "0x107F91C", Length = "0x8")]
		[IsReadOnly]
		[Token(Token = "0x6000083")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x107FA7C", Offset = "0x107FA7C", Length = "0xE8")]
	[Token(Token = "0x6000088")]
	public UnsafeList`1(int initialCapacity, AllocatorHandle allocator, NativeArrayOptions options = 0) { }

	[Address(RVA = "0x107FE44", Offset = "0x107FE44", Length = "0x140")]
	[Token(Token = "0x6000092")]
	public void Add(in T value) { }

	[Address(RVA = "0x107FD00", Offset = "0x107FD00", Length = "0x8")]
	[Token(Token = "0x600008D")]
	public override void Clear() { }

	[Address(RVA = "0xEEFC48", Offset = "0xEEFC48", Length = "0x17C")]
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(AllocatorHandle)})]
	[Token(Token = "0x6000089")]
	internal static UnsafeList<T>* Create(int initialCapacity, ref U allocator, NativeArrayOptions options) { }

	[Address(RVA = "0x107FB64", Offset = "0x107FB64", Length = "0xB4")]
	[Token(Token = "0x600008A")]
	public static void Destroy(UnsafeList<T>* listData) { }

	[Address(RVA = "0x107FC28", Offset = "0x107FC28", Length = "0xD8")]
	[Token(Token = "0x600008C")]
	public override void Dispose() { }

	[Address(RVA = "0x107FA2C", Offset = "0x107FA2C", Length = "0x50")]
	[Token(Token = "0x6000087")]
	public override T ElementAt(int index) { }

	[Address(RVA = "0x107F924", Offset = "0x107F924", Length = "0x8")]
	[IsReadOnly]
	[Token(Token = "0x6000084")]
	public override int get_Capacity() { }

	[Address(RVA = "0x107FC18", Offset = "0x107FC18", Length = "0x10")]
	[IsReadOnly]
	[Token(Token = "0x600008B")]
	public bool get_IsCreated() { }

	[Address(RVA = "0x107F92C", Offset = "0x107F92C", Length = "0x5C")]
	[Token(Token = "0x6000085")]
	public override T get_Item(int index) { }

	[Address(RVA = "0x107F91C", Offset = "0x107F91C", Length = "0x8")]
	[IsReadOnly]
	[Token(Token = "0x6000083")]
	public override int get_Length() { }

	[Address(RVA = "0x107FD08", Offset = "0x107FD08", Length = "0xF0")]
	[Token(Token = "0x600008E")]
	public void Resize(int length, NativeArrayOptions options = 0) { }

	[Address(RVA = "0xEEFDC4", Offset = "0xEEFDC4", Length = "0x1A0")]
	[Token(Token = "0x600008F")]
	private void ResizeExact(ref U allocator, int newCapacity) { }

	[Address(RVA = "0x107F988", Offset = "0x107F988", Length = "0xA4")]
	[Token(Token = "0x6000086")]
	public override void set_Item(int index, T value) { }

	[Address(RVA = "0xEEFF64", Offset = "0xEEFF64", Length = "0xDC")]
	[Token(Token = "0x6000090")]
	private void SetCapacity(ref U allocator, int capacity) { }

	[Address(RVA = "0x107FDF8", Offset = "0x107FDF8", Length = "0x4C")]
	[Token(Token = "0x6000091")]
	public void SetCapacity(int capacity) { }

	[Address(RVA = "0x107FFB8", Offset = "0x107FFB8", Length = "0x34")]
	[Token(Token = "0x6000094")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x107FF84", Offset = "0x107FF84", Length = "0x34")]
	[Token(Token = "0x6000093")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

