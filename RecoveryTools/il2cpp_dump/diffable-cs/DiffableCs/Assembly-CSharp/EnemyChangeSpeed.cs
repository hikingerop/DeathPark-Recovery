//Type is in global namespace

[Token(Token = "0x200004B")]
public class EnemyChangeSpeed : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001A6")]
	public float newSpeed; //Field offset: 0x20

	[Address(RVA = "0xE1B774", Offset = "0xE1B774", Length = "0x8")]
	[Token(Token = "0x6000159")]
	public EnemyChangeSpeed() { }

	[Address(RVA = "0xE1B6CC", Offset = "0xE1B6CC", Length = "0xA8")]
	[Token(Token = "0x6000158")]
	private void OnTriggerEnter(Collider other) { }

}

