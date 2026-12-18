namespace System.Xml;

[Token(Token = "0x20000D0")]
internal class Ucs4Encoding : Encoding
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000571")]
	internal Ucs4Decoder ucs4Decoder; //Field offset: 0x38

	[Token(Token = "0x170002CF")]
	public virtual int CodePage
	{
		[Address(RVA = "0x1658CD4", Offset = "0x1658CD4", Length = "0x8")]
		[Token(Token = "0x6000B22")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002D2")]
	internal static Encoding UCS4_2143
	{
		[Address(RVA = "0x1658E44", Offset = "0x1658E44", Length = "0x50")]
		[Token(Token = "0x6000B26")]
		internal get { } //Length: 80
	}

	[Token(Token = "0x170002D3")]
	internal static Encoding UCS4_3412
	{
		[Address(RVA = "0x1658EF4", Offset = "0x1658EF4", Length = "0x50")]
		[Token(Token = "0x6000B27")]
		internal get { } //Length: 80
	}

	[Token(Token = "0x170002D1")]
	internal static Encoding UCS4_Bigendian
	{
		[Address(RVA = "0x1658D94", Offset = "0x1658D94", Length = "0x50")]
		[Token(Token = "0x6000B25")]
		internal get { } //Length: 80
	}

	[Token(Token = "0x170002D0")]
	internal static Encoding UCS4_Littleendian
	{
		[Address(RVA = "0x1658CE4", Offset = "0x1658CE4", Length = "0x50")]
		[Token(Token = "0x6000B24")]
		internal get { } //Length: 80
	}

	[Token(Token = "0x170002CE")]
	public virtual string WebName
	{
		[Address(RVA = "0x1658BF4", Offset = "0x1658BF4", Length = "0xC")]
		[Token(Token = "0x6000B19")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x1658FA4", Offset = "0x1658FA4", Length = "0x8")]
	[Token(Token = "0x6000B28")]
	public Ucs4Encoding() { }

	[Address(RVA = "0x1658CD4", Offset = "0x1658CD4", Length = "0x8")]
	[Token(Token = "0x6000B22")]
	public virtual int get_CodePage() { }

	[Address(RVA = "0x1658E44", Offset = "0x1658E44", Length = "0x50")]
	[Token(Token = "0x6000B26")]
	internal static Encoding get_UCS4_2143() { }

	[Address(RVA = "0x1658EF4", Offset = "0x1658EF4", Length = "0x50")]
	[Token(Token = "0x6000B27")]
	internal static Encoding get_UCS4_3412() { }

	[Address(RVA = "0x1658D94", Offset = "0x1658D94", Length = "0x50")]
	[Token(Token = "0x6000B25")]
	internal static Encoding get_UCS4_Bigendian() { }

	[Address(RVA = "0x1658CE4", Offset = "0x1658CE4", Length = "0x50")]
	[Token(Token = "0x6000B24")]
	internal static Encoding get_UCS4_Littleendian() { }

	[Address(RVA = "0x1658BF4", Offset = "0x1658BF4", Length = "0xC")]
	[Token(Token = "0x6000B19")]
	public virtual string get_WebName() { }

	[Address(RVA = "0x1658C08", Offset = "0x1658C08", Length = "0x64")]
	[Token(Token = "0x6000B1B")]
	public virtual int GetByteCount(Char[] chars, int index, int count) { }

	[Address(RVA = "0x1658C6C", Offset = "0x1658C6C", Length = "0x8")]
	[Token(Token = "0x6000B1C")]
	public virtual Byte[] GetBytes(string s) { }

	[Address(RVA = "0x1658C74", Offset = "0x1658C74", Length = "0x8")]
	[Token(Token = "0x6000B1D")]
	public virtual int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x1658C84", Offset = "0x1658C84", Length = "0x1C")]
	[Token(Token = "0x6000B1F")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x1658CA0", Offset = "0x1658CA0", Length = "0x1C")]
	[Token(Token = "0x6000B20")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x1658C00", Offset = "0x1658C00", Length = "0x8")]
	[Token(Token = "0x6000B1A")]
	public virtual Decoder GetDecoder() { }

	[Address(RVA = "0x1658CDC", Offset = "0x1658CDC", Length = "0x8")]
	[Token(Token = "0x6000B23")]
	public virtual Encoder GetEncoder() { }

	[Address(RVA = "0x1658C7C", Offset = "0x1658C7C", Length = "0x8")]
	[Token(Token = "0x6000B1E")]
	public virtual int GetMaxByteCount(int charCount) { }

	[Address(RVA = "0x1658CBC", Offset = "0x1658CBC", Length = "0x18")]
	[Token(Token = "0x6000B21")]
	public virtual int GetMaxCharCount(int byteCount) { }

}

