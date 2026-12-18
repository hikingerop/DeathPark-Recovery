namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[Extension]
[Token(Token = "0x2000282")]
internal static class NativeListExtensions
{

	[Address(RVA = "0xF410C0", Offset = "0xF410C0", Length = "0x54")]
	[Extension]
	[Token(Token = "0x600118B")]
	internal static int LastIndex(ref NativeList<T>& list) { }

	[Address(RVA = "0xF41114", Offset = "0xF41114", Length = "0xE0")]
	[Extension]
	[Token(Token = "0x600118A")]
	internal static ReadOnlySpan<T> MakeReadOnlySpan(ref NativeList<T>& list, int first, int numElements) { }

}

