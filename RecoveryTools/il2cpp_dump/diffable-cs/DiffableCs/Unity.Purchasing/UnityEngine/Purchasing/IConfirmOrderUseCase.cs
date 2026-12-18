namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000044")]
internal interface IConfirmOrderUseCase
{

	[Token(Token = "0x60000B6")]
	public void ConfirmOrder(PendingOrder order, Action<PendingOrder, Order> action) { }

}

