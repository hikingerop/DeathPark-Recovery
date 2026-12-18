namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000218")]
internal sealed class RuntimeVariables : IRuntimeVariables
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003DD")]
	private readonly IStrongBox[] _boxes; //Field offset: 0x10

	[Address(RVA = "0x1410860", Offset = "0x1410860", Length = "0x28")]
	[Token(Token = "0x6000A7F")]
	private RuntimeVariables(IStrongBox[] boxes) { }

	[Address(RVA = "0x14062A8", Offset = "0x14062A8", Length = "0x5C")]
	[Token(Token = "0x6000A80")]
	internal static IRuntimeVariables Create(IStrongBox[] boxes) { }

}

