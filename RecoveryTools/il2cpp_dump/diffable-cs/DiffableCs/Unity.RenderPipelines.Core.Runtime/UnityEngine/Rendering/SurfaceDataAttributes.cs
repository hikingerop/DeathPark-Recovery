namespace UnityEngine.Rendering;

[AttributeUsage(AttributeTargets::Field (256))]
[Token(Token = "0x200016C")]
public class SurfaceDataAttributes : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006EE")]
	public String[] displayNames; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006EF")]
	public bool isDirection; //Field offset: 0x18
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x40006F0")]
	public bool sRGBDisplay; //Field offset: 0x19
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40006F1")]
	public FieldPrecision precision; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006F2")]
	public bool checkIsNormalized; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006F3")]
	public string preprocessor; //Field offset: 0x28

	[Address(RVA = "0x192FB80", Offset = "0x192FB80", Length = "0xC4")]
	[Token(Token = "0x6000ABF")]
	public SurfaceDataAttributes(string displayName = "", bool isDirection = false, bool sRGBDisplay = false, FieldPrecision precision = 2, bool checkIsNormalized = false, string preprocessor = "") { }

	[Address(RVA = "0x192FC44", Offset = "0x192FC44", Length = "0x60")]
	[Token(Token = "0x6000AC0")]
	public SurfaceDataAttributes(String[] displayNames, bool isDirection = false, bool sRGBDisplay = false, FieldPrecision precision = 2, bool checkIsNormalized = false, string preprocessor = "") { }

}

