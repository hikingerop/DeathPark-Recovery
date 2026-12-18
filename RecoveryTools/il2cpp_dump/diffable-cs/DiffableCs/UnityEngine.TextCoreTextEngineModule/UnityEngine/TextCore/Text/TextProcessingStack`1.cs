namespace UnityEngine.TextCore.Text;

[DebuggerDisplay("Item count = {m_Count}")]
[Token(Token = "0x2000065")]
internal struct TextProcessingStack
{
	[Token(Token = "0x400042C")]
	private const int k_DefaultCapacity = 4; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000426")]
	public T[] itemStack; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000427")]
	public int index; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000428")]
	private T m_DefaultItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000429")]
	private int m_Capacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400042A")]
	private int m_RolloverSize; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400042B")]
	private int m_Count; //Field offset: 0x0

	[Token(Token = "0x17000074")]
	public int Count
	{
		[Address(RVA = "0x106D1F0", Offset = "0x106D1F0", Length = "0x48")]
		[Token(Token = "0x60002D5")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000075")]
	public T current
	{
		[Address(RVA = "0x106D238", Offset = "0x106D238", Length = "0x1F8")]
		[Token(Token = "0x60002D6")]
		 get { } //Length: 504
	}

	[Address(RVA = "0x106CBEC", Offset = "0x106CBEC", Length = "0x1D8")]
	[Token(Token = "0x60002D2")]
	public TextProcessingStack`1(T[] stack) { }

	[Address(RVA = "0x106CDC4", Offset = "0x106CDC4", Length = "0x214")]
	[Token(Token = "0x60002D3")]
	public TextProcessingStack`1(int capacity) { }

	[Address(RVA = "0x106CFD8", Offset = "0x106CFD8", Length = "0x218")]
	[Token(Token = "0x60002D4")]
	public TextProcessingStack`1(int capacity, int rolloverSize) { }

	[Address(RVA = "0x106D98C", Offset = "0x106D98C", Length = "0x248")]
	[Token(Token = "0x60002DA")]
	public void Add(T item) { }

	[Address(RVA = "0x106D5F8", Offset = "0x106D5F8", Length = "0xA0")]
	[Token(Token = "0x60002D8")]
	public void Clear() { }

	[Address(RVA = "0x106ED3C", Offset = "0x106ED3C", Length = "0x1F8")]
	[Token(Token = "0x60002DF")]
	public T CurrentItem() { }

	[Address(RVA = "0x106D1F0", Offset = "0x106D1F0", Length = "0x48")]
	[Token(Token = "0x60002D5")]
	public int get_Count() { }

	[Address(RVA = "0x106D238", Offset = "0x106D238", Length = "0x1F8")]
	[Token(Token = "0x60002D6")]
	public T get_current() { }

	[Address(RVA = "0x106EB50", Offset = "0x106EB50", Length = "0x1EC")]
	[Token(Token = "0x60002DE")]
	public T Peek() { }

	[Address(RVA = "0x106E53C", Offset = "0x106E53C", Length = "0x614")]
	[Token(Token = "0x60002DD")]
	public T Pop() { }

	[Address(RVA = "0x106DF40", Offset = "0x106DF40", Length = "0x5FC")]
	[Token(Token = "0x60002DC")]
	public void Push(T item) { }

	[Address(RVA = "0x106DBD4", Offset = "0x106DBD4", Length = "0x36C")]
	[Token(Token = "0x60002DB")]
	public T Remove() { }

	[Address(RVA = "0x106D430", Offset = "0x106D430", Length = "0x1C8")]
	[Token(Token = "0x60002D7")]
	internal static void SetDefault(TextProcessingStack<T>[] stack, T item) { }

	[Address(RVA = "0x106D698", Offset = "0x106D698", Length = "0x2F4")]
	[Token(Token = "0x60002D9")]
	public void SetDefault(T item) { }

}

