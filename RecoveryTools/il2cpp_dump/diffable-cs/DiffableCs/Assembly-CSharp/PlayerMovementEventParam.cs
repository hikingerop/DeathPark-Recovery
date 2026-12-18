//Type is in global namespace

[Token(Token = "0x2000024")]
public class PlayerMovementEventParam
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000F9")]
	public float deltaX; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000FA")]
	public float deltaZ; //Field offset: 0x14

	[Address(RVA = "0xE12918", Offset = "0xE12918", Length = "0x8")]
	[Token(Token = "0x6000091")]
	public PlayerMovementEventParam() { }

}

