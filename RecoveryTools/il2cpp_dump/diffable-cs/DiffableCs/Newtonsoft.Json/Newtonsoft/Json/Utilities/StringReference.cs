namespace Newtonsoft.Json.Utilities;

[DefaultMember("Item")]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000090")]
internal struct StringReference
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000245")]
	private readonly Char[] _chars; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000246")]
	private readonly int _startIndex; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000247")]
	private readonly int _length; //Field offset: 0xC

	[Token(Token = "0x1700008E")]
	public Char[] Chars
	{
		[Address(RVA = "0x134A548", Offset = "0x134A548", Length = "0x8")]
		[Token(Token = "0x60003B1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008D")]
	public char Item
	{
		[Address(RVA = "0x133B94C", Offset = "0x133B94C", Length = "0x30")]
		[Token(Token = "0x60003B0")]
		 get { } //Length: 48
	}

	[Token(Token = "0x17000090")]
	public int Length
	{
		[Address(RVA = "0x134A558", Offset = "0x134A558", Length = "0x8")]
		[Token(Token = "0x60003B3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008F")]
	public int StartIndex
	{
		[Address(RVA = "0x134A550", Offset = "0x134A550", Length = "0x8")]
		[Token(Token = "0x60003B2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x133C030", Offset = "0x133C030", Length = "0xC")]
	[Token(Token = "0x60003B4")]
	public StringReference(Char[] chars, int startIndex, int length) { }

	[Address(RVA = "0x134A548", Offset = "0x134A548", Length = "0x8")]
	[Token(Token = "0x60003B1")]
	public Char[] get_Chars() { }

	[Address(RVA = "0x133B94C", Offset = "0x133B94C", Length = "0x30")]
	[Token(Token = "0x60003B0")]
	public char get_Item(int i) { }

	[Address(RVA = "0x134A558", Offset = "0x134A558", Length = "0x8")]
	[Token(Token = "0x60003B3")]
	public int get_Length() { }

	[Address(RVA = "0x134A550", Offset = "0x134A550", Length = "0x8")]
	[Token(Token = "0x60003B2")]
	public int get_StartIndex() { }

	[Address(RVA = "0x133BC74", Offset = "0x133BC74", Length = "0x18")]
	[Token(Token = "0x60003B5")]
	public virtual string ToString() { }

}

