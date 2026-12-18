namespace System.IO.Enumeration;

[Token(Token = "0x2000653")]
internal static class FileSystemEnumerableFactory
{
	[CompilerGenerated]
	[Token(Token = "0x2000655")]
	private sealed class <>c
	{
		[Token(Token = "0x4001960")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4001961")]
		public static FindTransform<String> <>9__3_0; //Field offset: 0x8
		[Token(Token = "0x4001962")]
		public static FindTransform<String> <>9__4_0; //Field offset: 0x10
		[Token(Token = "0x4001963")]
		public static FindTransform<String> <>9__5_0; //Field offset: 0x18

		[Address(RVA = "0x1274F0C", Offset = "0x1274F0C", Length = "0x5C")]
		[Token(Token = "0x6002FC4")]
		private static <>c() { }

		[Address(RVA = "0x1274F68", Offset = "0x1274F68", Length = "0x8")]
		[Token(Token = "0x6002FC5")]
		public <>c() { }

		[Address(RVA = "0x1274F78", Offset = "0x1274F78", Length = "0x8")]
		[Token(Token = "0x6002FC7")]
		internal string <UserDirectories>b__4_0(ref FileSystemEntry entry) { }

		[Address(RVA = "0x1274F80", Offset = "0x1274F80", Length = "0x8")]
		[Token(Token = "0x6002FC8")]
		internal string <UserEntries>b__5_0(ref FileSystemEntry entry) { }

		[Address(RVA = "0x1274F70", Offset = "0x1274F70", Length = "0x8")]
		[Token(Token = "0x6002FC6")]
		internal string <UserFiles>b__3_0(ref FileSystemEntry entry) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000654")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400195E")]
		public string expression; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400195F")]
		public EnumerationOptions options; //Field offset: 0x18

		[Address(RVA = "0x1274A38", Offset = "0x1274A38", Length = "0x8")]
		[Token(Token = "0x6002FC2")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x1274E6C", Offset = "0x1274E6C", Length = "0xA0")]
		[Token(Token = "0x6002FC3")]
		internal bool <UserFiles>b__1(ref FileSystemEntry entry) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000656")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001964")]
		public string expression; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001965")]
		public EnumerationOptions options; //Field offset: 0x18

		[Address(RVA = "0x1274C04", Offset = "0x1274C04", Length = "0x8")]
		[Token(Token = "0x6002FC9")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x1274F88", Offset = "0x1274F88", Length = "0xA0")]
		[Token(Token = "0x6002FCA")]
		internal bool <UserDirectories>b__1(ref FileSystemEntry entry) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000657")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001966")]
		public string expression; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001967")]
		public EnumerationOptions options; //Field offset: 0x18

		[Address(RVA = "0x1274DD0", Offset = "0x1274DD0", Length = "0x8")]
		[Token(Token = "0x6002FCB")]
		public <>c__DisplayClass5_0() { }

		[Address(RVA = "0x1275028", Offset = "0x1275028", Length = "0x84")]
		[Token(Token = "0x6002FCC")]
		internal bool <UserEntries>b__1(ref FileSystemEntry entry) { }

	}

	[Token(Token = "0x400195D")]
	private static readonly Char[] s_unixEscapeChars; //Field offset: 0x0

	[Address(RVA = "0x1274DD8", Offset = "0x1274DD8", Length = "0x94")]
	[Token(Token = "0x6002FC1")]
	private static FileSystemEnumerableFactory() { }

	[Address(RVA = "0x127453C", Offset = "0x127453C", Length = "0x228")]
	[Token(Token = "0x6002FBD")]
	private static bool MatchesPattern(string expression, ReadOnlySpan<Char> name, EnumerationOptions options) { }

	[Address(RVA = "0x1273CD0", Offset = "0x1273CD0", Length = "0x454")]
	[Token(Token = "0x6002FBC")]
	internal static void NormalizeInputs(ref string directory, ref string expression, EnumerationOptions options) { }

	[Address(RVA = "0x1274A40", Offset = "0x1274A40", Length = "0x1C4")]
	[Token(Token = "0x6002FBF")]
	internal static IEnumerable<String> UserDirectories(string directory, string expression, EnumerationOptions options) { }

	[Address(RVA = "0x1274C0C", Offset = "0x1274C0C", Length = "0x1C4")]
	[Token(Token = "0x6002FC0")]
	internal static IEnumerable<String> UserEntries(string directory, string expression, EnumerationOptions options) { }

	[Address(RVA = "0x1274874", Offset = "0x1274874", Length = "0x1C4")]
	[Token(Token = "0x6002FBE")]
	internal static IEnumerable<String> UserFiles(string directory, string expression, EnumerationOptions options) { }

}

