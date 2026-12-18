namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000042")]
public sealed class TemporalAntialiasing
{
	[Token(Token = "0x2000043")]
	private enum Pass
	{
		SolverDilate = 0,
		SolverNoDilate = 1,
	}

	[Token(Token = "0x4000122")]
	private const int k_SampleCount = 8; //Field offset: 0x0
	[Token(Token = "0x4000124")]
	private const int k_NumEyes = 2; //Field offset: 0x0
	[Token(Token = "0x4000125")]
	private const int k_NumHistoryTextures = 2; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Range(0.1, 1)]
	[Token(Token = "0x400011A")]
	[Tooltip("The diameter (in texels) inside which jitter samples are spread. Smaller values result in crisper but more aliased output, while larger values result in more stable, but blurrier, output.")]
	public float jitterSpread; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Range(0, 3)]
	[Token(Token = "0x400011B")]
	[Tooltip("Controls the amount of sharpening applied to the color buffer. High values may introduce dark-border artifacts.")]
	public float sharpness; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Range(0, 0.99)]
	[Token(Token = "0x400011C")]
	[Tooltip("The blend coefficient for a stationary fragment. Controls the percentage of history sample blended into the final color.")]
	public float stationaryBlending; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Range(0, 0.99)]
	[Token(Token = "0x400011D")]
	[Tooltip("The blend coefficient for a fragment with significant motion. Controls the percentage of history sample blended into the final color.")]
	public float motionBlending; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400011E")]
	public Func<Camera, Vector2, Matrix4x4> jitteredMatrixFunc; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400011F")]
	private Vector2 <jitter>k__BackingField; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000120")]
	private readonly RenderTargetIdentifier[] m_Mrt; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000121")]
	private bool m_ResetHistory; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000123")]
	private int <sampleIndex>k__BackingField; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000126")]
	private readonly RenderTexture[][] m_HistoryTextures; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000127")]
	private readonly Int32[] m_HistoryPingPong; //Field offset: 0x48

	[Token(Token = "0x17000001")]
	public private Vector2 jitter
	{
		[Address(RVA = "0x17BC32C", Offset = "0x17BC32C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008B")]
		 get { } //Length: 8
		[Address(RVA = "0x17BC334", Offset = "0x17BC334", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008C")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	public private int sampleIndex
	{
		[Address(RVA = "0x17BC33C", Offset = "0x17BC33C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008D")]
		 get { } //Length: 8
		[Address(RVA = "0x17BC344", Offset = "0x17BC344", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008E")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x17BD0E0", Offset = "0x17BD0E0", Length = "0xC8")]
	[Token(Token = "0x600009A")]
	public TemporalAntialiasing() { }

	[Address(RVA = "0x17BC86C", Offset = "0x17BC86C", Length = "0x430")]
	[Token(Token = "0x6000097")]
	private RenderTexture CheckHistory(int id, PostProcessRenderContext context) { }

	[Address(RVA = "0x17BC57C", Offset = "0x17BC57C", Length = "0x90")]
	[Token(Token = "0x6000094")]
	public void ConfigureJitteredProjectionMatrix(PostProcessRenderContext context) { }

	[Address(RVA = "0x17BC60C", Offset = "0x17BC60C", Length = "0x16C")]
	[Token(Token = "0x6000095")]
	public void ConfigureStereoJitteredProjectionMatrices(PostProcessRenderContext context) { }

	[Address(RVA = "0x17BC778", Offset = "0x17BC778", Length = "0xF4")]
	[Token(Token = "0x6000096")]
	private void GenerateHistoryName(RenderTexture rt, int id, PostProcessRenderContext context) { }

	[Address(RVA = "0x17BC38C", Offset = "0x17BC38C", Length = "0x70")]
	[Token(Token = "0x6000092")]
	private Vector2 GenerateRandomOffset() { }

	[Address(RVA = "0x17BC32C", Offset = "0x17BC32C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008B")]
	public Vector2 get_jitter() { }

	[Address(RVA = "0x17BC33C", Offset = "0x17BC33C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008D")]
	public int get_sampleIndex() { }

	[Address(RVA = "0x17BC378", Offset = "0x17BC378", Length = "0x8")]
	[Token(Token = "0x6000090")]
	internal DepthTextureMode GetCameraFlags() { }

	[Address(RVA = "0x17BC3FC", Offset = "0x17BC3FC", Length = "0x180")]
	[Token(Token = "0x6000093")]
	public Matrix4x4 GetJitteredProjectionMatrix(Camera camera) { }

	[Address(RVA = "0x17BC34C", Offset = "0x17BC34C", Length = "0x2C")]
	[Token(Token = "0x600008F")]
	public bool IsSupported() { }

	[Address(RVA = "0x17BCFD0", Offset = "0x17BCFD0", Length = "0x110")]
	[Token(Token = "0x6000099")]
	internal void Release() { }

	[Address(RVA = "0x17BCC9C", Offset = "0x17BCC9C", Length = "0x334")]
	[Token(Token = "0x6000098")]
	internal void Render(PostProcessRenderContext context) { }

	[Address(RVA = "0x17BC380", Offset = "0x17BC380", Length = "0xC")]
	[Token(Token = "0x6000091")]
	internal void ResetHistory() { }

	[Address(RVA = "0x17BC334", Offset = "0x17BC334", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008C")]
	private void set_jitter(Vector2 value) { }

	[Address(RVA = "0x17BC344", Offset = "0x17BC344", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008E")]
	private void set_sampleIndex(int value) { }

}

