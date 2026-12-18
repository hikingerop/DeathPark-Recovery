namespace RuStore.PayClient.Internal;

[Token(Token = "0x2000051")]
public class PurchaseResponseListener : ResponseListener<IPurchase>
{
	[Token(Token = "0x40000C6")]
	private const string javaClassName = "ru.rustore.unitysdk.payclient.callbacks.PurchaseResponseListener"; //Field offset: 0x0

	[Address(RVA = "0x13A1D80", Offset = "0x13A1D80", Length = "0x80")]
	[Token(Token = "0x60000E9")]
	public PurchaseResponseListener(Action<RuStoreError> onFailure, Action<IPurchase> onSuccess) { }

	[Address(RVA = "0x13A4EA0", Offset = "0x13A4EA0", Length = "0x8")]
	[Token(Token = "0x60000EB")]
	protected virtual RuStoreError ConvertError(AndroidJavaObject errorObject) { }

	[Address(RVA = "0x13A4B48", Offset = "0x13A4B48", Length = "0x14")]
	[Token(Token = "0x60000EA")]
	protected virtual IPurchase ConvertResponse(AndroidJavaObject responseObject) { }

}

