namespace Unity.Profiling.LowLevel.Unsafe;

[IsReadOnly]
[Token(Token = "0x200002F")]
public struct ProfilerCategoryDescription
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008C")]
	public readonly ushort Id; //Field offset: 0x0
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x400008D")]
	public readonly ushort Flags; //Field offset: 0x2
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400008E")]
	public readonly Color32 Color; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400008F")]
	private readonly int reserved0; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000090")]
	public readonly int NameUtf8Len; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000091")]
	public readonly Byte* NameUtf8; //Field offset: 0x10

}

