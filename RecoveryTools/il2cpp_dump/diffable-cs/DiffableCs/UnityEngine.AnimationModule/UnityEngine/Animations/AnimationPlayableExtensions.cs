namespace UnityEngine.Animations;

[Extension]
[NativeHeader("Modules/Animation/Director/AnimationPlayableExtensions.h")]
[NativeHeader("Modules/Animation/AnimationClip.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[Token(Token = "0x2000026")]
public static class AnimationPlayableExtensions
{

	[Address(RVA = "0xEF8F88", Offset = "0xEF8F88", Length = "0xF0")]
	[Extension]
	[Token(Token = "0x60000AD")]
	public static void SetAnimatedProperties(U playable, AnimationClip clip) { }

	[Address(RVA = "0x19E8034", Offset = "0x19E8034", Length = "0x8C")]
	[NativeThrows]
	[Token(Token = "0x60000AE")]
	internal static void SetAnimatedPropertiesInternal(ref PlayableHandle playable, AnimationClip animatedProperties) { }

	[Address(RVA = "0x19E80C0", Offset = "0x19E80C0", Length = "0x44")]
	[Token(Token = "0x60000AF")]
	private static void SetAnimatedPropertiesInternal_Injected(ref PlayableHandle playable, IntPtr animatedProperties) { }

}

