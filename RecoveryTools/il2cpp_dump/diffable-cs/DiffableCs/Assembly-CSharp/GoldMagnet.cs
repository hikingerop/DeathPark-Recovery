//Type is in global namespace

[Token(Token = "0x20000E0")]
public class GoldMagnet : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003CB")]
	private SphereCollider _sphere; //Field offset: 0x20

	[Address(RVA = "0xE34F44", Offset = "0xE34F44", Length = "0x8")]
	[Token(Token = "0x6000425")]
	public GoldMagnet() { }

	[Address(RVA = "0xE34EB0", Offset = "0xE34EB0", Length = "0x94")]
	[Token(Token = "0x6000424")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE34E30", Offset = "0xE34E30", Length = "0x80")]
	[Token(Token = "0x6000423")]
	private void Start() { }

}

