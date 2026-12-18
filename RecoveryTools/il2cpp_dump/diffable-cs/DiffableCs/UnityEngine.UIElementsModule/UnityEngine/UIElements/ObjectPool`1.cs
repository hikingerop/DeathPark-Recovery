namespace UnityEngine.UIElements;

[Token(Token = "0x2000284")]
internal class ObjectPool
{
	[CompilerGenerated]
	[Token(Token = "0x2000285")]
	private sealed class <>c
	{
		[Token(Token = "0x40009FC")]
		public static readonly <>c<T> <>9; //Field offset: 0x0
		[Token(Token = "0x40009FD")]
		public static Func<T> <>9__6_0; //Field offset: 0x0

		[Address(RVA = "0xF67CD0", Offset = "0xF67CD0", Length = "0xD8")]
		[Token(Token = "0x6001162")]
		private static <>c() { }

		[Address(RVA = "0xF67DA8", Offset = "0xF67DA8", Length = "0x8")]
		[Token(Token = "0x6001163")]
		public <>c() { }

		[Address(RVA = "0xF67DB0", Offset = "0xF67DB0", Length = "0x8C")]
		[Token(Token = "0x6001164")]
		internal T <.ctor>b__6_0() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009F9")]
	private readonly Stack<T> m_Stack; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009FA")]
	private int m_MaxSize; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009FB")]
	internal Func<T> CreateFunc; //Field offset: 0x0

	[Token(Token = "0x17000338")]
	public int maxSize
	{
		[Address(RVA = "0x1027B24", Offset = "0x1027B24", Length = "0x8")]
		[Token(Token = "0x600115C")]
		 get { } //Length: 8
		[Address(RVA = "0x1027B2C", Offset = "0x1027B2C", Length = "0x118")]
		[Token(Token = "0x600115D")]
		 set { } //Length: 280
	}

	[Address(RVA = "0x1027C44", Offset = "0x1027C44", Length = "0x1BC")]
	[Token(Token = "0x600115E")]
	public ObjectPool`1(Func<T> CreateFunc, int maxSize = 100) { }

	[Address(RVA = "0x1027E18", Offset = "0x1027E18", Length = "0x130")]
	[Token(Token = "0x6001160")]
	public T Get() { }

	[Address(RVA = "0x1027B24", Offset = "0x1027B24", Length = "0x8")]
	[Token(Token = "0x600115C")]
	public int get_maxSize() { }

	[Address(RVA = "0x1027F48", Offset = "0x1027F48", Length = "0x1E4")]
	[Token(Token = "0x6001161")]
	public void Release(T element) { }

	[Address(RVA = "0x1027B2C", Offset = "0x1027B2C", Length = "0x118")]
	[Token(Token = "0x600115D")]
	public void set_maxSize(int value) { }

	[Address(RVA = "0x1027E00", Offset = "0x1027E00", Length = "0x18")]
	[Token(Token = "0x600115F")]
	public int Size() { }

}

