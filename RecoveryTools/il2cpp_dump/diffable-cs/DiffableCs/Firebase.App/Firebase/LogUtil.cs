namespace Firebase;

[Token(Token = "0x2000006")]
internal sealed class LogUtil : IDisposable
{
	[Token(Token = "0x2000007")]
	public sealed class LogMessageDelegate : MulticastDelegate
	{

		[Address(RVA = "0xED3254", Offset = "0xED3254", Length = "0x8C")]
		[Token(Token = "0x6000014")]
		public LogMessageDelegate(object object, IntPtr method) { }

		[Address(RVA = "0xED34F8", Offset = "0xED34F8", Length = "0x14")]
		[Token(Token = "0x6000015")]
		public override void Invoke(LogLevel log_level, string message) { }

	}

	[Token(Token = "0x4000012")]
	private static LogUtil _instance; //Field offset: 0x0
	[Token(Token = "0x4000013")]
	private static object InitializeLoggingLock; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000014")]
	private bool _disposed; //Field offset: 0x10

	[Address(RVA = "0xED2E74", Offset = "0xED2E74", Length = "0x94")]
	[Token(Token = "0x600000A")]
	private static LogUtil() { }

	[Address(RVA = "0xED2F08", Offset = "0xED2F08", Length = "0xFC")]
	[Token(Token = "0x600000F")]
	public LogUtil() { }

	[Address(RVA = "0xED34CC", Offset = "0xED34CC", Length = "0x2C")]
	[CompilerGenerated]
	[Token(Token = "0x6000013")]
	private void <.ctor>b__9_0(object sender, EventArgs e) { }

	[Address(RVA = "0xED31B8", Offset = "0xED31B8", Length = "0xC")]
	[Token(Token = "0x600000C")]
	internal static PlatformLogLevel ConvertLogLevel(LogLevel logLevel) { }

	[Address(RVA = "0xED345C", Offset = "0xED345C", Length = "0x70")]
	[Token(Token = "0x6000011")]
	public override void Dispose() { }

	[Address(RVA = "0xED3430", Offset = "0xED3430", Length = "0x2C")]
	[Token(Token = "0x6000012")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0xED3394", Offset = "0xED3394", Length = "0x9C")]
	[Token(Token = "0x6000010")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xED3004", Offset = "0xED3004", Length = "0x100")]
	[Token(Token = "0x600000B")]
	public static void InitializeLogging() { }

	[Address(RVA = "0xED31C4", Offset = "0xED31C4", Length = "0x90")]
	[Token(Token = "0x600000D")]
	internal static void LogMessage(LogLevel logLevel, string message) { }

	[Address(RVA = "0xED2DD0", Offset = "0xED2DD0", Length = "0xA4")]
	[MonoPInvokeCallback(typeof(LogMessageDelegate))]
	[Token(Token = "0x600000E")]
	internal static void LogMessageFromCallback(LogLevel logLevel, string message) { }

}

