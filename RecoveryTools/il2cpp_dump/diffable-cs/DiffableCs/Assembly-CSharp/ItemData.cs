//Type is in global namespace

[CreateAssetMenu(fileName = "ItemData", menuName = "Inventory/Item data")]
[Token(Token = "0x20000D7")]
public class ItemData : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003A5")]
	public string name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003A6")]
	public Sprite image; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003A7")]
	public bool notDropped; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x40003A8")]
	public bool notShowInInventory; //Field offset: 0x29
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x40003A9")]
	public bool reusable; //Field offset: 0x2A
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40003AA")]
	public string messageOnPickup; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40003AB")]
	public string messageOnDrop; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40003AC")]
	public string hintIdPickup; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40003AD")]
	public string hintIdDrop; //Field offset: 0x48

	[Address(RVA = "0xE33514", Offset = "0xE33514", Length = "0x8")]
	[Token(Token = "0x6000401")]
	public ItemData() { }

}

