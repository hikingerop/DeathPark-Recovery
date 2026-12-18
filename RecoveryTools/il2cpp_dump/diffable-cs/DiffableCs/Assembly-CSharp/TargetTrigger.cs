//Type is in global namespace

[Token(Token = "0x2000128")]
public class TargetTrigger : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400052C")]
	public string target; //Field offset: 0x20

	[Address(RVA = "0xE401EC", Offset = "0xE401EC", Length = "0x8")]
	[Token(Token = "0x60005A0")]
	public TargetTrigger() { }

	[Address(RVA = "0xE40148", Offset = "0xE40148", Length = "0xA4")]
	[Token(Token = "0x600059F")]
	private void OnTriggerEnter(Collider other) { }

}

