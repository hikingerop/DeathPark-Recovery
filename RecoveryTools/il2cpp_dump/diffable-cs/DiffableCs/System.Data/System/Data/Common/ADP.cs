namespace System.Data.Common;

[Token(Token = "0x20000C1")]
internal static class ADP
{
	[Token(Token = "0x4000429")]
	private static readonly Type s_stackOverflowType; //Field offset: 0x0
	[Token(Token = "0x400042A")]
	private static readonly Type s_outOfMemoryType; //Field offset: 0x8
	[Token(Token = "0x400042B")]
	private static readonly Type s_threadAbortType; //Field offset: 0x10
	[Token(Token = "0x400042C")]
	private static readonly Type s_nullReferenceType; //Field offset: 0x18
	[Token(Token = "0x400042D")]
	private static readonly Type s_accessViolationType; //Field offset: 0x20
	[Token(Token = "0x400042E")]
	private static readonly Type s_securityType; //Field offset: 0x28
	[Token(Token = "0x400042F")]
	internal static readonly string StrEmpty; //Field offset: 0x30
	[Token(Token = "0x4000430")]
	internal static readonly String[] AzureSqlServerEndpoints; //Field offset: 0x38
	[Token(Token = "0x4000431")]
	internal static readonly IntPtr PtrZero; //Field offset: 0x40
	[Token(Token = "0x4000432")]
	internal static readonly int PtrSize; //Field offset: 0x48

	[Address(RVA = "0x14F370C", Offset = "0x14F370C", Length = "0x2E0")]
	[Token(Token = "0x6000A98")]
	private static ADP() { }

	[Address(RVA = "0x14F30AC", Offset = "0x14F30AC", Length = "0x90")]
	[Token(Token = "0x6000A8B")]
	internal static ArgumentException Argument(string error) { }

	[Address(RVA = "0x14EA81C", Offset = "0x14EA81C", Length = "0x90")]
	[Token(Token = "0x6000A8C")]
	internal static ArgumentOutOfRangeException ArgumentOutOfRange(string parameterName) { }

	[Address(RVA = "0x14F313C", Offset = "0x14F313C", Length = "0x98")]
	[Token(Token = "0x6000A8D")]
	internal static ArgumentOutOfRangeException ArgumentOutOfRange(string message, string parameterName) { }

	[Address(RVA = "0x14F3538", Offset = "0x14F3538", Length = "0x9C")]
	[Token(Token = "0x6000A94")]
	internal static ArgumentOutOfRangeException InvalidAcceptRejectRule(AcceptRejectRule value) { }

	[Address(RVA = "0x14F342C", Offset = "0x14F342C", Length = "0x10C")]
	[Token(Token = "0x6000A92")]
	internal static ArgumentOutOfRangeException InvalidEnumerationValue(Type type, int value) { }

	[Address(RVA = "0x14F35D4", Offset = "0x14F35D4", Length = "0x9C")]
	[Token(Token = "0x6000A95")]
	internal static ArgumentOutOfRangeException InvalidMissingSchemaAction(MissingSchemaAction value) { }

	[Address(RVA = "0x14F2434", Offset = "0x14F2434", Length = "0x90")]
	[Token(Token = "0x6000A8E")]
	internal static InvalidOperationException InvalidOperation(string error) { }

	[Address(RVA = "0x14F3670", Offset = "0x14F3670", Length = "0x9C")]
	[Token(Token = "0x6000A96")]
	internal static ArgumentOutOfRangeException InvalidRule(Rule value) { }

	[Address(RVA = "0x14EC844", Offset = "0x14EC844", Length = "0x6C")]
	[Token(Token = "0x6000A93")]
	internal static Exception InvalidSeekOrigin(string parameterName) { }

	[Address(RVA = "0x14EBBCC", Offset = "0x14EBBCC", Length = "0x200")]
	[Token(Token = "0x6000A90")]
	internal static bool IsCatchableExceptionType(Exception e) { }

	[Address(RVA = "0x14F3264", Offset = "0x14F3264", Length = "0x1C8")]
	[Token(Token = "0x6000A91")]
	internal static bool IsCatchableOrSecurityExceptionType(Exception e) { }

	[Address(RVA = "0x14F31D4", Offset = "0x14F31D4", Length = "0x90")]
	[Token(Token = "0x6000A8F")]
	internal static NotSupportedException NotSupported(string error) { }

	[Address(RVA = "0x14F2F3C", Offset = "0x14F2F3C", Length = "0x98")]
	[Token(Token = "0x6000A88")]
	private static void TraceException(string trace, Exception e) { }

	[Address(RVA = "0x14F2FD4", Offset = "0x14F2FD4", Length = "0x6C")]
	[Token(Token = "0x6000A89")]
	internal static void TraceExceptionAsReturnValue(Exception e) { }

	[Address(RVA = "0x14F3040", Offset = "0x14F3040", Length = "0x6C")]
	[Token(Token = "0x6000A8A")]
	internal static void TraceExceptionWithoutRethrow(Exception e) { }

	[Address(RVA = "0x14E948C", Offset = "0x14E948C", Length = "0xC4")]
	[Token(Token = "0x6000A97")]
	internal static Exception WrongType(Type got, Type expected) { }

}

