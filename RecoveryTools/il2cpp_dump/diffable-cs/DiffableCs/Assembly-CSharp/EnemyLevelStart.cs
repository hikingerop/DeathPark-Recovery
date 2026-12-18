//Type is in global namespace

[Token(Token = "0x200004E")]
public class EnemyLevelStart : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001AD")]
	public EnemyStartPoint startPoint; //Field offset: 0x20

	[Address(RVA = "0xE1BA08", Offset = "0xE1BA08", Length = "0x8")]
	[Token(Token = "0x6000165")]
	public EnemyLevelStart() { }

}

