namespace Unity.Properties;

[Token(Token = "0x2000027")]
public class DictionaryPropertyBag : KeyValueCollectionPropertyBag<Dictionary`2<TKey, TValue>, TKey, TValue>
{

	[Token(Token = "0x17000021")]
	protected virtual InstantiationKind InstantiationKind
	{
		[Address(RVA = "0xFBEBA4", Offset = "0xFBEBA4", Length = "0x8")]
		[Token(Token = "0x6000095")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xFBEC08", Offset = "0xFBEC08", Length = "0x10")]
	[Token(Token = "0x6000097")]
	public DictionaryPropertyBag`2() { }

	[Address(RVA = "0xFBEBA4", Offset = "0xFBEBA4", Length = "0x8")]
	[Token(Token = "0x6000095")]
	protected virtual InstantiationKind get_InstantiationKind() { }

	[Address(RVA = "0xFBEBAC", Offset = "0xFBEBAC", Length = "0x5C")]
	[Token(Token = "0x6000096")]
	protected virtual Dictionary<TKey, TValue> Instantiate() { }

}

