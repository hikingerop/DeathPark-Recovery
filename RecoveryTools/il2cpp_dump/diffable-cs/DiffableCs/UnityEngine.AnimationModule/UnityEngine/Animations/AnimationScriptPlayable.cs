namespace UnityEngine.Animations;

[MovedFrom("UnityEngine.Experimental.Animations")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationScriptPlayable.bindings.h")]
[NativeHeader("Runtime/Director/Core/HPlayableGraph.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationScriptPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200002B")]
public struct AnimationScriptPlayable : IPlayable, IEquatable<AnimationScriptPlayable>
{
	[Token(Token = "0x4000073")]
	private static readonly AnimationScriptPlayable m_NullPlayable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000072")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19E8F68", Offset = "0x19E8F68", Length = "0x9C")]
	[Token(Token = "0x60000CE")]
	private static AnimationScriptPlayable() { }

	[Address(RVA = "0x19E8DD0", Offset = "0x19E8DD0", Length = "0xF0")]
	[Token(Token = "0x60000CB")]
	internal AnimationScriptPlayable(PlayableHandle handle) { }

	[Address(RVA = "0x19E8ECC", Offset = "0x19E8ECC", Length = "0x9C")]
	[Token(Token = "0x60000CD")]
	public override bool Equals(AnimationScriptPlayable other) { }

	[Address(RVA = "0x19E8EC0", Offset = "0x19E8EC0", Length = "0xC")]
	[Token(Token = "0x60000CC")]
	public override PlayableHandle GetHandle() { }

}

