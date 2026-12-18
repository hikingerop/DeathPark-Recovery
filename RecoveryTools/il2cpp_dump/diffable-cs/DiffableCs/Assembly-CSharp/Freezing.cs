//Type is in global namespace

[Token(Token = "0x20000DB")]
public class Freezing : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003AF")]
	public GameObject fogConditioner; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003B0")]
	public GameObject fogRoom; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40003B1")]
	public GameObject pushPanel; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40003B2")]
	public AudioClip lastTicking; //Field offset: 0x38

	[Address(RVA = "0xE33C10", Offset = "0xE33C10", Length = "0x8")]
	[Token(Token = "0x600040B")]
	public Freezing() { }

	[Address(RVA = "0xE337E0", Offset = "0xE337E0", Length = "0x208")]
	[Token(Token = "0x6000409")]
	private void OnTriggerEnter(Collider collider) { }

	[Address(RVA = "0xE339E8", Offset = "0xE339E8", Length = "0x228")]
	[Token(Token = "0x600040A")]
	private void OnTriggerExit(Collider collider) { }

	[Address(RVA = "0xE337A8", Offset = "0xE337A8", Length = "0x38")]
	[Token(Token = "0x6000408")]
	private void Start() { }

}

