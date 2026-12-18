namespace UnityEngine.Purchasing;

[Token(Token = "0x2000030")]
internal class LaunchExternalLinkResponseListener : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x2000031")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400009A")]
		public LaunchExternalLinkResponseListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400009B")]
		public AndroidJavaObject billingResult; //Field offset: 0x18

		[Address(RVA = "0x18AF8E4", Offset = "0x18AF8E4", Length = "0x8")]
		[Token(Token = "0x60000A0")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x18AF8EC", Offset = "0x18AF8EC", Length = "0x98")]
		[Token(Token = "0x60000A1")]
		internal void <onLaunchExternalLinkResponse>b__0() { }

	}

	[Token(Token = "0x4000097")]
	private const string k_AndroidLaunchExternalLinkResponseListenerClassName = "com.android.billingclient.api.LaunchExternalLinkResponseListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000098")]
	private readonly IUtil m_Util; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000099")]
	private readonly Action<IGoogleBillingResult> m_OnBillingProgramAvailabilityResponseAction; //Field offset: 0x28

	[Address(RVA = "0x18AF738", Offset = "0x18AF738", Length = "0x88")]
	[Token(Token = "0x600009E")]
	internal LaunchExternalLinkResponseListener(Action<IGoogleBillingResult> onLaunchExternalLinkResponseAction, IUtil util) { }

	[Address(RVA = "0x18AF7C0", Offset = "0x18AF7C0", Length = "0x124")]
	[Preserve]
	[Token(Token = "0x600009F")]
	public void onLaunchExternalLinkResponse(AndroidJavaObject billingResult) { }

}

