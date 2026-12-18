namespace System.IO.Enumeration;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x200064D")]
public struct FileSystemEntry
{
	[CompilerGenerated]
	[Token(Token = "0x200064E")]
	[UnsafeValueType]
	internal struct <_fileNameBuffer>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001955")]
		public char FixedElementField; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400194B")]
	internal DirectoryEntry _directoryEntry; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400194C")]
	private FileStatus _status; //Field offset: 0x10
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400194D")]
	private Span<Char> _pathBuffer; //Field offset: 0x88
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400194E")]
	private ReadOnlySpan<Char> _fullPath; //Field offset: 0x98
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400194F")]
	private ReadOnlySpan<Char> _fileName; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB8")]
	[FixedBuffer(typeof(char), 256)]
	[Token(Token = "0x4001950")]
	private <_fileNameBuffer>e__FixedBuffer _fileNameBuffer; //Field offset: 0xB8
	[FieldOffset(Offset = "0x2B8")]
	[Token(Token = "0x4001951")]
	private FileAttributes _initialAttributes; //Field offset: 0x2B8
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2C0")]
	[Token(Token = "0x4001952")]
	private ReadOnlySpan<Char> <Directory>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2D0")]
	[Token(Token = "0x4001953")]
	private ReadOnlySpan<Char> <RootDirectory>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2E0")]
	[Token(Token = "0x4001954")]
	private ReadOnlySpan<Char> <OriginalRootDirectory>k__BackingField; //Field offset: 0x2E0

	[Token(Token = "0x17000791")]
	public FileAttributes Attributes
	{
		[Address(RVA = "0x1273A9C", Offset = "0x1273A9C", Length = "0x48")]
		[Token(Token = "0x6002FAB")]
		 get { } //Length: 72
	}

	[Token(Token = "0x1700078E")]
	public private ReadOnlySpan<Char> Directory
	{
		[Address(RVA = "0x1273A48", Offset = "0x1273A48", Length = "0x10")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6002FA5")]
		 get { } //Length: 16
		[Address(RVA = "0x1273A58", Offset = "0x1273A58", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6002FA6")]
		private set { } //Length: 12
	}

	[Token(Token = "0x1700078D")]
	public ReadOnlySpan<Char> FileName
	{
		[Address(RVA = "0x127395C", Offset = "0x127395C", Length = "0xEC")]
		[Token(Token = "0x6002FA4")]
		 get { } //Length: 236
	}

	[Token(Token = "0x1700078C")]
	private ReadOnlySpan<Char> FullPath
	{
		[Address(RVA = "0x12737F8", Offset = "0x12737F8", Length = "0x164")]
		[Token(Token = "0x6002FA3")]
		private get { } //Length: 356
	}

	[Token(Token = "0x17000792")]
	public bool IsDirectory
	{
		[Address(RVA = "0x1273AE4", Offset = "0x1273AE4", Length = "0x8")]
		[Token(Token = "0x6002FAC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000790")]
	public private ReadOnlySpan<Char> OriginalRootDirectory
	{
		[Address(RVA = "0x1273A80", Offset = "0x1273A80", Length = "0x10")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6002FA9")]
		 get { } //Length: 16
		[Address(RVA = "0x1273A90", Offset = "0x1273A90", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6002FAA")]
		private set { } //Length: 12
	}

	[Token(Token = "0x1700078F")]
	public private ReadOnlySpan<Char> RootDirectory
	{
		[Address(RVA = "0x1273A64", Offset = "0x1273A64", Length = "0x10")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6002FA7")]
		 get { } //Length: 16
		[Address(RVA = "0x1273A74", Offset = "0x1273A74", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6002FA8")]
		private set { } //Length: 12
	}

	[Address(RVA = "0x1273A9C", Offset = "0x1273A9C", Length = "0x48")]
	[Token(Token = "0x6002FAB")]
	public FileAttributes get_Attributes() { }

	[Address(RVA = "0x1273A48", Offset = "0x1273A48", Length = "0x10")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6002FA5")]
	public ReadOnlySpan<Char> get_Directory() { }

	[Address(RVA = "0x127395C", Offset = "0x127395C", Length = "0xEC")]
	[Token(Token = "0x6002FA4")]
	public ReadOnlySpan<Char> get_FileName() { }

	[Address(RVA = "0x12737F8", Offset = "0x12737F8", Length = "0x164")]
	[Token(Token = "0x6002FA3")]
	private ReadOnlySpan<Char> get_FullPath() { }

	[Address(RVA = "0x1273AE4", Offset = "0x1273AE4", Length = "0x8")]
	[Token(Token = "0x6002FAC")]
	public bool get_IsDirectory() { }

	[Address(RVA = "0x1273A80", Offset = "0x1273A80", Length = "0x10")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6002FA9")]
	public ReadOnlySpan<Char> get_OriginalRootDirectory() { }

	[Address(RVA = "0x1273A64", Offset = "0x1273A64", Length = "0x10")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6002FA7")]
	public ReadOnlySpan<Char> get_RootDirectory() { }

	[Address(RVA = "0x12734FC", Offset = "0x12734FC", Length = "0x2FC")]
	[Token(Token = "0x6002FA2")]
	internal static FileAttributes Initialize(ref FileSystemEntry entry, DirectoryEntry directoryEntry, ReadOnlySpan<Char> directory, ReadOnlySpan<Char> rootDirectory, ReadOnlySpan<Char> originalRootDirectory, Span<Char> pathBuffer) { }

	[Address(RVA = "0x1273A58", Offset = "0x1273A58", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6002FA6")]
	private void set_Directory(ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x1273A90", Offset = "0x1273A90", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6002FAA")]
	private void set_OriginalRootDirectory(ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x1273A74", Offset = "0x1273A74", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6002FA8")]
	private void set_RootDirectory(ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x1273AEC", Offset = "0x1273AEC", Length = "0x1E4")]
	[Token(Token = "0x6002FAD")]
	public string ToSpecifiedFullPath() { }

}

