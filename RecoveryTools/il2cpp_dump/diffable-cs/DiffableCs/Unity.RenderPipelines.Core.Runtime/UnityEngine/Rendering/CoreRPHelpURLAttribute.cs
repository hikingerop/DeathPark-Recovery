namespace UnityEngine.Rendering;

[AttributeUsage(20, AllowMultiple = False)]
[Conditional("UNITY_EDITOR")]
[Token(Token = "0x20000E5")]
public class CoreRPHelpURLAttribute : HelpURLAttribute
{

	[Address(RVA = "0x18FED6C", Offset = "0x18FED6C", Length = "0x6C")]
	[Token(Token = "0x600079C")]
	public CoreRPHelpURLAttribute(string pageName, string packageName = "com.unity.render-pipelines.core") { }

	[Address(RVA = "0x18FEF90", Offset = "0x18FEF90", Length = "0x24")]
	[Token(Token = "0x600079D")]
	public CoreRPHelpURLAttribute(string pageName, string pageHash, string packageName = "com.unity.render-pipelines.core") { }

}

