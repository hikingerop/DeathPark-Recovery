namespace GooglePlayGames.OurUtils;

[Token(Token = "0x2000069")]
public class Logger
{
	[CompilerGenerated]
	[Token(Token = "0x200006A")]
	private sealed class <>c
	{
		[Token(Token = "0x4000107")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000108")]
		public static Action <>9__12_0; //Field offset: 0x8

		[Address(RVA = "0x10EFD8C", Offset = "0x10EFD8C", Length = "0x5C")]
		[Token(Token = "0x60001FB")]
		private static <>c() { }

		[Address(RVA = "0x10EFDE8", Offset = "0x10EFDE8", Length = "0x8")]
		[Token(Token = "0x60001FC")]
		public <>c() { }

		[Address(RVA = "0x10EFDF0", Offset = "0x10EFDF0", Length = "0x68")]
		[Token(Token = "0x60001FD")]
		internal void <ToLogMessage>b__12_0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006B")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000109")]
		public string msg; //Field offset: 0x10

		[Address(RVA = "0x10EF970", Offset = "0x10EF970", Length = "0x8")]
		[Token(Token = "0x60001FE")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0x10EFE58", Offset = "0x10EFE58", Length = "0xC8")]
		[Token(Token = "0x60001FF")]
		internal void <e>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006C")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400010A")]
		public string msg; //Field offset: 0x10

		[Address(RVA = "0x10EF960", Offset = "0x10EF960", Length = "0x8")]
		[Token(Token = "0x6000200")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0x10EFF20", Offset = "0x10EFF20", Length = "0xC8")]
		[Token(Token = "0x6000201")]
		internal void <d>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006D")]
	private sealed class <>c__DisplayClass9_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400010B")]
		public string msg; //Field offset: 0x10

		[Address(RVA = "0x10EF968", Offset = "0x10EF968", Length = "0x8")]
		[Token(Token = "0x6000202")]
		public <>c__DisplayClass9_0() { }

		[Address(RVA = "0x10EFFE8", Offset = "0x10EFFE8", Length = "0xC8")]
		[Token(Token = "0x6000203")]
		internal void <w>b__0() { }

	}

	[Token(Token = "0x4000105")]
	private static bool debugLogEnabled; //Field offset: 0x0
	[Token(Token = "0x4000106")]
	private static bool warningLogEnabled; //Field offset: 0x1

	[Token(Token = "0x1700003F")]
	public static bool DebugLogEnabled
	{
		[Address(RVA = "0x10EF7F0", Offset = "0x10EF7F0", Length = "0x58")]
		[Token(Token = "0x60001F0")]
		 get { } //Length: 88
		[Address(RVA = "0x10EF848", Offset = "0x10EF848", Length = "0x60")]
		[Token(Token = "0x60001F1")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000040")]
	public static bool WarningLogEnabled
	{
		[Address(RVA = "0x10EF8A8", Offset = "0x10EF8A8", Length = "0x58")]
		[Token(Token = "0x60001F2")]
		 get { } //Length: 88
		[Address(RVA = "0x10EF900", Offset = "0x10EF900", Length = "0x60")]
		[Token(Token = "0x60001F3")]
		 set { } //Length: 96
	}

	[Address(RVA = "0x10EFD40", Offset = "0x10EFD40", Length = "0x4C")]
	[Token(Token = "0x60001FA")]
	private static Logger() { }

	[Address(RVA = "0x10EFD38", Offset = "0x10EFD38", Length = "0x8")]
	[Token(Token = "0x60001F9")]
	public Logger() { }

	[Address(RVA = "0x10CCFA0", Offset = "0x10CCFA0", Length = "0x10C")]
	[Token(Token = "0x60001F4")]
	public static void d(string msg) { }

	[Address(RVA = "0x10EF978", Offset = "0x10EF978", Length = "0xA4")]
	[Token(Token = "0x60001F7")]
	public static string describe(Byte[] b) { }

	[Address(RVA = "0x10CEFB0", Offset = "0x10CEFB0", Length = "0x10C")]
	[Token(Token = "0x60001F6")]
	public static void e(string msg) { }

	[Address(RVA = "0x10EF7F0", Offset = "0x10EF7F0", Length = "0x58")]
	[Token(Token = "0x60001F0")]
	public static bool get_DebugLogEnabled() { }

	[Address(RVA = "0x10EF8A8", Offset = "0x10EF8A8", Length = "0x58")]
	[Token(Token = "0x60001F2")]
	public static bool get_WarningLogEnabled() { }

	[Address(RVA = "0x10EF848", Offset = "0x10EF848", Length = "0x60")]
	[Token(Token = "0x60001F1")]
	public static void set_DebugLogEnabled(bool value) { }

	[Address(RVA = "0x10EF900", Offset = "0x10EF900", Length = "0x60")]
	[Token(Token = "0x60001F3")]
	public static void set_WarningLogEnabled(bool value) { }

	[Address(RVA = "0x10EFA1C", Offset = "0x10EFA1C", Length = "0x31C")]
	[Token(Token = "0x60001F8")]
	private static string ToLogMessage(string prefix, string logType, string msg) { }

	[Address(RVA = "0x10D218C", Offset = "0x10D218C", Length = "0x10C")]
	[Token(Token = "0x60001F5")]
	public static void w(string msg) { }

}

