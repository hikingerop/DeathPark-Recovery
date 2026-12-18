namespace System.Reflection;

[AttributeUsage(AttributeTargets::Assembly (1), Inherited = False)]
[Token(Token = "0x20004A4")]
public sealed class AssemblyKeyFileAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400124D")]
	private readonly string <KeyFile>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x11E37FC", Offset = "0x11E37FC", Length = "0x28")]
	[Token(Token = "0x6002133")]
	public AssemblyKeyFileAttribute(string keyFile) { }

}

