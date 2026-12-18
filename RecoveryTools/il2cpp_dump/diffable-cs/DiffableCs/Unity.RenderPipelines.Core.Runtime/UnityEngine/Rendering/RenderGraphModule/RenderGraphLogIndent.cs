namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x2000248")]
internal struct RenderGraphLogIndent : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A46")]
	private int m_Indentation; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000A47")]
	private RenderGraphLogger m_Logger; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A48")]
	private bool m_Disposed; //Field offset: 0x10

	[Address(RVA = "0x196D8AC", Offset = "0x196D8AC", Length = "0x24")]
	[Token(Token = "0x6001002")]
	public RenderGraphLogIndent(RenderGraphLogger logger, int indentation = 1) { }

	[Address(RVA = "0x196D940", Offset = "0x196D940", Length = "0x34")]
	[Token(Token = "0x6001003")]
	public override void Dispose() { }

	[Address(RVA = "0x196D974", Offset = "0x196D974", Length = "0x38")]
	[Token(Token = "0x6001004")]
	private void Dispose(bool disposing) { }

}

