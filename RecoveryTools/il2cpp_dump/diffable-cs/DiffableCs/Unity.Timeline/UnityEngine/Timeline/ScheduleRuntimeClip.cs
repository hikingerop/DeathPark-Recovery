namespace UnityEngine.Timeline;

[Token(Token = "0x2000041")]
internal class ScheduleRuntimeClip : RuntimeClipBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000122")]
	private TimelineClip m_Clip; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000123")]
	private Playable m_Playable; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000124")]
	private Playable m_ParentMixer; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000125")]
	private double m_StartDelay; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000126")]
	private double m_FinishTail; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000127")]
	private bool m_Started; //Field offset: 0x50

	[Token(Token = "0x170000B3")]
	public TimelineClip clip
	{
		[Address(RVA = "0x19BDB88", Offset = "0x19BDB88", Length = "0x8")]
		[Token(Token = "0x600026D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000B2")]
	public virtual double duration
	{
		[Address(RVA = "0x19BDAD0", Offset = "0x19BDAD0", Length = "0x4C")]
		[Token(Token = "0x600026B")]
		 get { } //Length: 76
	}

	[Token(Token = "0x170000B6")]
	public virtual bool enable
	{
		[Address(RVA = "0x19BDC4C", Offset = "0x19BDC4C", Length = "0x148")]
		[Token(Token = "0x6000272")]
		 set { } //Length: 328
	}

	[Token(Token = "0x170000B4")]
	public Playable mixer
	{
		[Address(RVA = "0x19BDB90", Offset = "0x19BDB90", Length = "0xC")]
		[Token(Token = "0x600026E")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170000B5")]
	public Playable playable
	{
		[Address(RVA = "0x19BDB9C", Offset = "0x19BDB9C", Length = "0xC")]
		[Token(Token = "0x600026F")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170000B1")]
	public virtual double start
	{
		[Address(RVA = "0x19BDA58", Offset = "0x19BDA58", Length = "0x78")]
		[Token(Token = "0x600026A")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x19B84F8", Offset = "0x19B84F8", Length = "0x74")]
	[Token(Token = "0x6000270")]
	public ScheduleRuntimeClip(TimelineClip clip, Playable clipPlayable, Playable parentMixer, double startDelay = 0.2, double finishTail = 0.1) { }

	[Address(RVA = "0x19BDBA8", Offset = "0x19BDBA8", Length = "0xA4")]
	[Token(Token = "0x6000271")]
	private void Create(TimelineClip clip, Playable clipPlayable, Playable parentMixer, double startDelay, double finishTail) { }

	[Address(RVA = "0x19BE044", Offset = "0x19BE044", Length = "0x10")]
	[Token(Token = "0x6000274")]
	public virtual void DisableAt(double localTime, double rootDuration, FrameData frameData) { }

	[Address(RVA = "0x19BDD94", Offset = "0x19BDD94", Length = "0x2B0")]
	[Token(Token = "0x6000273")]
	public virtual void EvaluateAt(double localTime, FrameData frameData) { }

	[Address(RVA = "0x19BDB88", Offset = "0x19BDB88", Length = "0x8")]
	[Token(Token = "0x600026D")]
	public TimelineClip get_clip() { }

	[Address(RVA = "0x19BDAD0", Offset = "0x19BDAD0", Length = "0x4C")]
	[Token(Token = "0x600026B")]
	public virtual double get_duration() { }

	[Address(RVA = "0x19BDB90", Offset = "0x19BDB90", Length = "0xC")]
	[Token(Token = "0x600026E")]
	public Playable get_mixer() { }

	[Address(RVA = "0x19BDB9C", Offset = "0x19BDB9C", Length = "0xC")]
	[Token(Token = "0x600026F")]
	public Playable get_playable() { }

	[Address(RVA = "0x19BDA58", Offset = "0x19BDA58", Length = "0x78")]
	[Token(Token = "0x600026A")]
	public virtual double get_start() { }

	[Address(RVA = "0x19BDC4C", Offset = "0x19BDC4C", Length = "0x148")]
	[Token(Token = "0x6000272")]
	public virtual void set_enable(bool value) { }

	[Address(RVA = "0x19BDB1C", Offset = "0x19BDB1C", Length = "0x6C")]
	[Token(Token = "0x600026C")]
	public void SetTime(double time) { }

}

