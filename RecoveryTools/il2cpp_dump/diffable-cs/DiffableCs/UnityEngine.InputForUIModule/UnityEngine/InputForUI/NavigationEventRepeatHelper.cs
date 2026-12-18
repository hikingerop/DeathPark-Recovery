namespace UnityEngine.InputForUI;

[Token(Token = "0x200002B")]
internal class NavigationEventRepeatHelper
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000CF")]
	private int m_ConsecutiveMoveCount; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000D0")]
	private Direction m_LastDirection; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000D1")]
	private DiscreteTime m_PrevActionTime; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000D2")]
	private readonly DiscreteTime m_InitialRepeatDelay; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000D3")]
	private readonly DiscreteTime m_ConsecutiveRepeatDelay; //Field offset: 0x28

	[Address(RVA = "0x1A9E5E4", Offset = "0x1A9E5E4", Length = "0x13C")]
	[Token(Token = "0x60000D3")]
	public NavigationEventRepeatHelper() { }

	[Address(RVA = "0x1AA1060", Offset = "0x1AA1060", Length = "0x64")]
	[Token(Token = "0x60000D1")]
	public void Reset() { }

	[Address(RVA = "0x1AA10C4", Offset = "0x1AA10C4", Length = "0x104")]
	[Token(Token = "0x60000D2")]
	public bool ShouldSendMoveEvent(DiscreteTime timestamp, Direction direction, bool axisButtonsWherePressedThisFrame) { }

}

