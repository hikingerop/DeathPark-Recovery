namespace UnityEngine.UIElements;

[Token(Token = "0x2000446")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct StyleVariable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000E0D")]
	public readonly string name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000E0E")]
	public readonly StyleSheet sheet; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E0F")]
	public readonly StyleValueHandle[] handles; //Field offset: 0x10

	[Address(RVA = "0x1B8D020", Offset = "0x1B8D020", Length = "0xC")]
	[Token(Token = "0x6001FC2")]
	public StyleVariable(string name, StyleSheet sheet, StyleValueHandle[] handles) { }

	[Address(RVA = "0x1B8D02C", Offset = "0x1B8D02C", Length = "0x78")]
	[Token(Token = "0x6001FC3")]
	public virtual int GetHashCode() { }

}

