namespace System.IO;

[Token(Token = "0x2000645")]
internal struct MonoIOStat
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001935")]
	public FileAttributes fileAttributes; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001936")]
	public long Length; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001937")]
	public long CreationTime; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001938")]
	public long LastAccessTime; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001939")]
	public long LastWriteTime; //Field offset: 0x20

}

