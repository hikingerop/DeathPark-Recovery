namespace System.Diagnostics.Contracts;

[Token(Token = "0x2000564")]
public static class Contract
{

	[Address(RVA = "0xF09790", Offset = "0xF09790", Length = "0x414")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6002831")]
	public static bool ForAll(IEnumerable<T> collection, Predicate<T> predicate) { }

}

