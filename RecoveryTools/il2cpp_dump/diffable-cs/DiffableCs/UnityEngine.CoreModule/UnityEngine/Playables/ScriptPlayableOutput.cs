namespace UnityEngine.Playables;

[RequiredByNativeCode]
[Token(Token = "0x20002BB")]
public struct ScriptPlayableOutput : IPlayableOutput
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000739")]
	private PlayableOutputHandle m_Handle; //Field offset: 0x0

	[Token(Token = "0x17000264")]
	public static ScriptPlayableOutput Null
	{
		[Address(RVA = "0x1A4BB90", Offset = "0x1A4BB90", Length = "0x78")]
		[Token(Token = "0x6000E95")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x1A4BC08", Offset = "0x1A4BC08", Length = "0x10C")]
	[Token(Token = "0x6000E94")]
	internal ScriptPlayableOutput(PlayableOutputHandle handle) { }

	[Address(RVA = "0x1A4BB3C", Offset = "0x1A4BB3C", Length = "0x50")]
	[Token(Token = "0x6000E93")]
	public static ScriptPlayableOutput Create(PlayableGraph graph, string name) { }

	[Address(RVA = "0x1A4BB90", Offset = "0x1A4BB90", Length = "0x78")]
	[Token(Token = "0x6000E95")]
	public static ScriptPlayableOutput get_Null() { }

	[Address(RVA = "0x1A4BD14", Offset = "0x1A4BD14", Length = "0xC")]
	[Token(Token = "0x6000E96")]
	public override PlayableOutputHandle GetHandle() { }

	[Address(RVA = "0x1A4BB8C", Offset = "0x1A4BB8C", Length = "0x4")]
	[Token(Token = "0x6000E97")]
	public static PlayableOutput op_Implicit(ScriptPlayableOutput output) { }

}

