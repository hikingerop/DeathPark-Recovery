//Type is in global namespace

[Token(Token = "0x20000ED")]
public class PlayerLevelStart : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400041A")]
	public PlayerStartPoint startPoint; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400041B")]
	public bool isSitting; //Field offset: 0x24

	[Address(RVA = "0xE37C70", Offset = "0xE37C70", Length = "0x8")]
	[Token(Token = "0x6000484")]
	public PlayerLevelStart() { }

}

