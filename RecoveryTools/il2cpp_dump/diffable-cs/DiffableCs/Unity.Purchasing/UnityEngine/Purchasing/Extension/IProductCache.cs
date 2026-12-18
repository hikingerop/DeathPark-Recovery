namespace UnityEngine.Purchasing.Extension;

[NullableContext(1)]
[Token(Token = "0x2000123")]
internal interface IProductCache : IReadOnlyProductCache
{

	[Token(Token = "0x600036B")]
	public void Add(List<Product> product) { }

}

