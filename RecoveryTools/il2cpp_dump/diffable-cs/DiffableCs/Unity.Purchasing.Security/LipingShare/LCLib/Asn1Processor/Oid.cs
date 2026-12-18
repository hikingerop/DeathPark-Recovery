namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000006")]
internal class Oid
{
	[Token(Token = "0x4000015")]
	private static StringDictionary oidDictionary; //Field offset: 0x0

	[Address(RVA = "0x189F264", Offset = "0x189F264", Length = "0x8")]
	[Token(Token = "0x600004E")]
	public Oid() { }

	[Address(RVA = "0x18A1054", Offset = "0x18A1054", Length = "0xB4")]
	[Token(Token = "0x600004B")]
	public string Decode(Byte[] data) { }

	[Address(RVA = "0x18A1108", Offset = "0x18A1108", Length = "0x278")]
	[Token(Token = "0x600004C")]
	public override string Decode(Stream bt) { }

	[Address(RVA = "0x18A1380", Offset = "0x18A1380", Length = "0x5C")]
	[Token(Token = "0x600004F")]
	protected int DecodeValue(Stream bt, ref ulong v) { }

	[Address(RVA = "0x189F26C", Offset = "0x189F26C", Length = "0xA4")]
	[Token(Token = "0x600004A")]
	public string GetOidName(string inOidStr) { }

	[Address(RVA = "0x18A13DC", Offset = "0x18A13DC", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x600004D")]
	private static void ResetStaticsOnLoad() { }

}

