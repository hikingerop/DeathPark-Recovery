namespace Unity.Properties;

[Token(Token = "0x200003F")]
public class ListPropertyBag : IndexedCollectionPropertyBag<List`1<TElement>, TElement>
{

	[Token(Token = "0x17000030")]
	protected virtual InstantiationKind InstantiationKind
	{
		[Address(RVA = "0x1011B48", Offset = "0x1011B48", Length = "0x8")]
		[Token(Token = "0x60000EB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1011BF0", Offset = "0x1011BF0", Length = "0x10")]
	[Token(Token = "0x60000EE")]
	public ListPropertyBag`1() { }

	[Address(RVA = "0x1011B48", Offset = "0x1011B48", Length = "0x8")]
	[Token(Token = "0x60000EB")]
	protected virtual InstantiationKind get_InstantiationKind() { }

	[Address(RVA = "0x1011BA8", Offset = "0x1011BA8", Length = "0x48")]
	[Token(Token = "0x60000ED")]
	protected virtual List<TElement> Instantiate() { }

	[Address(RVA = "0x1011B50", Offset = "0x1011B50", Length = "0x58")]
	[Token(Token = "0x60000EC")]
	protected virtual List<TElement> InstantiateWithCount(int count) { }

}

