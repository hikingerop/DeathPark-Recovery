namespace UnityEngine.Rendering;

[IsReadOnly]
[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
[Token(Token = "0x2000367")]
public struct LocalKeywordSpace : IEquatable<LocalKeywordSpace>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B47")]
	private readonly IntPtr m_KeywordSpace; //Field offset: 0x0

	[Address(RVA = "0x1A6CC2C", Offset = "0x1A6CC2C", Length = "0x78")]
	[Token(Token = "0x600129D")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x1A6CCA4", Offset = "0x1A6CCA4", Length = "0x10")]
	[Token(Token = "0x600129E")]
	public override bool Equals(LocalKeywordSpace rhs) { }

	[Address(RVA = "0x1A6CC24", Offset = "0x1A6CC24", Length = "0x8")]
	[Token(Token = "0x60012A0")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A6CBE0", Offset = "0x1A6CBE0", Length = "0xC")]
	[Token(Token = "0x600129F")]
	public static bool op_Equality(LocalKeywordSpace lhs, LocalKeywordSpace rhs) { }

}

