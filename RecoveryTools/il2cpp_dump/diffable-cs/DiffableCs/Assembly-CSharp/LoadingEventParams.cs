//Type is in global namespace

[Token(Token = "0x2000028")]
public class LoadingEventParams
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000103")]
	public bool isActive; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000104")]
	public LevelInfo level; //Field offset: 0x14

	[Address(RVA = "0xE12938", Offset = "0xE12938", Length = "0x30")]
	[Token(Token = "0x6000095")]
	public LoadingEventParams(bool isActive, LevelInfo level) { }

	[Address(RVA = "0xE12968", Offset = "0xE12968", Length = "0x28")]
	[Token(Token = "0x6000096")]
	public LoadingEventParams(bool isActive) { }

}

