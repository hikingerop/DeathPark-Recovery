//Type is in global namespace

[Token(Token = "0x200002E")]
public class FogTent : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000123")]
	public GameObject fog; //Field offset: 0x20

	[Address(RVA = "0xE140CC", Offset = "0xE140CC", Length = "0x8")]
	[Token(Token = "0x60000BA")]
	public FogTent() { }

	[Address(RVA = "0xE13FD4", Offset = "0xE13FD4", Length = "0xF8")]
	[Token(Token = "0x60000B9")]
	private void OnTriggerExit(Collider other) { }

	[Address(RVA = "0xE13EDC", Offset = "0xE13EDC", Length = "0xF8")]
	[Token(Token = "0x60000B8")]
	private void OnTriggerStay(Collider other) { }

}

