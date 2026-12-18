namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[Token(Token = "0x2000286")]
internal class NativePassCompiler : IDisposable
{
	[Token(Token = "0x2000288")]
	public enum NativeCompilerProfileId
	{
		NRPRGComp_PrepareNativePass = 0,
		NRPRGComp_SetupContextData = 1,
		NRPRGComp_BuildGraph = 2,
		NRPRGComp_CullNodes = 3,
		NRPRGComp_TryMergeNativePasses = 4,
		NRPRGComp_FindResourceUsageRanges = 5,
		NRPRGComp_DetectMemorylessResources = 6,
		NRPRGComp_ExecuteInitializeResources = 7,
		NRPRGComp_ExecuteBeginRenderpassCommand = 8,
		NRPRGComp_ExecuteDestroyResources = 9,
	}

	[Token(Token = "0x2000287")]
	public struct RenderGraphInputInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B6F")]
		public RenderGraphResourceRegistry m_ResourcesForDebugOnly; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B70")]
		public List<RenderGraphPass> m_RenderPasses; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B71")]
		public string debugName; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B72")]
		public bool disableCulling; //Field offset: 0x18

	}

	[Token(Token = "0x4000B6A")]
	internal const int k_EstimatedPassCount = 100; //Field offset: 0x0
	[Token(Token = "0x4000B6B")]
	internal const int k_MaxSubpass = 8; //Field offset: 0x0
	[Token(Token = "0x4000B6D")]
	private const int ArbitraryMaxNbMergedPasses = 16; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B64")]
	internal RenderGraphInputInfo graph; //Field offset: 0x10
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B65")]
	internal CompilerContextData contextData; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B66")]
	internal CompilerContextData defaultContextData; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B67")]
	internal CommandBuffer previousCommandBuffer; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B68")]
	private Stack<Int32> toVisitPassIds; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B69")]
	private RenderGraphCompilationCache m_CompilationCache; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B6C")]
	private NativeList<AttachmentDescriptor> m_BeginRenderPassAttachments; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B6E")]
	private DynamicArray<Name> graphPassNamesForDebug; //Field offset: 0x60

	[Address(RVA = "0x197E1FC", Offset = "0x197E1FC", Length = "0x108")]
	[Token(Token = "0x60011AD")]
	public NativePassCompiler(RenderGraphCompilationCache cache) { }

	[Address(RVA = "0x197E69C", Offset = "0x197E69C", Length = "0xEFC")]
	[Token(Token = "0x60011B6")]
	private void BuildGraph() { }

	[Address(RVA = "0x197E388", Offset = "0x197E388", Length = "0x80")]
	[Token(Token = "0x60011B0")]
	public void Cleanup() { }

	[Address(RVA = "0x197E500", Offset = "0x197E500", Length = "0x64")]
	[Token(Token = "0x60011B3")]
	public void Clear(bool clearContextData) { }

	[Address(RVA = "0x197E564", Offset = "0x197E564", Length = "0x40")]
	[Token(Token = "0x60011B2")]
	public void Compile(RenderGraphResourceRegistry resources) { }

	[Address(RVA = "0x197F598", Offset = "0x197F598", Length = "0x498")]
	[Token(Token = "0x60011B7")]
	private void CullUnusedRenderPasses() { }

	[Address(RVA = "0x19805C8", Offset = "0x19805C8", Length = "0x4DC")]
	[Token(Token = "0x60011BC")]
	private void DetectMemoryLessResources() { }

	[Address(RVA = "0x1980B74", Offset = "0x1980B74", Length = "0x640")]
	[Token(Token = "0x60011BF")]
	private void DetermineLoadStoreActions(ref NativePassData nativePass) { }

	[Address(RVA = "0x197E408", Offset = "0x197E408", Length = "0x60")]
	[Token(Token = "0x60011AF")]
	public override void Dispose() { }

	[Address(RVA = "0x1981D94", Offset = "0x1981D94", Length = "0x78C")]
	[Token(Token = "0x60011C2")]
	internal void ExecuteBeginRenderPass(InternalRenderGraphContext rgContext, RenderGraphResourceRegistry resources, ref NativePassData nativePass) { }

	[Address(RVA = "0x1982520", Offset = "0x1982520", Length = "0x44C")]
	[Token(Token = "0x60011C3")]
	private void ExecuteDestroyResource(InternalRenderGraphContext rgContext, RenderGraphResourceRegistry resources, ref PassData pass) { }

	[Address(RVA = "0x1982F08", Offset = "0x1982F08", Length = "0x698")]
	[Token(Token = "0x60011C6")]
	public void ExecuteGraph(InternalRenderGraphContext rgContext, RenderGraphResourceRegistry resources, in List<RenderGraphPass>& passes) { }

	[Address(RVA = "0x1982B70", Offset = "0x1982B70", Length = "0x398")]
	[Token(Token = "0x60011C5")]
	internal void ExecuteGraphNode(ref InternalRenderGraphContext rgContext, RenderGraphResourceRegistry resources, RenderGraphPass pass) { }

	[Address(RVA = "0x198154C", Offset = "0x198154C", Length = "0x558")]
	[Token(Token = "0x60011BE")]
	private void ExecuteInitializeResource(InternalRenderGraphContext rgContext, RenderGraphResourceRegistry resources, in PassData pass) { }

	[Address(RVA = "0x198296C", Offset = "0x198296C", Length = "0x204")]
	[Token(Token = "0x60011C4")]
	internal void ExecuteSetRandomWriteTarget(in CommandBuffer cmd, RenderGraphResourceRegistry resources, int index, ResourceHandle resource, bool preserveCounterValue = true) { }

	[Address(RVA = "0x197E304", Offset = "0x197E304", Length = "0x84")]
	[Token(Token = "0x60011AE")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x197FD78", Offset = "0x197FD78", Length = "0x850")]
	[Token(Token = "0x60011B9")]
	private void FindResourceUsageRanges() { }

	[Address(RVA = "0x1984448", Offset = "0x1984448", Length = "0x3AD8")]
	[Token(Token = "0x60011CB")]
	internal void GenerateNativeCompilerDebugData(ref DebugData debugData) { }

	[Address(RVA = "0x197E468", Offset = "0x197E468", Length = "0x98")]
	[Token(Token = "0x60011B1")]
	public bool Initialize(RenderGraphResourceRegistry resources, List<RenderGraphPass> renderPasses, bool disableCulling, string debugName, bool useCompilationCaching, int graphHash, int frameIndex) { }

	[Address(RVA = "0x19842D0", Offset = "0x19842D0", Length = "0x178")]
	[Token(Token = "0x60011CA")]
	private static string InjectSpaces(string camelCaseString) { }

	[Address(RVA = "0x19811B4", Offset = "0x19811B4", Length = "0x1EC")]
	[Token(Token = "0x60011BB")]
	private static bool IsGlobalTextureInPass(RenderGraphPass pass, ResourceHandle handle) { }

	[Address(RVA = "0x19813A0", Offset = "0x19813A0", Length = "0x1AC")]
	[Token(Token = "0x60011BD")]
	internal static bool IsSameNativeSubPass(ref SubPassDescriptor a, ref SubPassDescriptor b) { }

	[Address(RVA = "0x19835A0", Offset = "0x19835A0", Length = "0x4A8")]
	[Token(Token = "0x60011C7")]
	private static AttachmentInfo MakeAttachmentInfo(CompilerContextData ctx, in NativePassData nativePass, int attachmentIndex) { }

	[Address(RVA = "0x1983A48", Offset = "0x1983A48", Length = "0x120")]
	[Token(Token = "0x60011C8")]
	internal static string MakePassBreakInfoMessage(CompilerContextData ctx, in NativePassData nativePass) { }

	[Address(RVA = "0x1983B68", Offset = "0x1983B68", Length = "0x768")]
	[Token(Token = "0x60011C9")]
	internal static string MakePassMergeMessage(CompilerContextData ctx, in PassData pass, in PassData prevPass, PassBreakAudit mergeResult) { }

	[Address(RVA = "0x1980AA4", Offset = "0x1980AA4", Length = "0xC4")]
	[Token(Token = "0x60011BA")]
	private void PrepareNativeRenderPasses() { }

	[Address(RVA = "0x1980B68", Offset = "0x1980B68", Length = "0xC")]
	[Token(Token = "0x60011B4")]
	private void SetPassStatesForNativePass(int nativePassId) { }

	[Address(RVA = "0x197E5A4", Offset = "0x197E5A4", Length = "0xF8")]
	[Token(Token = "0x60011B5")]
	private void SetupContextData(RenderGraphResourceRegistry resources) { }

	[Address(RVA = "0x197FA30", Offset = "0x197FA30", Length = "0x348")]
	[Token(Token = "0x60011B8")]
	private void TryMergeNativePasses() { }

	[Address(RVA = "0x1981C7C", Offset = "0x1981C7C", Length = "0x118")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60011C1")]
	private void ValidateAttachmentRenderTarget(in RenderTargetInfo attRenderTargetInfo, RenderGraphResourceRegistry resources, int nativePassWidth, int nativePassHeight, int nativePassMSAASamples) { }

	[Address(RVA = "0x1981AA4", Offset = "0x1981AA4", Length = "0x1D8")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60011C0")]
	private void ValidateNativePass(in NativePassData nativePass, int width, int height, int depth, int samples, int attachmentCount) { }

}

