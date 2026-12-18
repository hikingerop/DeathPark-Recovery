//Type is in global namespace

[Token(Token = "0x2000127")]
public class ReverbOn : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400052B")]
	public GameObject reverbZone; //Field offset: 0x20

	[Address(RVA = "0xE40140", Offset = "0xE40140", Length = "0x8")]
	[Token(Token = "0x600059E")]
	public ReverbOn() { }

	[Address(RVA = "0xE400BC", Offset = "0xE400BC", Length = "0x84")]
	[Token(Token = "0x600059D")]
	private void OnTriggerEnter(Collider other) { }

}

