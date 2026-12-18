namespace UnityEngine.Rendering;

[Token(Token = "0x200017A")]
public static class STP
{
	[CompilerGenerated]
	[Token(Token = "0x200018A")]
	private sealed class <>c
	{
		[Token(Token = "0x4000799")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400079A")]
		public static BaseRenderFunc<SetupData, ComputeGraphContext> <>9__38_0; //Field offset: 0x8
		[Token(Token = "0x400079B")]
		public static BaseRenderFunc<PreTaaData, ComputeGraphContext> <>9__38_1; //Field offset: 0x10
		[Token(Token = "0x400079C")]
		public static BaseRenderFunc<TaaData, ComputeGraphContext> <>9__38_2; //Field offset: 0x18

		[Address(RVA = "0x1934898", Offset = "0x1934898", Length = "0x5C")]
		[Token(Token = "0x6000AE9")]
		private static <>c() { }

		[Address(RVA = "0x19348F4", Offset = "0x19348F4", Length = "0x8")]
		[Token(Token = "0x6000AEA")]
		public <>c() { }

		[Address(RVA = "0x19348FC", Offset = "0x19348FC", Length = "0x574")]
		[Token(Token = "0x6000AEB")]
		internal void <Execute>b__38_0(SetupData data, ComputeGraphContext ctx) { }

		[Address(RVA = "0x1934E70", Offset = "0x1934E70", Length = "0x2DC")]
		[Token(Token = "0x6000AEC")]
		internal void <Execute>b__38_1(PreTaaData data, ComputeGraphContext ctx) { }

		[Address(RVA = "0x193514C", Offset = "0x193514C", Length = "0x354")]
		[Token(Token = "0x6000AED")]
		internal void <Execute>b__38_2(TaaData data, ComputeGraphContext ctx) { }

	}

	[Token(Token = "0x200017C")]
	internal struct Config
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400071D")]
		public Texture2D noiseTexture; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400071E")]
		public TextureHandle inputColor; //Field offset: 0x8
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400071F")]
		public TextureHandle inputDepth; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000720")]
		public TextureHandle inputMotion; //Field offset: 0x28
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000721")]
		public TextureHandle inputStencil; //Field offset: 0x38
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000722")]
		public TextureHandle debugView; //Field offset: 0x48
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000723")]
		public TextureHandle destination; //Field offset: 0x58
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000724")]
		public HistoryContext historyContext; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000725")]
		public bool enableHwDrs; //Field offset: 0x70
		[FieldOffset(Offset = "0x71")]
		[Token(Token = "0x4000726")]
		public bool enableTexArray; //Field offset: 0x71
		[FieldOffset(Offset = "0x72")]
		[Token(Token = "0x4000727")]
		public bool enableMotionScaling; //Field offset: 0x72
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000728")]
		public float nearPlane; //Field offset: 0x74
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000729")]
		public float farPlane; //Field offset: 0x78
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400072A")]
		public int frameIndex; //Field offset: 0x7C
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400072B")]
		public bool hasValidHistory; //Field offset: 0x80
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x400072C")]
		public int stencilMask; //Field offset: 0x84
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400072D")]
		public int debugViewIndex; //Field offset: 0x88
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x400072E")]
		public float deltaTime; //Field offset: 0x8C
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400072F")]
		public float lastDeltaTime; //Field offset: 0x90
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000730")]
		public Vector2Int currentImageSize; //Field offset: 0x94
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000731")]
		public Vector2Int priorImageSize; //Field offset: 0x9C
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000732")]
		public Vector2Int outputImageSize; //Field offset: 0xA4
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000733")]
		public int numActiveViews; //Field offset: 0xAC
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000734")]
		public PerViewConfig[] perViewConfigs; //Field offset: 0xB0

	}

	[Token(Token = "0x200017F")]
	internal sealed class HistoryContext : IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400073F")]
		private RTHandle[] m_textures; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000740")]
		private Hash128 m_hash; //Field offset: 0x18

		[Address(RVA = "0x19341E0", Offset = "0x19341E0", Length = "0x6C")]
		[Token(Token = "0x6000ADB")]
		public HistoryContext() { }

		[Address(RVA = "0x1933F50", Offset = "0x1933F50", Length = "0x84")]
		[Token(Token = "0x6000ADA")]
		public override void Dispose() { }

