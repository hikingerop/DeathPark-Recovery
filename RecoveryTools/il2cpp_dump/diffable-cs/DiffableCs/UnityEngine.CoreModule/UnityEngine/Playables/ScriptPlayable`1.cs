namespace UnityEngine.Playables;

[Token(Token = "0x20002B9")]
public struct ScriptPlayable : IPlayable, IEquatable<ScriptPlayable`1<T>>
{
	[Token(Token = "0x4000738")]
	private static readonly ScriptPlayable<T> m_NullPlayable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000737")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Token(Token = "0x17000263")]
	public static ScriptPlayable<T> Null
	{
		[Address(RVA = "0x1048820", Offset = "0x1048820", Length = "0x7C")]
		[Token(Token = "0x6000E83")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x10494A0", Offset = "0x10494A0", Length = "0x6C0")]
	[Token(Token = "0x6000E90")]
	private static ScriptPlayable`1() { }

	[Address(RVA = "0x10490FC", Offset = "0x10490FC", Length = "0x1A8")]
	[Token(Token = "0x6000E8B")]
	internal ScriptPlayable`1(PlayableHandle handle) { }

	[Address(RVA = "0x1048E38", Offset = "0x1048E38", Length = "0x18C")]
	[Token(Token = "0x6000E88")]
	private static object CloneScriptInstance(IPlayableBehaviour source) { }

	[Address(RVA = "0x1048FC4", Offset = "0x1048FC4", Length = "0x9C")]
	[Token(Token = "0x6000E89")]
	private static object CloneScriptInstanceFromEngineObject(object source) { }

	[Address(RVA = "0x1049060", Offset = "0x1049060", Length = "0x9C")]
	[Token(Token = "0x6000E8A")]
	private static object CloneScriptInstanceFromIClonable(ICloneable source) { }

	[Address(RVA = "0x104889C", Offset = "0x104889C", Length = "0xDC")]
	[Token(Token = "0x6000E84")]
	public static ScriptPlayable<T> Create(PlayableGraph graph, int inputCount = 0) { }

	[Address(RVA = "0x1048978", Offset = "0x1048978", Length = "0xE0")]
	[Token(Token = "0x6000E85")]
	public static ScriptPlayable<T> Create(PlayableGraph graph, T template, int inputCount = 0) { }

	[Address(RVA = "0x1048A58", Offset = "0x1048A58", Length = "0x264")]
	[Token(Token = "0x6000E86")]
	private static PlayableHandle CreateHandle(PlayableGraph graph, T template, int inputCount) { }

	[Address(RVA = "0x1048CBC", Offset = "0x1048CBC", Length = "0x17C")]
	[Token(Token = "0x6000E87")]
	private static object CreateScriptInstance() { }

	[Address(RVA = "0x10493C4", Offset = "0x10493C4", Length = "0xDC")]
	[Token(Token = "0x6000E8F")]
	public override bool Equals(ScriptPlayable<T> other) { }

	[Address(RVA = "0x1048820", Offset = "0x1048820", Length = "0x7C")]
	[Token(Token = "0x6000E83")]
	public static ScriptPlayable<T> get_Null() { }

	[Address(RVA = "0x10492B0", Offset = "0x10492B0", Length = "0x7C")]
	[Token(Token = "0x6000E8D")]
	public T GetBehaviour() { }

	[Address(RVA = "0x10492A4", Offset = "0x10492A4", Length = "0xC")]
	[Token(Token = "0x6000E8C")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x104932C", Offset = "0x104932C", Length = "0x98")]
	[Token(Token = "0x6000E8E")]
	public static Playable op_Implicit(ScriptPlayable<T> playable) { }

}

