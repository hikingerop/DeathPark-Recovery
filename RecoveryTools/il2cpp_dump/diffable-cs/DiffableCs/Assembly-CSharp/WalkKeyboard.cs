//Type is in global namespace

[Token(Token = "0x200017E")]
public class WalkKeyboard : WalkBase
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400064D")]
	private bool _inventoryIsOpen; //Field offset: 0x20

	[Address(RVA = "0xE52DA4", Offset = "0xE52DA4", Length = "0x8")]
	[Token(Token = "0x600074D")]
	public WalkKeyboard() { }

	[Address(RVA = "0xE52D28", Offset = "0xE52D28", Length = "0x7C")]
	[Token(Token = "0x600074C")]
	protected virtual Vector2 GetDeltaMovement() { }

}

