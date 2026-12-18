//Type is in global namespace

[Token(Token = "0x2000120")]
public class FlashlightOn : MonoBehaviour
{

	[Address(RVA = "0xE3F74C", Offset = "0xE3F74C", Length = "0x8")]
	[Token(Token = "0x600058D")]
	public FlashlightOn() { }

	[Address(RVA = "0xE3F5EC", Offset = "0xE3F5EC", Length = "0x160")]
	[Token(Token = "0x600058C")]
	private void OnTriggerStay(Collider other) { }

}

