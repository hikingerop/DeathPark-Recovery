namespace Unity.Services.Core.Internal;

[Extension]
[Token(Token = "0x200003C")]
internal static class DictionaryExtensions
{

	[Address(RVA = "0xF1183C", Offset = "0xF1183C", Length = "0x5B0")]
	[Extension]
	[Token(Token = "0x6000099")]
	public static TDictionary MergeAllowOverride(TDictionary self, IDictionary<TKey, TValue> dictionary) { }

	[Address(RVA = "0xF11DEC", Offset = "0xF11DEC", Length = "0x50")]
	[Extension]
	[Token(Token = "0x600009A")]
	public static bool ValueEquals(IDictionary<TKey, TValue> x, IDictionary<TKey, TValue> y) { }

	[Address(RVA = "0xF11E3C", Offset = "0xF11E3C", Length = "0x78C")]
	[Extension]
	[Token(Token = "0x600009B")]
	public static bool ValueEquals(IDictionary<TKey, TValue> x, IDictionary<TKey, TValue> y, TComparer valueComparer) { }

}

