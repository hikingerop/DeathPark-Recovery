namespace UnityEngine.SceneManagement;

[NativeHeader("Runtime/SceneManager/SceneManager.h")]
[NativeHeader("Runtime/Export/SceneManager/SceneManager.bindings.h")]
[StaticAccessor("SceneManagerBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x20001F3")]
internal static class SceneManagerAPIInternal
{

	[Address(RVA = "0x1A455A4", Offset = "0x1A455A4", Length = "0x204")]
	[NativeThrows]
	[Token(Token = "0x6000D4F")]
	public static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	[Address(RVA = "0x1A457A8", Offset = "0x1A457A8", Length = "0x5C")]
	[Token(Token = "0x6000D51")]
	private static IntPtr LoadSceneAsyncNameIndexInternal_Injected(ref ManagedSpanWrapper sceneName, int sceneBuildIndex, in LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	[Address(RVA = "0x1A45804", Offset = "0x1A45804", Length = "0x218")]
	[NativeThrows]
	[Token(Token = "0x6000D50")]
	public static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

	[Address(RVA = "0x1A45A1C", Offset = "0x1A45A1C", Length = "0x6C")]
	[Token(Token = "0x6000D52")]
	private static IntPtr UnloadSceneNameIndexInternal_Injected(ref ManagedSpanWrapper sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

}

