namespace UnityEngine.Timeline;

[Token(Token = "0x2000039")]
internal class InfiniteRuntimeClip : RuntimeElement
{
	[Token(Token = "0x400010F")]
	private static readonly long kIntervalEnd; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400010E")]
	private Playable m_Playable; //Field offset: 0x18

	[Token(Token = "0x1700009F")]
	public virtual bool enable
	{
		[Address(RVA = "0x19BD0A0", Offset = "0x19BD0A0", Length = "0x8C")]
		[Token(Token = "0x600023F")]
		 set { } //Length: 140
	}

	[Token(Token = "0x1700009E")]
	public virtual long intervalEnd
	{
		[Address(RVA = "0x19BD048", Offset = "0x19BD048", Length = "0x58")]
		[Token(Token = "0x600023E")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700009D")]
	public virtual long intervalStart
	{
		[Address(RVA = "0x19BD040", Offset = "0x19BD040", Length = "0x8")]
		[Token(Token = "0x600023D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19BD218", Offset = "0x19BD218", Length = "0xB0")]
	[Token(Token = "0x6000242")]
	private static InfiniteRuntimeClip() { }

	[Address(RVA = "0x19A9E90", Offset = "0x19A9E90", Length = "0x2C")]
	[Token(Token = "0x600023C")]
	public InfiniteRuntimeClip(Playable playable) { }

	[Address(RVA = "0x19BD198", Offset = "0x19BD198", Length = "0x80")]
	[Token(Token = "0x6000241")]
	public virtual void DisableAt(double localTime, double rootDuration, FrameData frameData) { }

	[Address(RVA = "0x19BD12C", Offset = "0x19BD12C", Length = "0x6C")]
	[Token(Token = "0x6000240")]
	public virtual void EvaluateAt(double localTime, FrameData frameData) { }

	[Address(RVA = "0x19BD048", Offset = "0x19BD048", Length = "0x58")]
	[Token(Token = "0x600023E")]
	public virtual long get_intervalEnd() { }

	[Address(RVA = "0x19BD040", Offset = "0x19BD040", Length = "0x8")]
	[Token(Token = "0x600023D")]
	public virtual long get_intervalStart() { }

	[Address(RVA = "0x19BD0A0", Offset = "0x19BD0A0", Length = "0x8C")]
	[Token(Token = "0x600023F")]
	public virtual void set_enable(bool value) { }

}

