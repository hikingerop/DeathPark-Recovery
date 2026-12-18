namespace UnityEngine.Purchasing;

[Token(Token = "0x200002E")]
internal class GooglePurchasesUpdatedListener : AndroidJavaProxy, IGooglePurchasesUpdatedListener
{
	[CompilerGenerated]
	[Token(Token = "0x200002F")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000094")]
		public GooglePurchasesUpdatedListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000095")]
		public AndroidJavaObject billingResult; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000096")]
		public AndroidJavaObject javaPurchasesList; //Field offset: 0x20

		[Address(RVA = "0x18AF42C", Offset = "0x18AF42C", Length = "0x8")]
		[Token(Token = "0x600009C")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0x18AF71C", Offset = "0x18AF71C", Length = "0x1C")]
		[Token(Token = "0x600009D")]
		internal void <onPurchasesUpdated>b__0() { }

	}

	[Token(Token = "0x4000090")]
	private const string k_AndroidPurchaseListenerClassName = "com.android.billingclient.api.PurchasesUpdatedListener"; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000091")]
	private Action<IGoogleBillingResult, List`1<IGooglePurchase>> OnPurchaseUpdated; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000092")]
	private readonly IGooglePurchaseBuilder m_PurchaseBuilder; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000093")]
	private readonly IUtil m_Util; //Field offset: 0x30

	[Token(Token = "0x14000001")]
	public override event Action<IGoogleBillingResult, List`1<IGooglePurchase>> OnPurchaseUpdated
	{
		[Address(RVA = "0x18AF118", Offset = "0x18AF118", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000097")]
		 add { } //Length: 176
		[Address(RVA = "0x18AF1C8", Offset = "0x18AF1C8", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000098")]
		 remove { } //Length: 176
	}

	[Address(RVA = "0x18AF278", Offset = "0x18AF278", Length = "0x88")]
	[Token(Token = "0x6000099")]
	internal GooglePurchasesUpdatedListener(IGooglePurchaseBuilder purchaseBuilder, IUtil util) { }

	[Address(RVA = "0x18AF118", Offset = "0x18AF118", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000097")]
	public override void add_OnPurchaseUpdated(Action<IGoogleBillingResult, List`1<IGooglePurchase>> value) { }

	[Address(RVA = "0x18AF434", Offset = "0x18AF434", Length = "0x2E8")]
	[Token(Token = "0x600009B")]
	private void HandlePurchasesUpdated(AndroidJavaObject billingResult, AndroidJavaObject javaPurchasesList) { }

	[Address(RVA = "0x18AF300", Offset = "0x18AF300", Length = "0x12C")]
	[Preserve]
	[Token(Token = "0x600009A")]
	public void onPurchasesUpdated(AndroidJavaObject billingResult, AndroidJavaObject javaPurchasesList) { }

	[Address(RVA = "0x18AF1C8", Offset = "0x18AF1C8", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000098")]
	public override void remove_OnPurchaseUpdated(Action<IGoogleBillingResult, List`1<IGooglePurchase>> value) { }

}

