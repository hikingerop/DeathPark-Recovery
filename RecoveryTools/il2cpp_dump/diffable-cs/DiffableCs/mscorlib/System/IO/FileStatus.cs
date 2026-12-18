namespace System.IO;

[Token(Token = "0x200062A")]
internal struct FileStatus
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400188E")]
	private FileStatus _fileStatus; //Field offset: 0x0
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400188F")]
	private int _fileStatusInitialized; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4001890")]
	private bool <InitiallyDirectory>k__BackingField; //Field offset: 0x74
	[FieldOffset(Offset = "0x75")]
	[Token(Token = "0x4001891")]
	internal bool _isDirectory; //Field offset: 0x75
	[FieldOffset(Offset = "0x76")]
	[Token(Token = "0x4001892")]
	private bool _exists; //Field offset: 0x76

	[Token(Token = "0x17000762")]
	internal bool InitiallyDirectory
	{
		[Address(RVA = "0x1262598", Offset = "0x1262598", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6002E4A")]
		internal get { } //Length: 8
		[Address(RVA = "0x12625A0", Offset = "0x12625A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E4B")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x12626A4", Offset = "0x12626A4", Length = "0xC0")]
	[Token(Token = "0x6002E51")]
	internal void EnsureStatInitialized(ReadOnlySpan<Char> path, bool continueOnError = false) { }

	[Address(RVA = "0x1262598", Offset = "0x1262598", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6002E4A")]
	internal bool get_InitiallyDirectory() { }

	[Address(RVA = "0x1262764", Offset = "0x1262764", Length = "0xE8")]
	[Token(Token = "0x6002E4E")]
	public FileAttributes GetAttributes(ReadOnlySpan<Char> path, ReadOnlySpan<Char> fileName) { }

	[Address(RVA = "0x126284C", Offset = "0x126284C", Length = "0x18")]
	[Token(Token = "0x6002E4F")]
	internal long GetLength(ReadOnlySpan<Char> path, bool continueOnError = false) { }

	[Address(RVA = "0x12625A8", Offset = "0x12625A8", Length = "0x10")]
	[Token(Token = "0x6002E4C")]
	internal static void Initialize(ref FileStatus status, bool isDirectory) { }

	[Address(RVA = "0x12625B8", Offset = "0x12625B8", Length = "0xEC")]
	[Token(Token = "0x6002E4D")]
	internal bool IsReadOnly(ReadOnlySpan<Char> path, bool continueOnError = false) { }

	[Address(RVA = "0x1262864", Offset = "0x1262864", Length = "0x190")]
	[Token(Token = "0x6002E50")]
	public void Refresh(ReadOnlySpan<Char> path) { }

	[Address(RVA = "0x12625A0", Offset = "0x12625A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E4B")]
	private void set_InitiallyDirectory(bool value) { }

}

