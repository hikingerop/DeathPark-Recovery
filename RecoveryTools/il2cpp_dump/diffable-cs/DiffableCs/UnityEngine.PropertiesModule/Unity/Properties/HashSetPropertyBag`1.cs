namespace Unity.Properties;

[Token(Token = "0x2000028")]
public class HashSetPropertyBag : SetPropertyBagBase<HashSet`1<TElement>, TElement>
{

	[Token(Token = "0x17000022")]
	protected virtual InstantiationKind InstantiationKind
	{
		[Address(RVA = "0xFF46D0", Offset = "0xFF46D0", Length = "0x8")]
		[Token(Token = "0x6000098")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xFF4750", Offset = "0xFF4750", Length = "0x10")]
	[Token(Token = "0x600009A")]
	public HashSetPropertyBag`1() { }

	[Address(RVA = "0xFF46D0", Offset = "0xFF46D0", Length = "0x8")]
	[Token(Token = "0x6000098")]
	protected virtual InstantiationKind get_InstantiationKind() { }

	[Address(RVA = "0xFF46D8", Offset = "0xFF46D8", Length = "0x78")]
	[Token(Token = "0x6000099")]
	protected virtual HashSet<TElement> Instantiate() { }

}

