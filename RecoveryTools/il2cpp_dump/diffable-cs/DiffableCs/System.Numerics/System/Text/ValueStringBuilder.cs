namespace System.Text;

[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x200000D")]
internal struct ValueStringBuilder
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000020")]
	private Char[] _arrayToReturnToPool; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000021")]
	private Span<Char> _chars; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000022")]
	private int _pos; //Field offset: 0x18

	[Token(Token = "0x17000005")]
	public int Length
	{
		[Address(RVA = "0x1532AAC", Offset = "0x1532AAC", Length = "0x8")]
		[Token(Token = "0x600008A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x152D368", Offset = "0x152D368", Length = "0x10")]
	[Token(Token = "0x6000089")]
	public ValueStringBuilder(Span<Char> initialBuffer) { }

	[Address(RVA = "0x1532D18", Offset = "0x1532D18", Length = "0x7C")]
	[Token(Token = "0x600008E")]
	public void Append(char c) { }

	[Address(RVA = "0x1532E14", Offset = "0x1532E14", Length = "0xAC")]
	[Token(Token = "0x600008F")]
	public void Append(string s) { }

	[Address(RVA = "0x1531D5C", Offset = "0x1531D5C", Length = "0x228")]
	[Token(Token = "0x6000091")]
	public void Append(char c, int count) { }

	[Address(RVA = "0x1531C44", Offset = "0x1531C44", Length = "0x118")]
	[Token(Token = "0x6000092")]
	public void Append(Char* value, int length) { }

	[Address(RVA = "0x1532EC0", Offset = "0x1532EC0", Length = "0x164")]
	[Token(Token = "0x6000090")]
	private void AppendSlow(string s) { }

	[Address(RVA = "0x1533024", Offset = "0x1533024", Length = "0xF0")]
	[Token(Token = "0x6000093")]
	public Span<Char> AppendSpan(int length) { }

	[Address(RVA = "0x1533114", Offset = "0x1533114", Length = "0x300")]
	[Token(Token = "0x6000096")]
	public void Dispose() { }

	[Address(RVA = "0x1532AAC", Offset = "0x1532AAC", Length = "0x8")]
	[Token(Token = "0x600008A")]
	public int get_Length() { }

	[Address(RVA = "0x1532AB4", Offset = "0x1532AB4", Length = "0x264")]
	[Token(Token = "0x6000095")]
	private void Grow(int requiredAdditionalCapacity) { }

	[Address(RVA = "0x1532D94", Offset = "0x1532D94", Length = "0x80")]
	[Token(Token = "0x6000094")]
	private void GrowAndAppend(char c) { }

	[Address(RVA = "0x152D378", Offset = "0x152D378", Length = "0x258")]
	[Token(Token = "0x600008D")]
	public void Insert(int index, char value, int count) { }

	[Address(RVA = "0x152D6F8", Offset = "0x152D6F8", Length = "0x100")]
	[Token(Token = "0x600008B")]
	public virtual string ToString() { }

	[Address(RVA = "0x152D5D0", Offset = "0x152D5D0", Length = "0x128")]
	[Token(Token = "0x600008C")]
	public bool TryCopyTo(Span<Char> destination, out int charsWritten) { }

}

