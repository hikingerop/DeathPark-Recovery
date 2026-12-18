namespace System.Reflection;

[AttributeUsage(AttributeTargets::Assembly (1), Inherited = False)]
[Token(Token = "0x200049B")]
public sealed class AssemblyCompanyAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001242")]
	private readonly string <Company>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x11E3670", Offset = "0x11E3670", Length = "0x28")]
	[Token(Token = "0x600212B")]
	public AssemblyCompanyAttribute(string company) { }

}

