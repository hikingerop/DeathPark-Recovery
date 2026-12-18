namespace System.IO;

[Token(Token = "0x2000629")]
public sealed class FileInfo : FileSystemInfo
{

	[Token(Token = "0x17000760")]
	public long Length
	{
		[Address(RVA = "0x12623CC", Offset = "0x12623CC", Length = "0x80")]
		[Token(Token = "0x6002E47")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000761")]
	public virtual string Name
	{
		[Address(RVA = "0x1262590", Offset = "0x1262590", Length = "0x8")]
		[Token(Token = "0x6002E49")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1262298", Offset = "0x1262298", Length = "0x4")]
	[Token(Token = "0x6002E44")]
	private FileInfo() { }

	[Address(RVA = "0x126229C", Offset = "0x126229C", Length = "0x10")]
	[Token(Token = "0x6002E45")]
	public FileInfo(string fileName) { }

	[Address(RVA = "0x12622AC", Offset = "0x12622AC", Length = "0x120")]
	[Token(Token = "0x6002E46")]
	internal FileInfo(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false) { }

	[Address(RVA = "0x126258C", Offset = "0x126258C", Length = "0x4")]
	[Token(Token = "0x6002E48")]
	private FileInfo(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12623CC", Offset = "0x12623CC", Length = "0x80")]
	[Token(Token = "0x6002E47")]
	public long get_Length() { }

	[Address(RVA = "0x1262590", Offset = "0x1262590", Length = "0x8")]
	[Token(Token = "0x6002E49")]
	public virtual string get_Name() { }

}

