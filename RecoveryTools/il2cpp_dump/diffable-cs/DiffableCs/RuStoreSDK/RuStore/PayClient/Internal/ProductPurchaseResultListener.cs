namespace RuStore.PayClient.Internal;

[Token(Token = "0x200004C")]
public class ProductPurchaseResultListener : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x200004D")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C0")]
		public ProductPurchaseResultListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000C1")]
		public ProductPurchaseResult response; //Field offset: 0x18

		[Address(RVA = "0x13A3444", Offset = "0x13A3444", Length = "0x8")]
		[Token(Token = "0x60000DF")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x13A3974", Offset = "0x13A3974", Length = "0x30")]
		[Token(Token = "0x60000E0")]
		internal void <OnSuccess>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200004E")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C2")]
		public ProductPurchaseResultListener <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000C3")]
		public RuStorePaymentException error; //Field offset: 0x18

		[Address(RVA = "0x13A396C", Offset = "0x13A396C", Length = "0x8")]
		[Token(Token = "0x60000E1")]
		public <>c__DisplayClass5_0() { }

		[Address(RVA = "0x13A39A4", Offset = "0x13A39A4", Length = "0x30")]
		[Token(Token = "0x60000E2")]
		internal void <OnFailure>b__0() { }

	}

	[Token(Token = "0x40000BD")]
	private const string javaClassName = "ru.rustore.unitysdk.payclient.callbacks.ProductPurchaseResultListener"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000BE")]
	private Action<ProductPurchaseResult> onSuccessAction; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000BF")]
	private Action<RuStoreError> onFailureAction; //Field offset: 0x28

	[Address(RVA = "0x13A22DC", Offset = "0x13A22DC", Length = "0x88")]
	[Token(Token = "0x60000DC")]
	public ProductPurchaseResultListener(Action<RuStoreError> onFailure, Action<ProductPurchaseResult> onSuccess) { }

	[Address(RVA = "0x13A38A8", Offset = "0x13A38A8", Length = "0xC4")]
	[Token(Token = "0x60000DE")]
	public void OnFailure(AndroidJavaObject errorObject) { }

	[Address(RVA = "0x13A3380", Offset = "0x13A3380", Length = "0xC4")]
	[Token(Token = "0x60000DD")]
	public void OnSuccess(AndroidJavaObject responseObject) { }

}

