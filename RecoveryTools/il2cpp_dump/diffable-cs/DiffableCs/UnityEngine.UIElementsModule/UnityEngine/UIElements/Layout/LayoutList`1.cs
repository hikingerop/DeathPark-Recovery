namespace UnityEngine.UIElements.Layout;

[DefaultMember("Item")]
[Token(Token = "0x20005AC")]
internal struct LayoutList : IDisposable
{
	[Token(Token = "0x20005AD")]
	private struct Data
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001475")]
		public int Capacity; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001476")]
		public int Count; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001477")]
		public T* Values; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001473")]
	private readonly Allocator m_Allocator; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001474")]
	private Data<T>* m_Data; //Field offset: 0x0

	[Token(Token = "0x17000A23")]
	public int Count
	{
		[Address(RVA = "0x100CAB8", Offset = "0x100CAB8", Length = "0x18")]
		[Token(Token = "0x60027AE")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000A24")]
	public bool IsCreated
	{
		[Address(RVA = "0x100CAD0", Offset = "0x100CAD0", Length = "0x10")]
		[Token(Token = "0x60027AF")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000A25")]
	public T Item
	{
		[Address(RVA = "0x100CAE0", Offset = "0x100CAE0", Length = "0x98")]
		[Token(Token = "0x60027B0")]
		 get { } //Length: 152
	}

	[Address(RVA = "0x100CB78", Offset = "0x100CB78", Length = "0xC")]
	[Token(Token = "0x60027B1")]
	public LayoutList`1() { }

	[Address(RVA = "0x100CB84", Offset = "0x100CB84", Length = "0x140")]
	[Token(Token = "0x60027B2")]
	public LayoutList`1(int initialCapacity, Allocator allocator) { }

	[Address(RVA = "0x100CCC4", Offset = "0x100CCC4", Length = "0x44")]
	[Token(Token = "0x60027B3")]
	public override void Dispose() { }

	[Address(RVA = "0x100D02C", Offset = "0x100D02C", Length = "0x64")]
	[Token(Token = "0x60027B7")]
	private void EnsureCapacity(int capacity) { }

	[Address(RVA = "0x100CAB8", Offset = "0x100CAB8", Length = "0x18")]
	[Token(Token = "0x60027AE")]
	public int get_Count() { }

	[Address(RVA = "0x100CAD0", Offset = "0x100CAD0", Length = "0x10")]
	[Token(Token = "0x60027AF")]
	public bool get_IsCreated() { }

	[Address(RVA = "0x100CAE0", Offset = "0x100CAE0", Length = "0x98")]
	[Token(Token = "0x60027B0")]
	public T get_Item(int index) { }

	[Address(RVA = "0x100CFE0", Offset = "0x100CFE0", Length = "0x4C")]
	[Token(Token = "0x60027B6")]
	private void IncreaseCapacity() { }

	[Address(RVA = "0x100CD08", Offset = "0x100CD08", Length = "0x1B8")]
	[Token(Token = "0x60027B4")]
	public void Insert(int index, T value) { }

	[Address(RVA = "0x100CEC0", Offset = "0x100CEC0", Length = "0x120")]
	[Token(Token = "0x60027B5")]
	public void RemoveAt(int index) { }

	[Address(RVA = "0x100D1A4", Offset = "0x100D1A4", Length = "0xEC")]
	[Token(Token = "0x60027B9")]
	private static Void* ResizeArray(Void* fromPtr, long fromCount, long toCount, long size, int align, Allocator allocator) { }

	[Address(RVA = "0x100D090", Offset = "0x100D090", Length = "0x114")]
	[Token(Token = "0x60027B8")]
	private void ResizeCapacity(int capacity) { }

}

