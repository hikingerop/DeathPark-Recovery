namespace UnityEngine;

[NativeHeader("Modules/JSONSerialize/Public/JsonUtility.bindings.h")]
[Token(Token = "0x2000002")]
public static class JsonUtility
{

	[Address(RVA = "0xF2C5AC", Offset = "0xF2C5AC", Length = "0x118")]
	[Token(Token = "0x6000005")]
	public static T FromJson(string json) { }

	[Address(RVA = "0x1AA4AF8", Offset = "0x1AA4AF8", Length = "0x1C0")]
	[Token(Token = "0x6000006")]
	public static object FromJson(string json, Type type) { }

	[Address(RVA = "0x1AA47C4", Offset = "0x1AA47C4", Length = "0x188")]
	[FreeFunction("FromJsonInternal", True, ThrowsException = True)]
	[ThreadSafe]
	[Token(Token = "0x6000002")]
	private static object FromJsonInternal(string json, object objectToOverwrite, Type type) { }

	[Address(RVA = "0x1AA494C", Offset = "0x1AA494C", Length = "0x54")]
	[Token(Token = "0x6000008")]
	private static object FromJsonInternal_Injected(ref ManagedSpanWrapper json, object objectToOverwrite, Type type) { }

	[Address(RVA = "0x1AA49A0", Offset = "0x1AA49A0", Length = "0x8")]
	[Token(Token = "0x6000003")]
	public static string ToJson(object obj) { }

	[Address(RVA = "0x1AA49A8", Offset = "0x1AA49A8", Length = "0x150")]
	[Token(Token = "0x6000004")]
	public static string ToJson(object obj, bool prettyPrint) { }

	[Address(RVA = "0x1AA4640", Offset = "0x1AA4640", Length = "0x130")]
	[FreeFunction("ToJsonInternal", True)]
	[ThreadSafe]
	[Token(Token = "0x6000001")]
	private static string ToJsonInternal(object obj, bool prettyPrint) { }

	[Address(RVA = "0x1AA4770", Offset = "0x1AA4770", Length = "0x54")]
	[Token(Token = "0x6000007")]
	private static void ToJsonInternal_Injected(object obj, bool prettyPrint, out ManagedSpanWrapper ret) { }

}

