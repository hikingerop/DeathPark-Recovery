namespace Internal.Runtime.Augments;

[Token(Token = "0x2000063")]
internal sealed class RuntimeThread
{
	[Token(Token = "0x4000196")]
	internal static readonly int OptimalMaxSpinWaitsPerSpinIteration; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000197")]
	private readonly Thread thread; //Field offset: 0x10

	[Token(Token = "0x17000035")]
	public bool IsBackground
	{
		[Address(RVA = "0x11415EC", Offset = "0x11415EC", Length = "0x1C")]
		[Token(Token = "0x6000200")]
		 set { } //Length: 28
	}

	[Address(RVA = "0x1141650", Offset = "0x1141650", Length = "0x4C")]
	[Token(Token = "0x6000206")]
	private static RuntimeThread() { }

	[Address(RVA = "0x114152C", Offset = "0x114152C", Length = "0x28")]
	[Token(Token = "0x60001FE")]
	private RuntimeThread(Thread t) { }

	[Address(RVA = "0x1141554", Offset = "0x1141554", Length = "0x98")]
	[Token(Token = "0x60001FF")]
	public static RuntimeThread Create(ParameterizedThreadStart start, int maxStackSize) { }

	[Address(RVA = "0x1141648", Offset = "0x1141648", Length = "0x8")]
	[Token(Token = "0x6000205")]
	public static int GetCurrentProcessorId() { }

	[Address(RVA = "0x11415EC", Offset = "0x11415EC", Length = "0x1C")]
	[Token(Token = "0x6000200")]
	public void set_IsBackground(bool value) { }

	[Address(RVA = "0x1141620", Offset = "0x1141620", Length = "0x8")]
	[Token(Token = "0x6000202")]
	public static void Sleep(int millisecondsTimeout) { }

	[Address(RVA = "0x1141630", Offset = "0x1141630", Length = "0x18")]
	[Token(Token = "0x6000204")]
	public static bool SpinWait(int iterations) { }

	[Address(RVA = "0x1141608", Offset = "0x1141608", Length = "0x18")]
	[Token(Token = "0x6000201")]
	public void Start(object state) { }

	[Address(RVA = "0x1141628", Offset = "0x1141628", Length = "0x8")]
	[Token(Token = "0x6000203")]
	public static bool Yield() { }

}

