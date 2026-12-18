namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000227")]
public class RenderGraph
{
	[CompilerGenerated]
	[Token(Token = "0x2000239")]
	private sealed class <>c
	{
		[Token(Token = "0x4000A0C")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000A0D")]
		public static BaseRenderFunc<ProfilingScopePassData, RenderGraphContext> <>9__111_0; //Field offset: 0x8
		[Token(Token = "0x4000A0E")]
		public static BaseRenderFunc<ProfilingScopePassData, RenderGraphContext> <>9__112_0; //Field offset: 0x10

		[Address(RVA = "0x1969578", Offset = "0x1969578", Length = "0x5C")]
		[Token(Token = "0x6000F87")]
		private static <>c() { }

		[Address(RVA = "0x19695D4", Offset = "0x19695D4", Length = "0x8")]
		[Token(Token = "0x6000F88")]
		public <>c() { }

		[Address(RVA = "0x19695DC", Offset = "0x19695DC", Length = "0x28")]
		[Token(Token = "0x6000F89")]
		internal void <BeginProfilingSampler>b__111_0(ProfilingScopePassData data, RenderGraphContext ctx) { }

		[Address(RVA = "0x196961C", Offset = "0x196961C", Length = "0x28")]
		[Token(Token = "0x6000F8A")]
		internal void <EndProfilingSampler>b__112_0(ProfilingScopePassData data, RenderGraphContext ctx) { }

	}

	[Token(Token = "0x200022B")]
	public class CompiledGraph : ICompiledGraph
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009CE")]
		public DynamicArray<CompiledResourceInfo>[] compiledResourcesInfos; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009CF")]
		public DynamicArray<CompiledPassInfo> compiledPassInfos; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009D0")]
		public int lastExecutionFrame; //Field offset: 0x20

		[Address(RVA = "0x195E7A8", Offset = "0x195E7A8", Length = "0x144")]
		[Token(Token = "0x6000F71")]
		public CompiledGraph() { }

		[Address(RVA = "0x1960B48", Offset = "0x1960B48", Length = "0xA8")]
		[Token(Token = "0x6000F72")]
		public override void Clear() { }

		[Address(RVA = "0x196486C", Offset = "0x196486C", Length = "0x1A4")]
		[Token(Token = "0x6000F74")]
		public void InitializeCompilationData(List<RenderGraphPass> passes, RenderGraphResourceRegistry resources) { }

		[Address(RVA = "0x1969100", Offset = "0x1969100", Length = "0xB4")]
		[Token(Token = "0x6000F73")]
		private void InitResourceInfosData(DynamicArray<CompiledResourceInfo> resourceInfos, int count) { }

	}

	[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
	[Token(Token = "0x2000229")]
	public struct CompiledPassInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009BF")]
		public string name; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009C0")]
		public int index; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009C1")]
		public List<Int32>[] resourceCreateList; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009C2")]
		public List<Int32>[] resourceReleaseList; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009C3")]
		public GraphicsFence fence; //Field offset: 0x20
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009C4")]
		public int refCount; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40009C5")]
		public int syncToPassIndex; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40009C6")]
		public int syncFromPassIndex; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40009C7")]
		public bool enableAsyncCompute; //Field offset: 0x3C
		[FieldOffset(Offset = "0x3D")]
		[Token(Token = "0x40009C8")]
		public bool allowPassCulling; //Field offset: 0x3D
		[FieldOffset(Offset = "0x3E")]
		[Token(Token = "0x40009C9")]
		public bool needGraphicsFence; //Field offset: 0x3E
		[FieldOffset(Offset = "0x3F")]
		[Token(Token = "0x40009CA")]
		public bool culled; //Field offset: 0x3F
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40009CB")]
		public bool culledByRendererList; //Field offset: 0x40
		[FieldOffset(Offset = "0x41")]
		[Token(Token = "0x40009CC")]
		public bool hasSideEffect; //Field offset: 0x41
		[FieldOffset(Offset = "0x42")]
		[Token(Token = "0x40009CD")]
		public bool enableFoveatedRasterization; //Field offset: 0x42

		[Address(RVA = "0x1965490", Offset = "0x1965490", Length = "0x284")]
		[Token(Token = "0x6000F6F")]
		public void Reset(RenderGraphPass pass, int index) { }

	}

	[Token(Token = "0x2000228")]
	public struct CompiledResourceInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009BB")]
		public List<Int32> producers; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009BC")]
		public List<Int32> consumers; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009BD")]
		public int refCount; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40009BE")]
		public bool imported; //Field offset: 0x14

