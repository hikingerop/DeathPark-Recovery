namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets::Assembly (1), AllowMultiple = True)]
[Token(Token = "0x200047B")]
public sealed class DependencyAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011E4")]
	private string dependentAssembly; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40011E5")]
	private LoadHint loadHint; //Field offset: 0x18

	[Address(RVA = "0x11DCF78", Offset = "0x11DCF78", Length = "0x30")]
	[Token(Token = "0x600208C")]
	public DependencyAttribute(string dependentAssemblyArgument, LoadHint loadHintArgument) { }

}

