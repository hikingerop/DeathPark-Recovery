namespace UnityEngine.Animations;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Animation/Director/AnimationLayerMixerPlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationLayerMixerPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationLayerMixerPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000022")]
public struct AnimationLayerMixerPlayable : IPlayable, IEquatable<AnimationLayerMixerPlayable>
{
	[Token(Token = "0x4000066")]
	private static readonly AnimationLayerMixerPlayable m_NullPlayable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000065")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19E6EBC", Offset = "0x19E6EBC", Length = "0xA0")]
	[Token(Token = "0x600008D")]
	private static AnimationLayerMixerPlayable() { }

	[Address(RVA = "0x19E6838", Offset = "0x19E6838", Length = "0x14C")]
	[Token(Token = "0x6000085")]
	internal AnimationLayerMixerPlayable(PlayableHandle handle, bool singleLayerOptimization = true) { }

	[Address(RVA = "0x19E66A0", Offset = "0x19E66A0", Length = "0xA8")]
	[Token(Token = "0x6000083")]
	public static AnimationLayerMixerPlayable Create(PlayableGraph graph, int inputCount, bool singleLayerOptimization) { }

	[Address(RVA = "0x19E6748", Offset = "0x19E6748", Length = "0xF0")]
	[Token(Token = "0x6000084")]
	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount = 0) { }

	[Address(RVA = "0x19E6984", Offset = "0x19E6984", Length = "0x8C")]
	[NativeThrows]
	[Token(Token = "0x600008A")]
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E6E24", Offset = "0x19E6E24", Length = "0x44")]
	[Token(Token = "0x600008E")]
	private static bool CreateHandleInternal_Injected(in PlayableGraph graph, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E6AE0", Offset = "0x19E6AE0", Length = "0x9C")]
	[Token(Token = "0x6000088")]
	public override bool Equals(AnimationLayerMixerPlayable other) { }

	[Address(RVA = "0x19E6A54", Offset = "0x19E6A54", Length = "0xC")]
	[Token(Token = "0x6000086")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x19E6A60", Offset = "0x19E6A60", Length = "0x80")]
	[Token(Token = "0x6000087")]
	public static Playable op_Implicit(AnimationLayerMixerPlayable playable) { }

	[Address(RVA = "0x19E6B7C", Offset = "0x19E6B7C", Length = "0x1F0")]
	[Token(Token = "0x6000089")]
	public void SetLayerMaskFromAvatarMask(uint layerIndex, AvatarMask mask) { }

	[Address(RVA = "0x19E6D6C", Offset = "0x19E6D6C", Length = "0xB8")]
	[NativeThrows]
	[Token(Token = "0x600008C")]
	private static void SetLayerMaskFromAvatarMaskInternal(ref PlayableHandle handle, uint layerIndex, AvatarMask mask) { }

	[Address(RVA = "0x19E6E68", Offset = "0x19E6E68", Length = "0x54")]
	[Token(Token = "0x600008F")]
	private static void SetLayerMaskFromAvatarMaskInternal_Injected(ref PlayableHandle handle, uint layerIndex, IntPtr mask) { }

	[Address(RVA = "0x19E6A10", Offset = "0x19E6A10", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x600008B")]
	private static void SetSingleLayerOptimizationInternal(ref PlayableHandle handle, bool value) { }

}

