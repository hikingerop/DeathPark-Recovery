namespace System.IO;

[Token(Token = "0x2000643")]
internal static class MonoIO
{
	[Token(Token = "0x4001917")]
	public static readonly IntPtr InvalidHandle; //Field offset: 0x0
	[Token(Token = "0x4001918")]
	private static bool dump_handles; //Field offset: 0x8

	[Token(Token = "0x1700078A")]
	public static char AltDirectorySeparatorChar
	{
		[Address(RVA = "0x126DF40", Offset = "0x126DF40", Length = "0x4")]
		[Token(Token = "0x6002F5E")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000787")]
	public static IntPtr ConsoleError
	{
		[Address(RVA = "0x126DF34", Offset = "0x126DF34", Length = "0x4")]
		[Token(Token = "0x6002F5B")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000786")]
	public static IntPtr ConsoleInput
	{
		[Address(RVA = "0x126DF30", Offset = "0x126DF30", Length = "0x4")]
		[Token(Token = "0x6002F5A")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000785")]
	public static IntPtr ConsoleOutput
	{
		[Address(RVA = "0x126DF2C", Offset = "0x126DF2C", Length = "0x4")]
		[Token(Token = "0x6002F59")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000789")]
	public static char DirectorySeparatorChar
	{
		[Address(RVA = "0x126DF3C", Offset = "0x126DF3C", Length = "0x4")]
		[Token(Token = "0x6002F5D")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700078B")]
	public static char PathSeparator
	{
		[Address(RVA = "0x126DF44", Offset = "0x126DF44", Length = "0x4")]
		[Token(Token = "0x6002F5F")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000788")]
	public static char VolumeSeparatorChar
	{
		[Address(RVA = "0x126DF38", Offset = "0x126DF38", Length = "0x4")]
		[Token(Token = "0x6002F5C")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x126DF4C", Offset = "0x126DF4C", Length = "0x8C")]
	[Token(Token = "0x6002F62")]
	private static MonoIO() { }

	[Address(RVA = "0x126D9E8", Offset = "0x126D9E8", Length = "0x4")]
	[Token(Token = "0x6002F50")]
	public static bool Close(IntPtr handle, out MonoIOError error) { }

	[Address(RVA = "0x126D808", Offset = "0x126D808", Length = "0x4")]
	[Token(Token = "0x6002F60")]
	private static void DumpHandles() { }

	[Address(RVA = "0x126DF40", Offset = "0x126DF40", Length = "0x4")]
	[Token(Token = "0x6002F5E")]
	public static char get_AltDirectorySeparatorChar() { }

	[Address(RVA = "0x126DF34", Offset = "0x126DF34", Length = "0x4")]
	[Token(Token = "0x6002F5B")]
	public static IntPtr get_ConsoleError() { }

	[Address(RVA = "0x126DF30", Offset = "0x126DF30", Length = "0x4")]
	[Token(Token = "0x6002F5A")]
	public static IntPtr get_ConsoleInput() { }

	[Address(RVA = "0x126DF2C", Offset = "0x126DF2C", Length = "0x4")]
	[Token(Token = "0x6002F59")]
	public static IntPtr get_ConsoleOutput() { }

	[Address(RVA = "0x126DF3C", Offset = "0x126DF3C", Length = "0x4")]
	[Token(Token = "0x6002F5D")]
	public static char get_DirectorySeparatorChar() { }

	[Address(RVA = "0x126DF44", Offset = "0x126DF44", Length = "0x4")]
	[Token(Token = "0x6002F5F")]
	public static char get_PathSeparator() { }

	[Address(RVA = "0x126DF38", Offset = "0x126DF38", Length = "0x4")]
	[Token(Token = "0x6002F5C")]
	public static char get_VolumeSeparatorChar() { }

	[Address(RVA = "0x126D80C", Offset = "0x126D80C", Length = "0x4")]
	[Token(Token = "0x6002F4B")]
	public static string GetCurrentDirectory(out MonoIOError error) { }

	[Address(RVA = "0x126CFE8", Offset = "0x126CFE8", Length = "0x118")]
	[Token(Token = "0x6002F49")]
	public static Exception GetException(MonoIOError error) { }

	[Address(RVA = "0x126D100", Offset = "0x126D100", Length = "0x708")]
	[Token(Token = "0x6002F4A")]
	public static Exception GetException(string path, MonoIOError error) { }

	[Address(RVA = "0x126D814", Offset = "0x126D814", Length = "0x134")]
	[Token(Token = "0x6002F4D")]
	public static MonoFileType GetFileType(SafeHandle safeHandle, out MonoIOError error) { }

	[Address(RVA = "0x126D810", Offset = "0x126D810", Length = "0x4")]
	[Token(Token = "0x6002F4C")]
	private static MonoFileType GetFileType(IntPtr handle, out MonoIOError error) { }

	[Address(RVA = "0x126DDF4", Offset = "0x126DDF4", Length = "0x4")]
	[Token(Token = "0x6002F57")]
	private static long GetLength(IntPtr handle, out MonoIOError error) { }

	[Address(RVA = "0x126DDF8", Offset = "0x126DDF8", Length = "0x134")]
	[Token(Token = "0x6002F58")]
	public static long GetLength(SafeHandle safeHandle, out MonoIOError error) { }

	[Address(RVA = "0x126D94C", Offset = "0x126D94C", Length = "0x9C")]
	[Token(Token = "0x6002F4F")]
	public static IntPtr Open(string filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error) { }

	[Address(RVA = "0x126D948", Offset = "0x126D948", Length = "0x4")]
	[Token(Token = "0x6002F4E")]
	private static IntPtr Open(Char* filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error) { }

	[Address(RVA = "0x126D9F0", Offset = "0x126D9F0", Length = "0x158")]
	[Token(Token = "0x6002F52")]
	public static int Read(SafeHandle safeHandle, Byte[] dest, int dest_offset, int count, out MonoIOError error) { }

	[Address(RVA = "0x126D9EC", Offset = "0x126D9EC", Length = "0x4")]
	[Token(Token = "0x6002F51")]
	private static int Read(IntPtr handle, Byte[] dest, int dest_offset, int count, out MonoIOError error) { }

	[Address(RVA = "0x126DF48", Offset = "0x126DF48", Length = "0x4")]
	[Token(Token = "0x6002F61")]
	public static bool RemapPath(string path, out string newPath) { }

	[Address(RVA = "0x126DCA8", Offset = "0x126DCA8", Length = "0x14C")]
	[Token(Token = "0x6002F56")]
	public static long Seek(SafeHandle safeHandle, long offset, SeekOrigin origin, out MonoIOError error) { }

	[Address(RVA = "0x126DCA4", Offset = "0x126DCA4", Length = "0x4")]
	[Token(Token = "0x6002F55")]
	private static long Seek(IntPtr handle, long offset, SeekOrigin origin, out MonoIOError error) { }

	[Address(RVA = "0x126DB48", Offset = "0x126DB48", Length = "0x4")]
	[Token(Token = "0x6002F53")]
	private static int Write(IntPtr handle, in Byte[] src, int src_offset, int count, out MonoIOError error) { }

	[Address(RVA = "0x126DB4C", Offset = "0x126DB4C", Length = "0x158")]
	[Token(Token = "0x6002F54")]
	public static int Write(SafeHandle safeHandle, Byte[] src, int src_offset, int count, out MonoIOError error) { }

}

