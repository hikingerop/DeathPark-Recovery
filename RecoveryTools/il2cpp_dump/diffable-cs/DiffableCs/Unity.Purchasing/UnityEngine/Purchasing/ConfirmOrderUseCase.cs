namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000079")]
internal class ConfirmOrderUseCase : IConfirmOrderUseCase, IStorePurchaseConfirmCallback
{
	[CompilerGenerated]
	[Token(Token = "0x200007A")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40000C1")]
		public PendingOrder orderToCheckFor; //Field offset: 0x10

		[Address(RVA = "0x188CA94", Offset = "0x188CA94", Length = "0x8")]
		[Token(Token = "0x6000182")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x188D000", Offset = "0x188D000", Length = "0x13C")]
		[Token(Token = "0x6000183")]
		internal bool <FindExistingConfirmationRequest>b__0(ConfirmOrderRequest request) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200007B")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40000C2")]
		public string transactionIdentifier; //Field offset: 0x10

		[Address(RVA = "0x188CFF8", Offset = "0x188CFF8", Length = "0x8")]
		[Token(Token = "0x6000184")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0x188D13C", Offset = "0x188D13C", Length = "0xC0")]
		[NullableContext(0)]
		[Token(Token = "0x6000185")]
		internal bool <GetMatchingRequest>b__0(ConfirmOrderRequest request) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000BF")]
	private readonly IStore m_Store; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000C0")]
	private readonly List<ConfirmOrderRequest> m_ConfirmationRequests; //Field offset: 0x18

	[Address(RVA = "0x188C6E4", Offset = "0x188C6E4", Length = "0x100")]
	[Preserve]
	[Token(Token = "0x600017B")]
	internal ConfirmOrderUseCase(IStore storeResponsible) { }

	[Address(RVA = "0x188C984", Offset = "0x188C984", Length = "0x110")]
	[Token(Token = "0x600017E")]
	private void AddAndSendFinishTransactionRequest(PendingOrder order, Action<PendingOrder, Order> confirmationAction) { }

	[Address(RVA = "0x188C7E4", Offset = "0x188C7E4", Length = "0xC8")]
	[Token(Token = "0x600017C")]
	public override void ConfirmOrder(PendingOrder order, Action<PendingOrder, Order> confirmationAction) { }

	[Address(RVA = "0x188C8AC", Offset = "0x188C8AC", Length = "0xD8")]
	[Token(Token = "0x600017D")]
	private bool FindExistingConfirmationRequest(PendingOrder orderToCheckFor) { }

	[Address(RVA = "0x188CC14", Offset = "0x188CC14", Length = "0xE8")]
	[Token(Token = "0x6000181")]
	private ConfirmOrderRequest GetMatchingRequest(string transactionIdentifier) { }

	[Address(RVA = "0x188CCFC", Offset = "0x188CCFC", Length = "0x2FC")]
	[Token(Token = "0x6000180")]
	public override void OnConfirmOrderFailed(FailedOrder failedOrder) { }

	[Address(RVA = "0x188CA9C", Offset = "0x188CA9C", Length = "0x178")]
	[Token(Token = "0x600017F")]
	public override void OnConfirmOrderSucceeded(string transactionId) { }

}

