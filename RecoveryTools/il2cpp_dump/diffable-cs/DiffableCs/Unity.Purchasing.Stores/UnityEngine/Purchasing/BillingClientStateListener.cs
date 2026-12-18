namespace UnityEngine.Purchasing;

[Token(Token = "0x2000022")]
internal class BillingClientStateListener : AndroidJavaProxy, IBillingClientStateListener
{
	[CompilerGenerated]
	[Token(Token = "0x2000023")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000072")]
		public BillingClientStateListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000073")]
		public AndroidJavaObject billingResult; //Field offset: 0x18

		[Address(RVA = "0x18ADFE0", Offset = "0x18ADFE0", Length = "0x8")]
		[Token(Token = "0x6000081")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0x18AE290", Offset = "0x18AE290", Length = "0x1C")]
		[Token(Token = "0x6000082")]
		internal void <onBillingSetupFinished>b__0() { }

	}

	[Token(Token = "0x400006E")]
	private const string k_AndroidBillingClientStateListenerClassName = "com.android.billingclient.api.BillingClientStateListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400006F")]
	private Action m_OnConnected; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000070")]
	private Action<GoogleBillingResponseCode> m_Disconnect; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000071")]
	private readonly IUtil m_Util; //Field offset: 0x30

	[Address(RVA = "0x18ADE28", Offset = "0x18ADE28", Length = "0x84")]
	[Token(Token = "0x600007A")]
	internal BillingClientStateListener(IUtil util) { }

	[Address(RVA = "0x18AE25C", Offset = "0x18AE25C", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000080")]
	private void <onBillingServiceDisconnected>b__9_0() { }

	[Address(RVA = "0x18ADFE8", Offset = "0x18ADFE8", Length = "0x184")]
	[Token(Token = "0x600007E")]
	private void HandleBillingSetupFinished(AndroidJavaObject billingResult) { }

	[Address(RVA = "0x18AE16C", Offset = "0x18AE16C", Length = "0xF0")]
	[Preserve]
	[Token(Token = "0x600007F")]
	public void onBillingServiceDisconnected() { }

	[Address(RVA = "0x18ADEBC", Offset = "0x18ADEBC", Length = "0x124")]
	[Preserve]
	[Token(Token = "0x600007D")]
	public void onBillingSetupFinished(AndroidJavaObject billingResult) { }

	[Address(RVA = "0x18ADEAC", Offset = "0x18ADEAC", Length = "0x8")]
	[Token(Token = "0x600007B")]
	public override void RegisterOnConnected(Action onConnected) { }

	[Address(RVA = "0x18ADEB4", Offset = "0x18ADEB4", Length = "0x8")]
	[Token(Token = "0x600007C")]
	public override void RegisterOnDisconnected(Action<GoogleBillingResponseCode> onDisconnected) { }

}

