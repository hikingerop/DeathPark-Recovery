namespace UnityEngine.Animations;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Animation/Director/AnimationMixerPlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationMixerPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationMixerPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000023")]
public struct AnimationMixerPlayable : IPlayable, IEquatable<AnimationMixerPlayable>
{
	[Token(Token = "0x4000068")]
	private static readonly AnimationMixerPlayable m_NullPlayable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000067")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19E73CC", Offset = "0x19E73CC", Length = "0x9C")]
	[Token(Token = "0x6000097")]
	private static AnimationMixerPlayable() { }

	[Address(RVA = "0x19E70E4", Offset = "0x19E70E4", Length = "0xF0")]
	[Token(Token = "0x6000092")]
	internal AnimationMixerPlayable(PlayableHandle handle) { }

	[Address(RVA = "0x19E6F5C", Offset = "0x19E6F5C", Length = "0x98")]
	[Token(Token = "0x6000090")]
	public static AnimationMixerPlayable Create(PlayableGraph graph, int inputCount = 0) { }

	[Address(RVA = "0x19E6FF4", Offset = "0x19E6FF4", Length = "0xF0")]
	[Token(Token = "0x6000091")]
	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount = 0) { }

	[Address(RVA = "0x19E71D4", Offset = "0x19E71D4", Length = "0x8C")]
	[NativeThrows]
	[Token(Token = "0x6000096")]
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E7388", Offset = "0x19E7388", Length = "0x44")]
	[Token(Token = "0x6000098")]
	private static bool CreateHandleInternal_Injected(in PlayableGraph graph, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E72EC", Offset = "0x19E72EC", Length = "0x9C")]
	[Token(Token = "0x6000095")]
	public override bool Equals(AnimationMixerPlayable other) { }

	[Address(RVA = "0x19E7260", Offset = "0x19E7260", Length = "0xC")]
	[Token(Token = "0x6000093")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x19E726C", Offset = "0x19E726C", Length = "0x80")]
	[Token(Token = "0x6000094")]
	public static Playable op_Implicit(AnimationMixerPlayable playable) { }

}

