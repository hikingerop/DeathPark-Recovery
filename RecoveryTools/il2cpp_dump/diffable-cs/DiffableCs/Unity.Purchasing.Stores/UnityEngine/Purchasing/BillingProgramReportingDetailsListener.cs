namespace UnityEngine.Purchasing;

[Token(Token = "0x2000026")]
internal class BillingProgramReportingDetailsListener : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x2000027")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400007D")]
		public AndroidJavaObject billingResult; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400007E")]
		public AndroidJavaObject billingProgramReportingDetails; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400007F")]
		public BillingProgramReportingDetailsListener <>4__this; //Field offset: 0x20

		[Address(RVA = "0x18AE6C4", Offset = "0x18AE6C4", Length = "0x8")]
		[Token(Token = "0x6000089")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x18AE6CC", Offset = "0x18AE6CC", Length = "0x1AC")]
		[Token(Token = "0x600008A")]
		internal void <onCreateBillingProgramReportingDetailsResponse>b__0() { }

	}

	[Token(Token = "0x400007A")]
	private const string k_AndroidBillingProgramReportingDetailsListenerClassName = "com.android.billingclient.api.BillingProgramReportingDetailsListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400007B")]
	private readonly IUtil m_Util; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400007C")]
	private readonly Action<IGoogleBillingResult, String> m_OnCreateBillingProgramReportingDetailsResponseAction; //Field offset: 0x28

	[Address(RVA = "0x18AE510", Offset = "0x18AE510", Length = "0x88")]
	[Token(Token = "0x6000087")]
	internal BillingProgramReportingDetailsListener(Action<IGoogleBillingResult, String> onCreateBillingProgramReportingDetailsResponseAction, IUtil util) { }

	[Address(RVA = "0x18AE598", Offset = "0x18AE598", Length = "0x12C")]
	[Preserve]
	[Token(Token = "0x6000088")]
	public void onCreateBillingProgramReportingDetailsResponse(AndroidJavaObject billingResult, AndroidJavaObject billingProgramReportingDetails) { }

}

