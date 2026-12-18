namespace UnityEngine.Purchasing;

[Token(Token = "0x2000028")]
internal class GoogleAcknowledgePurchaseListener : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x2000029")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000083")]
		public GoogleAcknowledgePurchaseListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000084")]
		public AndroidJavaObject billingResult; //Field offset: 0x18

		[Address(RVA = "0x18AEA24", Offset = "0x18AEA24", Length = "0x8")]
		[Token(Token = "0x600008D")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x18AEA2C", Offset = "0x18AEA2C", Length = "0x98")]
		[Token(Token = "0x600008E")]
		internal void <onAcknowledgePurchaseResponse>b__0() { }

	}

	[Token(Token = "0x4000080")]
	private const string k_AndroidAcknowledgePurchaseResponseListenerClassName = "com.android.billingclient.api.AcknowledgePurchaseResponseListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000081")]
	private readonly Action<IGoogleBillingResult> m_OnAcknowledgePurchaseResponse; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000082")]
	private readonly IUtil m_Util; //Field offset: 0x28

	[Address(RVA = "0x18AE878", Offset = "0x18AE878", Length = "0x88")]
	[Token(Token = "0x600008B")]
	internal GoogleAcknowledgePurchaseListener(Action<IGoogleBillingResult> onAcknowledgePurchaseResponseAction, IUtil util) { }

	[Address(RVA = "0x18AE900", Offset = "0x18AE900", Length = "0x124")]
	[Preserve]
	[Token(Token = "0x600008C")]
	private void onAcknowledgePurchaseResponse(AndroidJavaObject billingResult) { }

}

