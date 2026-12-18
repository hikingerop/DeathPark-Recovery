namespace Unity.IO.LowLevel.Unsafe;

[Token(Token = "0x2000033")]
public struct ReadCommand
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000097")]
	public Void* Buffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000098")]
	public long Offset; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000099")]
	public long Size; //Field offset: 0x10

}

