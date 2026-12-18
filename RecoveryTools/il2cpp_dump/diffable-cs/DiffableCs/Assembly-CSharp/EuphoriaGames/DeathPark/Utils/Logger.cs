namespace EuphoriaGames.DeathPark.Utils;

[Token(Token = "0x2000300")]
public class Logger
{
	[CompilerGenerated]
	[Token(Token = "0x2000301")]
	private sealed class <>c
	{
		[Token(Token = "0x4000C81")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0xEAD5E4", Offset = "0xEAD5E4", Length = "0x5C")]
		[Token(Token = "0x600107A")]
		private static <>c() { }

		[Address(RVA = "0xEAD640", Offset = "0xEAD640", Length = "0x8")]
		[Token(Token = "0x600107B")]
		public <>c() { }

		[Address(RVA = "0xEAD648", Offset = "0xEAD648", Length = "0xAC")]
		[Token(Token = "0x600107C")]
		internal string <.cctor>b__20_0(DateTime time) { }

		[Address(RVA = "0xEAD6F4", Offset = "0xEAD6F4", Length = "0x18C")]
		[Token(Token = "0x600107D")]
		internal string <.cctor>b__20_1(Thread thread) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000302")]
	private sealed class <>c__DisplayClass21_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C82")]
		public Func<T, String> formatter; //Field offset: 0x0

		[Address(RVA = "0xF6D2FC", Offset = "0xF6D2FC", Length = "0x8")]
		[Token(Token = "0x600107E")]
		public <>c__DisplayClass21_0`1() { }

		[Address(RVA = "0xF6D304", Offset = "0xF6D304", Length = "0xF0")]
		[Token(Token = "0x600107F")]
		internal string <RegisterFormatter>b__0(object o) { }

	}

	[Token(Token = "0x4000C80")]
	private static readonly Dictionary<Type, Func`2<Object, String>> Formatters; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C7D")]
	private readonly string _prefix; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C7E")]
	private readonly LogLevel _level; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C7F")]
	private readonly object _context; //Field offset: 0x20

	[Token(Token = "0x170002F3")]
	public LogLevel Level
	{
		[Address(RVA = "0xEACA54", Offset = "0xEACA54", Length = "0x8")]
		[Token(Token = "0x6001068")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xEAD234", Offset = "0xEAD234", Length = "0x1A4")]
	[Token(Token = "0x6001077")]
	private static Logger() { }

	[Address(RVA = "0xEACEB0", Offset = "0xEACEB0", Length = "0xB0")]
	[Token(Token = "0x6001076")]
	private Logger(string tag, LogLevel level, object context) { }

	[Address(RVA = "0xEACDD8", Offset = "0xEACDD8", Length = "0x18")]
	[HideInCallstack]
	[Token(Token = "0x600106E")]
	public void Assert(bool condition, Object[] args) { }

	[Address(RVA = "0xEACDF0", Offset = "0xEACDF0", Length = "0x18")]
	[HideInCallstack]
	[Token(Token = "0x6001075")]
	private void AssertInternal(bool condition, Object[] args) { }

	[Address(RVA = "0xEACE08", Offset = "0xEACE08", Length = "0xA8")]
	[Token(Token = "0x6001070")]
	public static Logger Create(Component component, LogLevel level = 0) { }

	[Address(RVA = "0xF3C588", Offset = "0xF3C588", Length = "0xA0")]
	[Token(Token = "0x600106F")]
	public static Logger Create(bool enabled) { }

	[Address(RVA = "0xEACF60", Offset = "0xEACF60", Length = "0x7C")]
	[Token(Token = "0x6001072")]
	public static Logger Create(Type type, LogLevel level = 0) { }

	[Address(RVA = "0xF3C628", Offset = "0xF3C628", Length = "0x98")]
	[Token(Token = "0x6001071")]
	public static Logger Create(LogLevel level = 0) { }

	[Address(RVA = "0xEACC90", Offset = "0xEACC90", Length = "0x10")]
	[HideInCallstack]
	[Token(Token = "0x600106C")]
	public void Error(Object[] args) { }

	[Address(RVA = "0xEACCA0", Offset = "0xEACCA0", Length = "0x4")]
	[HideInCallstack]
	[Token(Token = "0x600106D")]
	public void Error(Exception exception) { }

	[Address(RVA = "0xEAD3D8", Offset = "0xEAD3D8", Length = "0x20C")]
	[Token(Token = "0x6001079")]
	private static string Format(object value) { }

	[Address(RVA = "0xEACA54", Offset = "0xEACA54", Length = "0x8")]
	[Token(Token = "0x6001068")]
	public LogLevel get_Level() { }

	[Address(RVA = "0xEACC70", Offset = "0xEACC70", Length = "0x10")]
	[HideInCallstack]
	[Token(Token = "0x600106A")]
	public void Log(Object[] args) { }

	[Address(RVA = "0xEACCA4", Offset = "0xEACCA4", Length = "0x134")]
	[HideInCallstack]
	[Token(Token = "0x6001074")]
	private void LogExceptionInternal(Exception exception) { }

	[Address(RVA = "0xEACA6C", Offset = "0xEACA6C", Length = "0x204")]
	[HideInCallstack]
	[Token(Token = "0x6001073")]
	private void LogInternal(LogLevel entryLevel, LogType entryType, Object[] args) { }

	[Address(RVA = "0xF3C6C0", Offset = "0xF3C6C0", Length = "0x138")]
	[Token(Token = "0x6001078")]
	public static void RegisterFormatter(Func<T, String> formatter) { }

	[Address(RVA = "0xEACA5C", Offset = "0xEACA5C", Length = "0x10")]
	[HideInCallstack]
	[Token(Token = "0x6001069")]
	public void Trace(Object[] args) { }

	[Address(RVA = "0xEACC80", Offset = "0xEACC80", Length = "0x10")]
	[HideInCallstack]
	[Token(Token = "0x600106B")]
	public void Warn(Object[] args) { }

}

