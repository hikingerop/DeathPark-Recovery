namespace UnityEngine.Timeline;

[Token(Token = "0x2000040")]
internal abstract class RuntimeElement : IInterval
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000121")]
	private int <intervalBit>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170000B0")]
	public abstract bool enable
	{
		[Token(Token = "0x6000266")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170000AF")]
	public int intervalBit
	{
		[Address(RVA = "0x19BDA48", Offset = "0x19BDA48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000264")]
		 get { } //Length: 8
		[Address(RVA = "0x19BDA50", Offset = "0x19BDA50", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000265")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000AE")]
	public abstract long intervalEnd
	{
		[Token(Token = "0x6000263")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000AD")]
	public abstract long intervalStart
	{
		[Token(Token = "0x6000262")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x19BD038", Offset = "0x19BD038", Length = "0x8")]
	[Token(Token = "0x6000269")]
	protected RuntimeElement() { }

	[Token(Token = "0x6000268")]
	public abstract void DisableAt(double localTime, double rootDuration, FrameData frameData) { }

	[Token(Token = "0x6000267")]
	public abstract void EvaluateAt(double localTime, FrameData frameData) { }

	[Address(RVA = "0x19BDA48", Offset = "0x19BDA48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000264")]
	public int get_intervalBit() { }

	[Token(Token = "0x6000263")]
	public abstract long get_intervalEnd() { }

	[Token(Token = "0x6000262")]
	public abstract long get_intervalStart() { }

	[Token(Token = "0x6000266")]
	public abstract void set_enable(bool value) { }

	[Address(RVA = "0x19BDA50", Offset = "0x19BDA50", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000265")]
	public void set_intervalBit(int value) { }

}

