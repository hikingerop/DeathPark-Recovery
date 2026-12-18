namespace Unity.IO.LowLevel.Unsafe;

[Token(Token = "0x2000034")]
public struct ReadCommandArray
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400009A")]
	public ReadCommand* ReadCommands; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400009B")]
	public int CommandCount; //Field offset: 0x8

}

