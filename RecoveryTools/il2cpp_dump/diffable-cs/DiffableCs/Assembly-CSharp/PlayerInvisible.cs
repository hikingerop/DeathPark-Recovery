//Type is in global namespace

[Token(Token = "0x20000EB")]
public class PlayerInvisible : MonoBehaviour
{

	[Address(RVA = "0xE37C3C", Offset = "0xE37C3C", Length = "0x8")]
	[Token(Token = "0x6000482")]
	public PlayerInvisible() { }

	[Address(RVA = "0xE37A5C", Offset = "0xE37A5C", Length = "0xF0")]
	[Token(Token = "0x6000480")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE37B4C", Offset = "0xE37B4C", Length = "0xF0")]
	[Token(Token = "0x6000481")]
	private void OnTriggerExit(Collider other) { }

}

