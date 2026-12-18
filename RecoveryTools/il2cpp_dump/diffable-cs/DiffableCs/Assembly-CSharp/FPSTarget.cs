//Type is in global namespace

[Token(Token = "0x2000031")]
public class FPSTarget : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400012A")]
	public int targetFPS; //Field offset: 0x20

	[Address(RVA = "0xE14510", Offset = "0xE14510", Length = "0x8")]
	[Token(Token = "0x60000C1")]
	public FPSTarget() { }

	[Address(RVA = "0xE144A4", Offset = "0xE144A4", Length = "0x68")]
	[Token(Token = "0x60000BF")]
	private void Start() { }

	[Address(RVA = "0xE1450C", Offset = "0xE1450C", Length = "0x4")]
	[Token(Token = "0x60000C0")]
	private void Update() { }

}

