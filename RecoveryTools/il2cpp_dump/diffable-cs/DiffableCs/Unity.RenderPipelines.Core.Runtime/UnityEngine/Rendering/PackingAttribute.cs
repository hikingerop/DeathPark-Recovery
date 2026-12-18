namespace UnityEngine.Rendering;

[AttributeUsage(AttributeTargets::Field (256), AllowMultiple = True)]
[Token(Token = "0x200016E")]
public class PackingAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006F6")]
	public String[] displayNames; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006F7")]
	public Single[] range; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006F8")]
	public FieldPacking packingScheme; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40006F9")]
	public int offsetInSource; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006FA")]
	public int sizeInBits; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40006FB")]
	public bool isDirection; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x40006FC")]
	public bool sRGBDisplay; //Field offset: 0x2D
	[FieldOffset(Offset = "0x2E")]
	[Token(Token = "0x40006FD")]
	public bool checkIsNormalized; //Field offset: 0x2E
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006FE")]
	public string preprocessor; //Field offset: 0x30

	[Address(RVA = "0x192FCD4", Offset = "0x192FCD4", Length = "0xF8")]
	[Token(Token = "0x6000AC2")]
	public PackingAttribute(String[] displayNames, FieldPacking packingScheme = 0, int bitSize = 32, int offsetInSource = 0, float minValue = 0, float maxValue = 1, bool isDirection = false, bool sRGBDisplay = false, bool checkIsNormalized = false, string preprocessor = "") { }

	[Address(RVA = "0x192FDCC", Offset = "0x192FDCC", Length = "0x128")]
	[Token(Token = "0x6000AC3")]
	public PackingAttribute(string displayName = "", FieldPacking packingScheme = 0, int bitSize = 0, int offsetInSource = 0, float minValue = 0, float maxValue = 1, bool isDirection = false, bool sRGBDisplay = false, bool checkIsNormalized = false, string preprocessor = "") { }

}

