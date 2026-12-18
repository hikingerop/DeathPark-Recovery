namespace UnityEngine.Rendering;

[IsReadOnly]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
[Token(Token = "0x2000365")]
[UsedByNativeCode]
public struct GlobalKeyword
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B42")]
	internal readonly string m_Name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B43")]
	internal readonly uint m_Index; //Field offset: 0x8

	[Address(RVA = "0x1A6C178", Offset = "0x1A6C178", Length = "0x12C")]
	[Token(Token = "0x600128B")]
	public GlobalKeyword(string name) { }

	[Address(RVA = "0x1A6C148", Offset = "0x1A6C148", Length = "0x30")]
	[Token(Token = "0x600128A")]
	public static GlobalKeyword Create(string name) { }

	[Address(RVA = "0x1A6BFA4", Offset = "0x1A6BFA4", Length = "0x168")]
	[FreeFunction("ShaderScripting::CreateGlobalKeyword")]
	[Token(Token = "0x6001289")]
	private static void CreateGlobalKeyword(string keyword) { }

	[Address(RVA = "0x1A6C10C", Offset = "0x1A6C10C", Length = "0x3C")]
	[Token(Token = "0x600128E")]
	private static void CreateGlobalKeyword_Injected(ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A6BDD0", Offset = "0x1A6BDD0", Length = "0x28")]
	[FreeFunction("ShaderScripting::GetGlobalKeywordCount")]
	[Token(Token = "0x6001287")]
	private static uint GetGlobalKeywordCount() { }

	[Address(RVA = "0x1A6BDF8", Offset = "0x1A6BDF8", Length = "0x170")]
	[FreeFunction("ShaderScripting::GetGlobalKeywordIndex")]
	[Token(Token = "0x6001288")]
	private static uint GetGlobalKeywordIndex(string keyword) { }

	[Address(RVA = "0x1A6BF68", Offset = "0x1A6BF68", Length = "0x3C")]
	[Token(Token = "0x600128D")]
	private static uint GetGlobalKeywordIndex_Injected(ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A6C2A4", Offset = "0x1A6C2A4", Length = "0x8")]
	[Token(Token = "0x600128C")]
	public virtual string ToString() { }

}

