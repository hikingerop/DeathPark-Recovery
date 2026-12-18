//Type is in global namespace

[Token(Token = "0x2000025")]
public class PlayerRotationEventParam
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000FB")]
	public Vector3 rotation; //Field offset: 0x10
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000FC")]
	public float minimumVert; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000FD")]
	public float maximumVert; //Field offset: 0x20

	[Address(RVA = "0xE12920", Offset = "0xE12920", Length = "0x8")]
	[Token(Token = "0x6000092")]
	public PlayerRotationEventParam() { }

}

