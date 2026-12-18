namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/Director/AnimationOffsetPlayable.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationOffsetPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationOffsetPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000025")]
internal struct AnimationOffsetPlayable : IPlayable, IEquatable<AnimationOffsetPlayable>
{
	[Token(Token = "0x400006C")]
	private static readonly AnimationOffsetPlayable m_NullPlayable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400006B")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19E7F98", Offset = "0x19E7F98", Length = "0x9C")]
	[Token(Token = "0x60000AB")]
	private static AnimationOffsetPlayable() { }

	[Address(RVA = "0x19E7C68", Offset = "0x19E7C68", Length = "0xF0")]
	[Token(Token = "0x60000A6")]
	internal AnimationOffsetPlayable(PlayableHandle handle) { }

	[Address(RVA = "0x19E7A30", Offset = "0x19E7A30", Length = "0xF0")]
	[Token(Token = "0x60000A4")]
	public static AnimationOffsetPlayable Create(PlayableGraph graph, Vector3 position, Quaternion rotation, int inputCount) { }

	[Address(RVA = "0x19E7B20", Offset = "0x19E7B20", Length = "0x148")]
	[Token(Token = "0x60000A5")]
	private static PlayableHandle CreateHandle(PlayableGraph graph, Vector3 position, Quaternion rotation, int inputCount) { }

	[Address(RVA = "0x19E7D58", Offset = "0x19E7D58", Length = "0xA4")]
	[NativeThrows]
	[Token(Token = "0x60000AA")]
	private static bool CreateHandleInternal(PlayableGraph graph, Vector3 position, Quaternion rotation, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E7F3C", Offset = "0x19E7F3C", Length = "0x5C")]
	[Token(Token = "0x60000AC")]
	private static bool CreateHandleInternal_Injected(in PlayableGraph graph, in Vector3 position, in Quaternion rotation, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E7E88", Offset = "0x19E7E88", Length = "0xB4")]
	[Token(Token = "0x60000A9")]
	public override bool Equals(AnimationOffsetPlayable other) { }

	[Address(RVA = "0x19E7DFC", Offset = "0x19E7DFC", Length = "0xC")]
	[Token(Token = "0x60000A7")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x19E7E08", Offset = "0x19E7E08", Length = "0x80")]
	[Token(Token = "0x60000A8")]
	public static Playable op_Implicit(AnimationOffsetPlayable playable) { }

}

