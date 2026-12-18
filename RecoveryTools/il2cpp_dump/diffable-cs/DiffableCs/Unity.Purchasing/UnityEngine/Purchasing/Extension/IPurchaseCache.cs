namespace UnityEngine.Purchasing.Extension;

[NullableContext(1)]
[Token(Token = "0x2000124")]
internal interface IPurchaseCache : IReadOnlyPurchaseCache
{

	[Token(Token = "0x600036C")]
	public void Add(Order order) { }

	[Token(Token = "0x600036E")]
	public void Clear() { }

	[Token(Token = "0x600036D")]
	public void Remove(Order order) { }

}

