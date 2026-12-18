//Type is in global namespace

[Token(Token = "0x2000121")]
public class FlashlightOnOff : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400051F")]
	public bool turnOnWhenInside; //Field offset: 0x20

	[Address(RVA = "0xE3FB24", Offset = "0xE3FB24", Length = "0x8")]
	[Token(Token = "0x6000590")]
	public FlashlightOnOff() { }

	[Address(RVA = "0xE3F754", Offset = "0xE3F754", Length = "0x1E8")]
	[Token(Token = "0x600058E")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE3F93C", Offset = "0xE3F93C", Length = "0x1E8")]
	[Token(Token = "0x600058F")]
	private void OnTriggerExit(Collider other) { }

}

