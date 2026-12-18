namespace System.Reflection;

[AttributeUsage(AttributeTargets::Assembly (1), Inherited = False)]
[Token(Token = "0x20004A3")]
public sealed class AssemblyInformationalVersionAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400124C")]
	private readonly string <InformationalVersion>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x11E37D4", Offset = "0x11E37D4", Length = "0x28")]
	[Token(Token = "0x6002132")]
	public AssemblyInformationalVersionAttribute(string informationalVersion) { }

}

