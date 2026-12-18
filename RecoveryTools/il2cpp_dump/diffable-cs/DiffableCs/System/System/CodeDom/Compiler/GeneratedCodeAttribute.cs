namespace System.CodeDom.Compiler;

[AttributeUsage(AttributeTargets::All (32767), Inherited = False, AllowMultiple = False)]
[Token(Token = "0x20000BC")]
public sealed class GeneratedCodeAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000373")]
	private readonly string tool; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000374")]
	private readonly string version; //Field offset: 0x18

	[Address(RVA = "0x16FE788", Offset = "0x16FE788", Length = "0x2C")]
	[Token(Token = "0x6000475")]
	public GeneratedCodeAttribute(string tool, string version) { }

}

