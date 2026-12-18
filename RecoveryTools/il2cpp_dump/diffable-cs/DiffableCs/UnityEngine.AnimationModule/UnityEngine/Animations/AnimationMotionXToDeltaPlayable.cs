namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/ScriptBindings/AnimationMotionXToDeltaPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationMotionXToDeltaPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000024")]
internal struct AnimationMotionXToDeltaPlayable : IPlayable, IEquatable<AnimationMotionXToDeltaPlayable>
{
	[Token(Token = "0x400006A")]
	private static readonly AnimationMotionXToDeltaPlayable m_NullPlayable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000069")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19E7994", Offset = "0x19E7994", Length = "0x9C")]
	[Token(Token = "0x60000A2")]
	private static AnimationMotionXToDeltaPlayable() { }

	[Address(RVA = "0x19E75E4", Offset = "0x19E75E4", Length = "0xF0")]
	[Token(Token = "0x600009B")]
	private AnimationMotionXToDeltaPlayable(PlayableHandle handle) { }

	[Address(RVA = "0x19E7468", Offset = "0x19E7468", Length = "0x90")]
	[Token(Token = "0x6000099")]
	public static AnimationMotionXToDeltaPlayable Create(PlayableGraph graph) { }

	[Address(RVA = "0x19E74F8", Offset = "0x19E74F8", Length = "0xEC")]
	[Token(Token = "0x600009A")]
	private static PlayableHandle CreateHandle(PlayableGraph graph) { }

	[Address(RVA = "0x19E76D4", Offset = "0x19E76D4", Length = "0x8C")]
	[NativeThrows]
	[Token(Token = "0x60000A0")]
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E7950", Offset = "0x19E7950", Length = "0x44")]
	[Token(Token = "0x60000A3")]
	private static bool CreateHandleInternal_Injected(in PlayableGraph graph, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E77EC", Offset = "0x19E77EC", Length = "0x9C")]
	[Token(Token = "0x600009E")]
	public override bool Equals(AnimationMotionXToDeltaPlayable other) { }

	[Address(RVA = "0x19E7760", Offset = "0x19E7760", Length = "0xC")]
	[Token(Token = "0x600009C")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x19E776C", Offset = "0x19E776C", Length = "0x80")]
	[Token(Token = "0x600009D")]
	public static Playable op_Implicit(AnimationMotionXToDeltaPlayable playable) { }

	[Address(RVA = "0x19E7888", Offset = "0x19E7888", Length = "0x84")]
	[Token(Token = "0x600009F")]
	public void SetAbsoluteMotion(bool value) { }

	[Address(RVA = "0x19E790C", Offset = "0x19E790C", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x60000A1")]
	private static void SetAbsoluteMotionInternal(ref PlayableHandle handle, bool value) { }

}

