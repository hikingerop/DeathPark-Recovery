namespace Tayx.Graphy.Ram;

[Token(Token = "0x200001D")]
public class G_RamGraph : G_Graph
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40000AB")]
	private Image m_imageAllocated; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000AC")]
	private Image m_imageReserved; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x40000AD")]
	private Image m_imageMono; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x40000AE")]
	private Shader ShaderFull; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x40000AF")]
	private Shader ShaderLight; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000B0")]
	private GraphyManager m_graphyManager; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000B1")]
	private G_RamMonitor m_ramMonitor; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000B2")]
	private int m_resolution; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000B3")]
	private G_GraphShader m_shaderGraphAllocated; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000B4")]
	private G_GraphShader m_shaderGraphReserved; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000B5")]
	private G_GraphShader m_shaderGraphMono; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000B6")]
	private Single[] m_allocatedArray; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000B7")]
	private Single[] m_reservedArray; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000B8")]
	private Single[] m_monoArray; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40000B9")]
	private float m_highestMemory; //Field offset: 0x90

	[Address(RVA = "0x179B11C", Offset = "0x179B11C", Length = "0x10")]
	[Token(Token = "0x60000A2")]
	public G_RamGraph() { }

	[Address(RVA = "0x179AE30", Offset = "0x179AE30", Length = "0x2EC")]
	[Token(Token = "0x60000A0")]
	protected virtual void CreatePoints() { }

	[Address(RVA = "0x179A818", Offset = "0x179A818", Length = "0x12C")]
	[Token(Token = "0x60000A1")]
	private void Init() { }

	[Address(RVA = "0x179A814", Offset = "0x179A814", Length = "0x4")]
	[Token(Token = "0x600009C")]
	private void OnEnable() { }

	[Address(RVA = "0x179A944", Offset = "0x179A944", Length = "0xC")]
	[Token(Token = "0x600009D")]
	private void Update() { }

	[Address(RVA = "0x179ABCC", Offset = "0x179ABCC", Length = "0x264")]
	[Token(Token = "0x600009F")]
	protected virtual void UpdateGraph() { }

	[Address(RVA = "0x179A950", Offset = "0x179A950", Length = "0x27C")]
	[Token(Token = "0x600009E")]
	public void UpdateParameters() { }

}

