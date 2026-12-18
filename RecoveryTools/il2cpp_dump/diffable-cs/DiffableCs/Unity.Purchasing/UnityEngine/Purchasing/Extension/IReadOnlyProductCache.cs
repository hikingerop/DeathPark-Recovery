namespace UnityEngine.Purchasing.Extension;

[NullableContext(1)]
[Token(Token = "0x2000125")]
public interface IReadOnlyProductCache
{

	[NullableContext(2)]
	[Token(Token = "0x6000370")]
	public Product Find(string productId) { }

	[Token(Token = "0x6000371")]
	public Product FindOrDefault(string productId) { }

	[Token(Token = "0x600036F")]
	public ReadOnlyObservableCollection<Product> GetProducts() { }

}

