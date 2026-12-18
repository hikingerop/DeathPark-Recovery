namespace System.Collections.Generic;

[Extension]
[Token(Token = "0x20005DB")]
public static class CollectionExtensions
{

	[Address(RVA = "0xF04B4C", Offset = "0xF04B4C", Length = "0x180")]
	[Extension]
	[Token(Token = "0x6002C26")]
	public static TValue GetValueOrDefault(IReadOnlyDictionary<TKey, TValue> dictionary, TKey key) { }

	[Address(RVA = "0xF04CCC", Offset = "0xF04CCC", Length = "0x218")]
	[Extension]
	[Token(Token = "0x6002C27")]
	public static TValue GetValueOrDefault(IReadOnlyDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue) { }

}

