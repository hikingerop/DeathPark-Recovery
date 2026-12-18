namespace System.Reflection;

[AttributeUsage(AttributeTargets::Assembly (1), Inherited = False)]
[Token(Token = "0x200049C")]
public sealed class AssemblyConfigurationAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001243")]
	private readonly string <Configuration>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x11E3698", Offset = "0x11E3698", Length = "0x28")]
	[Token(Token = "0x600212C")]
	public AssemblyConfigurationAttribute(string configuration) { }

}

