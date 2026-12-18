namespace UnityEngine.Rendering;

[NativeHeader("Editor/Src/Graphics/ShaderCompilerData.h")]
[Token(Token = "0x200036B")]
[UsedByNativeCode]
public struct ShaderKeywordSet
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B4D")]
	private IntPtr m_KeywordState; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B4E")]
	private IntPtr m_Shader; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B4F")]
	private IntPtr m_ComputeShader; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B50")]
	private ulong m_StateIndex; //Field offset: 0x18

	[Address(RVA = "0x1A6D350", Offset = "0x1A6D350", Length = "0xB4")]
	[Token(Token = "0x60012AC")]
	private void CheckKeywordCompatible(ShaderKeyword keyword) { }

	[Address(RVA = "0x1A6D404", Offset = "0x1A6D404", Length = "0x40")]
	[Token(Token = "0x60012AD")]
	public bool IsEnabled(ShaderKeyword keyword) { }

	[Address(RVA = "0x1A6D190", Offset = "0x1A6D190", Length = "0x17C")]
	[FreeFunction("keywords::IsKeywordEnabled")]
	[Token(Token = "0x60012AB")]
	private static bool IsKeywordNameEnabled(ShaderKeywordSet state, string name) { }

	[Address(RVA = "0x1A6D30C", Offset = "0x1A6D30C", Length = "0x44")]
	[Token(Token = "0x60012AE")]
	private static bool IsKeywordNameEnabled_Injected(in ShaderKeywordSet state, ref ManagedSpanWrapper name) { }

}

