namespace GameObjects.Triggers;

[Token(Token = "0x20002DF")]
public class SpecialOrder : MonoBehaviour
{

	[Address(RVA = "0xEA85D0", Offset = "0xEA85D0", Length = "0x8")]
	[Token(Token = "0x6000FDD")]
	public SpecialOrder() { }

	[Address(RVA = "0xEA8498", Offset = "0xEA8498", Length = "0x138")]
	[Token(Token = "0x6000FDC")]
	private void OnTriggerEnter(Collider other) { }

}

