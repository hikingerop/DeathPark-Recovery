namespace System.Text;

[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x2000296")]
internal struct ValueStringBuilder
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B2C")]
	private Char[] _arrayToReturnToPool; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B2D")]
	private Span<Char> _chars; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B2E")]
	private int _pos; //Field offset: 0x18

	[Token(Token = "0x17000233")]
	public char Item
	{
		[Address(RVA = "0x115C03C", Offset = "0x115C03C", Length = "0x20")]
		[Token(Token = "0x6001644")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000232")]
	public int Length
	{
		[Address(RVA = "0x115C034", Offset = "0x115C034", Length = "0x8")]
		[Token(Token = "0x6001643")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x115C024", Offset = "0x115C024", Length = "0x10")]
	[Token(Token = "0x6001642")]
	public ValueStringBuilder(Span<Char> initialBuffer) { }

	[Address(RVA = "0x115C284", Offset = "0x115C284", Length = "0x7C")]
	[Token(Token = "0x6001647")]
	public void Append(char c) { }

	[Address(RVA = "0x115C380", Offset = "0x115C380", Length = "0xAC")]
	[Token(Token = "0x6001648")]
	public void Append(string s) { }

	[Address(RVA = "0x115C7F4", Offset = "0x115C7F4", Length = "0x228")]
	[Token(Token = "0x600164A")]
	public void Append(char c, int count) { }

	[Address(RVA = "0x115CA1C", Offset = "0x115CA1C", Length = "0x118")]
	[Token(Token = "0x600164B")]
	public void Append(Char* value, int length) { }

	[Address(RVA = "0x115C42C", Offset = "0x115C42C", Length = "0x164")]
	[Token(Token = "0x6001649")]
	private void AppendSlow(string s) { }

	[Address(RVA = "0x115CB34", Offset = "0x115CB34", Length = "0xF0")]
	[Token(Token = "0x600164C")]
	public Span<Char> AppendSpan(int length) { }

	[Address(RVA = "0x115CC24", Offset = "0x115CC24", Length = "0x108")]
	[Token(Token = "0x600164F")]
	public void Dispose() { }

	[Address(RVA = "0x115C03C", Offset = "0x115C03C", Length = "0x20")]
	[Token(Token = "0x6001644")]
	public char get_Item(int index) { }

	[Address(RVA = "0x115C034", Offset = "0x115C034", Length = "0x8")]
	[Token(Token = "0x6001643")]
	public int get_Length() { }

	[Address(RVA = "0x115C590", Offset = "0x115C590", Length = "0x264")]
	[Token(Token = "0x600164E")]
	private void Grow(int requiredAdditionalCapacity) { }

	[Address(RVA = "0x115C300", Offset = "0x115C300", Length = "0x80")]
	[Token(Token = "0x600164D")]
	private void GrowAndAppend(char c) { }

	[Address(RVA = "0x115C05C", Offset = "0x115C05C", Length = "0x100")]
	[Token(Token = "0x6001645")]
	public virtual string ToString() { }

	[Address(RVA = "0x115C15C", Offset = "0x115C15C", Length = "0x128")]
	[Token(Token = "0x6001646")]
	public bool TryCopyTo(Span<Char> destination, out int charsWritten) { }

}

