//Type is in global namespace

[Token(Token = "0x2000106")]
public class Coridor : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004AC")]
	public GameObject doorCoridorThis; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004AD")]
	public GameObject enterPlace; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40004AE")]
	public GameObject thisCoridor; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40004AF")]
	public GameObject nextCoridor; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40004B0")]
	public GameObject nextCoridorTrigger; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40004B1")]
	public GameObject nextGraffity; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40004B2")]
	public GameObject coridorToSecondRoom; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40004B3")]
	public TriggerOnEnterFive triggerOnEnterFive; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40004B4")]
	public float rotateY; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40004B5")]
	public float invertZ; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40004B6")]
	public float invertX; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40004B7")]
	public string currentCoridorName; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40004B8")]
	public string nextCoridorName; //Field offset: 0x78

	[Address(RVA = "0xE3BFB4", Offset = "0xE3BFB4", Length = "0x8")]
	[Token(Token = "0x600050C")]
	public Coridor() { }

	[Address(RVA = "0xE3B868", Offset = "0xE3B868", Length = "0x36C")]
	[Token(Token = "0x600050A")]
	private void OnTriggerStay(Collider collider) { }

	[Address(RVA = "0xE3BBD4", Offset = "0xE3BBD4", Length = "0x60")]
	[Token(Token = "0x600050B")]
	private bool СheckVisible(GameObject target) { }

}

