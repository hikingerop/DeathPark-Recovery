namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000005")]
public class MMNVAHAPEventParameter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000008")]
	public string ParameterID; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000009")]
	public int ParameterValue; //Field offset: 0x18

	[Address(RVA = "0x1123C80", Offset = "0x1123C80", Length = "0x8")]
	[Token(Token = "0x6000004")]
	public MMNVAHAPEventParameter() { }

}

