namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/Director/AnimationRemoveScalePlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationRemoveScalePlayable.bindings.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationRemoveScalePlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200002A")]
internal struct AnimationRemoveScalePlayable : IPlayable, IEquatable<AnimationRemoveScalePlayable>
{
	[Token(Token = "0x4000071")]
	private static readonly AnimationRemoveScalePlayable m_NullPlayable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000070")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19E8D34", Offset = "0x19E8D34", Length = "0x9C")]
	[Token(Token = "0x60000C9")]
	private static AnimationRemoveScalePlayable() { }

	[Address(RVA = "0x19E8A34", Offset = "0x19E8A34", Length = "0xF0")]
	[Token(Token = "0x60000C4")]
	internal AnimationRemoveScalePlayable(PlayableHandle handle) { }

	[Address(RVA = "0x19E88AC", Offset = "0x19E88AC", Length = "0x98")]
	[Token(Token = "0x60000C2")]
	public static AnimationRemoveScalePlayable Create(PlayableGraph graph, int inputCount) { }

	[Address(RVA = "0x19E8944", Offset = "0x19E8944", Length = "0xF0")]
	[Token(Token = "0x60000C3")]
	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount) { }

	[Address(RVA = "0x19E8B24", Offset = "0x19E8B24", Length = "0x8C")]
	[NativeThrows]
	[Token(Token = "0x60000C8")]
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E8CF0", Offset = "0x19E8CF0", Length = "0x44")]
	[Token(Token = "0x60000CA")]
	private static bool CreateHandleInternal_Injected(in PlayableGraph graph, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E8C3C", Offset = "0x19E8C3C", Length = "0xB4")]
	[Token(Token = "0x60000C7")]
	public override bool Equals(AnimationRemoveScalePlayable other) { }

	[Address(RVA = "0x19E8BB0", Offset = "0x19E8BB0", Length = "0xC")]
	[Token(Token = "0x60000C5")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x19E8BBC", Offset = "0x19E8BBC", Length = "0x80")]
	[Token(Token = "0x60000C6")]
	public static Playable op_Implicit(AnimationRemoveScalePlayable playable) { }

}

