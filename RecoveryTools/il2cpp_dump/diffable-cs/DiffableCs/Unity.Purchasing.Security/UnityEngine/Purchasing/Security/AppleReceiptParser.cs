namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000008")]
public class AppleReceiptParser
{
	[Token(Token = "0x4000016")]
	private static Dictionary<String, Object> _mostRecentReceiptData; //Field offset: 0x0

	[Address(RVA = "0x18A27EC", Offset = "0x18A27EC", Length = "0x8C")]
	[Token(Token = "0x600005D")]
	private static AppleReceiptParser() { }

	[Address(RVA = "0x18A27E4", Offset = "0x18A27E4", Length = "0x8")]
	[Token(Token = "0x600005C")]
	public AppleReceiptParser() { }

	[Address(RVA = "0xEF9078", Offset = "0xEF9078", Length = "0x1F8")]
	[Token(Token = "0x600005B")]
	public static bool ArrayEquals(T[] a, T[] b) { }

	[Address(RVA = "0x18A2264", Offset = "0x18A2264", Length = "0x5C")]
	[Token(Token = "0x6000058")]
	private Asn1Node GetSetNode(Asn1Node data) { }

	[Address(RVA = "0x18A16EC", Offset = "0x18A16EC", Length = "0x14")]
	[Token(Token = "0x6000053")]
	public AppleReceipt Parse(Byte[] receiptData) { }

	[Address(RVA = "0x18A1700", Offset = "0x18A1700", Length = "0x638")]
	[Token(Token = "0x6000054")]
	internal AppleReceipt Parse(Byte[] receiptData, out PKCS7 receipt) { }

	[Address(RVA = "0x18A22C0", Offset = "0x18A22C0", Length = "0x444")]
	[Token(Token = "0x6000059")]
	private AppleInAppPurchaseReceipt ParseInAppReceipt(Asn1Node inApp) { }

	[Address(RVA = "0x18A1DFC", Offset = "0x18A1DFC", Length = "0x438")]
	[Token(Token = "0x6000057")]
	private AppleReceipt ParseReceipt(Asn1Node data) { }

	[Address(RVA = "0x18A2234", Offset = "0x18A2234", Length = "0x28")]
	[Token(Token = "0x6000056")]
	private static void PopCultureOffThread(CultureInfo originalCulture) { }

	[Address(RVA = "0x18A1D38", Offset = "0x18A1D38", Length = "0x98")]
	[Token(Token = "0x6000055")]
	private static CultureInfo PushInvariantCultureOnThread() { }

	[Address(RVA = "0x18A1648", Offset = "0x18A1648", Length = "0xA4")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000052")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x18A2704", Offset = "0x18A2704", Length = "0xE0")]
	[Token(Token = "0x600005A")]
	private static DateTime TryParseDateTimeNode(Asn1Node node) { }

}

