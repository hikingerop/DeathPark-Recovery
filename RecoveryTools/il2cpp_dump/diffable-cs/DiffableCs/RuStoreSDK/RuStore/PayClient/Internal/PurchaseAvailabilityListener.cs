namespace RuStore.PayClient.Internal;

[Token(Token = "0x2000050")]
public class PurchaseAvailabilityListener : ResponseListener<PurchaseAvailabilityResult>
{
	[Token(Token = "0x40000C5")]
	private const string javaClassName = "ru.rustore.unitysdk.payclient.callbacks.PurchaseAvailabilityListener"; //Field offset: 0x0

	[Address(RVA = "0x13A135C", Offset = "0x13A135C", Length = "0x80")]
	[Token(Token = "0x60000E6")]
	public PurchaseAvailabilityListener(Action<RuStoreError> onFailure, Action<PurchaseAvailabilityResult> onSuccess) { }

	[Address(RVA = "0x13A4B40", Offset = "0x13A4B40", Length = "0x8")]
	[Token(Token = "0x60000E8")]
	protected virtual RuStoreError ConvertError(AndroidJavaObject errorObject) { }

	[Address(RVA = "0x13A4334", Offset = "0x13A4334", Length = "0x4D8")]
	[Token(Token = "0x60000E7")]
	protected virtual PurchaseAvailabilityResult ConvertResponse(AndroidJavaObject responseObject) { }

}

