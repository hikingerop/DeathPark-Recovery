namespace UnityEngine.Playables;

[RequiredByNativeCode]
[Token(Token = "0x20002B6")]
public struct PlayableOutput : IPlayableOutput, IEquatable<PlayableOutput>
{
	[Token(Token = "0x4000733")]
	private static readonly PlayableOutput m_NullPlayableOutput; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000732")]
	private PlayableOutputHandle m_Handle; //Field offset: 0x0

	[Token(Token = "0x17000261")]
	public static PlayableOutput Null
	{
		[Address(RVA = "0x1A49B68", Offset = "0x1A49B68", Length = "0x58")]
		[Token(Token = "0x6000E5F")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1A4B2D8", Offset = "0x1A4B2D8", Length = "0x70")]
	[Token(Token = "0x6000E64")]
	private static PlayableOutput() { }

	[Address(RVA = "0x1A4B1B4", Offset = "0x1A4B1B4", Length = "0x8")]
	[Token(Token = "0x6000E60")]
	[VisibleToOtherModules]
	internal PlayableOutput(PlayableOutputHandle handle) { }

	[Address(RVA = "0x1A4B1C8", Offset = "0x1A4B1C8", Length = "0x98")]
	[Token(Token = "0x6000E63")]
	public override bool Equals(PlayableOutput other) { }

	[Address(RVA = "0x1A49B68", Offset = "0x1A49B68", Length = "0x58")]
	[Token(Token = "0x6000E5F")]
	public static PlayableOutput get_Null() { }

	[Address(RVA = "0x1A4B1BC", Offset = "0x1A4B1BC", Length = "0xC")]
	[Token(Token = "0x6000E61")]
	public override PlayableOutputHandle GetHandle() { }

	[Address(RVA = "0xF46364", Offset = "0xF46364", Length = "0xB0")]
	[Token(Token = "0x6000E62")]
	public bool IsPlayableOutputOfType() { }

}

