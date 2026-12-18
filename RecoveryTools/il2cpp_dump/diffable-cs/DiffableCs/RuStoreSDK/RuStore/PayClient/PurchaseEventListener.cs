namespace RuStore.PayClient;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200000D")]
public class PurchaseEventListener : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x200000E")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000021")]
		public PurchaseEventListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x4000022")]
		public PurchaseId purchaseId; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x4000023")]
		public InvoiceId invoiceId; //Field offset: 0x20

		[Address(RVA = "0x139F6E0", Offset = "0x139F6E0", Length = "0x8")]
		[Token(Token = "0x6000025")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0x139F7C4", Offset = "0x139F7C4", Length = "0x34")]
		[Token(Token = "0x6000026")]
		internal void <onPurchaseCancelled>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000F")]
	private sealed class <>c__DisplayClass11_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000024")]
		public PurchaseEventListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x4000025")]
		public PurchaseId purchaseId; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x4000026")]
		public InvoiceId invoiceId; //Field offset: 0x20

		[Address(RVA = "0x139F7BC", Offset = "0x139F7BC", Length = "0x8")]
		[Token(Token = "0x6000027")]
		public <>c__DisplayClass11_0() { }

		[Address(RVA = "0x139F7F8", Offset = "0x139F7F8", Length = "0x34")]
		[Token(Token = "0x6000028")]
		internal void <onPurchaseCreated>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000010")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000027")]
		public PurchaseEventListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x4000028")]
		public PurchaseId purchaseId; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x4000029")]
		public InvoiceId invoiceId; //Field offset: 0x20

		[Address(RVA = "0x139F30C", Offset = "0x139F30C", Length = "0x8")]
		[Token(Token = "0x6000029")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0x139F82C", Offset = "0x139F82C", Length = "0x34")]
		[Token(Token = "0x600002A")]
		internal void <onPaymentCompleted>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000011")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x400002A")]
		public PurchaseEventListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x400002B")]
		public PurchaseId purchaseId; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x400002C")]
		public InvoiceId invoiceId; //Field offset: 0x20

		[Address(RVA = "0x139F528", Offset = "0x139F528", Length = "0x8")]
		[Token(Token = "0x600002B")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0x139F860", Offset = "0x139F860", Length = "0x34")]
		[Token(Token = "0x600002C")]
		internal void <onPaymentFailed>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000012")]
	private sealed class <>c__DisplayClass9_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x400002D")]
		public PurchaseEventListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x400002E")]
		public PurchaseId purchaseId; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x400002F")]
		public InvoiceId invoiceId; //Field offset: 0x20

		[Address(RVA = "0x139F604", Offset = "0x139F604", Length = "0x8")]
		[Token(Token = "0x600002D")]
		public <>c__DisplayClass9_0() { }

		[Address(RVA = "0x139F894", Offset = "0x139F894", Length = "0x34")]
		[Token(Token = "0x600002E")]
		internal void <onPaymentStarted>b__0() { }

	}

	[Token(Token = "0x400001B")]
	private const string javaClassName = "ru.rustore.sdk.pay.callback.PurchaseEventListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001C")]
	private Action<PurchaseId, InvoiceId> onPaymentCompletedAction; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 2})]
	[Token(Token = "0x400001D")]
	private Action<PurchaseId, InvoiceId> onPaymentFailedAction; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400001E")]
	private Action<PurchaseId, InvoiceId> onPaymentStartedAction; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 2})]
	[Token(Token = "0x400001F")]
	private Action<PurchaseId, InvoiceId> onPurchaseCancelledAction; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000020")]
	private Action<PurchaseId, InvoiceId> onPurchaseCreatedAction; //Field offset: 0x40

	[Address(RVA = "0x139F18C", Offset = "0x139F18C", Length = "0xAC")]
	[Token(Token = "0x600001F")]
	public PurchaseEventListener(Action<PurchaseId, InvoiceId> onPaymentCompleted, Action<PurchaseId, InvoiceId> onPaymentFailed, Action<PurchaseId, InvoiceId> onPaymentStarted, Action<PurchaseId, InvoiceId> onPurchaseCancelled, Action<PurchaseId, InvoiceId> onPurchaseCreated) { }

	[Address(RVA = "0x139F238", Offset = "0x139F238", Length = "0xD4")]
	[Token(Token = "0x6000020")]
	public void onPaymentCompleted(AndroidJavaObject purchaseIdObject, AndroidJavaObject invoiceIdObject) { }

	[Address(RVA = "0x139F454", Offset = "0x139F454", Length = "0xD4")]
	[NullableContext(2)]
	[Token(Token = "0x6000021")]
	public void onPaymentFailed(AndroidJavaObject purchaseIdObject, AndroidJavaObject invoiceIdObject) { }

	[Address(RVA = "0x139F530", Offset = "0x139F530", Length = "0xD4")]
	[Token(Token = "0x6000022")]
	public void onPaymentStarted(AndroidJavaObject purchaseIdObject, AndroidJavaObject invoiceIdObject) { }

	[Address(RVA = "0x139F60C", Offset = "0x139F60C", Length = "0xD4")]
	[NullableContext(2)]
	[Token(Token = "0x6000023")]
	public void onPurchaseCancelled(AndroidJavaObject purchaseIdObject, AndroidJavaObject invoiceIdObject) { }

	[Address(RVA = "0x139F6E8", Offset = "0x139F6E8", Length = "0xD4")]
	[Token(Token = "0x6000024")]
	public void onPurchaseCreated(AndroidJavaObject purchaseIdObject, AndroidJavaObject invoiceIdObject) { }

}

