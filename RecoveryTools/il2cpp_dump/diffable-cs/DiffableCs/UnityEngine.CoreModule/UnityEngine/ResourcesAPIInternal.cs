namespace UnityEngine;

[NativeHeader("Runtime/Misc/ResourceManagerUtility.h")]
[NativeHeader("Runtime/Export/Resources/Resources.bindings.h")]
[Token(Token = "0x2000149")]
internal static class ResourcesAPIInternal
{

	[Address(RVA = "0x1A2AC44", Offset = "0x1A2AC44", Length = "0x3C")]
	[FreeFunction("Resources_Bindings::FindObjectsOfTypeAll")]
	[Token(Token = "0x6000977")]
	[TypeInferenceRule(TypeInferenceRules::ArrayOfTypeReferencedByFirstArgument (2))]
	public static Object[] FindObjectsOfTypeAll(Type type) { }

	[Address(RVA = "0x1A2AC80", Offset = "0x1A2AC80", Length = "0x1FC")]
	[FreeFunction("GetShaderNameRegistry().FindShader")]
	[Token(Token = "0x6000978")]
	public static Shader FindShaderByName(string name) { }

	[Address(RVA = "0x1A2AE7C", Offset = "0x1A2AE7C", Length = "0x3C")]
	[Token(Token = "0x600097B")]
	private static IntPtr FindShaderByName_Injected(ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x1A2AEB8", Offset = "0x1A2AEB8", Length = "0x210")]
	[FreeFunction("Resources_Bindings::Load")]
	[NativeThrows]
	[Token(Token = "0x6000979")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedBySecondArgument (1))]
	public static object Load(string path, Type systemTypeInstance) { }

	[Address(RVA = "0x1A2B0C8", Offset = "0x1A2B0C8", Length = "0x44")]
	[Token(Token = "0x600097C")]
	private static IntPtr Load_Injected(ref ManagedSpanWrapper path, Type systemTypeInstance) { }

	[Address(RVA = "0x1A2B10C", Offset = "0x1A2B10C", Length = "0x7C")]
	[FreeFunction("Scripting::UnloadAssetFromScripting")]
	[Token(Token = "0x600097A")]
	public static void UnloadAsset(object assetToUnload) { }

	[Address(RVA = "0x1A2B188", Offset = "0x1A2B188", Length = "0x3C")]
	[Token(Token = "0x600097D")]
	private static void UnloadAsset_Injected(IntPtr assetToUnload) { }

}

