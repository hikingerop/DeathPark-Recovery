namespace UnityEngine.Timeline;

[Token(Token = "0x200003E")]
internal class RuntimeClip : RuntimeClipBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400011E")]
	private TimelineClip m_Clip; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400011F")]
	private Playable m_Playable; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000120")]
	private Playable m_ParentMixer; //Field offset: 0x30

	[Token(Token = "0x170000A5")]
	public TimelineClip clip
	{
		[Address(RVA = "0x19BD39C", Offset = "0x19BD39C", Length = "0x8")]
		[Token(Token = "0x6000255")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000A4")]
	public virtual double duration
	{
		[Address(RVA = "0x19BD2F0", Offset = "0x19BD2F0", Length = "0x14")]
		[Token(Token = "0x6000252")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170000A8")]
	public virtual bool enable
	{
		[Address(RVA = "0x19BD3BC", Offset = "0x19BD3BC", Length = "0x15C")]
		[Token(Token = "0x6000258")]
		 set { } //Length: 348
	}

	[Token(Token = "0x170000A6")]
	public Playable mixer
	{
		[Address(RVA = "0x19BD3A4", Offset = "0x19BD3A4", Length = "0xC")]
		[Token(Token = "0x6000256")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170000A7")]
	public Playable playable
	{
		[Address(RVA = "0x19BD3B0", Offset = "0x19BD3B0", Length = "0xC")]
		[Token(Token = "0x6000257")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170000A3")]
	public virtual double start
	{
		[Address(RVA = "0x19BD2C8", Offset = "0x19BD2C8", Length = "0x28")]
		[Token(Token = "0x6000251")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x19A8098", Offset = "0x19A8098", Length = "0x5C")]
	[Token(Token = "0x6000253")]
	public RuntimeClip(TimelineClip clip, Playable clipPlayable, Playable parentMixer) { }

	[Address(RVA = "0x19BD30C", Offset = "0x19BD30C", Length = "0x90")]
	[Token(Token = "0x6000254")]
	private void Create(TimelineClip clip, Playable clipPlayable, Playable parentMixer) { }

	[Address(RVA = "0x19BD7FC", Offset = "0x19BD7FC", Length = "0x158")]
	[Token(Token = "0x600025C")]
	public virtual void DisableAt(double localTime, double rootDuration, FrameData frameData) { }

	[Address(RVA = "0x19BD5F0", Offset = "0x19BD5F0", Length = "0x20C")]
	[Token(Token = "0x600025B")]
	public virtual void EvaluateAt(double localTime, FrameData frameData) { }

	[Address(RVA = "0x19BD39C", Offset = "0x19BD39C", Length = "0x8")]
	[Token(Token = "0x6000255")]
	public TimelineClip get_clip() { }

	[Address(RVA = "0x19BD2F0", Offset = "0x19BD2F0", Length = "0x14")]
	[Token(Token = "0x6000252")]
	public virtual double get_duration() { }

	[Address(RVA = "0x19BD3A4", Offset = "0x19BD3A4", Length = "0xC")]
	[Token(Token = "0x6000256")]
	public Playable get_mixer() { }

	[Address(RVA = "0x19BD3B0", Offset = "0x19BD3B0", Length = "0xC")]
	[Token(Token = "0x6000257")]
	public Playable get_playable() { }

	[Address(RVA = "0x19BD2C8", Offset = "0x19BD2C8", Length = "0x28")]
	[Token(Token = "0x6000251")]
	public virtual double get_start() { }

	[Address(RVA = "0x19BD3BC", Offset = "0x19BD3BC", Length = "0x15C")]
	[Token(Token = "0x6000258")]
	public virtual void set_enable(bool value) { }

	[Address(RVA = "0x19BD584", Offset = "0x19BD584", Length = "0x6C")]
	[Token(Token = "0x600025A")]
	public void SetDuration(double duration) { }

	[Address(RVA = "0x19BD518", Offset = "0x19BD518", Length = "0x6C")]
	[Token(Token = "0x6000259")]
	public void SetTime(double time) { }

}

