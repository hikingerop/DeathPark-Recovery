namespace UnityEngine.Purchasing.Extension;

[NullableContext(1)]
[Token(Token = "0x2000126")]
internal interface IReadOnlyPurchaseCache
{

	[Token(Token = "0x6000372")]
	public ReadOnlyObservableCollection<Order> GetOrders() { }

}

