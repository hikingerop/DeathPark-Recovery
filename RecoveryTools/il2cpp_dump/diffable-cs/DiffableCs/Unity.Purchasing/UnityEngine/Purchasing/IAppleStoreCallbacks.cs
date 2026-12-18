namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x20000EE")]
internal interface IAppleStoreCallbacks
{

	[NullableContext(2)]
	[Token(Token = "0x60002EB")]
	public void SetRestoreTransactionsCallback(Action<Boolean, String> successCallback) { }

}

