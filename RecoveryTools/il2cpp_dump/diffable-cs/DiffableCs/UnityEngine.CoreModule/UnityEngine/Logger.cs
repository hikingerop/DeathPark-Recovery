namespace UnityEngine;

[Token(Token = "0x200011C")]
public class Logger : ILogger, ILogHandler
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004EB")]
	private ILogHandler <logHandler>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004EC")]
	private bool <logEnabled>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40004ED")]
	private LogType <filterLogType>k__BackingField; //Field offset: 0x1C

	[Token(Token = "0x17000155")]
	public override LogType filterLogType
	{
		[Address(RVA = "0x1A1D2D0", Offset = "0x1A1D2D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600076B")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1D2D8", Offset = "0x1A1D2D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600076C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000154")]
	public override bool logEnabled
	{
		[Address(RVA = "0x1A1D2C0", Offset = "0x1A1D2C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000769")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1D2C8", Offset = "0x1A1D2C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600076A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000153")]
	public override ILogHandler logHandler
	{
		[Address(RVA = "0x1A1D2B0", Offset = "0x1A1D2B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000767")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1D2B8", Offset = "0x1A1D2B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000768")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A1D278", Offset = "0x1A1D278", Length = "0x38")]
	[Token(Token = "0x6000766")]
	public Logger(ILogHandler logHandler) { }

	[Address(RVA = "0x1A1D2D0", Offset = "0x1A1D2D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600076B")]
	public override LogType get_filterLogType() { }

	[Address(RVA = "0x1A1D2C0", Offset = "0x1A1D2C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000769")]
	public override bool get_logEnabled() { }

	[Address(RVA = "0x1A1D2B0", Offset = "0x1A1D2B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000767")]
	public override ILogHandler get_logHandler() { }

	[Address(RVA = "0x1A1D314", Offset = "0x1A1D314", Length = "0x120")]
	[Token(Token = "0x600076E")]
	private static string GetString(object message) { }

	[Address(RVA = "0x1A1D2E0", Offset = "0x1A1D2E0", Length = "0x34")]
	[Token(Token = "0x600076D")]
	public override bool IsLogTypeAllowed(LogType logType) { }

	[Address(RVA = "0x1A1DA1C", Offset = "0x1A1DA1C", Length = "0x194")]
	[Token(Token = "0x6000773")]
	public override void Log(string tag, object message) { }

	[Address(RVA = "0x1A1D8C0", Offset = "0x1A1D8C0", Length = "0x15C")]
	[Token(Token = "0x6000772")]
	public override void Log(object message) { }

	[Address(RVA = "0x1A1D720", Offset = "0x1A1D720", Length = "0x1A0")]
	[Token(Token = "0x6000771")]
	public override void Log(LogType logType, string tag, object message) { }

	[Address(RVA = "0x1A1D5A8", Offset = "0x1A1D5A8", Length = "0x178")]
	[Token(Token = "0x6000770")]
	public override void Log(LogType logType, object message, object context) { }

	[Address(RVA = "0x1A1D434", Offset = "0x1A1D434", Length = "0x174")]
	[Token(Token = "0x600076F")]
	public override void Log(LogType logType, object message) { }

	[Address(RVA = "0x1A1DD44", Offset = "0x1A1DD44", Length = "0x190")]
	[Token(Token = "0x6000775")]
	public override void LogError(string tag, object message) { }

	[Address(RVA = "0x1A1DED4", Offset = "0x1A1DED4", Length = "0xC4")]
	[Token(Token = "0x6000776")]
	public override void LogException(Exception exception) { }

	[Address(RVA = "0x1A1DF98", Offset = "0x1A1DF98", Length = "0xD4")]
	[Token(Token = "0x6000777")]
	public override void LogException(Exception exception, object context) { }

	[Address(RVA = "0x1A1E06C", Offset = "0x1A1E06C", Length = "0xF8")]
	[Token(Token = "0x6000778")]
	public override void LogFormat(LogType logType, string format, Object[] args) { }

	[Address(RVA = "0x1A1E164", Offset = "0x1A1E164", Length = "0x108")]
	[Token(Token = "0x6000779")]
	public override void LogFormat(LogType logType, object context, string format, Object[] args) { }

	[Address(RVA = "0x1A1DBB0", Offset = "0x1A1DBB0", Length = "0x194")]
	[Token(Token = "0x6000774")]
	public override void LogWarning(string tag, object message) { }

	[Address(RVA = "0x1A1D2D8", Offset = "0x1A1D2D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600076C")]
	public override void set_filterLogType(LogType value) { }

	[Address(RVA = "0x1A1D2C8", Offset = "0x1A1D2C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600076A")]
	public override void set_logEnabled(bool value) { }

	[Address(RVA = "0x1A1D2B8", Offset = "0x1A1D2B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000768")]
	public override void set_logHandler(ILogHandler value) { }

}

