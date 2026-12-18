//Type is in global namespace

[Token(Token = "0x2000122")]
public class FogOff : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000520")]
	public GameObject fog; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000521")]
	public GameObject reverbZone; //Field offset: 0x28

	[Address(RVA = "0xE3FC38", Offset = "0xE3FC38", Length = "0x8")]
	[Token(Token = "0x6000592")]
	public FogOff() { }

	[Address(RVA = "0xE3FB2C", Offset = "0xE3FB2C", Length = "0x10C")]
	[Token(Token = "0x6000591")]
	private void OnTriggerEnter(Collider other) { }

}

