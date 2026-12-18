namespace System.IO;

[ComVisible(True)]
[Token(Token = "0x2000646")]
public static class Path
{
	[CompilerGenerated]
	[Token(Token = "0x2000647")]
	private sealed class <>c
	{
		[Token(Token = "0x4001944")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4001945")]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"First", "FirstLength", "Second", "SecondLength", "HasSeparator"})]
		public static SpanAction<Char, ValueTuple`5<IntPtr, Int32, IntPtr, Int32, Boolean>> <>9__56_0; //Field offset: 0x8
		[Token(Token = "0x4001946")]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"First", "FirstLength", "Second", "SecondLength", "Third", "ThirdLength", "FirstHasSeparator", "ThirdHasSeparator", null})]
		public static SpanAction<Char, ValueTuple`8<IntPtr, Int32, IntPtr, Int32, IntPtr, Int32, Boolean, ValueTuple`1<Boolean>>> <>9__57_0; //Field offset: 0x10

		[Address(RVA = "0x1271574", Offset = "0x1271574", Length = "0x5C")]
		[Token(Token = "0x6002F80")]
		private static <>c() { }

		[Address(RVA = "0x12715D0", Offset = "0x12715D0", Length = "0x8")]
		[Token(Token = "0x6002F81")]
		public <>c() { }

		[Address(RVA = "0x12715D8", Offset = "0x12715D8", Length = "0x290")]
		[Token(Token = "0x6002F82")]
		internal void <JoinInternal>b__56_0(Span<Char> destination, ValueTuple<IntPtr, Int32, IntPtr, Int32, Boolean> state) { }

		[Address(RVA = "0x1271868", Offset = "0x1271868", Length = "0x3D8")]
		[Token(Token = "0x6002F83")]
		internal void <JoinInternal>b__57_0(Span<Char> destination, ValueTuple<IntPtr, Int32, IntPtr, Int32, IntPtr, Int32, Boolean, ValueTuple`1<Boolean>> state) { }

	}

	[Obsolete("see GetInvalidPathChars and GetInvalidFileNameChars methods.")]
	[Token(Token = "0x400193A")]
	public static readonly Char[] InvalidPathChars; //Field offset: 0x0
	[Token(Token = "0x400193B")]
	public static readonly char AltDirectorySeparatorChar; //Field offset: 0x8
	[Token(Token = "0x400193C")]
	public static readonly char DirectorySeparatorChar; //Field offset: 0xA
	[Token(Token = "0x400193D")]
	public static readonly char PathSeparator; //Field offset: 0xC
	[Token(Token = "0x400193E")]
	internal static readonly string DirectorySeparatorStr; //Field offset: 0x10
	[Token(Token = "0x400193F")]
	public static readonly char VolumeSeparatorChar; //Field offset: 0x18
	[Token(Token = "0x4001940")]
	internal static readonly Char[] PathSeparatorChars; //Field offset: 0x20
	[Token(Token = "0x4001941")]
	private static readonly bool dirEqualsVolume; //Field offset: 0x28
	[Token(Token = "0x4001942")]
	internal static readonly Char[] trimEndCharsWindows; //Field offset: 0x30
	[Token(Token = "0x4001943")]
	internal static readonly Char[] trimEndCharsUnix; //Field offset: 0x38

	[Address(RVA = "0x1270358", Offset = "0x1270358", Length = "0x1C8")]
	[Token(Token = "0x6002F76")]
	private static Path() { }

	[Address(RVA = "0x126FCE4", Offset = "0x126FCE4", Length = "0x3DC")]
	[Token(Token = "0x6002F77")]
	private static string CanonicalizePath(string path) { }

	[Address(RVA = "0x126DFD8", Offset = "0x126DFD8", Length = "0x1E4")]
	[Token(Token = "0x6002F63")]
	public static string ChangeExtension(string path, string extension) { }

	[Address(RVA = "0x126E5D4", Offset = "0x126E5D4", Length = "0x45C")]
	[Token(Token = "0x6002F65")]
	internal static string CleanPath(string s) { }

	[Address(RVA = "0x126E250", Offset = "0x126E250", Length = "0x260")]
	[Token(Token = "0x6002F64")]
	public static string Combine(string path1, string path2) { }

	[Address(RVA = "0x1270810", Offset = "0x1270810", Length = "0x14C")]
	[Token(Token = "0x6002F79")]
	public static string Combine(string path1, string path2, string path3) { }

	[Address(RVA = "0x1270520", Offset = "0x1270520", Length = "0x2F0")]
	[Token(Token = "0x6002F78")]
	public static string Combine(String[] paths) { }

	[Address(RVA = "0x126E1BC", Offset = "0x126E1BC", Length = "0x94")]
	[Token(Token = "0x6002F75")]
	private static int findExtension(string path) { }

