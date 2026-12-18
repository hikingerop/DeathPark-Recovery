namespace UnityEngine.Rendering;

[AttributeUsage(28)]
[Token(Token = "0x200016B")]
public class GenerateHLSL : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006E4")]
	public PackingRules packingRules; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40006E5")]
	public bool containsPackedFields; //Field offset: 0x14
	[FieldOffset(Offset = "0x15")]
	[Token(Token = "0x40006E6")]
	public bool needAccessors; //Field offset: 0x15
	[FieldOffset(Offset = "0x16")]
	[Token(Token = "0x40006E7")]
	public bool needSetters; //Field offset: 0x16
	[FieldOffset(Offset = "0x17")]
	[Token(Token = "0x40006E8")]
	public bool needParamDebug; //Field offset: 0x17
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006E9")]
	public int paramDefinesStart; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40006EA")]
	public bool omitStructDeclaration; //Field offset: 0x1C
	[FieldOffset(Offset = "0x1D")]
	[Token(Token = "0x40006EB")]
	public bool generateCBuffer; //Field offset: 0x1D
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006EC")]
	public int constantRegister; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006ED")]
	public string sourcePath; //Field offset: 0x28

	[Address(RVA = "0x192FAF0", Offset = "0x192FAF0", Length = "0x90")]
	[Token(Token = "0x6000ABE")]
	public GenerateHLSL(PackingRules rules = 0, bool needAccessors = true, bool needSetters = false, bool needParamDebug = false, int paramDefinesStart = 1, bool omitStructDeclaration = false, bool containsPackedFields = false, bool generateCBuffer = false, int constantRegister = -1, string sourcePath = null) { }

}

