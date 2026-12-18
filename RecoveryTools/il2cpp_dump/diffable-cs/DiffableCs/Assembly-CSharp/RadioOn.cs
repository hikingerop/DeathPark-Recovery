//Type is in global namespace

[Token(Token = "0x2000125")]
public class RadioOn : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000527")]
	private Radio _radio; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000528")]
	private AudioSource _audioSource; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000529")]
	public GameObject radio; //Field offset: 0x30

	[Address(RVA = "0xE40028", Offset = "0xE40028", Length = "0x8")]
	[Token(Token = "0x600059A")]
	public RadioOn() { }

	[Address(RVA = "0xE3FF50", Offset = "0xE3FF50", Length = "0xD8")]
	[Token(Token = "0x6000599")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE3FEC0", Offset = "0xE3FEC0", Length = "0x90")]
	[Token(Token = "0x6000598")]
	private void Start() { }

}

