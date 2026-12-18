namespace System.Runtime.CompilerServices;

[AttributeUsage(1036, AllowMultiple = True, Inherited = False)]
[Token(Token = "0x2000480")]
internal sealed class TypeDependencyAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011EB")]
	private string typeName; //Field offset: 0x10

	[Address(RVA = "0x11DD040", Offset = "0x11DD040", Length = "0x74")]
	[Token(Token = "0x6002093")]
	public TypeDependencyAttribute(string typeName) { }

}

