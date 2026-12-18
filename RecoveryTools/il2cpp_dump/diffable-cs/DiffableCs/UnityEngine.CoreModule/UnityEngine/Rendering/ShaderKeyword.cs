namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
[Token(Token = "0x200036A")]
[UsedByNativeCode]
public struct ShaderKeyword
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B48")]
	internal string m_Name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B49")]
	internal uint m_Index; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000B4A")]
	internal bool m_IsLocal; //Field offset: 0xC
	[FieldOffset(Offset = "0xD")]
	[Token(Token = "0x4000B4B")]
	internal bool m_IsCompute; //Field offset: 0xD
	[FieldOffset(Offset = "0xE")]
	[Token(Token = "0x4000B4C")]
	internal bool m_IsValid; //Field offset: 0xE

	[Token(Token = "0x170002E2")]
	public string name
	{
		[Address(RVA = "0x1A6D0FC", Offset = "0x1A6D0FC", Length = "0x8")]
		[Token(Token = "0x60012A6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A6D104", Offset = "0x1A6D104", Length = "0x84")]
	[Token(Token = "0x60012A7")]
	public ShaderKeyword(string keywordName) { }

	[Address(RVA = "0x1A6CF58", Offset = "0x1A6CF58", Length = "0x168")]
	[FreeFunction("ShaderScripting::CreateGlobalKeyword")]
	[Token(Token = "0x60012A5")]
	internal static void CreateGlobalKeyword(string keyword) { }

	[Address(RVA = "0x1A6D0C0", Offset = "0x1A6D0C0", Length = "0x3C")]
	[Token(Token = "0x60012AA")]
	private static void CreateGlobalKeyword_Injected(ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A6D0FC", Offset = "0x1A6D0FC", Length = "0x8")]
	[Token(Token = "0x60012A6")]
	public string get_name() { }

	[Address(RVA = "0x1A6CD84", Offset = "0x1A6CD84", Length = "0x28")]
	[FreeFunction("ShaderScripting::GetGlobalKeywordCount")]
	[Token(Token = "0x60012A3")]
	internal static uint GetGlobalKeywordCount() { }

	[Address(RVA = "0x1A6CDAC", Offset = "0x1A6CDAC", Length = "0x170")]
	[FreeFunction("ShaderScripting::GetGlobalKeywordIndex")]
	[Token(Token = "0x60012A4")]
	internal static uint GetGlobalKeywordIndex(string keyword) { }

	[Address(RVA = "0x1A6CF1C", Offset = "0x1A6CF1C", Length = "0x3C")]
	[Token(Token = "0x60012A9")]
	private static uint GetGlobalKeywordIndex_Injected(ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A6D188", Offset = "0x1A6D188", Length = "0x8")]
	[Token(Token = "0x60012A8")]
	public virtual string ToString() { }

}

