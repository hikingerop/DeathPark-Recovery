//Type is in global namespace

[Token(Token = "0x2000230")]
public class WeaponInfoModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000918")]
	public int WeaponTypeId; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000919")]
	public int ShellsCount; //Field offset: 0x14

	[Address(RVA = "0xE83A40", Offset = "0xE83A40", Length = "0x8")]
	[Token(Token = "0x6000BA7")]
	public WeaponInfoModel() { }

}

