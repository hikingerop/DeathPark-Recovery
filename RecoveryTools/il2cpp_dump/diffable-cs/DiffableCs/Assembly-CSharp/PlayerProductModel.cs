//Type is in global namespace

[Token(Token = "0x200022C")]
public class PlayerProductModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400090D")]
	public string DeviceId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400090E")]
	public int PlatformTypeId; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400090F")]
	public int ProductTypeId; //Field offset: 0x1C

	[Address(RVA = "0xE83A20", Offset = "0xE83A20", Length = "0x8")]
	[Token(Token = "0x6000BA3")]
	public PlayerProductModel() { }

}

