namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000014")]
internal class TransactionLog : ITransactionLog
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x400001F")]
	private readonly string m_PersistentDataPath; //Field offset: 0x10

	[Address(RVA = "0x18D2F48", Offset = "0x18D2F48", Length = "0xC0")]
	[Token(Token = "0x6000035")]
	public TransactionLog(string persistentDataPath) { }

	[Address(RVA = "0x18D31F0", Offset = "0x18D31F0", Length = "0x168")]
	[Token(Token = "0x6000039")]
	private static string ComputeHash(string transactionID) { }

	[Address(RVA = "0x18D3064", Offset = "0x18D3064", Length = "0x78")]
	[Token(Token = "0x6000038")]
	private static string GetRecordPath(string dataPath, string transactionID) { }

	[Address(RVA = "0x18D3008", Offset = "0x18D3008", Length = "0x5C")]
	[Token(Token = "0x6000036")]
	public override bool HasRecordOf(string transactionID) { }

	[Address(RVA = "0x18D30DC", Offset = "0x18D30DC", Length = "0x114")]
	[Token(Token = "0x6000037")]
	public override void Record(string transactionID) { }

}

