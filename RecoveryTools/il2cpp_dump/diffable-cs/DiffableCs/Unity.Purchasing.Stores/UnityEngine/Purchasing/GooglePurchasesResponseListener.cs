namespace UnityEngine.Purchasing;

[Token(Token = "0x200002C")]
internal class GooglePurchasesResponseListener : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x200002D")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008D")]
		public AndroidJavaObject purchases; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400008E")]
		public GooglePurchasesResponseListener <>4__this; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400008F")]
		public AndroidJavaObject billingResult; //Field offset: 0x20

		[Address(RVA = "0x18AEEC4", Offset = "0x18AEEC4", Length = "0x8")]
		[Token(Token = "0x6000095")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x18AEECC", Offset = "0x18AEECC", Length = "0x24C")]
		[Token(Token = "0x6000096")]
		internal void <onQueryPurchasesResponse>b__0() { }

	}

	[Token(Token = "0x400008A")]
	private const string k_AndroidPurchasesResponseListenerClassName = "com.android.billingclient.api.PurchasesResponseListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400008B")]
	private readonly Action<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>> m_OnQueryPurchasesResponse; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400008C")]
	private readonly IUtil m_Util; //Field offset: 0x28

	[Address(RVA = "0x18AED10", Offset = "0x18AED10", Length = "0x88")]
	[Token(Token = "0x6000093")]
	internal GooglePurchasesResponseListener(Action<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>> onQueryPurchasesResponse, IUtil util) { }

	[Address(RVA = "0x18AED98", Offset = "0x18AED98", Length = "0x12C")]
	[Preserve]
	[Token(Token = "0x6000094")]
	public void onQueryPurchasesResponse(AndroidJavaObject billingResult, AndroidJavaObject purchases) { }

}

