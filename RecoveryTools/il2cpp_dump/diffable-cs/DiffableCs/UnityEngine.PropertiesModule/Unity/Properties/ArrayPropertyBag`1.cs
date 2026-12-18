namespace Unity.Properties;

[Token(Token = "0x2000025")]
public sealed class ArrayPropertyBag : IndexedCollectionPropertyBag<TElement[], TElement>
{

	[Token(Token = "0x17000020")]
	protected virtual InstantiationKind InstantiationKind
	{
		[Address(RVA = "0xF867A8", Offset = "0xF867A8", Length = "0x8")]
		[Token(Token = "0x600008B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xF8684C", Offset = "0xF8684C", Length = "0x10")]
	[Token(Token = "0x600008E")]
	public ArrayPropertyBag`1() { }

	[Address(RVA = "0xF867A8", Offset = "0xF867A8", Length = "0x8")]
	[Token(Token = "0x600008B")]
	protected virtual InstantiationKind get_InstantiationKind() { }

	[Address(RVA = "0xF867E0", Offset = "0xF867E0", Length = "0x6C")]
	[Token(Token = "0x600008D")]
	protected virtual TElement[] Instantiate() { }

	[Address(RVA = "0xF867B0", Offset = "0xF867B0", Length = "0x30")]
	[Token(Token = "0x600008C")]
	protected virtual TElement[] InstantiateWithCount(int count) { }

}

