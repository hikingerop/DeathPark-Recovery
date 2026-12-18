namespace UnityEngine.Purchasing;

[Token(Token = "0x2000050")]
public class DeferredPaymentUntilRenewalDateOrder
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004E")]
	private readonly Order <CurrentOrder>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004F")]
	private readonly Product <SubscriptionOrdered>k__BackingField; //Field offset: 0x18

	[Address(RVA = "0x1882CB8", Offset = "0x1882CB8", Length = "0x2C")]
	[Token(Token = "0x60000DE")]
	public DeferredPaymentUntilRenewalDateOrder(Order currentOrder, Product subscriptionOrdered) { }

}

