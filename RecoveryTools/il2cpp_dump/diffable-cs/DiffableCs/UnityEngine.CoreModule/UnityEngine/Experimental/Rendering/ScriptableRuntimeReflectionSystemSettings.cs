namespace UnityEngine.Experimental.Rendering;

[NativeHeader("Runtime/Camera/ScriptableRuntimeReflectionSystem.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000384")]
public static class ScriptableRuntimeReflectionSystemSettings
{
	[Token(Token = "0x4000BD6")]
	private static ScriptableRuntimeReflectionSystemWrapper s_Instance; //Field offset: 0x0

	[Token(Token = "0x170002EC")]
	private static ScriptableRuntimeReflectionSystemWrapper Internal_ScriptableRuntimeReflectionSystemSettings_instance
	{
		[Address(RVA = "0x1A6FBF0", Offset = "0x1A6FBF0", Length = "0x58")]
		[RequiredByNativeCode]
		[Token(Token = "0x60012E9")]
		private get { } //Length: 88
	}

	[Token(Token = "0x170002EB")]
	private static IScriptableRuntimeReflectionSystem Internal_ScriptableRuntimeReflectionSystemSettings_system
	{
		[Address(RVA = "0x1A6FAA8", Offset = "0x1A6FAA8", Length = "0x148")]
		[RequiredByNativeCode]
		[Token(Token = "0x60012E8")]
		private set { } //Length: 328
	}

	[Address(RVA = "0x1A6FC70", Offset = "0x1A6FC70", Length = "0x70")]
	[Token(Token = "0x60012EB")]
	private static ScriptableRuntimeReflectionSystemSettings() { }

	[Address(RVA = "0x1A6FBF0", Offset = "0x1A6FBF0", Length = "0x58")]
	[RequiredByNativeCode]
	[Token(Token = "0x60012E9")]
	private static ScriptableRuntimeReflectionSystemWrapper get_Internal_ScriptableRuntimeReflectionSystemSettings_instance() { }

	[Address(RVA = "0x1A6FC48", Offset = "0x1A6FC48", Length = "0x28")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	[StaticAccessor("ScriptableRuntimeReflectionSystem", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x60012EA")]
	private static void ScriptingDirtyReflectionSystemInstance() { }

	[Address(RVA = "0x1A6FAA8", Offset = "0x1A6FAA8", Length = "0x148")]
	[RequiredByNativeCode]
	[Token(Token = "0x60012E8")]
	private static void set_Internal_ScriptableRuntimeReflectionSystemSettings_system(IScriptableRuntimeReflectionSystem value) { }

}

