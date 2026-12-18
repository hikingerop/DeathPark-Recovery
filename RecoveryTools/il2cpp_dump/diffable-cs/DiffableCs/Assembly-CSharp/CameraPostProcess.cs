//Type is in global namespace

[Token(Token = "0x2000026")]
public class CameraPostProcess
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000FE")]
	public string processName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000FF")]
	public bool isEnabled; //Field offset: 0x18

	[Address(RVA = "0xE12928", Offset = "0xE12928", Length = "0x8")]
	[Token(Token = "0x6000093")]
	public CameraPostProcess() { }

}

