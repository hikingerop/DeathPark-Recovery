//Type is in global namespace

[Token(Token = "0x2000114")]
public class TriggerMessage : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000503")]
	public string phraseName; //Field offset: 0x20

	[Address(RVA = "0xE3E0B0", Offset = "0xE3E0B0", Length = "0x8")]
	[Token(Token = "0x600055E")]
	public TriggerMessage() { }

	[Address(RVA = "0xE3DFD0", Offset = "0xE3DFD0", Length = "0xE0")]
	[Token(Token = "0x600055D")]
	private void OnTriggerEnter(Collider other) { }

}

