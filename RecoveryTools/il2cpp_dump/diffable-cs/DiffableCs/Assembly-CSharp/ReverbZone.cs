//Type is in global namespace

[Token(Token = "0x2000215")]
public class ReverbZone : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008AD")]
	public GameObject reverb; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008AE")]
	public bool offOnExit; //Field offset: 0x28

	[Address(RVA = "0xE815CC", Offset = "0xE815CC", Length = "0x10")]
	[Token(Token = "0x6000B47")]
	public ReverbZone() { }

	[Address(RVA = "0xE814BC", Offset = "0xE814BC", Length = "0x84")]
	[Token(Token = "0x6000B45")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE81540", Offset = "0xE81540", Length = "0x8C")]
	[Token(Token = "0x6000B46")]
	private void OnTriggerExit(Collider other) { }

}

