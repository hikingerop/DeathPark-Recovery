namespace Tayx.Graphy.Audio;

[Token(Token = "0x2000026")]
public class G_AudioGraph : G_Graph
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40000FB")]
	private Image m_imageGraph; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000FC")]
	private Image m_imageGraphHighestValues; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x40000FD")]
	private Shader ShaderFull; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x40000FE")]
	private Shader ShaderLight; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000FF")]
	private GraphyManager m_graphyManager; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000100")]
	private G_AudioMonitor m_audioMonitor; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000101")]
	private int m_resolution; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000102")]
	private G_GraphShader m_shaderGraph; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000103")]
	private G_GraphShader m_shaderGraphHighestValues; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000104")]
	private Single[] m_graphArray; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000105")]
	private Single[] m_graphArrayHighestValue; //Field offset: 0x70

	[Address(RVA = "0x179D728", Offset = "0x179D728", Length = "0x10")]
	[Token(Token = "0x60000E0")]
	public G_AudioGraph() { }

	[Address(RVA = "0x179D520", Offset = "0x179D520", Length = "0x208")]
	[Token(Token = "0x60000DE")]
	protected virtual void CreatePoints() { }

	[Address(RVA = "0x179CCAC", Offset = "0x179CCAC", Length = "0x104")]
	[Token(Token = "0x60000DF")]
	private void Init() { }

	[Address(RVA = "0x179CCA8", Offset = "0x179CCA8", Length = "0x4")]
	[Token(Token = "0x60000DA")]
	private void OnEnable() { }

	[Address(RVA = "0x179CDB0", Offset = "0x179CDB0", Length = "0x38")]
	[Token(Token = "0x60000DB")]
	private void Update() { }

	[Address(RVA = "0x179CFE4", Offset = "0x179CFE4", Length = "0x4F4")]
	[Token(Token = "0x60000DD")]
	protected virtual void UpdateGraph() { }

	[Address(RVA = "0x179CE48", Offset = "0x179CE48", Length = "0x19C")]
	[Token(Token = "0x60000DC")]
	public void UpdateParameters() { }

}

