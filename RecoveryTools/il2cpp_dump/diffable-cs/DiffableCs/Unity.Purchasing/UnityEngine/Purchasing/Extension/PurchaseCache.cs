namespace UnityEngine.Purchasing.Extension;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200012A")]
internal class PurchaseCache : IPurchaseCache, IReadOnlyPurchaseCache
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000294")]
	private readonly ObservableCollection<Order> m_Orders; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000295")]
	private ReadOnlyObservableCollection<Order> m_OrdersReadOnly; //Field offset: 0x18

	[Address(RVA = "0x18D54F4", Offset = "0x18D54F4", Length = "0xD0")]
	[Token(Token = "0x6000395")]
	internal PurchaseCache() { }

	[Address(RVA = "0x18D55C4", Offset = "0x18D55C4", Length = "0x58")]
	[Token(Token = "0x6000396")]
	public override void Add(Order order) { }

	[Address(RVA = "0x18D5674", Offset = "0x18D5674", Length = "0x50")]
	[Token(Token = "0x6000398")]
	public override void Clear() { }

	[Address(RVA = "0x18D56C4", Offset = "0x18D56C4", Length = "0x8")]
	[Token(Token = "0x6000399")]
	public override ReadOnlyObservableCollection<Order> GetOrders() { }

	[Address(RVA = "0x18D561C", Offset = "0x18D561C", Length = "0x58")]
	[Token(Token = "0x6000397")]
	public override void Remove(Order order) { }

}

