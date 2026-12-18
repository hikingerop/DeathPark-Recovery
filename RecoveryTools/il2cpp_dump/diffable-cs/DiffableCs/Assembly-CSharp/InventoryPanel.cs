//Type is in global namespace

[Token(Token = "0x2000175")]
public class InventoryPanel : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000640")]
	private bool _isInventoryPanelVisible; //Field offset: 0x20

	[Address(RVA = "0xE506C8", Offset = "0xE506C8", Length = "0x10")]
	[Token(Token = "0x6000726")]
	public InventoryPanel() { }

	[Address(RVA = "0xE50678", Offset = "0xE50678", Length = "0x50")]
	[Token(Token = "0x6000725")]
	private void ChangeVisibleInventoryPanel() { }

	[Address(RVA = "0xE5041C", Offset = "0xE5041C", Length = "0x128")]
	[Token(Token = "0x6000724")]
	private void Start() { }

}

