namespace UnityEngine;

[NativeHeader("Runtime/Export/Resources/Resources.bindings.h")]
[NativeHeader("Runtime/Misc/ResourceManagerUtility.h")]
[Token(Token = "0x200014B")]
public sealed class Resources
{

	[Address(RVA = "0xF4F1D0", Offset = "0xF4F1D0", Length = "0x110")]
	[Token(Token = "0x6000986")]
	internal static T[] ConvertObjects(Object[] rawObjects) { }

	[Address(RVA = "0x1A2B380", Offset = "0x1A2B380", Length = "0x68")]
	[Token(Token = "0x6000987")]
	public static Object[] FindObjectsOfTypeAll(Type type) { }

	[Address(RVA = "0xF4F2E0", Offset = "0xF4F2E0", Length = "0x64")]
	[Token(Token = "0x6000988")]
	public static T[] FindObjectsOfTypeAll() { }

	[Address(RVA = "0x1A2B4D0", Offset = "0x1A2B4D0", Length = "0x210")]
	[FreeFunction("GetScriptingBuiltinResource", ThrowsException = True)]
	[Token(Token = "0x600098C")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public static object GetBuiltinResource(Type type, string path) { }

	[Address(RVA = "0xF4F344", Offset = "0xF4F344", Length = "0xAC")]
	[Token(Token = "0x600098D")]
	public static T GetBuiltinResource(string path) { }

	[Address(RVA = "0x1A2B6E0", Offset = "0x1A2B6E0", Length = "0x44")]
	[Token(Token = "0x6000992")]
	private static IntPtr GetBuiltinResource_Injected(Type type, ref ManagedSpanWrapper path) { }

	[Address(RVA = "0x1A2B8EC", Offset = "0x1A2B8EC", Length = "0x3C")]
	[FreeFunction("Resources_Bindings::DoesObjectWithInstanceIDExist", IsThreadSafe = True)]
	[Token(Token = "0x6000991")]
	public static bool InstanceIDIsValid(int instanceId) { }

	[Address(RVA = "0x1A2B844", Offset = "0x1A2B844", Length = "0x6C")]
	[FreeFunction("Resources_Bindings::InstanceIDToObject")]
	[Token(Token = "0x6000990")]
	public static object InstanceIDToObject(int instanceID) { }

	[Address(RVA = "0x1A2B8B0", Offset = "0x1A2B8B0", Length = "0x3C")]
	[Token(Token = "0x6000994")]
	private static IntPtr InstanceIDToObject_Injected(int instanceID) { }

	[Address(RVA = "0x1A2B3E8", Offset = "0x1A2B3E8", Length = "0x70")]
	[Token(Token = "0x6000989")]
	public static object Load(string path) { }

	[Address(RVA = "0xF4F3F0", Offset = "0xF4F3F0", Length = "0xB0")]
	[Token(Token = "0x600098A")]
	public static T Load(string path) { }

	[Address(RVA = "0x1A2B458", Offset = "0x1A2B458", Length = "0x78")]
	[Token(Token = "0x600098B")]
	public static object Load(string path, Type systemTypeInstance) { }

	[Address(RVA = "0x1A2B724", Offset = "0x1A2B724", Length = "0x68")]
	[Token(Token = "0x600098E")]
	public static void UnloadAsset(object assetToUnload) { }

	[Address(RVA = "0x1A2B78C", Offset = "0x1A2B78C", Length = "0x38")]
	[FreeFunction("Resources_Bindings::UnloadUnusedAssets")]
	[Token(Token = "0x600098F")]
	public static AsyncOperation UnloadUnusedAssets() { }

	[Address(RVA = "0x1A2B7C4", Offset = "0x1A2B7C4", Length = "0x28")]
	[Token(Token = "0x6000993")]
	private static IntPtr UnloadUnusedAssets_Injected() { }

}

