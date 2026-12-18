//Type is in global namespace

[Token(Token = "0x2000123")]
public class FogOn : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000522")]
	public GameObject fog; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000523")]
	public GameObject reverbZone; //Field offset: 0x28

	[Address(RVA = "0xE3FD4C", Offset = "0xE3FD4C", Length = "0x8")]
	[Token(Token = "0x6000594")]
	public FogOn() { }

	[Address(RVA = "0xE3FC40", Offset = "0xE3FC40", Length = "0x10C")]
	[Token(Token = "0x6000593")]
	private void OnTriggerEnter(Collider other) { }

}

