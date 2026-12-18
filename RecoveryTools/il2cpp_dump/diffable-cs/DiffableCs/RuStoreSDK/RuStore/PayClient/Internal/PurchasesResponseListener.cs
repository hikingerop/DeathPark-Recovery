namespace RuStore.PayClient.Internal;

[Token(Token = "0x2000052")]
public class PurchasesResponseListener : ResponseListener<List`1<IPurchase>>
{
	[Token(Token = "0x40000C7")]
	private const string javaClassName = "ru.rustore.unitysdk.payclient.callbacks.PurchasesResponseListener"; //Field offset: 0x0

	[Address(RVA = "0x13A1B6C", Offset = "0x13A1B6C", Length = "0x80")]
	[Token(Token = "0x60000EC")]
	public PurchasesResponseListener(Action<RuStoreError> onFailure, Action<List`1<IPurchase>> onSuccess) { }

	[Address(RVA = "0x13A51F8", Offset = "0x13A51F8", Length = "0x8")]
	[Token(Token = "0x60000EE")]
	protected virtual RuStoreError ConvertError(AndroidJavaObject errorObject) { }

	[Address(RVA = "0x13A4EA8", Offset = "0x13A4EA8", Length = "0x350")]
	[Token(Token = "0x60000ED")]
	protected virtual List<IPurchase> ConvertResponse(AndroidJavaObject responseObject) { }

}

