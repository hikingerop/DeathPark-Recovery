namespace UnityEngine.Animations;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationPosePlayable.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimationPosePlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationPosePlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000029")]
internal struct AnimationPosePlayable : IPlayable, IEquatable<AnimationPosePlayable>
{
	[Token(Token = "0x400006F")]
	private static readonly AnimationPosePlayable m_NullPlayable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400006E")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19E8810", Offset = "0x19E8810", Length = "0x9C")]
	[Token(Token = "0x60000C1")]
	private static AnimationPosePlayable() { }

	[Address(RVA = "0x19E8660", Offset = "0x19E8660", Length = "0xF0")]
	[Token(Token = "0x60000BE")]
	internal AnimationPosePlayable(PlayableHandle handle) { }

	[Address(RVA = "0x19E875C", Offset = "0x19E875C", Length = "0xB4")]
	[Token(Token = "0x60000C0")]
	public override bool Equals(AnimationPosePlayable other) { }

	[Address(RVA = "0x19E8750", Offset = "0x19E8750", Length = "0xC")]
	[Token(Token = "0x60000BF")]
	public override PlayableHandle GetHandle() { }

}

