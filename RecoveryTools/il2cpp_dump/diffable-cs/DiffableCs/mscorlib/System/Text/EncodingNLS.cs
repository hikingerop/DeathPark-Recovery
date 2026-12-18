namespace System.Text;

[Token(Token = "0x2000283")]
internal abstract class EncodingNLS : Encoding
{

	[Address(RVA = "0x114B36C", Offset = "0x114B36C", Length = "0x8")]
	[Token(Token = "0x600154A")]
	protected EncodingNLS(int codePage) { }

	[Address(RVA = "0x114B374", Offset = "0x114B374", Length = "0x188")]
	[Token(Token = "0x600154B")]
	public virtual int GetByteCount(Char[] chars, int index, int count) { }

	[Address(RVA = "0x114B4FC", Offset = "0x114B4FC", Length = "0x8C")]
	[Token(Token = "0x600154C")]
	public virtual int GetByteCount(string s) { }

	[Address(RVA = "0x114B588", Offset = "0x114B588", Length = "0xD0")]
	[Token(Token = "0x600154D")]
	public virtual int GetByteCount(Char* chars, int count) { }

	[Address(RVA = "0x114B658", Offset = "0x114B658", Length = "0x248")]
	[Token(Token = "0x600154E")]
	public virtual int GetBytes(string s, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x114B8A0", Offset = "0x114B8A0", Length = "0x274")]
	[Token(Token = "0x600154F")]
	public virtual int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x114BB14", Offset = "0x114BB14", Length = "0xF8")]
	[Token(Token = "0x6001550")]
	public virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount) { }

	[Address(RVA = "0x114BC0C", Offset = "0x114BC0C", Length = "0x188")]
	[Token(Token = "0x6001551")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x114BD94", Offset = "0x114BD94", Length = "0xD0")]
	[Token(Token = "0x6001552")]
	public virtual int GetCharCount(Byte* bytes, int count) { }

	[Address(RVA = "0x114BE64", Offset = "0x114BE64", Length = "0x278")]
	[Token(Token = "0x6001553")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x114C0DC", Offset = "0x114C0DC", Length = "0xF8")]
	[Token(Token = "0x6001554")]
	public virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount) { }

	[Address(RVA = "0x114C368", Offset = "0x114C368", Length = "0x5C")]
	[Token(Token = "0x6001556")]
	public virtual Decoder GetDecoder() { }

	[Address(RVA = "0x114C3C4", Offset = "0x114C3C4", Length = "0x5C")]
	[Token(Token = "0x6001557")]
	public virtual Encoder GetEncoder() { }

	[Address(RVA = "0x114C1D4", Offset = "0x114C1D4", Length = "0x194")]
	[Token(Token = "0x6001555")]
	public virtual string GetString(Byte[] bytes, int index, int count) { }

}

