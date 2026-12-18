namespace UnityEngine.Playables;

[RequiredByNativeCode]
[Token(Token = "0x20002AB")]
public struct Playable : IPlayable, IEquatable<Playable>
{
	[Token(Token = "0x400071F")]
	private static readonly Playable m_NullPlayable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400071E")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Token(Token = "0x1700025B")]
	public static Playable Null
	{
		[Address(RVA = "0x1A494C0", Offset = "0x1A494C0", Length = "0x58")]
		[Token(Token = "0x6000DE8")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1A49820", Offset = "0x1A49820", Length = "0x70")]
	[Token(Token = "0x6000DEF")]
	private static Playable() { }

	[Address(RVA = "0x1A49610", Offset = "0x1A49610", Length = "0x8")]
	[Token(Token = "0x6000DEA")]
	[VisibleToOtherModules]
	internal Playable(PlayableHandle handle) { }

	[Address(RVA = "0x1A49518", Offset = "0x1A49518", Length = "0xA4")]
	[Token(Token = "0x6000DE9")]
	public static Playable Create(PlayableGraph graph, int inputCount = 0) { }

	[Address(RVA = "0x1A49710", Offset = "0x1A49710", Length = "0x98")]
	[Token(Token = "0x6000DEE")]
	public override bool Equals(Playable other) { }

	[Address(RVA = "0x1A494C0", Offset = "0x1A494C0", Length = "0x58")]
	[Token(Token = "0x6000DE8")]
	public static Playable get_Null() { }

	[Address(RVA = "0x1A49618", Offset = "0x1A49618", Length = "0xC")]
	[Token(Token = "0x6000DEB")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x1A49624", Offset = "0x1A49624", Length = "0xB0")]
	[Token(Token = "0x6000DED")]
	public Type GetPlayableType() { }

	[Address(RVA = "0xF44770", Offset = "0xF44770", Length = "0xB0")]
	[Token(Token = "0x6000DEC")]
	public bool IsPlayableOfType() { }

}

