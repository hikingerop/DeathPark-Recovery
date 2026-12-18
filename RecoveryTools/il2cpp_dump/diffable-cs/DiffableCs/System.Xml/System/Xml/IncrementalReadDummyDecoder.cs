namespace System.Xml;

[Token(Token = "0x2000032")]
internal class IncrementalReadDummyDecoder : IncrementalReadDecoder
{

	[Token(Token = "0x17000044")]
	internal virtual bool IsFull
	{
		[Address(RVA = "0x160598C", Offset = "0x160598C", Length = "0x8")]
		[Token(Token = "0x600017C")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x160599C", Offset = "0x160599C", Length = "0x8")]
	[Token(Token = "0x600017E")]
	public IncrementalReadDummyDecoder() { }

	[Address(RVA = "0x1605994", Offset = "0x1605994", Length = "0x8")]
	[Token(Token = "0x600017D")]
	internal virtual int Decode(Char[] chars, int startPos, int len) { }

	[Address(RVA = "0x160598C", Offset = "0x160598C", Length = "0x8")]
	[Token(Token = "0x600017C")]
	internal virtual bool get_IsFull() { }

}

