namespace RuStore.PayClient.Internal;

[Token(Token = "0x200004A")]
public class CancelTwoStepPurchaseResponseListener : SimpleResponseListener
{
	[Token(Token = "0x40000BB")]
	private const string javaClassName = "ru.rustore.unitysdk.payclient.callbacks.CancelTwoStepPurchaseListener"; //Field offset: 0x0

	[Address(RVA = "0x13A2BD8", Offset = "0x13A2BD8", Length = "0x64")]
	[Token(Token = "0x60000D8")]
	public CancelTwoStepPurchaseResponseListener(Action<RuStoreError> onFailure, Action onSuccess) { }

	[Address(RVA = "0x13A2D7C", Offset = "0x13A2D7C", Length = "0x8")]
	[Token(Token = "0x60000D9")]
	protected virtual RuStoreError ConvertError(AndroidJavaObject errorObject) { }

}

