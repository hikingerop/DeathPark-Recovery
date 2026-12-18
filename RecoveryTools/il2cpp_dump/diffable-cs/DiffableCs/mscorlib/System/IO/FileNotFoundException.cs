namespace System.IO;

[Token(Token = "0x2000611")]
public class FileNotFoundException : IOException
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4001836")]
	private readonly string <FileName>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4001837")]
	private readonly string <FusionLog>k__BackingField; //Field offset: 0x98

	[Token(Token = "0x17000738")]
	public string FileName
	{
		[Address(RVA = "0x1256E00", Offset = "0x1256E00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002D3E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000739")]
	public string FusionLog
	{
		[Address(RVA = "0x1256E08", Offset = "0x1256E08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002D3F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000737")]
	public virtual string Message
	{
		[Address(RVA = "0x1256D74", Offset = "0x1256D74", Length = "0x18")]
		[Token(Token = "0x6002D3C")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1256CC0", Offset = "0x1256CC0", Length = "0x5C")]
	[Token(Token = "0x6002D39")]
	public FileNotFoundException() { }

	[Address(RVA = "0x1256D1C", Offset = "0x1256D1C", Length = "0x24")]
	[Token(Token = "0x6002D3A")]
	public FileNotFoundException(string message) { }

	[Address(RVA = "0x1256D40", Offset = "0x1256D40", Length = "0x34")]
	[Token(Token = "0x6002D3B")]
	public FileNotFoundException(string message, string fileName) { }

	[Address(RVA = "0x1256FF4", Offset = "0x1256FF4", Length = "0xB0")]
	[Token(Token = "0x6002D41")]
	protected FileNotFoundException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1256E00", Offset = "0x1256E00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002D3E")]
	public string get_FileName() { }

	[Address(RVA = "0x1256E08", Offset = "0x1256E08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002D3F")]
	public string get_FusionLog() { }

	[Address(RVA = "0x1256D74", Offset = "0x1256D74", Length = "0x18")]
	[Token(Token = "0x6002D3C")]
	public virtual string get_Message() { }

	[Address(RVA = "0x12570A4", Offset = "0x12570A4", Length = "0xF4")]
	[Token(Token = "0x6002D42")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1256D8C", Offset = "0x1256D8C", Length = "0x74")]
	[Token(Token = "0x6002D3D")]
	private void SetMessageField() { }

	[Address(RVA = "0x1256E10", Offset = "0x1256E10", Length = "0x1E4")]
	[Token(Token = "0x6002D40")]
	public virtual string ToString() { }

}

