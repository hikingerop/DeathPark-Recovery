namespace System.IO;

[Token(Token = "0x200060F")]
public class FileLoadException : IOException
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400182D")]
	private readonly string <FileName>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400182E")]
	private readonly string <FusionLog>k__BackingField; //Field offset: 0x98

	[Token(Token = "0x17000735")]
	public string FileName
	{
		[Address(RVA = "0x1256928", Offset = "0x1256928", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002D33")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000736")]
	public string FusionLog
	{
		[Address(RVA = "0x1256930", Offset = "0x1256930", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002D34")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000734")]
	public virtual string Message
	{
		[Address(RVA = "0x1256890", Offset = "0x1256890", Length = "0x24")]
		[Token(Token = "0x6002D32")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1256810", Offset = "0x1256810", Length = "0x5C")]
	[Token(Token = "0x6002D30")]
	public FileLoadException() { }

	[Address(RVA = "0x125686C", Offset = "0x125686C", Length = "0x24")]
	[Token(Token = "0x6002D31")]
	public FileLoadException(string message) { }

	[Address(RVA = "0x1256B1C", Offset = "0x1256B1C", Length = "0xB0")]
	[Token(Token = "0x6002D36")]
	protected FileLoadException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12568B4", Offset = "0x12568B4", Length = "0x74")]
	[Token(Token = "0x6002D38")]
	internal static string FormatFileLoadExceptionMessage(string fileName, int hResult) { }

	[Address(RVA = "0x1256928", Offset = "0x1256928", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002D33")]
	public string get_FileName() { }

	[Address(RVA = "0x1256930", Offset = "0x1256930", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002D34")]
	public string get_FusionLog() { }

	[Address(RVA = "0x1256890", Offset = "0x1256890", Length = "0x24")]
	[Token(Token = "0x6002D32")]
	public virtual string get_Message() { }

	[Address(RVA = "0x1256BCC", Offset = "0x1256BCC", Length = "0xF4")]
	[Token(Token = "0x6002D37")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1256938", Offset = "0x1256938", Length = "0x1E4")]
	[Token(Token = "0x6002D35")]
	public virtual string ToString() { }

}

