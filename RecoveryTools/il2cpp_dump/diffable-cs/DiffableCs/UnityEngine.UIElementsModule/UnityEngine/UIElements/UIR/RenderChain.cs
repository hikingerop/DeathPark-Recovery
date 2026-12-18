namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000546")]
internal class RenderChain : IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x200054B")]
	private sealed class <>c
	{
		[Token(Token = "0x4001247")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4001248")]
		public static Func<RenderChainCommand> <>9__31_0; //Field offset: 0x8
		[Token(Token = "0x4001249")]
		public static Action<RenderChainCommand> <>9__31_1; //Field offset: 0x10
		[Token(Token = "0x400124A")]
		public static Func<ExtraRenderChainVEData> <>9__31_2; //Field offset: 0x18
		[Token(Token = "0x400124B")]
		public static Action<ExtraRenderChainVEData> <>9__31_3; //Field offset: 0x20

		[Address(RVA = "0x1BDD2FC", Offset = "0x1BDD2FC", Length = "0x5C")]
		[Token(Token = "0x60025CF")]
		private static <>c() { }

		[Address(RVA = "0x1BDD358", Offset = "0x1BDD358", Length = "0x8")]
		[Token(Token = "0x60025D0")]
		public <>c() { }

		[Address(RVA = "0x1BDD360", Offset = "0x1BDD360", Length = "0x54")]
		[Token(Token = "0x60025D1")]
		internal RenderChainCommand <.ctor>b__31_0() { }

		[Address(RVA = "0x1BDD3B4", Offset = "0x1BDD3B4", Length = "0x18")]
		[Token(Token = "0x60025D2")]
		internal void <.ctor>b__31_1(RenderChainCommand r) { }

		[Address(RVA = "0x1BDD3CC", Offset = "0x1BDD3CC", Length = "0x50")]
		[Token(Token = "0x60025D3")]
		internal ExtraRenderChainVEData <.ctor>b__31_2() { }

		[Address(RVA = "0x1BDD464", Offset = "0x1BDD464", Length = "0x14")]
		[Token(Token = "0x60025D4")]
		internal void <.ctor>b__31_3(ExtraRenderChainVEData e) { }

	}

	[Token(Token = "0x2000547")]
	private struct DepthOrderedDirtyTracking
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001233")]
		public List<VisualElement> heads; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001234")]
		public List<VisualElement> tails; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001235")]
		public Int32[] minDepths; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001236")]
		public Int32[] maxDepths; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001237")]
		public uint dirtyID; //Field offset: 0x20

		[Address(RVA = "0x1BDB9E0", Offset = "0x1BDB9E0", Length = "0x1A0")]
		[Token(Token = "0x60025BE")]
		public void ClearDirty(VisualElement ve, RenderDataDirtyTypes dirtyTypesInverse) { }

		[Address(RVA = "0x1BDB780", Offset = "0x1BDB780", Length = "0x90")]
		[Token(Token = "0x60025BC")]
		public void EnsureFits(int maxDepth) { }

		[Address(RVA = "0x1BDB810", Offset = "0x1BDB810", Length = "0x1D0")]
		[Token(Token = "0x60025BD")]
		public void RegisterDirty(VisualElement ve, RenderDataDirtyTypes dirtyTypes, RenderDataDirtyTypeClasses dirtyTypeClass) { }

		[Address(RVA = "0x1BDBB80", Offset = "0x1BDBB80", Length = "0x74")]
		[Token(Token = "0x60025BF")]
		public void Reset() { }

	}

	[Token(Token = "0x2000548")]
	private class VisualChangesProcessor : IDisposable
	{
		[Token(Token = "0x200054A")]
		private struct EntryProcessingInfo
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001244")]
			public VisualElement visualElement; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001245")]
			public VisualsProcessingType type; //Field offset: 0x8
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001246")]
			public Entry rootEntry; //Field offset: 0x10

		}

		[Token(Token = "0x2000549")]
		private enum VisualsProcessingType
		{
			Head = 0,
			Tail = 1,
		}

		[Token(Token = "0x4001238")]
		private static readonly ProfilerMarker k_GenerateEntriesMarker; //Field offset: 0x0
		[Token(Token = "0x4001239")]
		private static readonly ProfilerMarker k_ConvertEntriesToCommandsMarker; //Field offset: 0x8
		[Token(Token = "0x400123A")]
		private static readonly ProfilerMarker k_UpdateOpacityIdMarker; //Field offset: 0x10
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400123B")]
		private RenderChain m_RenderChain; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400123C")]
		private MeshGenerationContext m_MeshGenerationContext; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400123D")]
		private BaseElementBuilder m_ElementBuilder; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400123E")]
		private List<EntryProcessingInfo> m_EntryProcessingList; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400123F")]
		private List<EntryProcessor> m_Processors; //Field offset: 0x30
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001240")]
		private bool <disposed>k__BackingField; //Field offset: 0x38

		[Token(Token = "0x170009A7")]
		protected private bool disposed
		{
			[Address(RVA = "0x1BDD158", Offset = "0x1BDD158", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60025CA")]
			 get { } //Length: 8
			[Address(RVA = "0x1BDD160", Offset = "0x1BDD160", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60025CB")]
			private set { } //Length: 8
		}

		[Token(Token = "0x170009A5")]
		public BaseElementBuilder elementBuilder
		{
			[Address(RVA = "0x1BDBBF4", Offset = "0x1BDBBF4", Length = "0x8")]
			[Token(Token = "0x60025C0")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170009A6")]
		public MeshGenerationContext meshGenerationContext
		{
			[Address(RVA = "0x1BDBBFC", Offset = "0x1BDBBFC", Length = "0x8")]
			[Token(Token = "0x60025C1")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1BDD208", Offset = "0x1BDD208", Length = "0xF4")]
		[Token(Token = "0x60025CE")]
		private static VisualChangesProcessor() { }

		[Address(RVA = "0x1BDBC04", Offset = "0x1BDBC04", Length = "0x16C")]
		[Token(Token = "0x60025C2")]
		public VisualChangesProcessor(RenderChain renderChain) { }

		[Address(RVA = "0x1BDCB24", Offset = "0x1BDCB24", Length = "0x27C")]
		[Token(Token = "0x60025C7")]
		public void ConvertEntriesToCommands(ref ChainBuilderStats stats) { }

		[Address(RVA = "0x1BDBDD8", Offset = "0x1BDBDD8", Length = "0x458")]
		[Token(Token = "0x60025C5")]
		private void DepthFirstOnVisualsChanged(VisualElement ve, uint dirtyID, bool hierarchical, ref ChainBuilderStats stats) { }

		[Address(RVA = "0x1BDD168", Offset = "0x1BDD168", Length = "0x64")]
		[Token(Token = "0x60025CC")]
		public override void Dispose() { }

		[Address(RVA = "0x1BDD1CC", Offset = "0x1BDD1CC", Length = "0x3C")]
		[Token(Token = "0x60025CD")]
		protected void Dispose(bool disposing) { }

		[Address(RVA = "0x1BDCDA0", Offset = "0x1BDCDA0", Length = "0xEC")]
		[Token(Token = "0x60025C9")]
		private static void DoUpdateOpacityId(VisualElement ve, RenderChain renderChain, MeshHandle mesh) { }

		[Address(RVA = "0x1BDD158", Offset = "0x1BDD158", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025CA")]
		protected bool get_disposed() { }

		[Address(RVA = "0x1BDBBF4", Offset = "0x1BDBBF4", Length = "0x8")]
		[Token(Token = "0x60025C0")]
		public BaseElementBuilder get_elementBuilder() { }

		[Address(RVA = "0x1BDBBFC", Offset = "0x1BDBBFC", Length = "0x8")]
		[Token(Token = "0x60025C1")]
		public MeshGenerationContext get_meshGenerationContext() { }

		[Address(RVA = "0x1BDBD94", Offset = "0x1BDBD94", Length = "0x44")]
		[Token(Token = "0x60025C4")]
		public void ProcessOnVisualsChanged(VisualElement ve, uint dirtyID, ref ChainBuilderStats stats) { }

		[Address(RVA = "0x1BDBD70", Offset = "0x1BDBD70", Length = "0x24")]
		[Token(Token = "0x60025C3")]
		public void ScheduleMeshGenerationJobs() { }

		[Address(RVA = "0x1BDD160", Offset = "0x1BDD160", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025CB")]
		private void set_disposed(bool value) { }

		[Address(RVA = "0x1BDC230", Offset = "0x1BDC230", Length = "0xF8")]
		[Token(Token = "0x60025C8")]
		public static void UpdateOpacityId(VisualElement ve, RenderChain renderChain) { }

		[Address(RVA = "0x1BDC328", Offset = "0x1BDC328", Length = "0x58")]
		[Token(Token = "0x60025C6")]
		private static void UpdateWorldFlipsWinding(VisualElement ve) { }

	}

	[Token(Token = "0x400121C")]
	private static EntryPool s_SharedEntryPool; //Field offset: 0x0
	[Token(Token = "0x400121D")]
	private static readonly ProfilerMarker k_MarkerProcess; //Field offset: 0x8
	[Token(Token = "0x400121E")]
	private static readonly ProfilerMarker k_MarkerClipProcessing; //Field offset: 0x10
	[Token(Token = "0x400121F")]
	private static readonly ProfilerMarker k_MarkerOpacityProcessing; //Field offset: 0x18
	[Token(Token = "0x4001220")]
	private static readonly ProfilerMarker k_MarkerColorsProcessing; //Field offset: 0x20
	[Token(Token = "0x4001221")]
	private static readonly ProfilerMarker k_MarkerTransformProcessing; //Field offset: 0x28
	[Token(Token = "0x4001222")]
	private static readonly ProfilerMarker k_MarkerVisualsProcessing; //Field offset: 0x30
	[Token(Token = "0x4001223")]
	private static readonly ProfilerMarker k_MarkerSerialize; //Field offset: 0x38
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400120C")]
	private RenderChainCommand m_FirstCommand; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400120D")]
	private DepthOrderedDirtyTracking m_DirtyTracker; //Field offset: 0x18
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400120E")]
	private VisualChangesProcessor m_VisualChangesProcessor; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400120F")]
	private LinkedPool<RenderChainCommand> m_CommandPool; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001210")]
	private LinkedPool<ExtraRenderChainVEData> m_ExtraDataPool; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001211")]
	private BasicNodePool<MeshHandle> m_MeshHandleNodePool; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001212")]
	private BasicNodePool<TextureEntry> m_TexturePool; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001213")]
	private Dictionary<VisualElement, ExtraRenderChainVEData> m_ExtraData; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001214")]
	private MeshGenerationDeferrer m_MeshGenerationDeferrer; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001215")]
	private Material m_DefaultMat; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4001216")]
	private bool m_BlockDirtyRegistration; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4001217")]
	private ChainBuilderStats m_Stats; //Field offset: 0x84
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4001218")]
	private uint m_StatsElementsAdded; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x4001219")]
	private uint m_StatsElementsRemoved; //Field offset: 0xE4
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x400121A")]
	private TextureRegistry m_TextureRegistry; //Field offset: 0xE8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x400121B")]
	private OpacityIdAccelerator <opacityIdAccelerator>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4001224")]
	private bool <disposed>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4001225")]
	private BaseVisualElementPanel <panel>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4001226")]
	private UIRenderDevice <device>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4001227")]
	private AtlasBase <atlas>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4001228")]
	private VectorImageManager <vectorImageManager>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4001229")]
	private TempMeshAllocatorImpl <tempMeshAllocator>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x400122A")]
	private readonly MeshWriteDataPool <meshWriteDataPool>k__BackingField; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x400122B")]
	public EntryRecorder entryRecorder; //Field offset: 0x130
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x400122C")]
	private MeshGenerationNodeManager <meshGenerationNodeManager>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x400122D")]
	private JobManager <jobManager>k__BackingField; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x400122E")]
	internal UIRVEShaderInfoAllocator shaderInfoAllocator; //Field offset: 0x148
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x400122F")]
	private bool <drawStats>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x151")]
	[Token(Token = "0x4001230")]
	private readonly bool <drawInCameras>k__BackingField; //Field offset: 0x151
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x152")]
	[Token(Token = "0x4001231")]
	private readonly bool <isFlat>k__BackingField; //Field offset: 0x152
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x153")]
	[Token(Token = "0x4001232")]
	private readonly bool <forceGammaRendering>k__BackingField; //Field offset: 0x153

	[Token(Token = "0x17000999")]
	internal AtlasBase atlas
	{
		[Address(RVA = "0x1BD9718", Offset = "0x1BD9718", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600259A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BD9720", Offset = "0x1BD9720", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600259B")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000997")]
	internal UIRenderDevice device
	{
		[Address(RVA = "0x1BD96F0", Offset = "0x1BD96F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002597")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BD96F8", Offset = "0x1BD96F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002598")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000994")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BD7264", Offset = "0x1BD7264", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002582")]
		 get { } //Length: 8
		[Address(RVA = "0x1BD726C", Offset = "0x1BD726C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002583")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170009A2")]
	internal bool drawInCameras
	{
		[Address(RVA = "0x1BD97E0", Offset = "0x1BD97E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025A9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170009A1")]
	internal bool drawStats
	{
		[Address(RVA = "0x1BD97D0", Offset = "0x1BD97D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025A7")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BD97D8", Offset = "0x1BD97D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025A8")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000998")]
	public BaseElementBuilder elementBuilder
	{
		[Address(RVA = "0x1BD9700", Offset = "0x1BD9700", Length = "0x18")]
		[Token(Token = "0x6002599")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700099D")]
	internal EntryPool entryPool
	{
		[Address(RVA = "0x1BD9750", Offset = "0x1BD9750", Length = "0x58")]
		[Token(Token = "0x60025A1")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170009A4")]
	public bool forceGammaRendering
	{
		[Address(RVA = "0x1BD97F0", Offset = "0x1BD97F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025AB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170009A3")]
	internal bool isFlat
	{
		[Address(RVA = "0x1BD97E8", Offset = "0x1BD97E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025AA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170009A0")]
	internal JobManager jobManager
	{
		[Address(RVA = "0x1BD97C0", Offset = "0x1BD97C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025A5")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BD97C8", Offset = "0x1BD97C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025A6")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700099E")]
	public MeshGenerationDeferrer meshGenerationDeferrer
	{
		[Address(RVA = "0x1BD97A8", Offset = "0x1BD97A8", Length = "0x8")]
		[Token(Token = "0x60025A2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700099F")]
	public private MeshGenerationNodeManager meshGenerationNodeManager
	{
		[Address(RVA = "0x1BD97B0", Offset = "0x1BD97B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025A3")]
		 get { } //Length: 8
		[Address(RVA = "0x1BD97B8", Offset = "0x1BD97B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025A4")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700099C")]
	internal MeshWriteDataPool meshWriteDataPool
	{
		[Address(RVA = "0x1BD9748", Offset = "0x1BD9748", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025A0")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000993")]
	public private OpacityIdAccelerator opacityIdAccelerator
	{
		[Address(RVA = "0x1BD6818", Offset = "0x1BD6818", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600257E")]
		 get { } //Length: 8
		[Address(RVA = "0x1BD6820", Offset = "0x1BD6820", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600257F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000996")]
	internal BaseVisualElementPanel panel
	{
		[Address(RVA = "0x1BD96E0", Offset = "0x1BD96E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002595")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BD96E8", Offset = "0x1BD96E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002596")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000995")]
	internal ChainBuilderStats statsByRef
	{
		[Address(RVA = "0x1BD7588", Offset = "0x1BD7588", Length = "0x8")]
		[Token(Token = "0x6002586")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700099B")]
	internal TempMeshAllocatorImpl tempMeshAllocator
	{
		[Address(RVA = "0x1BD9738", Offset = "0x1BD9738", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600259E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BD9740", Offset = "0x1BD9740", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600259F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700099A")]
	internal VectorImageManager vectorImageManager
	{
		[Address(RVA = "0x1BD9728", Offset = "0x1BD9728", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600259C")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BD9730", Offset = "0x1BD9730", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600259D")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BD9E90", Offset = "0x1BD9E90", Length = "0x18F0")]
	[Token(Token = "0x60025BB")]
	private static RenderChain() { }

	[Address(RVA = "0x1BD6828", Offset = "0x1BD6828", Length = "0x16C")]
	[Token(Token = "0x6002580")]
	public RenderChain(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1BD6994", Offset = "0x1BD6994", Length = "0x8D0")]
	[Token(Token = "0x6002581")]
	protected RenderChain(BaseVisualElementPanel panel, UIRenderDevice device, AtlasBase atlas, VectorImageManager vectorImageManager) { }

	[Address(RVA = "0x1BD98C0", Offset = "0x1BD98C0", Length = "0x50")]
	[Token(Token = "0x60025AE")]
	internal RenderChainCommand AllocCommand() { }

	[Address(RVA = "0x1BD9804", Offset = "0x1BD9804", Length = "0xBC")]
	[Token(Token = "0x60025AD")]
	internal void ChildWillBeRemoved(VisualElement ve) { }

	[Address(RVA = "0x1BD7274", Offset = "0x1BD7274", Length = "0x64")]
	[Token(Token = "0x6002584")]
	public override void Dispose() { }

	[Address(RVA = "0x1BD72D8", Offset = "0x1BD72D8", Length = "0x184")]
	[Token(Token = "0x6002585")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x1BD8284", Offset = "0x1BD8284", Length = "0xB20")]
	[Token(Token = "0x60025B9")]
	private void DrawStats() { }

	[Address(RVA = "0x1BD97F8", Offset = "0x1BD97F8", Length = "0xC")]
	[Token(Token = "0x60025AC")]
	internal void EnsureFitsDepth(int depth) { }

	[Address(RVA = "0x1BD9910", Offset = "0x1BD9910", Length = "0x68")]
	[Token(Token = "0x60025AF")]
	internal void FreeCommand(RenderChainCommand cmd) { }

	[Address(RVA = "0x1BD9B60", Offset = "0x1BD9B60", Length = "0xEC")]
	[Token(Token = "0x60025B4")]
	public void FreeExtraData(VisualElement ve) { }

	[Address(RVA = "0x1BD9D00", Offset = "0x1BD9D00", Length = "0xE8")]
	[Token(Token = "0x60025B6")]
	public void FreeExtraMeshes(VisualElement ve) { }

	[Address(RVA = "0x1BD9718", Offset = "0x1BD9718", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600259A")]
	internal AtlasBase get_atlas() { }

	[Address(RVA = "0x1BD96F0", Offset = "0x1BD96F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002597")]
	internal UIRenderDevice get_device() { }

	[Address(RVA = "0x1BD7264", Offset = "0x1BD7264", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002582")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BD97E0", Offset = "0x1BD97E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025A9")]
	internal bool get_drawInCameras() { }

	[Address(RVA = "0x1BD97D0", Offset = "0x1BD97D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025A7")]
	internal bool get_drawStats() { }

	[Address(RVA = "0x1BD9700", Offset = "0x1BD9700", Length = "0x18")]
	[Token(Token = "0x6002599")]
	public BaseElementBuilder get_elementBuilder() { }

	[Address(RVA = "0x1BD9750", Offset = "0x1BD9750", Length = "0x58")]
	[Token(Token = "0x60025A1")]
	internal EntryPool get_entryPool() { }

	[Address(RVA = "0x1BD97F0", Offset = "0x1BD97F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025AB")]
	public bool get_forceGammaRendering() { }

	[Address(RVA = "0x1BD97E8", Offset = "0x1BD97E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025AA")]
	internal bool get_isFlat() { }

	[Address(RVA = "0x1BD97C0", Offset = "0x1BD97C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025A5")]
	internal JobManager get_jobManager() { }

	[Address(RVA = "0x1BD97A8", Offset = "0x1BD97A8", Length = "0x8")]
	[Token(Token = "0x60025A2")]
	public MeshGenerationDeferrer get_meshGenerationDeferrer() { }

	[Address(RVA = "0x1BD97B0", Offset = "0x1BD97B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025A3")]
	public MeshGenerationNodeManager get_meshGenerationNodeManager() { }

	[Address(RVA = "0x1BD9748", Offset = "0x1BD9748", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025A0")]
	internal MeshWriteDataPool get_meshWriteDataPool() { }

	[Address(RVA = "0x1BD6818", Offset = "0x1BD6818", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600257E")]
	public OpacityIdAccelerator get_opacityIdAccelerator() { }

	[Address(RVA = "0x1BD96E0", Offset = "0x1BD96E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002595")]
	internal BaseVisualElementPanel get_panel() { }

	[Address(RVA = "0x1BD7588", Offset = "0x1BD7588", Length = "0x8")]
	[Token(Token = "0x6002586")]
	internal ChainBuilderStats get_statsByRef() { }

	[Address(RVA = "0x1BD9738", Offset = "0x1BD9738", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600259E")]
	internal TempMeshAllocatorImpl get_tempMeshAllocator() { }

	[Address(RVA = "0x1BD9728", Offset = "0x1BD9728", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600259C")]
	internal VectorImageManager get_vectorImageManager() { }

	[Address(RVA = "0x1BD745C", Offset = "0x1BD745C", Length = "0x20")]
	[Token(Token = "0x60025BA")]
	private static VisualElement GetFirstElementInPanel(VisualElement ve) { }

	[Address(RVA = "0x1BD9A84", Offset = "0x1BD9A84", Length = "0xDC")]
	[Token(Token = "0x60025B3")]
	public ExtraRenderChainVEData GetOrAddExtraData(VisualElement ve) { }

	[Address(RVA = "0x1BD9C4C", Offset = "0x1BD9C4C", Length = "0xB4")]
	[Token(Token = "0x60025B5")]
	public void InsertExtraMesh(VisualElement ve, MeshHandle mesh) { }

	[Address(RVA = "0x1BD9DE8", Offset = "0x1BD9DE8", Length = "0xA8")]
	[Token(Token = "0x60025B7")]
	public void InsertTexture(VisualElement ve, Texture src, TextureId id, bool isAtlas) { }

	[Address(RVA = "0x1BD9978", Offset = "0x1BD9978", Length = "0x20")]
	[Token(Token = "0x60025B0")]
	internal void OnRenderCommandAdded(RenderChainCommand command) { }

	[Address(RVA = "0x1BD9998", Offset = "0x1BD9998", Length = "0x28")]
	[Token(Token = "0x60025B1")]
	internal void OnRenderCommandsRemoved(RenderChainCommand firstCommand, RenderChainCommand lastCommand) { }

	[Address(RVA = "0x1BD7590", Offset = "0x1BD7590", Length = "0x68C")]
	[Token(Token = "0x6002587")]
	public void ProcessChanges() { }

	[Address(RVA = "0x1BD7F40", Offset = "0x1BD7F40", Length = "0x344")]
	[Token(Token = "0x6002589")]
	public void Render() { }

	[Address(RVA = "0x1BD99C0", Offset = "0x1BD99C0", Length = "0xC4")]
	[Token(Token = "0x60025B2")]
	internal void RepaintTexturedElements() { }

	[Address(RVA = "0x1BD747C", Offset = "0x1BD747C", Length = "0x10C")]
	[Token(Token = "0x60025B8")]
	public void ResetTextures(VisualElement ve) { }

	[Address(RVA = "0x1BD7C1C", Offset = "0x1BD7C1C", Length = "0x324")]
	[Token(Token = "0x6002588")]
	private void SerializeCommandsForCameras() { }

	[Address(RVA = "0x1BD9720", Offset = "0x1BD9720", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600259B")]
	private void set_atlas(AtlasBase value) { }

	[Address(RVA = "0x1BD96F8", Offset = "0x1BD96F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002598")]
	private void set_device(UIRenderDevice value) { }

	[Address(RVA = "0x1BD726C", Offset = "0x1BD726C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002583")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1BD97D8", Offset = "0x1BD97D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025A8")]
	internal void set_drawStats(bool value) { }

	[Address(RVA = "0x1BD97C8", Offset = "0x1BD97C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025A6")]
	private void set_jobManager(JobManager value) { }

	[Address(RVA = "0x1BD97B8", Offset = "0x1BD97B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025A4")]
	private void set_meshGenerationNodeManager(MeshGenerationNodeManager value) { }

	[Address(RVA = "0x1BD6820", Offset = "0x1BD6820", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600257F")]
	private void set_opacityIdAccelerator(OpacityIdAccelerator value) { }

	[Address(RVA = "0x1BD96E8", Offset = "0x1BD96E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002596")]
	private void set_panel(BaseVisualElementPanel value) { }

	[Address(RVA = "0x1BD9740", Offset = "0x1BD9740", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600259F")]
	private void set_tempMeshAllocator(TempMeshAllocatorImpl value) { }

	[Address(RVA = "0x1BD9730", Offset = "0x1BD9730", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600259D")]
	private void set_vectorImageManager(VectorImageManager value) { }

	[Address(RVA = "0x1BD8DA4", Offset = "0x1BD8DA4", Length = "0x1C4")]
	[Token(Token = "0x600258A")]
	public void UIEOnChildAdded(VisualElement ve) { }

	[Address(RVA = "0x1BD92CC", Offset = "0x1BD92CC", Length = "0xFC")]
	[Token(Token = "0x600258C")]
	public void UIEOnChildRemoving(VisualElement ve) { }

	[Address(RVA = "0x1BD9118", Offset = "0x1BD9118", Length = "0x1B4")]
	[Token(Token = "0x600258B")]
	public void UIEOnChildrenReordered(VisualElement ve) { }

	[Address(RVA = "0x1BD8F68", Offset = "0x1BD8F68", Length = "0x90")]
	[Token(Token = "0x600258E")]
	public void UIEOnClippingChanged(VisualElement ve, bool hierarchical) { }

	[Address(RVA = "0x1BD949C", Offset = "0x1BD949C", Length = "0x84")]
	[Token(Token = "0x6002590")]
	public void UIEOnColorChanged(VisualElement ve) { }

	[Address(RVA = "0x1BD9638", Offset = "0x1BD9638", Length = "0xA8")]
	[Token(Token = "0x6002594")]
	public void UIEOnDisableRenderingChanged(VisualElement ve) { }

	[Address(RVA = "0x1BD8FF8", Offset = "0x1BD8FF8", Length = "0x90")]
	[Token(Token = "0x600258F")]
	public void UIEOnOpacityChanged(VisualElement ve, bool hierarchical = false) { }

	[Address(RVA = "0x1BD95B4", Offset = "0x1BD95B4", Length = "0x84")]
	[Token(Token = "0x6002593")]
	public void UIEOnOpacityIdChanged(VisualElement ve) { }

	[Address(RVA = "0x1BD93C8", Offset = "0x1BD93C8", Length = "0xD4")]
	[Token(Token = "0x600258D")]
	public void UIEOnRenderHintsChanged(VisualElement ve) { }

	[Address(RVA = "0x1BD9520", Offset = "0x1BD9520", Length = "0x94")]
	[Token(Token = "0x6002591")]
	public void UIEOnTransformOrSizeChanged(VisualElement ve, bool transformChanged, bool clipRectSizeChanged) { }

	[Address(RVA = "0x1BD9088", Offset = "0x1BD9088", Length = "0x90")]
	[Token(Token = "0x6002592")]
	public void UIEOnVisualsChanged(VisualElement ve, bool hierarchical) { }

}

