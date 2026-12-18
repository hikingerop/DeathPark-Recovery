namespace RuStore.PayClient.Internal;

[Token(Token = "0x200004B")]
public class ConfirmTwoStepPurchaseResponseListener : SimpleResponseListener
{
	[Token(Token = "0x40000BC")]
	private const string javaClassName = "ru.rustore.unitysdk.payclient.callbacks.ConfirmTwoStepPurchaseListener"; //Field offset: 0x0

	[Address(RVA = "0x13A29E0", Offset = "0x13A29E0", Length = "0x64")]
	[Token(Token = "0x60000DA")]
	public ConfirmTwoStepPurchaseResponseListener(Action<RuStoreError> onFailure, Action onSuccess) { }

	[Address(RVA = "0x13A3378", Offset = "0x13A3378", Length = "0x8")]
	[Token(Token = "0x60000DB")]
	protected virtual RuStoreError ConvertError(AndroidJavaObject errorObject) { }

}

