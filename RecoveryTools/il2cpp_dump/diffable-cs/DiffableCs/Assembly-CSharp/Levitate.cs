//Type is in global namespace

[Token(Token = "0x20001A6")]
public class Levitate : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Range(0, 40)]
	[Token(Token = "0x40006C6")]
	public float degreesPerSecond; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Range(0.02, 0.2)]
	[Token(Token = "0x40006C7")]
	public float amplitude; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Range(0.1, 0.6)]
	[Token(Token = "0x40006C8")]
	public float frequency; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40006C9")]
	private Vector3 posOffset; //Field offset: 0x2C
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40006CA")]
	private Vector3 tempPos; //Field offset: 0x38

	[Address(RVA = "0xE598CC", Offset = "0xE598CC", Length = "0x20")]
	[Token(Token = "0x6000807")]
	public Levitate() { }

	[Address(RVA = "0xE597E0", Offset = "0xE597E0", Length = "0x30")]
	[Token(Token = "0x6000805")]
	private void Start() { }

	[Address(RVA = "0xE59810", Offset = "0xE59810", Length = "0xBC")]
	[Token(Token = "0x6000806")]
	private void Update() { }

}

