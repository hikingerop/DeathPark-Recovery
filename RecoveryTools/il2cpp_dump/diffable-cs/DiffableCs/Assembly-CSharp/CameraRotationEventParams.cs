//Type is in global namespace

[Token(Token = "0x2000027")]
public class CameraRotationEventParams
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000100")]
	public bool useHorizontalLimit; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000101")]
	public float minimumHor; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000102")]
	public float maximumHor; //Field offset: 0x18

	[Address(RVA = "0xE12930", Offset = "0xE12930", Length = "0x8")]
	[Token(Token = "0x6000094")]
	public CameraRotationEventParams() { }

}

