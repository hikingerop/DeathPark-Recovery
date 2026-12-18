namespace UnityEngine;

[ExtensionOfNativeClass]
[NativeClass(null)]
[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000186")]
public class ScriptableObject : object
{

	[Address(RVA = "0x1A34DA4", Offset = "0x1A34DA4", Length = "0x80")]
	[Token(Token = "0x6000AC2")]
	public ScriptableObject() { }

	[Address(RVA = "0x1A34E60", Offset = "0x1A34E60", Length = "0x8")]
	[Token(Token = "0x6000AC3")]
	public static ScriptableObject CreateInstance(Type type) { }

	[Address(RVA = "0xF4FF0C", Offset = "0xF4FF0C", Length = "0xA4")]
	[Token(Token = "0x6000AC4")]
	public static T CreateInstance() { }

	[Address(RVA = "0x1A34E24", Offset = "0x1A34E24", Length = "0x3C")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000AC5")]
	private static void CreateScriptableObject(ScriptableObject self) { }

	[Address(RVA = "0x1A34E68", Offset = "0x1A34E68", Length = "0x7C")]
	[NativeMethod(Name = "Scripting::CreateScriptableObjectWithType", IsFreeFunction = True, ThrowsException = True)]
	[Token(Token = "0x6000AC6")]
	internal static ScriptableObject CreateScriptableObjectInstanceFromType(Type type, bool applyDefaultsAndReset) { }

	[Address(RVA = "0x1A34EE4", Offset = "0x1A34EE4", Length = "0x44")]
	[Token(Token = "0x6000AC7")]
	private static IntPtr CreateScriptableObjectInstanceFromType_Injected(Type type, bool applyDefaultsAndReset) { }

}