		[Address(RVA = "0x1968F94", Offset = "0x1968F94", Length = "0x16C")]
		[Token(Token = "0x6000F6E")]
		public void Reset() { }

	}

	[Token(Token = "0x200022F")]
	public class DebugData
	{
		[Token(Token = "0x2000235")]
		internal class BufferResourceData
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40009F6")]
			public int count; //Field offset: 0x10
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40009F7")]
			public int stride; //Field offset: 0x14
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40009F8")]
			public Target target; //Field offset: 0x18
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40009F9")]
			public UsageFlags usage; //Field offset: 0x1C

			[Address(RVA = "0x1968A74", Offset = "0x1968A74", Length = "0x8")]
			[Token(Token = "0x6000F84")]
			public BufferResourceData() { }

		}

		[DebuggerDisplay("PassDebug: {name}")]
		[Token(Token = "0x2000230")]
		internal struct PassData
		{
			[Token(Token = "0x2000231")]
			internal class NRPInfo
			{
				[Token(Token = "0x2000232")]
				internal class NativeRenderPassInfo
				{
					[Token(Token = "0x2000233")]
					internal class AttachmentInfo
					{
						[FieldOffset(Offset = "0x10")]
						[Token(Token = "0x40009EE")]
						public string resourceName; //Field offset: 0x10
						[FieldOffset(Offset = "0x18")]
						[Token(Token = "0x40009EF")]
						public string loadReason; //Field offset: 0x18
						[FieldOffset(Offset = "0x20")]
						[Token(Token = "0x40009F0")]
						public string storeReason; //Field offset: 0x20
						[FieldOffset(Offset = "0x28")]
						[Token(Token = "0x40009F1")]
						public string storeMsaaReason; //Field offset: 0x28
						[FieldOffset(Offset = "0x30")]
						[Token(Token = "0x40009F2")]
						public int attachmentIndex; //Field offset: 0x30
						[FieldOffset(Offset = "0x34")]
						[Token(Token = "0x40009F3")]
						public NativePassAttachment attachment; //Field offset: 0x34

						[Address(RVA = "0x1969570", Offset = "0x1969570", Length = "0x8")]
						[Token(Token = "0x6000F83")]
						public AttachmentInfo() { }

					}

					[Token(Token = "0x2000234")]
					internal struct PassCompatibilityInfo
					{
						[FieldOffset(Offset = "0x0")]
						[Token(Token = "0x40009F4")]
						public string message; //Field offset: 0x0
						[FieldOffset(Offset = "0x8")]
						[Token(Token = "0x40009F5")]
						public bool isCompatible; //Field offset: 0x8

					}

					[FieldOffset(Offset = "0x10")]
					[Token(Token = "0x40009EA")]
					public string passBreakReasoning; //Field offset: 0x10
					[FieldOffset(Offset = "0x18")]
					[Token(Token = "0x40009EB")]
					public List<AttachmentInfo> attachmentInfos; //Field offset: 0x18
					[FieldOffset(Offset = "0x20")]
					[Token(Token = "0x40009EC")]
					public Dictionary<Int32, PassCompatibilityInfo> passCompatibility; //Field offset: 0x20
					[FieldOffset(Offset = "0x28")]
					[Token(Token = "0x40009ED")]
					public List<Int32> mergedPassIds; //Field offset: 0x28

					[Address(RVA = "0x1969568", Offset = "0x1969568", Length = "0x8")]
					[Token(Token = "0x6000F82")]
					public NativeRenderPassInfo() { }

				}

				[FieldOffset(Offset = "0x10")]
				[Token(Token = "0x40009E2")]
				public NativeRenderPassInfo nativePassInfo; //Field offset: 0x10
				[FieldOffset(Offset = "0x18")]
				[Token(Token = "0x40009E3")]
				public List<Int32> textureFBFetchList; //Field offset: 0x18
				[FieldOffset(Offset = "0x20")]
				[Token(Token = "0x40009E4")]
				public List<Int32> setGlobals; //Field offset: 0x20
				[FieldOffset(Offset = "0x28")]
				[Token(Token = "0x40009E5")]
				public int width; //Field offset: 0x28
				[FieldOffset(Offset = "0x2C")]
				[Token(Token = "0x40009E6")]
				public int height; //Field offset: 0x2C
				[FieldOffset(Offset = "0x30")]
				[Token(Token = "0x40009E7")]
				public int volumeDepth; //Field offset: 0x30
				[FieldOffset(Offset = "0x34")]
				[Token(Token = "0x40009E8")]
				public int samples; //Field offset: 0x34
				[FieldOffset(Offset = "0x38")]
				[Token(Token = "0x40009E9")]
				public bool hasDepth; //Field offset: 0x38

				[Address(RVA = "0x19694D4", Offset = "0x19694D4", Length = "0x94")]
				[Token(Token = "0x6000F81")]
				public NRPInfo() { }

			}

			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009D6")]
			public string name; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40009D7")]
			public RenderGraphPassType type; //Field offset: 0x8
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40009D8")]
			public List<Int32>[] resourceReadLists; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40009D9")]
			public List<Int32>[] resourceWriteLists; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40009DA")]
			public bool culled; //Field offset: 0x20
			[FieldOffset(Offset = "0x21")]
			[Token(Token = "0x40009DB")]
			public bool async; //Field offset: 0x21
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40009DC")]
			public int nativeSubPassIndex; //Field offset: 0x24
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40009DD")]
			public int syncToPassIndex; //Field offset: 0x28
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x40009DE")]
			public int syncFromPassIndex; //Field offset: 0x2C
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x40009DF")]
			public bool generateDebugData; //Field offset: 0x30
			[FieldOffset(Offset = "0x38")]
			[Token(Token = "0x40009E0")]
			public NRPInfo nrpInfo; //Field offset: 0x38
			[FieldOffset(Offset = "0x40")]
			[Token(Token = "0x40009E1")]
			public PassScriptInfo scriptInfo; //Field offset: 0x40

		}

		[Token(Token = "0x2000238")]
		internal class PassScriptInfo
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000A0A")]
			public string filePath; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000A0B")]
			public int line; //Field offset: 0x18

			[Address(RVA = "0x1968E78", Offset = "0x1968E78", Length = "0x8")]
			[Token(Token = "0x6000F86")]
			public PassScriptInfo() { }

		}

		[DebuggerDisplay("ResourceDebug: {name} [{creationPassIndex}:{releasePassIndex}]")]
		[Token(Token = "0x2000237")]
		internal struct ResourceData
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A01")]
			public string name; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000A02")]
			public bool imported; //Field offset: 0x8
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000A03")]
			public int creationPassIndex; //Field offset: 0xC
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000A04")]
			public int releasePassIndex; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000A05")]
			public List<Int32> consumerList; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000A06")]
			public List<Int32> producerList; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000A07")]
			public bool memoryless; //Field offset: 0x28
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000A08")]
			public TextureResourceData textureData; //Field offset: 0x30
			[FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4000A09")]
			public BufferResourceData bufferData; //Field offset: 0x38

		}

		[Token(Token = "0x2000236")]
		internal class TextureResourceData
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40009FA")]
			public int width; //Field offset: 0x10
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40009FB")]
			public int height; //Field offset: 0x14
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40009FC")]
			public int depth; //Field offset: 0x18
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40009FD")]
			public bool bindMS; //Field offset: 0x1C
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40009FE")]
			public int samples; //Field offset: 0x20
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40009FF")]
			public GraphicsFormat format; //Field offset: 0x24
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000A00")]
			public bool clearBuffer; //Field offset: 0x28

			[Address(RVA = "0x1968A6C", Offset = "0x1968A6C", Length = "0x8")]
			[Token(Token = "0x6000F85")]
			public TextureResourceData() { }

		}

		[Token(Token = "0x40009D5")]
		internal static readonly Dictionary<Object, PassScriptInfo> s_PassScriptMetadata; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009D2")]
		public readonly List<PassData> passList; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009D3")]
		public readonly List<ResourceData>[] resourceLists; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009D4")]
		public bool isNRPCompiler; //Field offset: 0x20

		[Address(RVA = "0x1969448", Offset = "0x1969448", Length = "0x8C")]
		[Token(Token = "0x6000F80")]
		private static DebugData() { }

		[Address(RVA = "0x196752C", Offset = "0x196752C", Length = "0x140")]
		[Token(Token = "0x6000F7E")]
		public DebugData() { }

		[Address(RVA = "0x196766C", Offset = "0x196766C", Length = "0x134")]
		[Token(Token = "0x6000F7F")]
		public void Clear() { }

	}

	[Token(Token = "0x200022A")]
	public interface ICompiledGraph
	{

		[Token(Token = "0x6000F70")]
		public void Clear() { }

	}

	[Token(Token = "0x200022E")]
	public sealed class OnExecutionRegisteredDelegate : MulticastDelegate
	{

		[Address(RVA = "0x19692FC", Offset = "0x19692FC", Length = "0x104")]
		[Token(Token = "0x6000F7A")]
		public OnExecutionRegisteredDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1969414", Offset = "0x1969414", Length = "0x28")]
		[Token(Token = "0x6000F7C")]
		public override IAsyncResult BeginInvoke(RenderGraph graph, string executionName, AsyncCallback callback, object object) { }

		[Address(RVA = "0x196943C", Offset = "0x196943C", Length = "0xC")]
		[Token(Token = "0x6000F7D")]
		public override void EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x1969400", Offset = "0x1969400", Length = "0x14")]
		[Token(Token = "0x6000F7B")]
		public override void Invoke(RenderGraph graph, string executionName) { }

	}

	[Token(Token = "0x200022D")]
	public sealed class OnGraphRegisteredDelegate : MulticastDelegate
	{

		[Address(RVA = "0x19691BC", Offset = "0x19691BC", Length = "0x100")]
		[Token(Token = "0x6000F76")]
		public OnGraphRegisteredDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x19692D0", Offset = "0x19692D0", Length = "0x20")]
		[Token(Token = "0x6000F78")]
		public override IAsyncResult BeginInvoke(RenderGraph graph, AsyncCallback callback, object object) { }

		[Address(RVA = "0x19692F0", Offset = "0x19692F0", Length = "0xC")]
		[Token(Token = "0x6000F79")]
		public override void EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x19692BC", Offset = "0x19692BC", Length = "0x14")]
		[Token(Token = "0x6000F77")]
		public override void Invoke(RenderGraph graph) { }

	}

	[Token(Token = "0x200022C")]
	private class ProfilingScopePassData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009D1")]
		public ProfilingSampler sampler; //Field offset: 0x10

		[Address(RVA = "0x19691B4", Offset = "0x19691B4", Length = "0x8")]
		[Token(Token = "0x6000F75")]
		public ProfilingScopePassData() { }

	}

	[Token(Token = "0x4000991")]
	public static readonly int kMaxMRTCount; //Field offset: 0x0
	[Token(Token = "0x40009B2")]
	private const string k_BeginProfilingSamplerPassName = "BeginProfile"; //Field offset: 0x0
	[Token(Token = "0x40009B3")]
	private const string k_EndProfilingSamplerPassName = "EndProfile"; //Field offset: 0x0
	[Token(Token = "0x40009AE")]
	private static List<RenderGraph> s_RegisteredGraphs; //Field offset: 0x8
	[CompilerGenerated]
	[Token(Token = "0x40009B0")]
	private static bool <isRenderGraphViewerActive>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Token(Token = "0x40009B1")]
	private static bool <enableValidityChecks>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	[Token(Token = "0x40009B4")]
	private static OnGraphRegisteredDelegate onGraphRegistered; //Field offset: 0x18
	[CompilerGenerated]
	[Token(Token = "0x40009B5")]
	private static OnGraphRegisteredDelegate onGraphUnregistered; //Field offset: 0x20
	[CompilerGenerated]
	[Token(Token = "0x40009B6")]
	private static OnExecutionRegisteredDelegate onExecutionRegistered; //Field offset: 0x28
	[CompilerGenerated]
	[Token(Token = "0x40009B7")]
	private static OnExecutionRegisteredDelegate onExecutionUnregistered; //Field offset: 0x30
	[CompilerGenerated]
	[Token(Token = "0x40009B8")]
	private static Action onDebugDataCaptured; //Field offset: 0x38
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000990")]
	private NativePassCompiler nativeCompiler; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000992")]
	private bool <nativeRenderPassesEnabled>k__BackingField; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000993")]
	internal RenderGraphResourceRegistry m_Resources; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000994")]
	private RenderGraphObjectPool m_RenderGraphPool; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000995")]
	private RenderGraphBuilders m_builderInstance; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000996")]
	internal List<RenderGraphPass> m_RenderPasses; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000997")]
	private List<RendererListHandle> m_RendererLists; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000998")]
	private RenderGraphDebugParams m_DebugParameters; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000999")]
	private RenderGraphLogger m_FrameInformationLogger; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400099A")]
	private RenderGraphDefaultResources m_DefaultResources; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400099B")]
	private Dictionary<Int32, ProfilingSampler> m_DefaultProfilingSamplers; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400099C")]
	private InternalRenderGraphContext m_RenderGraphContext; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400099D")]
	private CommandBuffer m_PreviousCommandBuffer; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400099E")]
	private List<Int32>[] m_ImmediateModeResourceList; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400099F")]
	private RenderGraphCompilationCache m_CompilationCache; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40009A0")]
	private RenderTargetIdentifier[][] m_TempMRTArrays; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40009A1")]
	private Stack<Int32> m_CullingStack; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40009A2")]
	private string m_CurrentExecutionName; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40009A3")]
	private int m_ExecutionCount; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40009A4")]
	private int m_CurrentFrameIndex; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40009A5")]
	private int m_CurrentImmediatePassIndex; //Field offset: 0xA8
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40009A6")]
	private bool m_ExecutionExceptionWasRaised; //Field offset: 0xAC
	[FieldOffset(Offset = "0xAD")]
	[Token(Token = "0x40009A7")]
	private bool m_HasRenderGraphBegun; //Field offset: 0xAD
	[FieldOffset(Offset = "0xAE")]
	[Token(Token = "0x40009A8")]
	private bool m_RendererListCulling; //Field offset: 0xAE
	[FieldOffset(Offset = "0xAF")]
	[Token(Token = "0x40009A9")]
	private bool m_EnableCompilationCaching; //Field offset: 0xAF
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40009AA")]
	private CompiledGraph m_DefaultCompiledGraph; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40009AB")]
	private CompiledGraph m_CurrentCompiledGraph; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40009AC")]
	private string m_CaptureDebugDataForExecution; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40009AD")]
	private Dictionary<String, DebugData> m_DebugData; //Field offset: 0xC8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40009AF")]
	private string <name>k__BackingField; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40009B9")]
	private Dictionary<Int32, TextureHandle> registeredGlobals; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40009BA")]
	private readonly String[] k_PassNameDebugIgnoreList; //Field offset: 0xE0

	[Token(Token = "0x1400000E")]
	internal static event Action onDebugDataCaptured
	{
		[Address(RVA = "0x1961340", Offset = "0x1961340", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3D")]
		internal add { } //Length: 220
		[Address(RVA = "0x196141C", Offset = "0x196141C", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3E")]
		internal remove { } //Length: 220
	}

	[Token(Token = "0x1400000C")]
	internal static event OnExecutionRegisteredDelegate onExecutionRegistered
	{
		[Address(RVA = "0x1960FD0", Offset = "0x1960FD0", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F39")]
		internal add { } //Length: 220
		[Address(RVA = "0x19610AC", Offset = "0x19610AC", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3A")]
		internal remove { } //Length: 220
	}

	[Token(Token = "0x1400000D")]
	internal static event OnExecutionRegisteredDelegate onExecutionUnregistered
	{
		[Address(RVA = "0x1961188", Offset = "0x1961188", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3B")]
		internal add { } //Length: 220
		[Address(RVA = "0x1961264", Offset = "0x1961264", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3C")]
		internal remove { } //Length: 220
	}

	[Token(Token = "0x1400000A")]
	internal static event OnGraphRegisteredDelegate onGraphRegistered
	{
		[Address(RVA = "0x1960C60", Offset = "0x1960C60", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F35")]
		internal add { } //Length: 220
		[Address(RVA = "0x1960D3C", Offset = "0x1960D3C", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F36")]
		internal remove { } //Length: 220
	}

	[Token(Token = "0x1400000B")]
	internal static event OnGraphRegisteredDelegate onGraphUnregistered
	{
		[Address(RVA = "0x1960E18", Offset = "0x1960E18", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F37")]
		internal add { } //Length: 220
		[Address(RVA = "0x1960EF4", Offset = "0x1960EF4", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F38")]
		internal remove { } //Length: 220
	}

	[Token(Token = "0x170001F7")]
	internal bool areAnySettingsActive
	{
		[Address(RVA = "0x195EA2C", Offset = "0x195EA2C", Length = "0x48")]
		[Token(Token = "0x6000EFF")]
		internal get { } //Length: 72
	}

	[Token(Token = "0x170001F6")]
	internal RenderGraphDebugParams debugParams
	{
		[Address(RVA = "0x195EA08", Offset = "0x195EA08", Length = "0x8")]
		[Token(Token = "0x6000EFD")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001F5")]
	public RenderGraphDefaultResources defaultResources
	{
		[Address(RVA = "0x195E10C", Offset = "0x195E10C", Length = "0x8")]
		[Token(Token = "0x6000EFA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F4")]
	internal static bool enableValidityChecks
	{
		[Address(RVA = "0x195E054", Offset = "0x195E054", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000EF8")]
		internal get { } //Length: 88
		[Address(RVA = "0x195E0AC", Offset = "0x195E0AC", Length = "0x60")]
		[CompilerGenerated]
		[Token(Token = "0x6000EF9")]
		private set { } //Length: 96
	}

	[Token(Token = "0x170001F3")]
	public internal static bool isRenderGraphViewerActive
	{
		[Address(RVA = "0x195DF9C", Offset = "0x195DF9C", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000EF6")]
		 get { } //Length: 88
		[Address(RVA = "0x195DFF4", Offset = "0x195DFF4", Length = "0x60")]
		[CompilerGenerated]
		[Token(Token = "0x6000EF7")]
		internal set { } //Length: 96
	}

	[Token(Token = "0x170001F2")]
	public private string name
	{
		[Address(RVA = "0x195DF84", Offset = "0x195DF84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EF3")]
		 get { } //Length: 8
		[Address(RVA = "0x195DF8C", Offset = "0x195DF8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EF4")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170001F1")]
	public bool nativeRenderPassesEnabled
	{
		[Address(RVA = "0x195DF74", Offset = "0x195DF74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EF1")]
		 get { } //Length: 8
		[Address(RVA = "0x195DF7C", Offset = "0x195DF7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EF2")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1968EF8", Offset = "0x1968EF8", Length = "0x9C")]
	[Token(Token = "0x6000F6D")]
	private static RenderGraph() { }

	[Address(RVA = "0x195E114", Offset = "0x195E114", Length = "0x664")]
	[Token(Token = "0x6000EFB")]
	public RenderGraph(string name = "RenderGraph") { }

	[Address(RVA = "0x1961340", Offset = "0x1961340", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3D")]
	internal static void add_onDebugDataCaptured(Action value) { }

	[Address(RVA = "0x1960FD0", Offset = "0x1960FD0", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F39")]
	internal static void add_onExecutionRegistered(OnExecutionRegisteredDelegate value) { }

	[Address(RVA = "0x1961188", Offset = "0x1961188", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3B")]
	internal static void add_onExecutionUnregistered(OnExecutionRegisteredDelegate value) { }

	[Address(RVA = "0x1960C60", Offset = "0x1960C60", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F35")]
	internal static void add_onGraphRegistered(OnGraphRegisteredDelegate value) { }

	[Address(RVA = "0x1960E18", Offset = "0x1960E18", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F37")]
	internal static void add_onGraphUnregistered(OnGraphRegisteredDelegate value) { }

	[Address(RVA = "0xF4D8C4", Offset = "0xF4D8C4", Length = "0x10C")]
	[Token(Token = "0x6000F26")]
	public IComputeRenderGraphBuilder AddComputePass(string passName, out PassData passData, ProfilingSampler sampler, string file = "", int line = 0) { }

	[Address(RVA = "0xF4D860", Offset = "0xF4D860", Length = "0x64")]
	[Token(Token = "0x6000F25")]
	public IComputeRenderGraphBuilder AddComputePass(string passName, out PassData passData, string file = "", int line = 0) { }

	[Address(RVA = "0x1968D44", Offset = "0x1968D44", Length = "0x134")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x6000F6B")]
	private void AddPassDebugMetadata(RenderGraphPass renderPass, string file, int line) { }

	[Address(RVA = "0xF4DA34", Offset = "0xF4DA34", Length = "0x10C")]
	[Token(Token = "0x6000F24")]
	public IRasterRenderGraphBuilder AddRasterRenderPass(string passName, out PassData passData, ProfilingSampler sampler, string file = "", int line = 0) { }

	[Address(RVA = "0xF4D9D0", Offset = "0xF4D9D0", Length = "0x64")]
	[Token(Token = "0x6000F23")]
	public IRasterRenderGraphBuilder AddRasterRenderPass(string passName, out PassData passData, string file = "", int line = 0) { }

	[Address(RVA = "0xF4DB40", Offset = "0xF4DB40", Length = "0x80")]
	[Token(Token = "0x6000F2A")]
	public RenderGraphBuilder AddRenderPass(string passName, out PassData passData, string file = "", int line = 0) { }

	[Address(RVA = "0xF4DBC0", Offset = "0xF4DBC0", Length = "0x118")]
	[Token(Token = "0x6000F29")]
	public RenderGraphBuilder AddRenderPass(string passName, out PassData passData, ProfilingSampler sampler, string file = "", int line = 0) { }

	[Address(RVA = "0xF4DD3C", Offset = "0xF4DD3C", Length = "0x110")]
	[Token(Token = "0x6000F28")]
	public IUnsafeRenderGraphBuilder AddUnsafePass(string passName, out PassData passData, ProfilingSampler sampler, string file = "", int line = 0) { }

	[Address(RVA = "0xF4DCD8", Offset = "0xF4DCD8", Length = "0x64")]
	[Token(Token = "0x6000F27")]
	public IUnsafeRenderGraphBuilder AddUnsafePass(string passName, out PassData passData, string file = "", int line = 0) { }

	[Address(RVA = "0x1968C80", Offset = "0x1968C80", Length = "0x50")]
	[Token(Token = "0x6000F68")]
	internal ValueCollection<Int32, TextureHandle> AllGlobals() { }

	[Address(RVA = "0x196355C", Offset = "0x196355C", Length = "0x428")]
	[Token(Token = "0x6000F4C")]
	private void AllocateCulledPassResources(ref CompiledPassInfo passInfo) { }

	[Address(RVA = "0x19643F0", Offset = "0x19643F0", Length = "0x288")]
	[Token(Token = "0x6000F4F")]
	private bool AreRendererListsEmpty(List<RendererListHandle> rendererLists) { }

	[Address(RVA = "0x19603DC", Offset = "0x19603DC", Length = "0x1F0")]
	[Token(Token = "0x6000F2E")]
	public void BeginProfilingSampler(ProfilingSampler sampler, string file = "", int line = 0) { }

	[Address(RVA = "0x195F52C", Offset = "0x195F52C", Length = "0x2F4")]
	[Token(Token = "0x6000F2B")]
	public void BeginRecording(in RenderGraphParameters parameters) { }

	[Address(RVA = "0x195E8EC", Offset = "0x195E8EC", Length = "0x110")]
	[Token(Token = "0x6000EFC")]
	public void Cleanup() { }

	[Address(RVA = "0x196727C", Offset = "0x196727C", Length = "0x2B0")]
	[Token(Token = "0x6000F65")]
	private void CleanupDebugData() { }

	[Address(RVA = "0x196080C", Offset = "0x196080C", Length = "0x10C")]
	[Token(Token = "0x6000F32")]
	private void ClearCompiledGraph(CompiledGraph compiledGraph, bool useCompilationCaching) { }

	[Address(RVA = "0x195E9FC", Offset = "0x195E9FC", Length = "0xC")]
	[Token(Token = "0x6000F31")]
	internal void ClearCompiledGraph() { }

	[Address(RVA = "0x19600D4", Offset = "0x19600D4", Length = "0x308")]
	[Token(Token = "0x6000F6A")]
	internal void ClearGlobalBindings() { }

	[Address(RVA = "0x1968E80", Offset = "0x1968E80", Length = "0x78")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x6000F6C")]
	private void ClearPassDebugMetadata() { }

	[Address(RVA = "0x1960918", Offset = "0x1960918", Length = "0x230")]
	[Token(Token = "0x6000F5B")]
	private void ClearRenderPasses() { }

	[Address(RVA = "0x195DAF4", Offset = "0x195DAF4", Length = "0x2FC")]
	[Token(Token = "0x6000EEF")]
	internal NativePassCompiler CompileNativeRenderGraph(int graphHash) { }

	[Address(RVA = "0x1964B18", Offset = "0x1964B18", Length = "0x978")]
	[Token(Token = "0x6000F54")]
	private CompiledPassInfo CompilePassImmediatly(RenderGraphPass pass) { }

	[Address(RVA = "0x195FDEC", Offset = "0x195FDEC", Length = "0x17C")]
	[Token(Token = "0x6000F53")]
	internal void CompileRenderGraph(int graphHash) { }

	[Address(RVA = "0x195FC78", Offset = "0x195FC78", Length = "0x174")]
	[Token(Token = "0x6000F3F")]
	internal int ComputeGraphHash() { }

	[Address(RVA = "0x19614F8", Offset = "0x19614F8", Length = "0x7E8")]
	[Token(Token = "0x6000F40")]
	private void CountReferences() { }

	[Address(RVA = "0x195F460", Offset = "0x195F460", Length = "0x64")]
	[Token(Token = "0x6000F20")]
	public BufferHandle CreateBuffer(in BufferHandle graphicsBuffer) { }

	[Address(RVA = "0x195F438", Offset = "0x195F438", Length = "0x28")]
	[Token(Token = "0x6000F1F")]
	public BufferHandle CreateBuffer(in BufferDesc desc) { }

	[Address(RVA = "0x195F1FC", Offset = "0x195F1FC", Length = "0x38")]
	[Token(Token = "0x6000F17")]
	public RendererListHandle CreateGizmoRendererList(in Camera camera, in GizmoSubset gizmoSubset) { }

	[Address(RVA = "0x195F1A4", Offset = "0x195F1A4", Length = "0x24")]
	[Token(Token = "0x6000F15")]
	public RendererListHandle CreateRendererList(in RendererListParams desc) { }

	[Address(RVA = "0x195F180", Offset = "0x195F180", Length = "0x24")]
	[Token(Token = "0x6000F14")]
	public RendererListHandle CreateRendererList(in RendererListDesc desc) { }

	[Address(RVA = "0x1963130", Offset = "0x1963130", Length = "0x138")]
	[Token(Token = "0x6000F4A")]
	private void CreateRendererLists() { }

	[Address(RVA = "0x195F1C8", Offset = "0x195F1C8", Length = "0x34")]
	[Token(Token = "0x6000F16")]
	public RendererListHandle CreateShadowRendererList(ref ShadowDrawingSettings shadowDrawingSettings) { }

	[Address(RVA = "0x195EDB4", Offset = "0x195EDB4", Length = "0x70")]
	[Token(Token = "0x6000F0C")]
	public TextureHandle CreateSharedTexture(in TextureDesc desc, bool explicitRelease = false) { }

	[Address(RVA = "0x195F318", Offset = "0x195F318", Length = "0x68")]
	[Token(Token = "0x6000F1C")]
	public RendererListHandle CreateSkyboxRendererList(in Camera camera, Matrix4x4 projectionMatrix, Matrix4x4 viewMatrix) { }

	[Address(RVA = "0x195F2E4", Offset = "0x195F2E4", Length = "0x34")]
	[Token(Token = "0x6000F1B")]
	public RendererListHandle CreateSkyboxRendererList(in Camera camera) { }

	[Address(RVA = "0x195F380", Offset = "0x195F380", Length = "0x90")]
	[Token(Token = "0x6000F1D")]
	public RendererListHandle CreateSkyboxRendererList(in Camera camera, Matrix4x4 projectionMatrixL, Matrix4x4 viewMatrixL, Matrix4x4 projectionMatrixR, Matrix4x4 viewMatrixR) { }

	[Address(RVA = "0x195EF54", Offset = "0x195EF54", Length = "0x68")]
	[Token(Token = "0x6000F10")]
	public TextureHandle CreateTexture(TextureHandle texture, string name, bool clear = false) { }

	[Address(RVA = "0x195EED8", Offset = "0x195EED8", Length = "0x7C")]
	[Token(Token = "0x6000F0F")]
	public TextureHandle CreateTexture(TextureHandle texture) { }

	[Address(RVA = "0x195ED98", Offset = "0x195ED98", Length = "0x1C")]
	[Token(Token = "0x6000F0B")]
	public TextureHandle CreateTexture(in TextureDesc desc) { }

	[Address(RVA = "0x195F008", Offset = "0x195F008", Length = "0x128")]
	[Token(Token = "0x6000F11")]
	public void CreateTextureIfInvalid(in TextureDesc desc, ref TextureHandle texture) { }

	[Address(RVA = "0x195F278", Offset = "0x195F278", Length = "0x38")]
	[Token(Token = "0x6000F19")]
	public RendererListHandle CreateUIOverlayRendererList(in Camera camera, in UISubset uiSubset) { }

	[Address(RVA = "0x195F234", Offset = "0x195F234", Length = "0x44")]
	[Token(Token = "0x6000F18")]
	public RendererListHandle CreateUIOverlayRendererList(in Camera camera) { }

	[Address(RVA = "0x195F2B0", Offset = "0x195F2B0", Length = "0x34")]
	[Token(Token = "0x6000F1A")]
	public RendererListHandle CreateWireOverlayRendererList(in Camera camera) { }

	[Address(RVA = "0x196475C", Offset = "0x196475C", Length = "0x110")]
	[Token(Token = "0x6000F51")]
	private void CullRendererLists() { }

	[Address(RVA = "0x1961CE0", Offset = "0x1961CE0", Length = "0x700")]
	[Token(Token = "0x6000F41")]
	private void CullUnusedPasses() { }

	[Address(RVA = "0x195EB78", Offset = "0x195EB78", Length = "0xC8")]
	[Token(Token = "0x6000F04")]
	public void EndFrame() { }

	[Address(RVA = "0x1960604", Offset = "0x1960604", Length = "0x1F0")]
	[Token(Token = "0x6000F2F")]
	public void EndProfilingSampler(ProfilingSampler sampler, string file = "", int line = 0) { }

	[Address(RVA = "0x195FA3C", Offset = "0x195FA3C", Length = "0x4")]
	[Token(Token = "0x6000F2C")]
	public void EndRecordingAndExecute() { }

	[Address(RVA = "0x195FA40", Offset = "0x195FA40", Length = "0x238")]
	[Token(Token = "0x6000F2D")]
	internal void Execute() { }

	[Address(RVA = "0x1965714", Offset = "0x1965714", Length = "0x3C4")]
	[Token(Token = "0x6000F56")]
	private void ExecuteCompiledPass(ref CompiledPassInfo passInfo) { }

	[Address(RVA = "0x195DDF0", Offset = "0x195DDF0", Length = "0x184")]
	[Token(Token = "0x6000EF0")]
	private void ExecuteNativeRenderGraph() { }

	[Address(RVA = "0x1960C44", Offset = "0x1960C44", Length = "0x1C")]
	[Token(Token = "0x6000F55")]
	private void ExecutePassImmediately(RenderGraphPass pass) { }

	[Address(RVA = "0x195FF68", Offset = "0x195FF68", Length = "0x16C")]
	[Token(Token = "0x6000F57")]
	private void ExecuteRenderGraph() { }

	[Address(RVA = "0x1962D38", Offset = "0x1962D38", Length = "0x120")]
	[Token(Token = "0x6000F45")]
	private int FindTextureProducer(int consumerPass, in CompiledResourceInfo info, out int index) { }

	[Address(RVA = "0x19677A0", Offset = "0x19677A0", Length = "0x12CC")]
	[Token(Token = "0x6000F64")]
	private void GenerateCompilerDebugData(ref DebugData debugData) { }

	[Address(RVA = "0x1967078", Offset = "0x1967078", Length = "0x204")]
	[Token(Token = "0x6000F63")]
	private void GenerateDebugData() { }

	[Address(RVA = "0x195EA2C", Offset = "0x195EA2C", Length = "0x48")]
	[Token(Token = "0x6000EFF")]
	internal bool get_areAnySettingsActive() { }

	[Address(RVA = "0x195EA08", Offset = "0x195EA08", Length = "0x8")]
	[Token(Token = "0x6000EFD")]
	internal RenderGraphDebugParams get_debugParams() { }

	[Address(RVA = "0x195E10C", Offset = "0x195E10C", Length = "0x8")]
	[Token(Token = "0x6000EFA")]
	public RenderGraphDefaultResources get_defaultResources() { }

	[Address(RVA = "0x195E054", Offset = "0x195E054", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000EF8")]
	internal static bool get_enableValidityChecks() { }

	[Address(RVA = "0x195DF9C", Offset = "0x195DF9C", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000EF6")]
	public static bool get_isRenderGraphViewerActive() { }

	[Address(RVA = "0x195DF84", Offset = "0x195DF84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EF3")]
	public string get_name() { }

	[Address(RVA = "0x195DF74", Offset = "0x195DF74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EF1")]
	public bool get_nativeRenderPassesEnabled() { }

	[Address(RVA = "0x195F4C4", Offset = "0x195F4C4", Length = "0x44")]
	[Token(Token = "0x6000F21")]
	public BufferDesc GetBufferDesc(in BufferHandle graphicsBuffer) { }

	[Address(RVA = "0x19607F4", Offset = "0x19607F4", Length = "0x18")]
	[Token(Token = "0x6000F30")]
	internal DynamicArray<CompiledPassInfo> GetCompiledPassInfos() { }

	[Address(RVA = "0x195EB00", Offset = "0x195EB00", Length = "0x78")]
	[Token(Token = "0x6000F03")]
	internal DebugData GetDebugData(string executionName) { }

	[Address(RVA = "0x1966E30", Offset = "0x1966E30", Length = "0x8")]
	[Token(Token = "0x6000F61")]
	private ProfilingSampler GetDefaultProfilingSampler(string name) { }

	[Address(RVA = "0x1962B30", Offset = "0x1962B30", Length = "0x208")]
	[Token(Token = "0x6000F44")]
	private int GetFirstValidConsumerIndex(int passIndex, in CompiledResourceInfo info) { }

	[Address(RVA = "0x1962F44", Offset = "0x1962F44", Length = "0x100")]
	[Token(Token = "0x6000F48")]
	private int GetFirstValidWriteIndex(in CompiledResourceInfo info) { }

	[Address(RVA = "0x1968CD0", Offset = "0x1968CD0", Length = "0x74")]
	[Token(Token = "0x6000F69")]
	internal TextureHandle GetGlobal(int globalPropertyId) { }

	[Address(RVA = "0x1963268", Offset = "0x1963268", Length = "0x2F4")]
	[Token(Token = "0x6000F4B")]
	internal bool GetImportedFallback(TextureDesc desc, out TextureHandle fallback) { }

	[Address(RVA = "0x1962918", Offset = "0x1962918", Length = "0x218")]
	[Token(Token = "0x6000F46")]
	private int GetLatestProducerIndex(int passIndex, in CompiledResourceInfo info) { }

	[Address(RVA = "0x1962E58", Offset = "0x1962E58", Length = "0xEC")]
	[Token(Token = "0x6000F47")]
	private int GetLatestValidReadIndex(in CompiledResourceInfo info) { }

	[Address(RVA = "0x1963044", Offset = "0x1963044", Length = "0xEC")]
	[Token(Token = "0x6000F49")]
	private int GetLatestValidWriteIndex(in CompiledResourceInfo info) { }

	[Address(RVA = "0x195EAA8", Offset = "0x195EAA8", Length = "0x58")]
	[Token(Token = "0x6000F02")]
	public static List<RenderGraph> GetRegisteredRenderGraphs() { }

	[Address(RVA = "0x195F130", Offset = "0x195F130", Length = "0x50")]
	[Token(Token = "0x6000F13")]
	public RenderTargetInfo GetRenderTargetInfo(TextureHandle texture) { }

	[Address(RVA = "0x195EFBC", Offset = "0x195EFBC", Length = "0x4C")]
	[Token(Token = "0x6000F12")]
	public TextureDesc GetTextureDesc(TextureHandle texture) { }

	[Address(RVA = "0x195EA10", Offset = "0x195EA10", Length = "0x1C")]
	[Token(Token = "0x6000EFE")]
	internal List<Widget> GetWidgetList() { }

	[Address(RVA = "0x195ED34", Offset = "0x195ED34", Length = "0x64")]
	[Token(Token = "0x6000F0A")]
	public TextureHandle ImportBackbuffer(RenderTargetIdentifier rt) { }

	[Address(RVA = "0x195ECF8", Offset = "0x195ECF8", Length = "0x3C")]
	[Token(Token = "0x6000F09")]
	public TextureHandle ImportBackbuffer(RenderTargetIdentifier rt, RenderTargetInfo info, ImportResourceParams importParams = null) { }

	[Address(RVA = "0x195F410", Offset = "0x195F410", Length = "0x28")]
	[Token(Token = "0x6000F1E")]
	public BufferHandle ImportBuffer(GraphicsBuffer graphicsBuffer, bool forceRelease = false) { }

	[Address(RVA = "0x195F508", Offset = "0x195F508", Length = "0x24")]
	[Token(Token = "0x6000F22")]
	public RayTracingAccelerationStructureHandle ImportRayTracingAccelerationStructure(in RayTracingAccelerationStructure accelStruct, string name = null) { }

	[Address(RVA = "0x195EC90", Offset = "0x195EC90", Length = "0x40")]
	[Token(Token = "0x6000F07")]
	public TextureHandle ImportTexture(RTHandle rt, RenderTargetInfo info, ImportResourceParams importParams = null) { }

	[Address(RVA = "0x195EC40", Offset = "0x195EC40", Length = "0x28")]
	[Token(Token = "0x6000F05")]
	public TextureHandle ImportTexture(RTHandle rt) { }

	[Address(RVA = "0x195ECD0", Offset = "0x195ECD0", Length = "0x28")]
	[Token(Token = "0x6000F08")]
	internal TextureHandle ImportTexture(RTHandle rt, bool isBuiltin) { }

	[Address(RVA = "0x195EC68", Offset = "0x195EC68", Length = "0x28")]
	[Token(Token = "0x6000F06")]
	public TextureHandle ImportTexture(RTHandle rt, ImportResourceParams importParams) { }

	[Address(RVA = "0x1960BF0", Offset = "0x1960BF0", Length = "0x1C")]
	[Token(Token = "0x6000F33")]
	private void InvalidateContext() { }

	[Address(RVA = "0x1968C14", Offset = "0x1968C14", Length = "0x6C")]
	[Token(Token = "0x6000F67")]
	internal bool IsGlobal(int globalPropertyId) { }

	[Address(RVA = "0x19623E0", Offset = "0x19623E0", Length = "0x3D8")]
	[Token(Token = "0x6000F60")]
	private void LogCulledPasses() { }

	[Address(RVA = "0x195F860", Offset = "0x195F860", Length = "0x1DC")]
	[Token(Token = "0x6000F5D")]
	private void LogFrameInformation() { }

	[Address(RVA = "0x1964A10", Offset = "0x1964A10", Length = "0x108")]
	[Token(Token = "0x6000F5E")]
	private void LogRendererListsCreation() { }

	[Address(RVA = "0x1965AD8", Offset = "0x1965AD8", Length = "0x2F8")]
	[Token(Token = "0x6000F5F")]
	private void LogRenderPassBegin(in CompiledPassInfo passInfo) { }

	[Address(RVA = "0x1960C0C", Offset = "0x1960C0C", Length = "0x38")]
	[Token(Token = "0x6000F34")]
	internal void OnPassAdded(RenderGraphPass pass) { }

	[Address(RVA = "0x1966180", Offset = "0x1966180", Length = "0x51C")]
	[Token(Token = "0x6000F5A")]
	private void PostRenderPassExecute(ref CompiledPassInfo passInfo, RenderGraphPass pass, InternalRenderGraphContext rgContext) { }

	[Address(RVA = "0x1965DD0", Offset = "0x1965DD0", Length = "0x3B0")]
	[Token(Token = "0x6000F59")]
	private void PreRenderPassExecute(in CompiledPassInfo passInfo, RenderGraphPass pass, InternalRenderGraphContext rgContext) { }

	[Address(RVA = "0x196669C", Offset = "0x196669C", Length = "0x588")]
	[Token(Token = "0x6000F58")]
	private void PreRenderPassSetRenderTargets(in CompiledPassInfo passInfo, RenderGraphPass pass, InternalRenderGraphContext rgContext) { }

	[Address(RVA = "0x195EE24", Offset = "0x195EE24", Length = "0x34")]
	[Token(Token = "0x6000F0D")]
	public void RefreshSharedTextureDesc(TextureHandle handle, in TextureDesc desc) { }

	[Address(RVA = "0x195EA74", Offset = "0x195EA74", Length = "0x20")]
	[Token(Token = "0x6000F00")]
	public void RegisterDebug(Panel panel = null) { }

	[Address(RVA = "0x1966C24", Offset = "0x1966C24", Length = "0x20C")]
	[Token(Token = "0x6000F5C")]
	private void ReleaseImmediateModeResources() { }

	[Address(RVA = "0x195EE58", Offset = "0x195EE58", Length = "0x80")]
	[Token(Token = "0x6000F0E")]
	public void ReleaseSharedTexture(TextureHandle texture) { }

	[Address(RVA = "0x196141C", Offset = "0x196141C", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3E")]
	internal static void remove_onDebugDataCaptured(Action value) { }

	[Address(RVA = "0x19610AC", Offset = "0x19610AC", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3A")]
	internal static void remove_onExecutionRegistered(OnExecutionRegisteredDelegate value) { }

	[Address(RVA = "0x1961264", Offset = "0x1961264", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3C")]
	internal static void remove_onExecutionUnregistered(OnExecutionRegisteredDelegate value) { }

	[Address(RVA = "0x1960D3C", Offset = "0x1960D3C", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F36")]
	internal static void remove_onGraphRegistered(OnGraphRegisteredDelegate value) { }

	[Address(RVA = "0x1960EF4", Offset = "0x1960EF4", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F38")]
	internal static void remove_onGraphUnregistered(OnGraphRegisteredDelegate value) { }

	[Address(RVA = "0x195DF94", Offset = "0x195DF94", Length = "0x8")]
	[Token(Token = "0x6000EF5")]
	internal void RequestCaptureDebugData(string executionName) { }

	[Address(RVA = "0x195E0AC", Offset = "0x195E0AC", Length = "0x60")]
	[CompilerGenerated]
	[Token(Token = "0x6000EF9")]
	private static void set_enableValidityChecks(bool value) { }

	[Address(RVA = "0x195DFF4", Offset = "0x195DFF4", Length = "0x60")]
	[CompilerGenerated]
	[Token(Token = "0x6000EF7")]
	internal static void set_isRenderGraphViewerActive(bool value) { }

	[Address(RVA = "0x195DF8C", Offset = "0x195DF8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EF4")]
	private void set_name(string value) { }

	[Address(RVA = "0x195DF7C", Offset = "0x195DF7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EF2")]
	public void set_nativeRenderPassesEnabled(bool value) { }

	[Address(RVA = "0x1968A7C", Offset = "0x1968A7C", Length = "0x198")]
	[Token(Token = "0x6000F66")]
	internal void SetGlobal(TextureHandle h, int globalPropertyId) { }

	[Address(RVA = "0x1964678", Offset = "0x1964678", Length = "0xE4")]
	[Token(Token = "0x6000F50")]
	private void TryCullPassAtIndex(int passIndex) { }

	[Address(RVA = "0x195EA94", Offset = "0x195EA94", Length = "0x14")]
	[Token(Token = "0x6000F01")]
	public void UnRegisterDebug() { }

	[Address(RVA = "0x19642B8", Offset = "0x19642B8", Length = "0x138")]
	[Token(Token = "0x6000F4E")]
	private void UpdateAllSharedResourceLastFrameIndex() { }

	[Address(RVA = "0x195F820", Offset = "0x195F820", Length = "0x40")]
	[Token(Token = "0x6000F52")]
	private bool UpdateCurrentCompiledGraph(int graphHash, bool forceNoCaching = false) { }

	[Address(RVA = "0x1966E38", Offset = "0x1966E38", Length = "0x240")]
	[Token(Token = "0x6000F62")]
	private void UpdateImportedResourceLifeTime(ref ResourceData data, List<Int32> passList) { }

	[Address(RVA = "0x19627B8", Offset = "0x19627B8", Length = "0x28")]
	[Token(Token = "0x6000F42")]
	private void UpdatePassSynchronization(ref CompiledPassInfo currentPassInfo, ref CompiledPassInfo producerPassInfo, int currentPassIndex, int lastProducer, ref int intLastSyncIndex) { }

	[Address(RVA = "0x1963984", Offset = "0x1963984", Length = "0x934")]
	[Token(Token = "0x6000F4D")]
	private void UpdateResourceAllocationAndSynchronization() { }

	[Address(RVA = "0x19627E0", Offset = "0x19627E0", Length = "0x138")]
	[Token(Token = "0x6000F43")]
	private void UpdateResourceSynchronization(ref int lastGraphicsPipeSync, ref int lastComputePipeSync, int currentPassIndex, in CompiledResourceInfo resource) { }

}

