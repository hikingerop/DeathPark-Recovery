//Type is in global namespace

[Token(Token = "0x2000227")]
public class WindowHit : Screamer
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008F6")]
	public GameObject window; //Field offset: 0x28

	[Address(RVA = "0xE835F0", Offset = "0xE835F0", Length = "0x8")]
	[Token(Token = "0x6000B96")]
	public WindowHit() { }

	[Address(RVA = "0xE834F4", Offset = "0xE834F4", Length = "0xFC")]
	[Token(Token = "0x6000B95")]
	private void OnTriggerEnter(Collider collider) { }

}

