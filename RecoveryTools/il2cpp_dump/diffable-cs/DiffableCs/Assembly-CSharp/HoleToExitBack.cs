//Type is in global namespace

[Token(Token = "0x2000101")]
public class HoleToExitBack : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400048D")]
	public bool playerInTheHole; //Field offset: 0x20

	[Address(RVA = "0xE3ABAC", Offset = "0xE3ABAC", Length = "0x8")]
	[Token(Token = "0x60004F0")]
	public HoleToExitBack() { }

	[Address(RVA = "0xE3AAE0", Offset = "0xE3AAE0", Length = "0x68")]
	[Token(Token = "0x60004EE")]
	private void OnTriggerEnter(Collider collider) { }

	[Address(RVA = "0xE3AB48", Offset = "0xE3AB48", Length = "0x64")]
	[Token(Token = "0x60004EF")]
	private void OnTriggerExit(Collider collider) { }

}

