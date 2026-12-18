namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200000A")]
public class MMNVAHAP
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000015")]
	public float Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000016")]
	public MMNVAHAPMetadata Metadata; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000017")]
	public List<MMNVAHAPPattern> Pattern; //Field offset: 0x20

	[Address(RVA = "0x1123CC4", Offset = "0x1123CC4", Length = "0x8")]
	[Token(Token = "0x600000A")]
	public MMNVAHAP() { }

	[Address(RVA = "0x1123CA8", Offset = "0x1123CA8", Length = "0x1C")]
	[Token(Token = "0x6000009")]
	public static float Remap(float x, float A, float B, float C, float D) { }

}