		[Address(RVA = "0x19337F4", Offset = "0x19337F4", Length = "0x38")]
		[Token(Token = "0x6000AD8")]
		internal RTHandle GetCurrentHistoryTexture(HistoryTextureType historyType, int frameIndex) { }

		[Address(RVA = "0x19337B8", Offset = "0x19337B8", Length = "0x3C")]
		[Token(Token = "0x6000AD9")]
		internal RTHandle GetPreviousHistoryTexture(HistoryTextureType historyType, int frameIndex) { }

		[Address(RVA = "0x1933BD8", Offset = "0x1933BD8", Length = "0x378")]
		[Token(Token = "0x6000AD7")]
		public bool Update(ref HistoryUpdateInfo info) { }

	}

	[Token(Token = "0x200017D")]
	public enum HistoryTextureType
	{
		DepthMotion = 0,
		Luma = 1,
		Convergence = 2,
		Feedback = 3,
		Count = 4,
	}

	[Token(Token = "0x200017E")]
	internal struct HistoryUpdateInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400073B")]
		public Vector2Int preUpscaleSize; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400073C")]
		public Vector2Int postUpscaleSize; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400073D")]
		public bool useHwDrs; //Field offset: 0x10
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x400073E")]
		public bool useTexArray; //Field offset: 0x11

	}

	[Token(Token = "0x200017B")]
	internal struct PerViewConfig
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000717")]
		public Matrix4x4 currentProj; //Field offset: 0x0
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000718")]
		public Matrix4x4 lastProj; //Field offset: 0x40
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000719")]
		public Matrix4x4 lastLastProj; //Field offset: 0x80
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x400071A")]
		public Matrix4x4 currentView; //Field offset: 0xC0
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x400071B")]
		public Matrix4x4 lastView; //Field offset: 0x100
		[FieldOffset(Offset = "0x140")]
		[Token(Token = "0x400071C")]
		public Matrix4x4 lastLastView; //Field offset: 0x140

	}

	[Token(Token = "0x2000188")]
	private class PreTaaData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000782")]
		public ComputeShader cs; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000783")]
		public int kernelIndex; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000784")]
		public int viewCount; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000785")]
		public Vector2Int dispatchSize; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000786")]
		public TextureHandle noiseTexture; //Field offset: 0x28
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000787")]
		public TextureHandle debugView; //Field offset: 0x38
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000788")]
		public TextureHandle intermediateConvergence; //Field offset: 0x48
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000789")]
		public TextureHandle intermediateWeights; //Field offset: 0x58
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400078A")]
		public TextureHandle luma; //Field offset: 0x68
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400078B")]
		public TextureHandle convergence; //Field offset: 0x78

		[Address(RVA = "0x1934888", Offset = "0x1934888", Length = "0x8")]
		[Token(Token = "0x6000AE7")]
		public PreTaaData() { }

	}

	[Token(Token = "0x2000186")]
	private enum ProfileId
	{
		StpSetup = 0,
		StpPreTaa = 1,
		StpTaa = 2,
	}

	[CategoryInfo(Name = "R: STP", Order = 1000)]
	[ElementInfo(Order = 0)]
	[HideInInspector]
	[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
	[Token(Token = "0x2000185")]
	public class RuntimeResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
	{
		[FieldOffset(Offset = "0x10")]
		[ResourcePath("Runtime/STP/StpSetup.compute", SearchType::ProjectPath (0))]
		[SerializeField]
		[Token(Token = "0x4000768")]
		private ComputeShader m_setupCS; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[ResourcePath("Runtime/STP/StpPreTaa.compute", SearchType::ProjectPath (0))]
		[SerializeField]
		[Token(Token = "0x4000769")]
		private ComputeShader m_preTaaCS; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[ResourcePath("Runtime/STP/StpTaa.compute", SearchType::ProjectPath (0))]
		[SerializeField]
		[Token(Token = "0x400076A")]
		private ComputeShader m_taaCS; //Field offset: 0x20

		[Token(Token = "0x17000156")]
		public ComputeShader preTaaCS
		{
			[Address(RVA = "0x1934780", Offset = "0x1934780", Length = "0x8")]
			[Token(Token = "0x6000AE1")]
			 get { } //Length: 8
			[Address(RVA = "0x1934788", Offset = "0x1934788", Length = "0x74")]
			[Token(Token = "0x6000AE2")]
			 set { } //Length: 116
		}

		[Token(Token = "0x17000155")]
		public ComputeShader setupCS
		{
			[Address(RVA = "0x1934704", Offset = "0x1934704", Length = "0x8")]
			[Token(Token = "0x6000ADF")]
			 get { } //Length: 8
			[Address(RVA = "0x193470C", Offset = "0x193470C", Length = "0x74")]
			[Token(Token = "0x6000AE0")]
			 set { } //Length: 116
		}

		[Token(Token = "0x17000157")]
		public ComputeShader taaCS
		{
			[Address(RVA = "0x19347FC", Offset = "0x19347FC", Length = "0x8")]
			[Token(Token = "0x6000AE3")]
			 get { } //Length: 8
			[Address(RVA = "0x1934804", Offset = "0x1934804", Length = "0x74")]
			[Token(Token = "0x6000AE4")]
			 set { } //Length: 116
		}

		[Token(Token = "0x17000154")]
		public override int version
		{
			[Address(RVA = "0x19346FC", Offset = "0x19346FC", Length = "0x8")]
			[Token(Token = "0x6000ADE")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1934878", Offset = "0x1934878", Length = "0x8")]
		[Token(Token = "0x6000AE5")]
		public RuntimeResources() { }

		[Address(RVA = "0x1934780", Offset = "0x1934780", Length = "0x8")]
		[Token(Token = "0x6000AE1")]
		public ComputeShader get_preTaaCS() { }

		[Address(RVA = "0x1934704", Offset = "0x1934704", Length = "0x8")]
		[Token(Token = "0x6000ADF")]
		public ComputeShader get_setupCS() { }

		[Address(RVA = "0x19347FC", Offset = "0x19347FC", Length = "0x8")]
		[Token(Token = "0x6000AE3")]
		public ComputeShader get_taaCS() { }

		[Address(RVA = "0x19346FC", Offset = "0x19346FC", Length = "0x8")]
		[Token(Token = "0x6000ADE")]
		public override int get_version() { }

		[Address(RVA = "0x1934788", Offset = "0x1934788", Length = "0x74")]
		[Token(Token = "0x6000AE2")]
		public void set_preTaaCS(ComputeShader value) { }

		[Address(RVA = "0x193470C", Offset = "0x193470C", Length = "0x74")]
		[Token(Token = "0x6000AE0")]
		public void set_setupCS(ComputeShader value) { }

		[Address(RVA = "0x1934804", Offset = "0x1934804", Length = "0x74")]
		[Token(Token = "0x6000AE4")]
		public void set_taaCS(ComputeShader value) { }

	}

	[Token(Token = "0x2000187")]
	private class SetupData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400076F")]
		public ComputeShader cs; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000770")]
		public int kernelIndex; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000771")]
		public int viewCount; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000772")]
		public Vector2Int dispatchSize; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000773")]
		public StpConstantBufferData constantBufferData; //Field offset: 0x28
		[FieldOffset(Offset = "0x1E8")]
		[Token(Token = "0x4000774")]
		public TextureHandle noiseTexture; //Field offset: 0x1E8
		[FieldOffset(Offset = "0x1F8")]
		[Token(Token = "0x4000775")]
		public TextureHandle debugView; //Field offset: 0x1F8
		[FieldOffset(Offset = "0x208")]
		[Token(Token = "0x4000776")]
		public TextureHandle inputColor; //Field offset: 0x208
		[FieldOffset(Offset = "0x218")]
		[Token(Token = "0x4000777")]
		public TextureHandle inputDepth; //Field offset: 0x218
		[FieldOffset(Offset = "0x228")]
		[Token(Token = "0x4000778")]
		public TextureHandle inputMotion; //Field offset: 0x228
		[FieldOffset(Offset = "0x238")]
		[Token(Token = "0x4000779")]
		public TextureHandle inputStencil; //Field offset: 0x238
		[FieldOffset(Offset = "0x248")]
		[Token(Token = "0x400077A")]
		public TextureHandle intermediateColor; //Field offset: 0x248
		[FieldOffset(Offset = "0x258")]
		[Token(Token = "0x400077B")]
		public TextureHandle intermediateConvergence; //Field offset: 0x258
		[FieldOffset(Offset = "0x268")]
		[Token(Token = "0x400077C")]
		public TextureHandle priorDepthMotion; //Field offset: 0x268
		[FieldOffset(Offset = "0x278")]
		[Token(Token = "0x400077D")]
		public TextureHandle depthMotion; //Field offset: 0x278
		[FieldOffset(Offset = "0x288")]
		[Token(Token = "0x400077E")]
		public TextureHandle priorLuma; //Field offset: 0x288
		[FieldOffset(Offset = "0x298")]
		[Token(Token = "0x400077F")]
		public TextureHandle luma; //Field offset: 0x298
		[FieldOffset(Offset = "0x2A8")]
		[Token(Token = "0x4000780")]
		public TextureHandle priorFeedback; //Field offset: 0x2A8
		[FieldOffset(Offset = "0x2B8")]
		[Token(Token = "0x4000781")]
		public TextureHandle priorConvergence; //Field offset: 0x2B8

		[Address(RVA = "0x1934880", Offset = "0x1934880", Length = "0x8")]
		[Token(Token = "0x6000AE6")]
		public SetupData() { }

	}

	[Token(Token = "0x2000184")]
	private static class ShaderKeywords
	{
		[Token(Token = "0x4000764")]
		public static readonly string EnableDebugMode; //Field offset: 0x0
		[Token(Token = "0x4000765")]
		public static readonly string EnableLargeKernel; //Field offset: 0x8
		[Token(Token = "0x4000766")]
		public static readonly string EnableStencilResponsive; //Field offset: 0x10
		[Token(Token = "0x4000767")]
		public static readonly string DisableTexture2DXArray; //Field offset: 0x18

		[Address(RVA = "0x1934634", Offset = "0x1934634", Length = "0xC8")]
		[Token(Token = "0x6000ADD")]
		private static ShaderKeywords() { }

	}

	[Token(Token = "0x2000183")]
	private static class ShaderResources
	{
		[Token(Token = "0x4000751")]
		public static readonly int _StpConstantBufferData; //Field offset: 0x0
		[Token(Token = "0x4000752")]
		public static readonly int _StpBlueNoiseIn; //Field offset: 0x4
		[Token(Token = "0x4000753")]
		public static readonly int _StpDebugOut; //Field offset: 0x8
		[Token(Token = "0x4000754")]
		public static readonly int _StpInputColor; //Field offset: 0xC
		[Token(Token = "0x4000755")]
		public static readonly int _StpInputDepth; //Field offset: 0x10
		[Token(Token = "0x4000756")]
		public static readonly int _StpInputMotion; //Field offset: 0x14
		[Token(Token = "0x4000757")]
		public static readonly int _StpInputStencil; //Field offset: 0x18
		[Token(Token = "0x4000758")]
		public static readonly int _StpIntermediateColor; //Field offset: 0x1C
		[Token(Token = "0x4000759")]
		public static readonly int _StpIntermediateConvergence; //Field offset: 0x20
		[Token(Token = "0x400075A")]
		public static readonly int _StpIntermediateWeights; //Field offset: 0x24
		[Token(Token = "0x400075B")]
		public static readonly int _StpPriorLuma; //Field offset: 0x28
		[Token(Token = "0x400075C")]
		public static readonly int _StpLuma; //Field offset: 0x2C
		[Token(Token = "0x400075D")]
		public static readonly int _StpPriorDepthMotion; //Field offset: 0x30
		[Token(Token = "0x400075E")]
		public static readonly int _StpDepthMotion; //Field offset: 0x34
		[Token(Token = "0x400075F")]
		public static readonly int _StpPriorFeedback; //Field offset: 0x38
		[Token(Token = "0x4000760")]
		public static readonly int _StpFeedback; //Field offset: 0x3C
		[Token(Token = "0x4000761")]
		public static readonly int _StpPriorConvergence; //Field offset: 0x40
		[Token(Token = "0x4000762")]
		public static readonly int _StpConvergence; //Field offset: 0x44
		[Token(Token = "0x4000763")]
		public static readonly int _StpOutput; //Field offset: 0x48

		[Address(RVA = "0x193424C", Offset = "0x193424C", Length = "0x3E8")]
		[Token(Token = "0x6000ADC")]
		private static ShaderResources() { }

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@8e5ef103a380\\Runtime\\STP\\STP.cs", needAccessors = False, generateCBuffer = True)]
	[Token(Token = "0x2000181")]
	private struct StpConstantBufferData
	{
		[CompilerGenerated]
		[Token(Token = "0x2000182")]
		[UnsafeValueType]
		internal struct <_StpSetupPerViewConstants>e__FixedBuffer
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000750")]
			public float FixedElementField; //Field offset: 0x0

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000743")]
		public Vector4 _StpCommonConstant; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000744")]
		public Vector4 _StpSetupConstants0; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000745")]
		public Vector4 _StpSetupConstants1; //Field offset: 0x20
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000746")]
		public Vector4 _StpSetupConstants2; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000747")]
		public Vector4 _StpSetupConstants3; //Field offset: 0x40
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000748")]
		public Vector4 _StpSetupConstants4; //Field offset: 0x50
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000749")]
		public Vector4 _StpSetupConstants5; //Field offset: 0x60
		[FieldOffset(Offset = "0x70")]
		[FixedBuffer(typeof(float), 64)]
		[HLSLArray(16, typeof(Vector4))]
		[Token(Token = "0x400074A")]
		public <_StpSetupPerViewConstants>e__FixedBuffer _StpSetupPerViewConstants; //Field offset: 0x70
		[FieldOffset(Offset = "0x170")]
		[Token(Token = "0x400074B")]
		public Vector4 _StpDilConstants0; //Field offset: 0x170
		[FieldOffset(Offset = "0x180")]
		[Token(Token = "0x400074C")]
		public Vector4 _StpTaaConstants0; //Field offset: 0x180
		[FieldOffset(Offset = "0x190")]
		[Token(Token = "0x400074D")]
		public Vector4 _StpTaaConstants1; //Field offset: 0x190
		[FieldOffset(Offset = "0x1A0")]
		[Token(Token = "0x400074E")]
		public Vector4 _StpTaaConstants2; //Field offset: 0x1A0
		[FieldOffset(Offset = "0x1B0")]
		[Token(Token = "0x400074F")]
		public Vector4 _StpTaaConstants3; //Field offset: 0x1B0

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@8e5ef103a380\\Runtime\\STP\\STP.cs")]
	[Token(Token = "0x2000180")]
	private enum StpSetupPerViewConstants
	{
		Count = 8,
	}

	[Token(Token = "0x2000189")]
	private class TaaData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400078C")]
		public ComputeShader cs; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400078D")]
		public int kernelIndex; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400078E")]
		public int viewCount; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400078F")]
		public Vector2Int dispatchSize; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000790")]
		public TextureHandle noiseTexture; //Field offset: 0x28
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000791")]
		public TextureHandle debugView; //Field offset: 0x38
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000792")]
		public TextureHandle intermediateColor; //Field offset: 0x48
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000793")]
		public TextureHandle intermediateWeights; //Field offset: 0x58
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000794")]
		public TextureHandle priorFeedback; //Field offset: 0x68
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000795")]
		public TextureHandle depthMotion; //Field offset: 0x78
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000796")]
		public TextureHandle convergence; //Field offset: 0x88
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000797")]
		public TextureHandle feedback; //Field offset: 0x98
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000798")]
		public TextureHandle output; //Field offset: 0xA8

		[Address(RVA = "0x1934890", Offset = "0x1934890", Length = "0x8")]
		[Token(Token = "0x6000AE8")]
		public TaaData() { }

	}

	[Token(Token = "0x400070F")]
	private const int kNumDebugViews = 6; //Field offset: 0x0
	[Token(Token = "0x4000710")]
	private static readonly GUIContent[] s_DebugViewDescriptions; //Field offset: 0x0
	[Token(Token = "0x4000712")]
	private const int kMaxPerViewConfigs = 2; //Field offset: 0x0
	[Token(Token = "0x4000714")]
	private const int kNumHistoryTextureTypes = 4; //Field offset: 0x0
	[Token(Token = "0x4000715")]
	private const int kTotalSetupViewConstantsCount = 16; //Field offset: 0x0
	[Token(Token = "0x4000711")]
	private static readonly Int32[] s_DebugViewIndices; //Field offset: 0x8
	[Token(Token = "0x4000713")]
	private static PerViewConfig[] s_PerViewConfigs; //Field offset: 0x10
	[Token(Token = "0x4000716")]
	private static readonly int kQualcommVendorId; //Field offset: 0x18

	[Token(Token = "0x17000151")]
	public static GUIContent[] debugViewDescriptions
	{
		[Address(RVA = "0x1930694", Offset = "0x1930694", Length = "0x58")]
		[Token(Token = "0x6000ACA")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000152")]
	public static Int32[] debugViewIndices
	{
		[Address(RVA = "0x19306EC", Offset = "0x19306EC", Length = "0x58")]
		[Token(Token = "0x6000ACB")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000153")]
	public static PerViewConfig[] perViewConfigs
	{
		[Address(RVA = "0x1930744", Offset = "0x1930744", Length = "0x58")]
		[Token(Token = "0x6000ACC")]
		 get { } //Length: 88
		[Address(RVA = "0x193079C", Offset = "0x193079C", Length = "0x5C")]
		[Token(Token = "0x6000ACD")]
		 set { } //Length: 92
	}

	[Address(RVA = "0x193382C", Offset = "0x193382C", Length = "0x3AC")]
	[Token(Token = "0x6000AD6")]
	private static STP() { }

	[Address(RVA = "0x19308AC", Offset = "0x19308AC", Length = "0x80")]
	[Token(Token = "0x6000ACF")]
	private static Vector2Int CalculateConvergenceTextureSize(Vector2Int historyTextureSize) { }

	[Address(RVA = "0x193092C", Offset = "0x193092C", Length = "0x8C")]
	[Token(Token = "0x6000AD0")]
	private static float CalculateMotionScale(float deltaTime, float lastDeltaTime) { }

	[Address(RVA = "0x19307F8", Offset = "0x19307F8", Length = "0xB4")]
	[Token(Token = "0x6000ACE")]
	private static Hash128 ComputeHistoryHash(ref HistoryUpdateInfo info) { }

	[Address(RVA = "0x1931820", Offset = "0x1931820", Length = "0x1ED4")]
	[Token(Token = "0x6000AD5")]
	public static TextureHandle Execute(RenderGraph renderGraph, ref Config config) { }

	[Address(RVA = "0x19309B8", Offset = "0x19309B8", Length = "0x88")]
	[Token(Token = "0x6000AD1")]
	private static Matrix4x4 ExtractRotation(Matrix4x4 input) { }

	[Address(RVA = "0x1930694", Offset = "0x1930694", Length = "0x58")]
	[Token(Token = "0x6000ACA")]
	public static GUIContent[] get_debugViewDescriptions() { }

	[Address(RVA = "0x19306EC", Offset = "0x19306EC", Length = "0x58")]
	[Token(Token = "0x6000ACB")]
	public static Int32[] get_debugViewIndices() { }

	[Address(RVA = "0x1930744", Offset = "0x1930744", Length = "0x58")]
	[Token(Token = "0x6000ACC")]
	public static PerViewConfig[] get_perViewConfigs() { }

	[Address(RVA = "0x1930620", Offset = "0x1930620", Length = "0x2C")]
	[Token(Token = "0x6000AC8")]
	public static bool IsSupported() { }

	[Address(RVA = "0x193064C", Offset = "0x193064C", Length = "0x48")]
	[Token(Token = "0x6000AC9")]
	public static Vector2 Jit16(int frameIndex) { }

	[Address(RVA = "0x1930A40", Offset = "0x1930A40", Length = "0x38")]
	[Token(Token = "0x6000AD2")]
	private static int PackVector2ToInt(Vector2 value) { }

	[Address(RVA = "0x1930A78", Offset = "0x1930A78", Length = "0xCEC")]
	[Token(Token = "0x6000AD3")]
	private static void PopulateConstantData(ref Config config, ref StpConstantBufferData constants) { }

	[Address(RVA = "0x193079C", Offset = "0x193079C", Length = "0x5C")]
	[Token(Token = "0x6000ACD")]
	public static void set_perViewConfigs(PerViewConfig[] value) { }

	[Address(RVA = "0x1931764", Offset = "0x1931764", Length = "0xBC")]
	[Token(Token = "0x6000AD4")]
	private static TextureHandle UseTexture(IBaseRenderGraphBuilder builder, TextureHandle texture, AccessFlags flags = 1) { }

}

