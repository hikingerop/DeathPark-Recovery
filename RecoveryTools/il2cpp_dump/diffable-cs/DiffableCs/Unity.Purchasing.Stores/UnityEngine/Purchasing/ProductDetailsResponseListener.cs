namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000032")]
internal class ProductDetailsResponseListener : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x2000033")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40000A0")]
		public AndroidJavaObject queryProductDetailsResult; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x40000A1")]
		public ProductDetailsResponseListener <>4__this; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40000A2")]
		public AndroidJavaObject billingResult; //Field offset: 0x20

		[Address(RVA = "0x18AFB48", Offset = "0x18AFB48", Length = "0x8")]
		[Token(Token = "0x60000A4")]
		public <>c__DisplayClass5_0() { }

		[Address(RVA = "0x18AFB50", Offset = "0x18AFB50", Length = "0x37C")]
		[Token(Token = "0x60000A5")]
		internal void <onProductDetailsResponse>b__0() { }

	}

	[Token(Token = "0x400009C")]
	private const string k_AndroidProductDetailsResponseListenerClassName = "com.android.billingclient.api.ProductDetailsResponseListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400009D")]
	private readonly Action<IGoogleBillingResult, List`1<AndroidJavaObject>> m_OnProductDetailsResponse; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400009E")]
	private readonly IUtil m_Util; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400009F")]
	private readonly ITelemetryDiagnostics m_TelemetryDiagnostics; //Field offset: 0x30

	[Address(RVA = "0x18AF984", Offset = "0x18AF984", Length = "0x98")]
	[Token(Token = "0x60000A2")]
	internal ProductDetailsResponseListener(Action<IGoogleBillingResult, List`1<AndroidJavaObject>> onProductDetailsResponseAction, IUtil util, ITelemetryDiagnostics telemetryDiagnostics) { }

	[Address(RVA = "0x18AFA1C", Offset = "0x18AFA1C", Length = "0x12C")]
	[Preserve]
	[Token(Token = "0x60000A3")]
	public void onProductDetailsResponse(AndroidJavaObject billingResult, AndroidJavaObject queryProductDetailsResult) { }

}

