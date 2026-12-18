namespace UnityEngine.Purchasing;

[Token(Token = "0x20000CD")]
public class PayoutDefinition
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x40001A9")]
	private string m_Subtype; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40001AA")]
	private string m_Data; //Field offset: 0x18

	[Address(RVA = "0x18958FC", Offset = "0x18958FC", Length = "0x20")]
	[Token(Token = "0x6000284")]
	public PayoutDefinition() { }

}

