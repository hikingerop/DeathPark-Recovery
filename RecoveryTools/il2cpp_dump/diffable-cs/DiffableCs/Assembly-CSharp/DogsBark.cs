//Type is in global namespace

[Token(Token = "0x2000041")]
public class DogsBark : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400016D")]
	private AudioSource _dog; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400016E")]
	public GameObject dogHouse; //Field offset: 0x28

	[Address(RVA = "0xE18BD0", Offset = "0xE18BD0", Length = "0x8")]
	[Token(Token = "0x600010C")]
	public DogsBark() { }

	[Address(RVA = "0xE18A70", Offset = "0xE18A70", Length = "0xDC")]
	[Token(Token = "0x600010A")]
	private void OnTriggerEnter(Collider collider) { }

	[Address(RVA = "0xE18B4C", Offset = "0xE18B4C", Length = "0x84")]
	[Token(Token = "0x600010B")]
	private void OnTriggerExit(Collider collider) { }

	[Address(RVA = "0xE18A10", Offset = "0xE18A10", Length = "0x60")]
	[Token(Token = "0x6000109")]
	private void Start() { }

}