	[Address(RVA = "0x12701C0", Offset = "0x12701C0", Length = "0x4")]
	[Token(Token = "0x6002F71")]
	private static string get_temp_path() { }

	[Address(RVA = "0x126EA30", Offset = "0x126EA30", Length = "0x378")]
	[Token(Token = "0x6002F66")]
	public static string GetDirectoryName(string path) { }

	[Address(RVA = "0x126F1C8", Offset = "0x126F1C8", Length = "0xD0")]
	[Token(Token = "0x6002F67")]
	public static ReadOnlySpan<Char> GetDirectoryName(ReadOnlySpan<Char> path) { }

	[Address(RVA = "0x126F298", Offset = "0x126F298", Length = "0x11C")]
	[Token(Token = "0x6002F68")]
	public static string GetExtension(string path) { }

	[Address(RVA = "0x127095C", Offset = "0x127095C", Length = "0x17C")]
	[Token(Token = "0x6002F7A")]
	public static ReadOnlySpan<Char> GetFileName(ReadOnlySpan<Char> path) { }

	[Address(RVA = "0x126F3B4", Offset = "0x126F3B4", Length = "0x10C")]
	[Token(Token = "0x6002F69")]
	public static string GetFileName(string path) { }

	[Address(RVA = "0x126F4C0", Offset = "0x126F4C0", Length = "0x5C")]
	[Token(Token = "0x6002F6A")]
	public static string GetFileNameWithoutExtension(string path) { }

	[Address(RVA = "0x126F51C", Offset = "0x126F51C", Length = "0x68")]
	[Token(Token = "0x6002F6B")]
	public static string GetFullPath(string path) { }

	[Address(RVA = "0x126FC00", Offset = "0x126FC00", Length = "0x54")]
	[Token(Token = "0x6002F6C")]
	internal static string GetFullPathInternal(string path) { }

	[Address(RVA = "0x12702C8", Offset = "0x12702C8", Length = "0x90")]
	[Token(Token = "0x6002F74")]
	public static Char[] GetInvalidPathChars() { }

	[Address(RVA = "0x126EDA8", Offset = "0x126EDA8", Length = "0x420")]
	[Token(Token = "0x6002F6F")]
	public static string GetPathRoot(string path) { }

	[Address(RVA = "0x12700C0", Offset = "0x12700C0", Length = "0x100")]
	[Token(Token = "0x6002F70")]
	public static string GetTempPath() { }

	[Address(RVA = "0x126F584", Offset = "0x126F584", Length = "0x67C")]
	[Token(Token = "0x6002F6D")]
	internal static string InsecureGetFullPath(string path) { }

	[Address(RVA = "0x126FC54", Offset = "0x126FC54", Length = "0x90")]
	[Token(Token = "0x6002F6E")]
	internal static bool IsDirectorySeparator(char c) { }

	[Address(RVA = "0x12701C4", Offset = "0x12701C4", Length = "0x104")]
	[Token(Token = "0x6002F72")]
	public static bool IsPathRooted(ReadOnlySpan<Char> path) { }

	[Address(RVA = "0x126E4B0", Offset = "0x126E4B0", Length = "0x124")]
	[Token(Token = "0x6002F73")]
	public static bool IsPathRooted(string path) { }

	[Address(RVA = "0x1270AD8", Offset = "0x1270AD8", Length = "0xB8")]
	[Token(Token = "0x6002F7B")]
	public static string Join(ReadOnlySpan<Char> path1, ReadOnlySpan<Char> path2) { }

	[Address(RVA = "0x1270E18", Offset = "0x1270E18", Length = "0x110")]
	[Token(Token = "0x6002F7C")]
	public static string Join(ReadOnlySpan<Char> path1, ReadOnlySpan<Char> path2, ReadOnlySpan<Char> path3) { }

	[Address(RVA = "0x1270B90", Offset = "0x1270B90", Length = "0x288")]
	[Token(Token = "0x6002F7E")]
	private static string JoinInternal(ReadOnlySpan<Char> first, ReadOnlySpan<Char> second) { }

	[Address(RVA = "0x1270F28", Offset = "0x1270F28", Length = "0x3AC")]
	[Token(Token = "0x6002F7F")]
	private static string JoinInternal(ReadOnlySpan<Char> first, ReadOnlySpan<Char> second, ReadOnlySpan<Char> third) { }

	[Address(RVA = "0x12712D4", Offset = "0x12712D4", Length = "0x2A0")]
	[Token(Token = "0x6002F7D")]
	public static bool TryJoin(ReadOnlySpan<Char> path1, ReadOnlySpan<Char> path2, Span<Char> destination, out int charsWritten) { }

}

