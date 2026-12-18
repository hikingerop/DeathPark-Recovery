namespace UnityEngine.Purchasing.Interfaces;

[NullableContext(2)]
[Token(Token = "0x200011C")]
internal interface IRestoreTransactionsUseCase
{

	[Token(Token = "0x6000353")]
	public void RestoreTransactions(Action<Boolean, String> callback) { }

}

