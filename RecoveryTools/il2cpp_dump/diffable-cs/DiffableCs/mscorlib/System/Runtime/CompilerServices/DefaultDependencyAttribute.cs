namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets::Assembly (1))]
[Token(Token = "0x200047A")]
public sealed class DefaultDependencyAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011E3")]
	private LoadHint loadHint; //Field offset: 0x10

	[Address(RVA = "0x11DCF50", Offset = "0x11DCF50", Length = "0x28")]
	[Token(Token = "0x600208B")]
	public DefaultDependencyAttribute(LoadHint loadHintArgument) { }

}

