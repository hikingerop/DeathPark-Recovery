namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/Director/AnimatorControllerPlayable.h")]
[NativeHeader("Modules/Animation/AnimatorInfo.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimatorControllerPlayable.bindings.h")]
[NativeHeader("Modules/Animation/ScriptBindings/Animator.bindings.h")]
[NativeHeader("Modules/Animation/RuntimeAnimatorController.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimatorControllerPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200002D")]
public struct AnimatorControllerPlayable : IPlayable, IEquatable<AnimatorControllerPlayable>
{
	[Token(Token = "0x400007C")]
	private static readonly AnimatorControllerPlayable m_NullPlayable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400007B")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19E928C", Offset = "0x19E928C", Length = "0x9C")]
	[Token(Token = "0x60000D3")]
	private static AnimatorControllerPlayable() { }

	[Address(RVA = "0x19E9004", Offset = "0x19E9004", Length = "0x9C")]
	[Token(Token = "0x60000CF")]
	internal AnimatorControllerPlayable(PlayableHandle handle) { }

	[Address(RVA = "0x19E91F0", Offset = "0x19E91F0", Length = "0x9C")]
	[Token(Token = "0x60000D2")]
	public override bool Equals(AnimatorControllerPlayable other) { }

	[Address(RVA = "0x19E91E4", Offset = "0x19E91E4", Length = "0xC")]
	[Token(Token = "0x60000D0")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x19E90A0", Offset = "0x19E90A0", Length = "0x144")]
	[Token(Token = "0x60000D1")]
	public void SetHandle(PlayableHandle handle) { }

}

