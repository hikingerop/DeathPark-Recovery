namespace UnityEngine.Purchasing;

[Token(Token = "0x20000F8")]
public class UnifiedReceipt
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000242")]
	public string Payload; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000243")]
	public string Store; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000244")]
	public string TransactionID; //Field offset: 0x20

	[Address(RVA = "0x1897D30", Offset = "0x1897D30", Length = "0x8")]
	[Token(Token = "0x6000306")]
	public UnifiedReceipt() { }

}

