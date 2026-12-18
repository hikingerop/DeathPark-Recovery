namespace System.IO;

[Token(Token = "0x200062B")]
public abstract class FileSystemInfo : MarshalByRefObject, ISerializable
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001893")]
	private FileStatus _fileStatus; //Field offset: 0x18
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4001894")]
	protected string FullPath; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4001895")]
	protected string OriginalPath; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4001896")]
	internal string _name; //Field offset: 0xA0

	[Token(Token = "0x17000763")]
	public FileAttributes Attributes
	{
		[Address(RVA = "0x126244C", Offset = "0x126244C", Length = "0xCC")]
		[Token(Token = "0x6002E53")]
		 get { } //Length: 204
	}

	[Token(Token = "0x17000764")]
	internal long LengthCore
	{
		[Address(RVA = "0x1262518", Offset = "0x1262518", Length = "0x74")]
		[Token(Token = "0x6002E54")]
		internal get { } //Length: 116
	}

	[Token(Token = "0x17000765")]
	public override string Name
	{
		[Address(RVA = "0x1262B20", Offset = "0x1262B20", Length = "0x8")]
		[Token(Token = "0x6002E57")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1260994", Offset = "0x1260994", Length = "0x74")]
	[Token(Token = "0x6002E52")]
	protected FileSystemInfo() { }

	[Address(RVA = "0x1260C88", Offset = "0x1260C88", Length = "0x140")]
	[Token(Token = "0x6002E55")]
	protected FileSystemInfo(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x126244C", Offset = "0x126244C", Length = "0xCC")]
	[Token(Token = "0x6002E53")]
	public FileAttributes get_Attributes() { }

	[Address(RVA = "0x1262518", Offset = "0x1262518", Length = "0x74")]
	[Token(Token = "0x6002E54")]
	internal long get_LengthCore() { }

	[Address(RVA = "0x1262B20", Offset = "0x1262B20", Length = "0x8")]
	[Token(Token = "0x6002E57")]
	public override string get_Name() { }

	[Address(RVA = "0x12629F4", Offset = "0x12629F4", Length = "0x12C")]
	[ComVisible(False)]
	[Token(Token = "0x6002E56")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1262B28", Offset = "0x1262B28", Length = "0x24")]
	[Token(Token = "0x6002E58")]
	public virtual string ToString() { }

}

