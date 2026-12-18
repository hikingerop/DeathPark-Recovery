namespace System.Reflection;

[AttributeUsage(AttributeTargets::Assembly (1), AllowMultiple = True, Inherited = False)]
[Token(Token = "0x20004A5")]
public sealed class AssemblyMetadataAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400124E")]
	private readonly string <Key>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400124F")]
	private readonly string <Value>k__BackingField; //Field offset: 0x18

	[Address(RVA = "0x11E3824", Offset = "0x11E3824", Length = "0x2C")]
	[Token(Token = "0x6002134")]
	public AssemblyMetadataAttribute(string key, string value) { }

}

