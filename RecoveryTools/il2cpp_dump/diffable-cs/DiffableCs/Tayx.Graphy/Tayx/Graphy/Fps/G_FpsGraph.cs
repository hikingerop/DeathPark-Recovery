namespace Tayx.Graphy.Fps;

[Token(Token = "0x2000022")]
public class G_FpsGraph : G_Graph
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40000CE")]
	private Image m_imageGraph; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000CF")]
	private Shader ShaderFull; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x40000D0")]
	private Shader ShaderLight; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000D1")]
	private GraphyManager m_graphyManager; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000D2")]
	private G_FpsMonitor m_fpsMonitor; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000D3")]
	private int m_resolution; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000D4")]
	private G_GraphShader m_shaderGraph; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000D5")]
	private Int32[] m_fpsArray; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000D6")]
	private int m_highestFps; //Field offset: 0x60

	[Address(RVA = "0x179BEFC", Offset = "0x179BEFC", Length = "0x10")]
	[Token(Token = "0x60000C0")]
	public G_FpsGraph() { }

	[Address(RVA = "0x179BDE4", Offset = "0x179BDE4", Length = "0x118")]
	[Token(Token = "0x60000BE")]
	protected virtual void CreatePoints() { }

	[Address(RVA = "0x179BA40", Offset = "0x179BA40", Length = "0xE4")]
	[Token(Token = "0x60000BF")]
	private void Init() { }

	[Address(RVA = "0x179BA3C", Offset = "0x179BA3C", Length = "0x4")]
	[Token(Token = "0x60000BA")]
	private void OnEnable() { }

	[Address(RVA = "0x179BB24", Offset = "0x179BB24", Length = "0xC")]
	[Token(Token = "0x60000BB")]
	private void Update() { }

	[Address(RVA = "0x179BC28", Offset = "0x179BC28", Length = "0x1BC")]
	[Token(Token = "0x60000BD")]
	protected virtual void UpdateGraph() { }

	[Address(RVA = "0x179BB30", Offset = "0x179BB30", Length = "0xF8")]
	[Token(Token = "0x60000BC")]
	public void UpdateParameters() { }

}

