//Type is in global namespace

[Token(Token = "0x20000D6")]
public class InventoryEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003A4")]
	public InventoryCell Item; //Field offset: 0x10

	[Address(RVA = "0xE334A8", Offset = "0xE334A8", Length = "0x6C")]
	[Token(Token = "0x6000400")]
	public InventoryEventArgs(InventoryCell item) { }

}

