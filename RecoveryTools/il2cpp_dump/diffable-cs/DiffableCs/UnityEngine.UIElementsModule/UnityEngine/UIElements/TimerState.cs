namespace UnityEngine.UIElements;

[Token(Token = "0x20002BA")]
public struct TimerState : IEquatable<TimerState>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B00")]
	private long <start>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B01")]
	private long <now>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x170003A0")]
	public long deltaTime
	{
		[Address(RVA = "0x1CC8388", Offset = "0x1CC8388", Length = "0xC")]
		[Token(Token = "0x600130C")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700039F")]
	public long now
	{
		[Address(RVA = "0x1CC8378", Offset = "0x1CC8378", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600130A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC8380", Offset = "0x1CC8380", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600130B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700039E")]
	public long start
	{
		[Address(RVA = "0x1CC8368", Offset = "0x1CC8368", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6001308")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC8370", Offset = "0x1CC8370", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001309")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CC8394", Offset = "0x1CC8394", Length = "0x88")]
	[Token(Token = "0x600130D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1CC841C", Offset = "0x1CC841C", Length = "0x24")]
	[Token(Token = "0x600130E")]
	public override bool Equals(TimerState other) { }

	[Address(RVA = "0x1CC8388", Offset = "0x1CC8388", Length = "0xC")]
	[Token(Token = "0x600130C")]
	public long get_deltaTime() { }

	[Address(RVA = "0x1CC8378", Offset = "0x1CC8378", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600130A")]
	public long get_now() { }

	[Address(RVA = "0x1CC8368", Offset = "0x1CC8368", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6001308")]
	public long get_start() { }

	[Address(RVA = "0x1CC8440", Offset = "0x1CC8440", Length = "0x84")]
	[Token(Token = "0x600130F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1CC8380", Offset = "0x1CC8380", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600130B")]
	public void set_now(long value) { }

	[Address(RVA = "0x1CC8370", Offset = "0x1CC8370", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001309")]
	public void set_start(long value) { }

}

