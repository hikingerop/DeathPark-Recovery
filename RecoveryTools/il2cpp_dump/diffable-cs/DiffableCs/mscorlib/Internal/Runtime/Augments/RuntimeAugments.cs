namespace Internal.Runtime.Augments;

[Token(Token = "0x2000061")]
internal class RuntimeAugments
{
	[Token(Token = "0x4000195")]
	private static ReflectionExecutionDomainCallbacks s_reflectionExecutionDomainCallbacks; //Field offset: 0x0

	[Token(Token = "0x17000034")]
	internal static ReflectionExecutionDomainCallbacks Callbacks
	{
		[Address(RVA = "0x1141408", Offset = "0x1141408", Length = "0x58")]
		[Token(Token = "0x60001FA")]
		internal get { } //Length: 88
	}

	[Address(RVA = "0x1141460", Offset = "0x1141460", Length = "0x70")]
	[Token(Token = "0x60001FB")]
	private static RuntimeAugments() { }

	[Address(RVA = "0x1141408", Offset = "0x1141408", Length = "0x58")]
	[Token(Token = "0x60001FA")]
	internal static ReflectionExecutionDomainCallbacks get_Callbacks() { }

	[Address(RVA = "0x11413E8", Offset = "0x11413E8", Length = "0x20")]
	[Token(Token = "0x60001F9")]
	public static void ReportUnhandledException(Exception exception) { }

}

