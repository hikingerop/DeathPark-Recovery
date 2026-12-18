namespace UnityEngine.Purchasing;

[Token(Token = "0x200002A")]
internal class GoogleConsumeResponseListener : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x200002B")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000088")]
		public GoogleConsumeResponseListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000089")]
		public AndroidJavaObject billingResult; //Field offset: 0x18

		[Address(RVA = "0x18AEC70", Offset = "0x18AEC70", Length = "0x8")]
		[Token(Token = "0x6000091")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x18AEC78", Offset = "0x18AEC78", Length = "0x98")]
		[Token(Token = "0x6000092")]
		internal void <onConsumeResponse>b__0() { }

	}

	[Token(Token = "0x4000085")]
	private const string k_AndroidConsumeResponseListenerClassName = "com.android.billingclient.api.ConsumeResponseListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000086")]
	private readonly Action<IGoogleBillingResult> m_OnConsumeResponse; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000087")]
	private readonly IUtil m_Util; //Field offset: 0x28

	[Address(RVA = "0x18AEAC4", Offset = "0x18AEAC4", Length = "0x88")]
	[Token(Token = "0x600008F")]
	internal GoogleConsumeResponseListener(Action<IGoogleBillingResult> onConsumeResponseAction, IUtil util) { }

	[Address(RVA = "0x18AEB4C", Offset = "0x18AEB4C", Length = "0x124")]
	[Preserve]
	[Token(Token = "0x6000090")]
	private void onConsumeResponse(AndroidJavaObject billingResult, string purchaseToken) { }

}

