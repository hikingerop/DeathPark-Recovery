namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000004")]
public class MMNVAHAPMetadata
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000006")]
	public string Project; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000007")]
	public string Created; //Field offset: 0x18

	[Address(RVA = "0x1123C78", Offset = "0x1123C78", Length = "0x8")]
	[Token(Token = "0x6000003")]
	public MMNVAHAPMetadata() { }

}

