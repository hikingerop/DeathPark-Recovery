//Type is in global namespace

[Token(Token = "0x2000115")]
public class CageTrigger : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000504")]
	public bool playerInside; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000505")]
	public GameObject battleObjects; //Field offset: 0x28

	[Address(RVA = "0xE3E1CC", Offset = "0xE3E1CC", Length = "0x8")]
	[Token(Token = "0x6000563")]
	public CageTrigger() { }

	[Address(RVA = "0xE3E1B0", Offset = "0xE3E1B0", Length = "0x1C")]
	[Token(Token = "0x6000562")]
	public void HideCage() { }

	[Address(RVA = "0xE3E0B8", Offset = "0xE3E0B8", Length = "0x70")]
	[Token(Token = "0x600055F")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE3E128", Offset = "0xE3E128", Length = "0x6C")]
	[Token(Token = "0x6000560")]
	private void OnTriggerExit(Collider other) { }

	[Address(RVA = "0xE3E194", Offset = "0xE3E194", Length = "0x1C")]
	[Token(Token = "0x6000561")]
	public void ShowCage() { }

}

