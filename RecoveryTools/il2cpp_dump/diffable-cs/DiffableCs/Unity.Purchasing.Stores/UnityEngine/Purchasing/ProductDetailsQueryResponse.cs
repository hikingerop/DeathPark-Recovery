namespace UnityEngine.Purchasing;

[Token(Token = "0x2000037")]
internal class ProductDetailsQueryResponse : IProductDetailsQueryResponse
{
	[CompilerGenerated]
	[Token(Token = "0x2000038")]
	private sealed class <>c
	{
		[Token(Token = "0x40000AD")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40000AE")]
		public static Func<AndroidJavaObject, AndroidJavaObject> <>9__2_0; //Field offset: 0x8
		[Token(Token = "0x40000AF")]
		public static Func<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>, Boolean> <>9__3_0; //Field offset: 0x10
		[Token(Token = "0x40000B0")]
		public static Func<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>, IEnumerable`1<AndroidJavaObject>> <>9__3_1; //Field offset: 0x18
		[Token(Token = "0x40000B1")]
		public static Func<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>, IGoogleBillingResult> <>9__4_0; //Field offset: 0x20
		[Token(Token = "0x40000B2")]
		public static Func<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>, IGoogleBillingResult> <>9__5_0; //Field offset: 0x28
		[Token(Token = "0x40000B3")]
		public static Func<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>, IGoogleBillingResult> <>9__5_1; //Field offset: 0x30

		[Address(RVA = "0x18B1158", Offset = "0x18B1158", Length = "0x5C")]
		[Token(Token = "0x60000B8")]
		private static <>c() { }

		[Address(RVA = "0x18B11B4", Offset = "0x18B11B4", Length = "0x8")]
		[Token(Token = "0x60000B9")]
		public <>c() { }

		[Address(RVA = "0x18B11BC", Offset = "0x18B11BC", Length = "0x8")]
		[Token(Token = "0x60000BA")]
		internal AndroidJavaObject <AddResponse>b__2_0(AndroidJavaObject product) { }

		[Address(RVA = "0x18B127C", Offset = "0x18B127C", Length = "0x8")]
		[Token(Token = "0x60000BE")]
		internal IGoogleBillingResult <GetRecoverableBillingResponseCode>b__5_0(ValueTuple<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>> response) { }

		[Address(RVA = "0x18B1284", Offset = "0x18B1284", Length = "0x8")]
		[Token(Token = "0x60000BF")]
		internal IGoogleBillingResult <GetRecoverableBillingResponseCode>b__5_1(ValueTuple<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>> response) { }

		[Address(RVA = "0x18B1274", Offset = "0x18B1274", Length = "0x8")]
		[Token(Token = "0x60000BD")]
		internal IGoogleBillingResult <IsRecoverable>b__4_0(ValueTuple<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>> response) { }

		[Address(RVA = "0x18B11C4", Offset = "0x18B11C4", Length = "0xA8")]
		[Token(Token = "0x60000BB")]
		internal bool <ProductDetails>b__3_0(ValueTuple<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>> response) { }

		[Address(RVA = "0x18B126C", Offset = "0x18B126C", Length = "0x8")]
		[Token(Token = "0x60000BC")]
		internal IEnumerable<AndroidJavaObject> <ProductDetails>b__3_1(ValueTuple<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>> response) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000AC")]
	private readonly ConcurrentBag<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>> m_Responses; //Field offset: 0x10

	[Address(RVA = "0x18B10DC", Offset = "0x18B10DC", Length = "0x7C")]
	[Token(Token = "0x60000B7")]
	public ProductDetailsQueryResponse() { }

	[Address(RVA = "0x18B0780", Offset = "0x18B0780", Length = "0x194")]
	[Token(Token = "0x60000B0")]
	public override void AddResponse(IGoogleBillingResult billingResult, IEnumerable<AndroidJavaObject> productDetails) { }

	[Address(RVA = "0x18B0284", Offset = "0x18B0284", Length = "0x4FC")]
	[Token(Token = "0x60000AF")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x18B0C58", Offset = "0x18B0C58", Length = "0x30C")]
	[Token(Token = "0x60000B3")]
	public override GoogleBillingResponseCode GetRecoverableBillingResponseCode() { }

	[Address(RVA = "0x18B1034", Offset = "0x18B1034", Length = "0xA8")]
	[Token(Token = "0x60000B6")]
	private static bool IsDeveloperError(IGoogleBillingResult billingResult) { }

	[Address(RVA = "0x18B0AE4", Offset = "0x18B0AE4", Length = "0x174")]
	[Token(Token = "0x60000B2")]
	public override bool IsRecoverable() { }

	[Address(RVA = "0x18B0F64", Offset = "0x18B0F64", Length = "0x28")]
	[Token(Token = "0x60000B4")]
	private static bool IsRecoverable(IGoogleBillingResult billingResult) { }

	[Address(RVA = "0x18B0F8C", Offset = "0x18B0F8C", Length = "0xA8")]
	[Token(Token = "0x60000B5")]
	private static bool IsServiceUnavailable(IGoogleBillingResult billingResult) { }

	[Address(RVA = "0x18B0914", Offset = "0x18B0914", Length = "0x1D0")]
	[Token(Token = "0x60000B1")]
	public override List<AndroidJavaObject> ProductDetails() { }

}

