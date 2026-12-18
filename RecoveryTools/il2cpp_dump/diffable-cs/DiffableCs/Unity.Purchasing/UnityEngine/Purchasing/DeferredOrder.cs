namespace UnityEngine.Purchasing;

[Token(Token = "0x200004F")]
public class DeferredOrder : Order
{

	[Address(RVA = "0x1884B60", Offset = "0x1884B60", Length = "0x2C")]
	[NullableContext(1)]
	[Token(Token = "0x60000DD")]
	public DeferredOrder(ICart cart, IOrderInfo info) { }

}

