namespace UnityEngine.SceneManagement;

[NativeHeader("Runtime/Export/SceneManager/SceneManager.bindings.h")]
[RequiredByNativeCode]
[Token(Token = "0x20001F5")]
public class SceneManager
{
	[Token(Token = "0x40006C2")]
	internal static bool s_AllowLoadScene; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x40006C3")]
	private static UnityAction<Scene, LoadSceneMode> sceneLoaded; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x40006C4")]
	private static UnityAction<Scene> sceneUnloaded; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x40006C5")]
	private static UnityAction<Scene, Scene> activeSceneChanged; //Field offset: 0x18

	[Token(Token = "0x14000007")]
	public static event UnityAction<Scene, LoadSceneMode> sceneLoaded
	{
		[Address(RVA = "0x1A46448", Offset = "0x1A46448", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x6000D64")]
		 add { } //Length: 244
		[Address(RVA = "0x1A4653C", Offset = "0x1A4653C", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x6000D65")]
		 remove { } //Length: 244
	}

	[Token(Token = "0x17000248")]
	public static int sceneCount
	{
		[Address(RVA = "0x1A45C20", Offset = "0x1A45C20", Length = "0x28")]
		[NativeHeader("Runtime/SceneManager/SceneManager.h")]
		[NativeMethod("GetSceneCount")]
		[StaticAccessor("GetSceneManager()", StaticAccessorType::Dot (0))]
		[Token(Token = "0x6000D5A")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x1A46ABC", Offset = "0x1A46ABC", Length = "0x4C")]
	[Token(Token = "0x6000D6F")]
	private static SceneManager() { }

	[Address(RVA = "0x1A46448", Offset = "0x1A46448", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x6000D64")]
	public static void add_sceneLoaded(UnityAction<Scene, LoadSceneMode> value) { }

	[Address(RVA = "0x1A45C20", Offset = "0x1A45C20", Length = "0x28")]
	[NativeHeader("Runtime/SceneManager/SceneManager.h")]
	[NativeMethod("GetSceneCount")]
	[StaticAccessor("GetSceneManager()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x6000D5A")]
	public static int get_sceneCount() { }

	[Address(RVA = "0x1A45C48", Offset = "0x1A45C48", Length = "0x7C")]
	[StaticAccessor("SceneManagerBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D5B")]
	public static Scene GetActiveScene() { }

	[Address(RVA = "0x1A45CC4", Offset = "0x1A45CC4", Length = "0x3C")]
	[Token(Token = "0x6000D70")]
	private static void GetActiveScene_Injected(out Scene ret) { }

	[Address(RVA = "0x1A45F6C", Offset = "0x1A45F6C", Length = "0x8C")]
	[NativeThrows]
	[StaticAccessor("SceneManagerBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D5E")]
	public static Scene GetSceneAt(int index) { }

	[Address(RVA = "0x1A45FF8", Offset = "0x1A45FF8", Length = "0x44")]
	[Token(Token = "0x6000D73")]
	private static void GetSceneAt_Injected(int index, out Scene ret) { }

	[Address(RVA = "0x1A45DB8", Offset = "0x1A45DB8", Length = "0x170")]
	[StaticAccessor("SceneManagerBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D5D")]
	public static Scene GetSceneByName(string name) { }

	[Address(RVA = "0x1A45F28", Offset = "0x1A45F28", Length = "0x44")]
	[Token(Token = "0x6000D72")]
	private static void GetSceneByName_Injected(ref ManagedSpanWrapper name, out Scene ret) { }

	[Address(RVA = "0x1A46A14", Offset = "0x1A46A14", Length = "0xA8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000D6E")]
	private static void Internal_ActiveSceneChanged(Scene previousActiveScene, Scene newActiveScene) { }

	[Address(RVA = "0x1A468CC", Offset = "0x1A468CC", Length = "0xA8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000D6C")]
	private static void Internal_SceneLoaded(Scene scene, LoadSceneMode mode) { }

	[Address(RVA = "0x1A46974", Offset = "0x1A46974", Length = "0xA0")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000D6D")]
	private static void Internal_SceneUnloaded(Scene scene) { }

	[Address(RVA = "0x1A463E0", Offset = "0x1A463E0", Length = "0x68")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000D63")]
	internal static AsyncOperation LoadFirstScene_Internal(bool async) { }

	[Address(RVA = "0x1A4669C", Offset = "0x1A4669C", Length = "0x94")]
	[Token(Token = "0x6000D67")]
	public static Scene LoadScene(string sceneName, LoadSceneParameters parameters) { }

	[Address(RVA = "0x1A46630", Offset = "0x1A46630", Length = "0x64")]
	[Token(Token = "0x6000D66")]
	public static void LoadScene(string sceneName, LoadSceneMode mode) { }

	[Address(RVA = "0x1A46730", Offset = "0x1A46730", Length = "0x64")]
	[Token(Token = "0x6000D68")]
	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode mode) { }

	[Address(RVA = "0x1A46794", Offset = "0x1A46794", Length = "0x6C")]
	[Token(Token = "0x6000D69")]
	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneParameters parameters) { }

	[Address(RVA = "0x1A46114", Offset = "0x1A46114", Length = "0xDC")]
	[Token(Token = "0x6000D60")]
	private static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	[Address(RVA = "0x1A462D8", Offset = "0x1A462D8", Length = "0xC4")]
	[NativeThrows]
	[StaticAccessor("SceneManagerBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D62")]
	public static void MoveGameObjectToScene(GameObject go, Scene scene) { }

	[Address(RVA = "0x1A4639C", Offset = "0x1A4639C", Length = "0x44")]
	[Token(Token = "0x6000D75")]
	private static void MoveGameObjectToScene_Injected(IntPtr go, in Scene scene) { }

	[Address(RVA = "0x1A4653C", Offset = "0x1A4653C", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x6000D65")]
	public static void remove_sceneLoaded(UnityAction<Scene, LoadSceneMode> value) { }

	[Address(RVA = "0x1A45D00", Offset = "0x1A45D00", Length = "0x7C")]
	[NativeThrows]
	[StaticAccessor("SceneManagerBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D5C")]
	public static bool SetActiveScene(Scene scene) { }

	[Address(RVA = "0x1A45D7C", Offset = "0x1A45D7C", Length = "0x3C")]
	[Token(Token = "0x6000D71")]
	private static bool SetActiveScene_Injected(in Scene scene) { }

	[Address(RVA = "0x1A46800", Offset = "0x1A46800", Length = "0x74")]
	[Token(Token = "0x6000D6A")]
	public static AsyncOperation UnloadSceneAsync(string sceneName) { }

	[Address(RVA = "0x1A46874", Offset = "0x1A46874", Length = "0x58")]
	[Token(Token = "0x6000D6B")]
	public static AsyncOperation UnloadSceneAsync(Scene scene) { }

	[Address(RVA = "0x1A4603C", Offset = "0x1A4603C", Length = "0x94")]
	[NativeThrows]
	[StaticAccessor("SceneManagerBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000D5F")]
	private static AsyncOperation UnloadSceneAsyncInternal(Scene scene, UnloadSceneOptions options) { }

	[Address(RVA = "0x1A460D0", Offset = "0x1A460D0", Length = "0x44")]
	[Token(Token = "0x6000D74")]
	private static IntPtr UnloadSceneAsyncInternal_Injected(in Scene scene, UnloadSceneOptions options) { }

	[Address(RVA = "0x1A461F0", Offset = "0x1A461F0", Length = "0xE8")]
	[Token(Token = "0x6000D61")]
	private static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

}

