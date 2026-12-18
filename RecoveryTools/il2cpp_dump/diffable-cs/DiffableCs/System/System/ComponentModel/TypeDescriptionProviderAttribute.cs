namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4), Inherited = True)]
[Token(Token = "0x2000145")]
public sealed class TypeDescriptionProviderAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000522")]
	private readonly string <TypeName>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000191")]
	public string TypeName
	{
		[Address(RVA = "0x1726ED4", Offset = "0x1726ED4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007CB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1726E60", Offset = "0x1726E60", Length = "0x74")]
	[Token(Token = "0x60007CA")]
	public TypeDescriptionProviderAttribute(string typeName) { }

	[Address(RVA = "0x1726ED4", Offset = "0x1726ED4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007CB")]
	public string get_TypeName() { }

}

