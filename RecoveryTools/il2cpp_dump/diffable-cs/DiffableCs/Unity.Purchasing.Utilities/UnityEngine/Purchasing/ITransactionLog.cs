namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000013")]
internal interface ITransactionLog
{

	[Token(Token = "0x6000033")]
	public bool HasRecordOf(string transactionID) { }

	[Token(Token = "0x6000034")]
	public void Record(string transactionID) { }

}

