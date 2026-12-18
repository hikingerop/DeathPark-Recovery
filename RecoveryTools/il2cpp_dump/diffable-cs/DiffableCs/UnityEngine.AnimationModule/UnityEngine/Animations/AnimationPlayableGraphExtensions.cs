namespace UnityEngine.Animations;

[Extension]
[NativeHeader("Runtime/Director/Core/HPlayableOutput.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationPlayableGraphExtensions.bindings.h")]
[NativeHeader("Modules/Animation/Animator.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[StaticAccessor("AnimationPlayableGraphExtensionsBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000027")]
internal static class AnimationPlayableGraphExtensions
{

	[Address(RVA = "0x19E8104", Offset = "0x19E8104", Length = "0x18C")]
	[NativeThrows]
	[Token(Token = "0x60000B0")]
	internal static bool InternalCreateAnimationOutput(ref PlayableGraph graph, string name, out PlayableOutputHandle handle) { }

	[Address(RVA = "0x19E8290", Offset = "0x19E8290", Length = "0x54")]
	[Token(Token = "0x60000B1")]
	private static bool InternalCreateAnimationOutput_Injected(ref PlayableGraph graph, ref ManagedSpanWrapper name, out PlayableOutputHandle handle) { }

}

