namespace System.Xml;

[Token(Token = "0x2000031")]
internal abstract class IncrementalReadDecoder
{

	[Token(Token = "0x17000043")]
	internal abstract bool IsFull
	{
		[Token(Token = "0x6000179")]
		internal get { } //Length: 0
	}

	[Address(RVA = "0x1605984", Offset = "0x1605984", Length = "0x8")]
	[Token(Token = "0x600017B")]
	protected IncrementalReadDecoder() { }

	[Token(Token = "0x600017A")]
	internal abstract int Decode(Char[] chars, int startPos, int len) { }

	[Token(Token = "0x6000179")]
	internal abstract bool get_IsFull() { }

}

