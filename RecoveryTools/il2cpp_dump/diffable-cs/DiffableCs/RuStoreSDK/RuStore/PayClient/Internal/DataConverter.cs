namespace RuStore.PayClient.Internal;

[Token(Token = "0x2000055")]
public static class DataConverter
{

	[Address(RVA = "0x13A6FE8", Offset = "0x13A6FE8", Length = "0x84")]
	[Token(Token = "0x6000101")]
	public static ApplicationSchemeWasNotProvided ConvertApplicationSchemeWasNotProvided(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A6DD0", Offset = "0x13A6DD0", Length = "0x19C")]
	[Token(Token = "0x60000FD")]
	public static Nullable<DateTime> ConvertDateTime(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A706C", Offset = "0x13A706C", Length = "0x84")]
	[Token(Token = "0x6000102")]
	public static EmptyPaymentTokenException ConvertEmptyPaymentTokenException(AndroidJavaObject obj) { }

	[Address(RVA = "0xF0FCAC", Offset = "0xF0FCAC", Length = "0x234")]
	[Token(Token = "0x60000FB")]
	public static Nullable<T> ConvertEnum(AndroidJavaObject obj) { }

	[Address(RVA = "0xF0FEE0", Offset = "0xF0FEE0", Length = "0x1F0")]
	[Token(Token = "0x60000FC")]
	public static T ConvertEnumStrict(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A2D84", Offset = "0x13A2D84", Length = "0x5F4")]
	[Token(Token = "0x60000FF")]
	public static RuStorePaymentException ConvertExceptionClasses(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A3D24", Offset = "0x13A3D24", Length = "0x608")]
	[Token(Token = "0x60000F4")]
	public static Product ConvertProduct(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A5F04", Offset = "0x13A5F04", Length = "0x790")]
	[Token(Token = "0x60000F8")]
	private static ProductPurchase ConvertProductPurchase(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A70F0", Offset = "0x13A70F0", Length = "0x204")]
	[Token(Token = "0x6000103")]
	public static ProductPurchaseCancelled ConvertProductPurchaseCancelled(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A72F4", Offset = "0x13A72F4", Length = "0x688")]
	[Token(Token = "0x6000104")]
	public static ProductPurchaseException ConvertProductPurchaseException(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A344C", Offset = "0x13A344C", Length = "0x45C")]
	[Token(Token = "0x60000FA")]
	public static ProductPurchaseResult ConvertProductPurchaseResult(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A4B5C", Offset = "0x13A4B5C", Length = "0x344")]
	[Token(Token = "0x60000F7")]
	public static IPurchase ConvertPurchase(AndroidJavaObject obj) { }

	[Address(RVA = "0x139F314", Offset = "0x139F314", Length = "0x140")]
	[Token(Token = "0x60000FE")]
	public static ValueTuple<PurchaseId, InvoiceId> ConvertPurchaseIdInvoiceIdPair(AndroidJavaObject purchaseIdObject, AndroidJavaObject invoiceIdObject) { }

	[Address(RVA = "0x13A797C", Offset = "0x13A797C", Length = "0x84")]
	[Token(Token = "0x6000105")]
	public static RuStorePayClientAlreadyExist ConvertRuStorePayClientAlreadyExist(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A7A00", Offset = "0x13A7A00", Length = "0x84")]
	[Token(Token = "0x6000106")]
	public static RuStorePayClientNotCreated ConvertRuStorePayClientNotCreated(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A7A84", Offset = "0x13A7A84", Length = "0x84")]
	[Token(Token = "0x6000107")]
	public static RuStorePayInvalidActivePurchase ConvertRuStorePayInvalidActivePurchase(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A7B08", Offset = "0x13A7B08", Length = "0x84")]
	[Token(Token = "0x6000108")]
	public static RuStorePayInvalidConsoleAppId ConvertRuStorePayInvalidConsoleAppId(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A7C10", Offset = "0x13A7C10", Length = "0x84")]
	[Token(Token = "0x600010A")]
	public static RuStorePaymentCommonException ConvertRuStorePaymentCommonException(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A7D98", Offset = "0x13A7D98", Length = "0x84")]
	[Token(Token = "0x6000100")]
	public static RuStorePaymentException ConvertRuStorePaymentException(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A7C94", Offset = "0x13A7C94", Length = "0x104")]
	[Token(Token = "0x600010B")]
	public static RuStorePaymentNetworkException ConvertRuStorePaymentNetworkException(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A7B8C", Offset = "0x13A7B8C", Length = "0x84")]
	[Token(Token = "0x6000109")]
	public static RuStorePaySignatureException ConvertRuStorePaySignatureException(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A55A0", Offset = "0x13A55A0", Length = "0x2BC")]
	[Token(Token = "0x60000F5")]
	private static SubscriptionInfo ConvertSubscriptionInfo(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A585C", Offset = "0x13A585C", Length = "0x6A8")]
	[Token(Token = "0x60000F6")]
	private static SubscriptionPeriod ConvertSubscriptionPeriod(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A6694", Offset = "0x13A6694", Length = "0x73C")]
	[Token(Token = "0x60000F9")]
	private static SubscriptionPurchase ConvertSubscriptionPurchase(AndroidJavaObject obj) { }

	[Address(RVA = "0x13A7E1C", Offset = "0x13A7E1C", Length = "0x2A0")]
	[Token(Token = "0x600010C")]
	private static ValueTuple<String, String, RuStoreError> ExtractNameMessageCause(AndroidJavaObject obj) { }

}

