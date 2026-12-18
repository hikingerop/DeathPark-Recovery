namespace UnityEngine.Purchasing;

[Token(Token = "0x2000024")]
internal class BillingProgramAvailabilityListener : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x2000025")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000077")]
		public BillingProgramAvailabilityListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000078")]
		public AndroidJavaObject billingResult; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000079")]
		public AndroidJavaObject billingProgramAvailabilityDetails; //Field offset: 0x20

		[Address(RVA = "0x18AE460", Offset = "0x18AE460", Length = "0x8")]
		[Token(Token = "0x6000085")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x18AE468", Offset = "0x18AE468", Length = "0xA8")]
		[Token(Token = "0x6000086")]
		internal void <onBillingProgramAvailabilityResponse>b__0() { }

	}

	[Token(Token = "0x4000074")]
	private const string k_AndroidBillingProgramAvailabilityListenerClassName = "com.android.billingclient.api.BillingProgramAvailabilityListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000075")]
	private readonly IUtil m_Util; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000076")]
	private readonly Action<IGoogleBillingResult> m_OnBillingProgramAvailabilityResponseAction; //Field offset: 0x28

	[Address(RVA = "0x18AE2AC", Offset = "0x18AE2AC", Length = "0x88")]
	[Token(Token = "0x6000083")]
	internal BillingProgramAvailabilityListener(Action<IGoogleBillingResult> onBillingProgramAvailabilityResponseAction, IUtil util) { }

	[Address(RVA = "0x18AE334", Offset = "0x18AE334", Length = "0x12C")]
	[Preserve]
	[Token(Token = "0x6000084")]
	public void onBillingProgramAvailabilityResponse(AndroidJavaObject billingResult, AndroidJavaObject billingProgramAvailabilityDetails) { }

}

