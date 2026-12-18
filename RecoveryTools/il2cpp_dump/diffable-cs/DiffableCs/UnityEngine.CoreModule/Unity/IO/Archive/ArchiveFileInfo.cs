namespace Unity.IO.Archive;

[NativeHeader("Runtime/VirtualFileSystem/ArchiveFileSystem/ArchiveFileHandle.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000042")]
public struct ArchiveFileInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000DB")]
	public string Filename; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000DC")]
	public ulong FileSize; //Field offset: 0x8

}

