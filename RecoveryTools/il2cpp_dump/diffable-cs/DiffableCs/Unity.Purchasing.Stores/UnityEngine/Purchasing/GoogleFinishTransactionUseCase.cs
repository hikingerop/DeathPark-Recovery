namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200000A")]
internal class GoogleFinishTransactionUseCase : IGoogleFinishTransactionUseCase
{
	[CompilerGenerated]
	[Token(Token = "0x200000B")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x4000009")]
		public Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x400000A")]
		public IGooglePurchase purchase; //Field offset: 0x18

		[Address(RVA = "0x18A5C44", Offset = "0x18A5C44", Length = "0x8")]
		[Token(Token = "0x600001B")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x18A5C4C", Offset = "0x18A5C4C", Length = "0x28")]
		[NullableContext(0)]
		[Token(Token = "0x600001C")]
		internal void <FinishTransactionForPurchase>b__0(IGoogleBillingResult result) { }

		[Address(RVA = "0x18A5C74", Offset = "0x18A5C74", Length = "0x28")]
		[NullableContext(0)]
		[Token(Token = "0x600001D")]
		internal void <FinishTransactionForPurchase>b__1(IGoogleBillingResult result) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000C")]
	private struct <FinishTransaction>d__3 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000B")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000C")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x400000D")]
		public GoogleFinishTransactionUseCase <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x400000E")]
		public string purchaseToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x400000F")]
		public ProductDefinition product; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x4000010")]
		public Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		[Token(Token = "0x4000011")]
		private TaskAwaiter<IGooglePurchase> <>u__1; //Field offset: 0x40

		[Address(RVA = "0x18A5C9C", Offset = "0x18A5C9C", Length = "0x3FC")]
		[Token(Token = "0x600001E")]
		private override void MoveNext() { }

		[Address(RVA = "0x18A6098", Offset = "0x18A6098", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600001F")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000007")]
	private readonly IBillingClient m_BillingClient; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000008")]
	private readonly IGoogleQueryPurchasesUseCase m_GoogleQueryPurchasesUseCase; //Field offset: 0x18

	[Address(RVA = "0x18A58CC", Offset = "0x18A58CC", Length = "0x2C")]
	[Preserve]
	[Token(Token = "0x6000018")]
	internal GoogleFinishTransactionUseCase(IBillingClient billingClient, IGoogleQueryPurchasesUseCase googleQueryPurchasesUseCase) { }

	[Address(RVA = "0x18A58F8", Offset = "0x18A58F8", Length = "0xE4")]
	[AsyncStateMachine(typeof(<FinishTransaction>d__3))]
	[Token(Token = "0x6000019")]
	public override Task FinishTransaction(ProductDefinition product, string purchaseToken, Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished) { }

	[Address(RVA = "0x18A59DC", Offset = "0x18A59DC", Length = "0x268")]
	[Token(Token = "0x600001A")]
	private void FinishTransactionForPurchase(IGooglePurchase purchase, ProductDefinition product, string purchaseToken, Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished) { }

}

