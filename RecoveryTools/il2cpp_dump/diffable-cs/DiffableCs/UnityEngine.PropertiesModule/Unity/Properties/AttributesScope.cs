namespace Unity.Properties;

[IsReadOnly]
[Token(Token = "0x200000F")]
public struct AttributesScope : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001E")]
	private readonly IAttributes m_Target; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400001F")]
	private readonly List<Attribute> m_Previous; //Field offset: 0x8

	[Address(RVA = "0x1AAD1D4", Offset = "0x1AAD1D4", Length = "0x1E0")]
	[Token(Token = "0x6000020")]
	public AttributesScope(IProperty target, IProperty source) { }

	[Address(RVA = "0x1AAD3B4", Offset = "0x1AAD3B4", Length = "0x114")]
	[Token(Token = "0x6000021")]
	internal AttributesScope(IAttributes target, List<Attribute> attributes) { }

	[Address(RVA = "0x1AAD4C8", Offset = "0x1AAD4C8", Length = "0xB4")]
	[Token(Token = "0x6000022")]
	public override void Dispose() { }

}

