//Type is in global namespace

[Token(Token = "0x2000259")]
public class ResetPosition : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400095A")]
	public float distanceToReset; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400095B")]
	private Vector3 startPosition; //Field offset: 0x24

	[Address(RVA = "0xE85D4C", Offset = "0xE85D4C", Length = "0x10")]
	[Token(Token = "0x6000C3F")]
	public ResetPosition() { }

	[Address(RVA = "0xE85C24", Offset = "0xE85C24", Length = "0x30")]
	[Token(Token = "0x6000C3D")]
	private void Start() { }

	[Address(RVA = "0xE85C54", Offset = "0xE85C54", Length = "0xF8")]
	[Token(Token = "0x6000C3E")]
	private void Update() { }

}

