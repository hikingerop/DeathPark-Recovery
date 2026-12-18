//Type is in global namespace

[Token(Token = "0x2000107")]
public class CoridorFake : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004B9")]
	public GameObject doorCoridorThis; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004BA")]
	public GameObject enterPlace; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40004BB")]
	public GameObject thisCoridor; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40004BC")]
	public GameObject coridorToSecondRoom; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40004BD")]
	public TriggerOnEnterFive triggerOnEnterFive; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40004BE")]
	public float rotateY; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40004BF")]
	public float invertZ; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40004C0")]
	public float invertX; //Field offset: 0x50

	[Address(RVA = "0xE3C19C", Offset = "0xE3C19C", Length = "0x8")]
	[Token(Token = "0x600050F")]
	public CoridorFake() { }

	[Address(RVA = "0xE3BFBC", Offset = "0xE3BFBC", Length = "0x180")]
	[Token(Token = "0x600050D")]
	private void OnTriggerStay(Collider collider) { }

	[Address(RVA = "0xE3C13C", Offset = "0xE3C13C", Length = "0x60")]
	[Token(Token = "0x600050E")]
	private bool СheckVisible(GameObject target) { }

}

