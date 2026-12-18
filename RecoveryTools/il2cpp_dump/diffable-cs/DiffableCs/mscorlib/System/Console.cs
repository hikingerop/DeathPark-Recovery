namespace System;

[Token(Token = "0x2000179")]
public static class Console
{
	[Token(Token = "0x200017A")]
	private class WindowsConsole
	{
		[Token(Token = "0x200017B")]
		private sealed class WindowsCancelHandler : MulticastDelegate
		{

			[Address(RVA = "0x12DEAD8", Offset = "0x12DEAD8", Length = "0x8C")]
			[Token(Token = "0x6000ED9")]
			public WindowsCancelHandler(object object, IntPtr method) { }

			[Address(RVA = "0x12DEB64", Offset = "0x12DEB64", Length = "0x14")]
			[Token(Token = "0x6000EDA")]
			public override bool Invoke(int keyCode) { }

		}

		[Token(Token = "0x4000636")]
		public static bool ctrlHandlerAdded; //Field offset: 0x0
		[Token(Token = "0x4000637")]
		private static WindowsCancelHandler cancelHandler; //Field offset: 0x8

		[Address(RVA = "0x12DEA3C", Offset = "0x12DEA3C", Length = "0x9C")]
		[Token(Token = "0x6000ED8")]
		private static WindowsConsole() { }

		[Address(RVA = "0x12DE9DC", Offset = "0x12DE9DC", Length = "0x60")]
		[Token(Token = "0x6000ED5")]
		private static bool DoWindowsConsoleCancelEvent(int keyCode) { }

		[Address(RVA = "0x12DE910", Offset = "0x12DE910", Length = "0x64")]
		[Token(Token = "0x6000ED3")]
		private static int GetConsoleCP() { }

		[Address(RVA = "0x12DE974", Offset = "0x12DE974", Length = "0x68")]
		[Token(Token = "0x6000ED4")]
		private static int GetConsoleOutputCP() { }

		[Address(RVA = "0x12DDA2C", Offset = "0x12DDA2C", Length = "0x4C")]
		[Token(Token = "0x6000ED6")]
		public static int GetInputCodePage() { }

		[Address(RVA = "0x12DDA78", Offset = "0x12DDA78", Length = "0x4C")]
		[Token(Token = "0x6000ED7")]
		public static int GetOutputCodePage() { }

	}

	[Token(Token = "0x400062F")]
	internal static TextWriter stdout; //Field offset: 0x0
	[Token(Token = "0x4000630")]
	private static TextWriter stderr; //Field offset: 0x8
	[Token(Token = "0x4000631")]
	private static TextReader stdin; //Field offset: 0x10
	[Token(Token = "0x4000632")]
	internal static bool IsRunningOnAndroid; //Field offset: 0x18
	[Token(Token = "0x4000633")]
	private static Encoding inputEncoding; //Field offset: 0x20
	[Token(Token = "0x4000634")]
	private static Encoding outputEncoding; //Field offset: 0x28
	[Token(Token = "0x4000635")]
	private static ConsoleCancelEventHandler cancel_event; //Field offset: 0x30

	[Token(Token = "0x17000152")]
	public static Encoding InputEncoding
	{
		[Address(RVA = "0x12DE4E0", Offset = "0x12DE4E0", Length = "0x58")]
		[Token(Token = "0x6000ECE")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000153")]
	public static Encoding OutputEncoding
	{
		[Address(RVA = "0x12DE538", Offset = "0x12DE538", Length = "0x58")]
		[Token(Token = "0x6000ECF")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x12DD7D4", Offset = "0x12DD7D4", Length = "0x258")]
	[Token(Token = "0x6000EC5")]
	private static Console() { }

	[Address(RVA = "0x12DE71C", Offset = "0x12DE71C", Length = "0x1F4")]
	[Token(Token = "0x6000ED2")]
	private static void DoConsoleCancelEvent() { }

	[Address(RVA = "0x12DE4E0", Offset = "0x12DE4E0", Length = "0x58")]
	[Token(Token = "0x6000ECE")]
	public static Encoding get_InputEncoding() { }

	[Address(RVA = "0x12DE538", Offset = "0x12DE538", Length = "0x58")]
	[Token(Token = "0x6000ECF")]
	public static Encoding get_OutputEncoding() { }

	[Address(RVA = "0x12DE15C", Offset = "0x12DE15C", Length = "0x150")]
	[Token(Token = "0x6000EC7")]
	private static Stream Open(IntPtr handle, FileAccess access, int bufferSize) { }

	[Address(RVA = "0x12DE0CC", Offset = "0x12DE0CC", Length = "0x90")]
	[Token(Token = "0x6000EC8")]
	public static Stream OpenStandardError(int bufferSize) { }

	[Address(RVA = "0x12DDFAC", Offset = "0x12DDFAC", Length = "0x90")]
	[Token(Token = "0x6000EC9")]
	public static Stream OpenStandardInput(int bufferSize) { }

	[Address(RVA = "0x12DE03C", Offset = "0x12DE03C", Length = "0x90")]
	[Token(Token = "0x6000ECA")]
	public static Stream OpenStandardOutput(int bufferSize) { }

	[Address(RVA = "0x12DE590", Offset = "0x12DE590", Length = "0x58")]
	[Token(Token = "0x6000ED0")]
	public static ConsoleKeyInfo ReadKey() { }

	[Address(RVA = "0x12DE5E8", Offset = "0x12DE5E8", Length = "0x5C")]
	[Token(Token = "0x6000ED1")]
	public static ConsoleKeyInfo ReadKey(bool intercept) { }

	[Address(RVA = "0x12DE2AC", Offset = "0x12DE2AC", Length = "0xE0")]
	[Token(Token = "0x6000ECB")]
	public static void SetError(TextWriter newError) { }

	[Address(RVA = "0x12DE38C", Offset = "0x12DE38C", Length = "0xE0")]
	[Token(Token = "0x6000ECC")]
	public static void SetOut(TextWriter newOut) { }

	[Address(RVA = "0x12DDAC4", Offset = "0x12DDAC4", Length = "0x3A8")]
	[Token(Token = "0x6000EC6")]
	private static void SetupStreams(Encoding inputEncoding, Encoding outputEncoding) { }

	[Address(RVA = "0x12DE46C", Offset = "0x12DE46C", Length = "0x74")]
	[Token(Token = "0x6000ECD")]
	public static void WriteLine(string value) { }

}

