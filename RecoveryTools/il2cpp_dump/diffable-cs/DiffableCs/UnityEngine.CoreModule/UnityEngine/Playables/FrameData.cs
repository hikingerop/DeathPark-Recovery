namespace UnityEngine.Playables;

[Token(Token = "0x20002A1")]
public struct FrameData
{
	[Token(Token = "0x20002A3")]
	internal enum EvaluationType
	{
		Evaluate = 0,
		Playback = 1,
	}

	[Flags]
	[Token(Token = "0x20002A2")]
	public enum Flags
	{
		Evaluate = 1,
		SeekOccured = 2,
		Loop = 4,
		Hold = 8,
		EffectivePlayStateDelayed = 16,
		EffectivePlayStatePlaying = 32,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006FE")]
	internal ulong m_FrameID; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40006FF")]
	internal double m_DeltaTime; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000700")]
	internal float m_Weight; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000701")]
	internal float m_EffectiveWeight; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000702")]
	internal double m_EffectiveParentDelay; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000703")]
	internal float m_EffectiveParentSpeed; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000704")]
	internal float m_EffectiveSpeed; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000705")]
	internal Flags m_Flags; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000706")]
	internal PlayableOutput m_Output; //Field offset: 0x30

	[Token(Token = "0x17000250")]
	public float deltaTime
	{
		[Address(RVA = "0x1A48F3C", Offset = "0x1A48F3C", Length = "0xC")]
		[Token(Token = "0x6000DC8")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000257")]
	public PlayState effectivePlayState
	{
		[Address(RVA = "0x1A48F90", Offset = "0x1A48F90", Length = "0x18")]
		[Token(Token = "0x6000DCF")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000251")]
	public float effectiveSpeed
	{
		[Address(RVA = "0x1A48F48", Offset = "0x1A48F48", Length = "0x8")]
		[Token(Token = "0x6000DC9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000252")]
	public EvaluationType evaluationType
	{
		[Address(RVA = "0x1A48F50", Offset = "0x1A48F50", Length = "0x10")]
		[Token(Token = "0x6000DCA")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000256")]
	public PlayableOutput output
	{
		[Address(RVA = "0x1A48F84", Offset = "0x1A48F84", Length = "0xC")]
		[Token(Token = "0x6000DCE")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000253")]
	public bool seekOccurred
	{
		[Address(RVA = "0x1A48F60", Offset = "0x1A48F60", Length = "0xC")]
		[Token(Token = "0x6000DCB")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000255")]
	public bool timeHeld
	{
		[Address(RVA = "0x1A48F78", Offset = "0x1A48F78", Length = "0xC")]
		[Token(Token = "0x6000DCD")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000254")]
	public bool timeLooped
	{
		[Address(RVA = "0x1A48F6C", Offset = "0x1A48F6C", Length = "0xC")]
		[Token(Token = "0x6000DCC")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x1A48F3C", Offset = "0x1A48F3C", Length = "0xC")]
	[Token(Token = "0x6000DC8")]
	public float get_deltaTime() { }

	[Address(RVA = "0x1A48F90", Offset = "0x1A48F90", Length = "0x18")]
	[Token(Token = "0x6000DCF")]
	public PlayState get_effectivePlayState() { }

	[Address(RVA = "0x1A48F48", Offset = "0x1A48F48", Length = "0x8")]
	[Token(Token = "0x6000DC9")]
	public float get_effectiveSpeed() { }

	[Address(RVA = "0x1A48F50", Offset = "0x1A48F50", Length = "0x10")]
	[Token(Token = "0x6000DCA")]
	public EvaluationType get_evaluationType() { }

	[Address(RVA = "0x1A48F84", Offset = "0x1A48F84", Length = "0xC")]
	[Token(Token = "0x6000DCE")]
	public PlayableOutput get_output() { }

	[Address(RVA = "0x1A48F60", Offset = "0x1A48F60", Length = "0xC")]
	[Token(Token = "0x6000DCB")]
	public bool get_seekOccurred() { }

	[Address(RVA = "0x1A48F78", Offset = "0x1A48F78", Length = "0xC")]
	[Token(Token = "0x6000DCD")]
	public bool get_timeHeld() { }

	[Address(RVA = "0x1A48F6C", Offset = "0x1A48F6C", Length = "0xC")]
	[Token(Token = "0x6000DCC")]
	public bool get_timeLooped() { }

	[Address(RVA = "0x1A48F2C", Offset = "0x1A48F2C", Length = "0x10")]
	[Token(Token = "0x6000DC7")]
	private bool HasFlags(Flags flag) { }

}

