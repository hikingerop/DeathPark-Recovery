namespace UnityEngine.Rendering;

[IsReadOnly]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
[Token(Token = "0x2000366")]
[UsedByNativeCode]
public struct LocalKeyword : IEquatable<LocalKeyword>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B44")]
	internal readonly LocalKeywordSpace m_SpaceInfo; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B45")]
	internal readonly string m_Name; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B46")]
	internal readonly uint m_Index; //Field offset: 0x10

	[Address(RVA = "0x1A6C804", Offset = "0x1A6C804", Length = "0x190")]
	[Token(Token = "0x6001293")]
	public LocalKeyword(Shader shader, string name) { }

	[Address(RVA = "0x1A6C994", Offset = "0x1A6C994", Length = "0x190")]
	[Token(Token = "0x6001294")]
	public LocalKeyword(ComputeShader shader, string name) { }

	[Address(RVA = "0x1A6CB2C", Offset = "0x1A6CB2C", Length = "0x88")]
	[Token(Token = "0x6001296")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x1A6CBB4", Offset = "0x1A6CBB4", Length = "0x2C")]
	[Token(Token = "0x6001297")]
	public override bool Equals(LocalKeyword rhs) { }

	[Address(RVA = "0x1A6C558", Offset = "0x1A6C558", Length = "0x7C")]
	[FreeFunction("ShaderScripting::GetKeywordCount")]
	[Token(Token = "0x6001291")]
	private static uint GetComputeShaderKeywordCount(ComputeShader shader) { }

	[Address(RVA = "0x1A6C5D4", Offset = "0x1A6C5D4", Length = "0x3C")]
	[Token(Token = "0x600129B")]
	private static uint GetComputeShaderKeywordCount_Injected(IntPtr shader) { }

	[Address(RVA = "0x1A6C610", Offset = "0x1A6C610", Length = "0x1B0")]
	[FreeFunction("ShaderScripting::GetKeywordIndex")]
	[Token(Token = "0x6001292")]
	private static uint GetComputeShaderKeywordIndex(ComputeShader shader, string keyword) { }

	[Address(RVA = "0x1A6C7C0", Offset = "0x1A6C7C0", Length = "0x44")]
	[Token(Token = "0x600129C")]
	private static uint GetComputeShaderKeywordIndex_Injected(IntPtr shader, ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A6CBEC", Offset = "0x1A6CBEC", Length = "0x38")]
	[Token(Token = "0x6001298")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A6C2AC", Offset = "0x1A6C2AC", Length = "0x7C")]
	[FreeFunction("ShaderScripting::GetKeywordCount")]
	[Token(Token = "0x600128F")]
	private static uint GetShaderKeywordCount(Shader shader) { }

	[Address(RVA = "0x1A6C328", Offset = "0x1A6C328", Length = "0x3C")]
	[Token(Token = "0x6001299")]
	private static uint GetShaderKeywordCount_Injected(IntPtr shader) { }

	[Address(RVA = "0x1A6C364", Offset = "0x1A6C364", Length = "0x1B0")]
	[FreeFunction("ShaderScripting::GetKeywordIndex")]
	[Token(Token = "0x6001290")]
	private static uint GetShaderKeywordIndex(Shader shader, string keyword) { }

	[Address(RVA = "0x1A6C514", Offset = "0x1A6C514", Length = "0x44")]
	[Token(Token = "0x600129A")]
	private static uint GetShaderKeywordIndex_Injected(IntPtr shader, ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A6CB24", Offset = "0x1A6CB24", Length = "0x8")]
	[Token(Token = "0x6001295")]
	public virtual string ToString() { }

}

