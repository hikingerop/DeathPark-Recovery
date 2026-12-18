//Type is in global namespace

[Token(Token = "0x2000124")]
public class RadioOff : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000524")]
	private Radio _radio; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000525")]
	private AudioSource _audioSource; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000526")]
	public GameObject radio; //Field offset: 0x30

	[Address(RVA = "0xE3FEB8", Offset = "0xE3FEB8", Length = "0x8")]
	[Token(Token = "0x6000597")]
	public RadioOff() { }

	[Address(RVA = "0xE3FDE4", Offset = "0xE3FDE4", Length = "0xD4")]
	[Token(Token = "0x6000596")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE3FD54", Offset = "0xE3FD54", Length = "0x90")]
	[Token(Token = "0x6000595")]
	private void Start() { }

}

