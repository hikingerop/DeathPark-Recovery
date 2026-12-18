//Type is in global namespace

[Token(Token = "0x2000126")]
public class ReverbOff : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400052A")]
	public GameObject reverbZone; //Field offset: 0x20

	[Address(RVA = "0xE400B4", Offset = "0xE400B4", Length = "0x8")]
	[Token(Token = "0x600059C")]
	public ReverbOff() { }

	[Address(RVA = "0xE40030", Offset = "0xE40030", Length = "0x84")]
	[Token(Token = "0x600059B")]
	private void OnTriggerEnter(Collider other) { }

}

