namespace System.Diagnostics;

[Token(Token = "0x20000C2")]
public class Stopwatch
{
	[Token(Token = "0x4000382")]
	public static readonly long Frequency; //Field offset: 0x0
	[Token(Token = "0x4000383")]
	public static readonly bool IsHighResolution; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000384")]
	private long elapsed; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000385")]
	private long started; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000386")]
	private bool is_running; //Field offset: 0x20

	[Token(Token = "0x170000BA")]
	public TimeSpan Elapsed
	{
		[Address(RVA = "0x16FF0E4", Offset = "0x16FF0E4", Length = "0xF8")]
		[Token(Token = "0x6000480")]
		 get { } //Length: 248
	}

	[Token(Token = "0x170000BB")]
	public long ElapsedMilliseconds
	{
		[Address(RVA = "0x16FF24C", Offset = "0x16FF24C", Length = "0x144")]
		[Token(Token = "0x6000481")]
		 get { } //Length: 324
	}

	[Token(Token = "0x170000BC")]
	public long ElapsedTicks
	{
		[Address(RVA = "0x16FF1DC", Offset = "0x16FF1DC", Length = "0x70")]
		[Token(Token = "0x6000482")]
		 get { } //Length: 112
	}

	[Token(Token = "0x170000BD")]
	public bool IsRunning
	{
		[Address(RVA = "0x16FF390", Offset = "0x16FF390", Length = "0x8")]
		[Token(Token = "0x6000483")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16FF4D8", Offset = "0x16FF4D8", Length = "0x58")]
	[Token(Token = "0x6000487")]
	private static Stopwatch() { }

	[Address(RVA = "0x16FF0DC", Offset = "0x16FF0DC", Length = "0x8")]
	[Token(Token = "0x600047F")]
	public Stopwatch() { }

	[Address(RVA = "0x16FF0E4", Offset = "0x16FF0E4", Length = "0xF8")]
	[Token(Token = "0x6000480")]
	public TimeSpan get_Elapsed() { }

	[Address(RVA = "0x16FF24C", Offset = "0x16FF24C", Length = "0x144")]
	[Token(Token = "0x6000481")]
	public long get_ElapsedMilliseconds() { }

	[Address(RVA = "0x16FF1DC", Offset = "0x16FF1DC", Length = "0x70")]
	[Token(Token = "0x6000482")]
	public long get_ElapsedTicks() { }

	[Address(RVA = "0x16FF390", Offset = "0x16FF390", Length = "0x8")]
	[Token(Token = "0x6000483")]
	public bool get_IsRunning() { }

	[Address(RVA = "0x16FF0D8", Offset = "0x16FF0D8", Length = "0x4")]
	[Token(Token = "0x600047E")]
	public static long GetTimestamp() { }

	[Address(RVA = "0x16FF478", Offset = "0x16FF478", Length = "0x60")]
	[Token(Token = "0x6000486")]
	public void Restart() { }

	[Address(RVA = "0x16FF398", Offset = "0x16FF398", Length = "0x68")]
	[Token(Token = "0x6000484")]
	public void Start() { }

	[Address(RVA = "0x16FF400", Offset = "0x16FF400", Length = "0x78")]
	[Token(Token = "0x6000485")]
	public void Stop() { }

}

