namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/ScriptBindings/AnimationClipPlayable.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimationClipPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationClipPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000020")]
public struct AnimationClipPlayable : IPlayable, IEquatable<AnimationClipPlayable>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000063")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19E61E4", Offset = "0x19E61E4", Length = "0xF0")]
	[Token(Token = "0x6000075")]
	internal AnimationClipPlayable(PlayableHandle handle) { }

	[Address(RVA = "0x19E60FC", Offset = "0x19E60FC", Length = "0x38")]
	[Token(Token = "0x6000073")]
	public static AnimationClipPlayable Create(PlayableGraph graph, AnimationClip clip) { }

	[Address(RVA = "0x19E6134", Offset = "0x19E6134", Length = "0xB0")]
	[Token(Token = "0x6000074")]
	private static PlayableHandle CreateHandle(PlayableGraph graph, AnimationClip clip) { }

	[Address(RVA = "0x19E62D4", Offset = "0x19E62D4", Length = "0xA4")]
	[NativeThrows]
	[Token(Token = "0x600007D")]
	private static bool CreateHandleInternal(PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E664C", Offset = "0x19E664C", Length = "0x54")]
	[Token(Token = "0x6000082")]
	private static bool CreateHandleInternal_Injected(in PlayableGraph graph, IntPtr clip, ref PlayableHandle handle) { }

	[Address(RVA = "0x19E63B4", Offset = "0x19E63B4", Length = "0x78")]
	[Token(Token = "0x6000078")]
	public override bool Equals(AnimationClipPlayable other) { }

	[Address(RVA = "0x19E6378", Offset = "0x19E6378", Length = "0xC")]
	[Token(Token = "0x6000076")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x19E6384", Offset = "0x19E6384", Length = "0x30")]
	[Token(Token = "0x6000077")]
	public static Playable op_Implicit(AnimationClipPlayable playable) { }

	[Address(RVA = "0x19E642C", Offset = "0x19E642C", Length = "0x44")]
	[Token(Token = "0x6000079")]
	public void SetApplyFootIK(bool value) { }

	[Address(RVA = "0x19E6470", Offset = "0x19E6470", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x600007E")]
	private static void SetApplyFootIKInternal(ref PlayableHandle handle, bool value) { }

	[Address(RVA = "0x19E65C4", Offset = "0x19E65C4", Length = "0x44")]
	[Token(Token = "0x600007C")]
	internal void SetLoopTime(bool value) { }

	[Address(RVA = "0x19E6608", Offset = "0x19E6608", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x6000081")]
	private static void SetLoopTimeInternal(ref PlayableHandle handle, bool value) { }

	[Address(RVA = "0x19E653C", Offset = "0x19E653C", Length = "0x44")]
	[Token(Token = "0x600007B")]
	internal void SetOverrideLoopTime(bool value) { }

	[Address(RVA = "0x19E6580", Offset = "0x19E6580", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x6000080")]
	private static void SetOverrideLoopTimeInternal(ref PlayableHandle handle, bool value) { }

	[Address(RVA = "0x19E64B4", Offset = "0x19E64B4", Length = "0x44")]
	[Token(Token = "0x600007A")]
	internal void SetRemoveStartOffset(bool value) { }

	[Address(RVA = "0x19E64F8", Offset = "0x19E64F8", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x600007F")]
	private static void SetRemoveStartOffsetInternal(ref PlayableHandle handle, bool value) { }

}

