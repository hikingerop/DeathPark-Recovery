//Type is in global namespace

[Token(Token = "0x200001A")]
public class ClownLookAtPlayer : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400007B")]
	public Transform target; //Field offset: 0x20

	[Address(RVA = "0xE1125C", Offset = "0xE1125C", Length = "0x8")]
	[Token(Token = "0x6000074")]
	public ClownLookAtPlayer() { }

	[Address(RVA = "0xE11234", Offset = "0xE11234", Length = "0x28")]
	[Token(Token = "0x6000073")]
	private void LateUpdate() { }

	[Address(RVA = "0xE111BC", Offset = "0xE111BC", Length = "0x78")]
	[Token(Token = "0x6000072")]
	private void Start() { }

}

