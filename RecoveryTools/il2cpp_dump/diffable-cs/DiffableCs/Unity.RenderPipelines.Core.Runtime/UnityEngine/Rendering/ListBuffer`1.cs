namespace UnityEngine.Rendering;

[DefaultMember("Item")]
[Token(Token = "0x200004F")]
public struct ListBuffer
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000124")]
	private T* m_BufferPtr; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000125")]
	private int m_Capacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000126")]
	private Int32* m_CountPtr; //Field offset: 0x0

	[Token(Token = "0x17000038")]
	internal T* BufferPtr
	{
		[Address(RVA = "0x101089C", Offset = "0x101089C", Length = "0x8")]
		[Token(Token = "0x6000484")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700003A")]
	public int Capacity
	{
		[Address(RVA = "0x10108B0", Offset = "0x10108B0", Length = "0x8")]
		[Token(Token = "0x6000486")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000039")]
	public int Count
	{
		[Address(RVA = "0x10108A4", Offset = "0x10108A4", Length = "0xC")]
		[Token(Token = "0x6000485")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700003B")]
	public T Item
	{
		[Address(RVA = "0x10108C8", Offset = "0x10108C8", Length = "0x130")]
		[Token(Token = "0x6000488")]
		 get { } //Length: 304
	}

	[Address(RVA = "0x10108B8", Offset = "0x10108B8", Length = "0x10")]
	[Token(Token = "0x6000487")]
	public ListBuffer`1(T* bufferPtr, Int32* countPtr, int capacity) { }

	[Address(RVA = "0x1010B50", Offset = "0x1010B50", Length = "0xC0")]
	[Token(Token = "0x600048B")]
	public void CopyTo(T* dstBuffer, int startDstIndex, int copyCount) { }

	[Address(RVA = "0x101089C", Offset = "0x101089C", Length = "0x8")]
	[Token(Token = "0x6000484")]
	internal T* get_BufferPtr() { }

	[Address(RVA = "0x10108B0", Offset = "0x10108B0", Length = "0x8")]
	[Token(Token = "0x6000486")]
	public int get_Capacity() { }

	[Address(RVA = "0x10108A4", Offset = "0x10108A4", Length = "0xC")]
	[Token(Token = "0x6000485")]
	public int get_Count() { }

	[Address(RVA = "0x10108C8", Offset = "0x10108C8", Length = "0x130")]
	[Token(Token = "0x6000488")]
	public T get_Item(in int index) { }

	[Address(RVA = "0x10109F8", Offset = "0x10109F8", Length = "0x54")]
	[Token(Token = "0x6000489")]
	public T GetUnchecked(in int index) { }

	[Address(RVA = "0x1010A4C", Offset = "0x1010A4C", Length = "0x104")]
	[Token(Token = "0x600048A")]
	public bool TryAdd(in T value) { }

	[Address(RVA = "0x1010D94", Offset = "0x1010D94", Length = "0x124")]
	[Token(Token = "0x600048D")]
	public bool TryCopyFrom(T* srcPtr, int count) { }

	[Address(RVA = "0x1010C10", Offset = "0x1010C10", Length = "0x184")]
	[Token(Token = "0x600048C")]
	public bool TryCopyTo(ListBuffer<T> other) { }

}

