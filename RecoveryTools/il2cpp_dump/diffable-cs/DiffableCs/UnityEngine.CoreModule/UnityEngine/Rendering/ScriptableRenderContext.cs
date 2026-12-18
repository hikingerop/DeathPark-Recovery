namespace UnityEngine.Rendering;

[NativeHeader("Modules/UI/CanvasManager.h")]
[NativeHeader("Modules/UI/Canvas.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderContext.bindings.h")]
[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableDrawRenderersUtility.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderPipeline.bindings.h")]
[NativeType("Runtime/Graphics/ScriptableRenderLoop/ScriptableRenderContext.h")]
[Token(Token = "0x200032E")]
public struct ScriptableRenderContext : IEquatable<ScriptableRenderContext>
{
	[Token(Token = "0x200032F")]
	private struct CullShadowCastersContext
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009C0")]
		public IntPtr cullResults; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009C1")]
		public ShadowSplitData* splitBuffer; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009C2")]
		public int splitBufferLength; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009C3")]
		public LightShadowCasterCullingInfo* perLightInfos; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009C4")]
		public int perLightInfoCount; //Field offset: 0x20

	}

	[Token(Token = "0x40009BE")]
	private static readonly ShaderTagId kRenderTypeTag; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009BF")]
	private IntPtr m_Ptr; //Field offset: 0x0

	[Address(RVA = "0x1A68C48", Offset = "0x1A68C48", Length = "0x68")]
	[Token(Token = "0x600120D")]
	private static ScriptableRenderContext() { }

	[Address(RVA = "0x1A65D9C", Offset = "0x1A65D9C", Length = "0x8")]
	[Token(Token = "0x60011FC")]
	internal ScriptableRenderContext(IntPtr ptr) { }

	[Address(RVA = "0x1A6896C", Offset = "0x1A6896C", Length = "0x9C")]
	[Token(Token = "0x6001208")]
	public RendererList CreateGizmoRendererList(Camera camera, GizmoSubset gizmoSubset) { }

	[Address(RVA = "0x1A67B40", Offset = "0x1A67B40", Length = "0x114")]
	[Token(Token = "0x60011F7")]
	private RendererList CreateGizmoRendererList_Internal(Camera camera, GizmoSubset gizmoSubset) { }

	[Address(RVA = "0x1A67C54", Offset = "0x1A67C54", Length = "0x5C")]
	[Token(Token = "0x6001214")]
	private static void CreateGizmoRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr camera, GizmoSubset gizmoSubset, out RendererList ret) { }

	[Address(RVA = "0x1A6837C", Offset = "0x1A6837C", Length = "0x124")]
	[Token(Token = "0x6001203")]
	public RendererList CreateRendererList(ref RendererListParams param) { }

	[Address(RVA = "0x1A676C8", Offset = "0x1A676C8", Length = "0x100")]
	[Token(Token = "0x60011F4")]
	private RendererList CreateRendererList_Internal(IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount) { }

	[Address(RVA = "0x1A677C8", Offset = "0x1A677C8", Length = "0xA4")]
	[Token(Token = "0x6001211")]
	private static void CreateRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, in ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount, out RendererList ret) { }

	[Address(RVA = "0x1A684A0", Offset = "0x1A684A0", Length = "0xA4")]
	[Token(Token = "0x6001204")]
	public RendererList CreateShadowRendererList(ref ShadowDrawingSettings settings) { }

	[Address(RVA = "0x1A6786C", Offset = "0x1A6786C", Length = "0xB0")]
	[Token(Token = "0x60011F5")]
	private RendererList CreateShadowRendererList_Internal(IntPtr shadowDrawinSettings) { }

	[Address(RVA = "0x1A6791C", Offset = "0x1A6791C", Length = "0x54")]
	[Token(Token = "0x6001212")]
	private static void CreateShadowRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr shadowDrawinSettings, out RendererList ret) { }

	[Address(RVA = "0x1A68698", Offset = "0x1A68698", Length = "0x16C")]
	[Token(Token = "0x6001206")]
	public RendererList CreateSkyboxRendererList(Camera camera, Matrix4x4 projectionMatrix, Matrix4x4 viewMatrix) { }

	[Address(RVA = "0x1A68804", Offset = "0x1A68804", Length = "0x168")]
	[Token(Token = "0x6001207")]
	public RendererList CreateSkyboxRendererList(Camera camera) { }

	[Address(RVA = "0x1A68544", Offset = "0x1A68544", Length = "0x154")]
	[Token(Token = "0x6001205")]
	public RendererList CreateSkyboxRendererList(Camera camera, Matrix4x4 projectionMatrixL, Matrix4x4 viewMatrixL, Matrix4x4 projectionMatrixR, Matrix4x4 viewMatrixR) { }

	[Address(RVA = "0x1A67970", Offset = "0x1A67970", Length = "0x144")]
	[Token(Token = "0x60011F6")]
	private RendererList CreateSkyboxRendererList_Internal(Camera camera, int mode, Matrix4x4 proj, Matrix4x4 view, Matrix4x4 projR, Matrix4x4 viewR) { }

	[Address(RVA = "0x1A67AB4", Offset = "0x1A67AB4", Length = "0x8C")]
	[Token(Token = "0x6001213")]
	private static void CreateSkyboxRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr camera, int mode, in Matrix4x4 proj, in Matrix4x4 view, in Matrix4x4 projR, in Matrix4x4 viewR, out RendererList ret) { }

	[Address(RVA = "0x1A68A08", Offset = "0x1A68A08", Length = "0x9C")]
	[Token(Token = "0x6001209")]
	public RendererList CreateUIOverlayRendererList(Camera camera, UISubset uiSubset) { }

	[Address(RVA = "0x1A67CB0", Offset = "0x1A67CB0", Length = "0x114")]
	[Token(Token = "0x60011F8")]
	private RendererList CreateUIOverlayRendererList_Internal(Camera camera, UISubset uiSubset) { }

	[Address(RVA = "0x1A67DC4", Offset = "0x1A67DC4", Length = "0x5C")]
	[Token(Token = "0x6001215")]
	private static void CreateUIOverlayRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr camera, UISubset uiSubset, out RendererList ret) { }

	[Address(RVA = "0x1A68AA4", Offset = "0x1A68AA4", Length = "0x90")]
	[Token(Token = "0x600120A")]
	public RendererList CreateWireOverlayRendererList(Camera camera) { }

	[Address(RVA = "0x1A67E20", Offset = "0x1A67E20", Length = "0x108")]
	[Token(Token = "0x60011F9")]
	private RendererList CreateWireOverlayRendererList_Internal(Camera camera) { }

	[Address(RVA = "0x1A67F28", Offset = "0x1A67F28", Length = "0x54")]
	[Token(Token = "0x6001216")]
	private static void CreateWireOverlayRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr camera, out RendererList ret) { }

	[Address(RVA = "0x1A68260", Offset = "0x1A68260", Length = "0x44")]
	[Token(Token = "0x6001200")]
	public override bool Equals(ScriptableRenderContext other) { }

	[Address(RVA = "0x1A682A4", Offset = "0x1A682A4", Length = "0xD0")]
	[Token(Token = "0x6001201")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A68088", Offset = "0x1A68088", Length = "0xE4")]
	[Token(Token = "0x60011FE")]
	public void ExecuteCommandBuffer(CommandBuffer commandBuffer) { }

	[Address(RVA = "0x1A67518", Offset = "0x1A67518", Length = "0x84")]
	[NativeThrows]
	[Token(Token = "0x60011F2")]
	private void ExecuteCommandBuffer_Internal(CommandBuffer commandBuffer) { }

	[Address(RVA = "0x1A6759C", Offset = "0x1A6759C", Length = "0x44")]
	[Token(Token = "0x600120F")]
	private static void ExecuteCommandBuffer_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr commandBuffer) { }

	[Address(RVA = "0x1A6816C", Offset = "0x1A6816C", Length = "0xF4")]
	[Token(Token = "0x60011FF")]
	public void ExecuteCommandBufferAsync(CommandBuffer commandBuffer, ComputeQueueType queueType) { }

	[Address(RVA = "0x1A675E0", Offset = "0x1A675E0", Length = "0x94")]
	[NativeThrows]
	[Token(Token = "0x60011F3")]
	private void ExecuteCommandBufferAsync_Internal(CommandBuffer commandBuffer, ComputeQueueType queueType) { }

	[Address(RVA = "0x1A67674", Offset = "0x1A67674", Length = "0x54")]
	[Token(Token = "0x6001210")]
	private static void ExecuteCommandBufferAsync_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr commandBuffer, ComputeQueueType queueType) { }

	[Address(RVA = "0x1A65DA4", Offset = "0x1A65DA4", Length = "0xCC")]
	[Token(Token = "0x60011FD")]
	internal void GetCameras(List<Camera> results) { }

	[Address(RVA = "0x1A674C4", Offset = "0x1A674C4", Length = "0x54")]
	[Token(Token = "0x60011F1")]
	private void GetCameras_Internal(Type listType, object resultList) { }

	[Address(RVA = "0x1A68374", Offset = "0x1A68374", Length = "0x8")]
	[Token(Token = "0x6001202")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A673D0", Offset = "0x1A673D0", Length = "0xB0")]
	[FreeFunction("InitializeSortSettings")]
	[Token(Token = "0x60011F0")]
	internal static void InitializeSortSettings(Camera camera, out SortingSettings sortingSettings) { }

	[Address(RVA = "0x1A67480", Offset = "0x1A67480", Length = "0x44")]
	[Token(Token = "0x600120E")]
	private static void InitializeSortSettings_Injected(IntPtr camera, out SortingSettings sortingSettings) { }

	[Address(RVA = "0x1A68B34", Offset = "0x1A68B34", Length = "0x84")]
	[Token(Token = "0x600120B")]
	public void PrepareRendererListsAsync(List<RendererList> rendererLists) { }

	[Address(RVA = "0x1A67F7C", Offset = "0x1A67F7C", Length = "0x44")]
	[Token(Token = "0x60011FA")]
	private void PrepareRendererListsAsync_Internal(object rendererLists) { }

	[Address(RVA = "0x1A68BB8", Offset = "0x1A68BB8", Length = "0x90")]
	[Token(Token = "0x600120C")]
	public RendererListStatus QueryRendererListStatus(RendererList rendererList) { }

	[Address(RVA = "0x1A67FC0", Offset = "0x1A67FC0", Length = "0x84")]
	[Token(Token = "0x60011FB")]
	private RendererListStatus QueryRendererListStatus_Internal(RendererList handle) { }

	[Address(RVA = "0x1A68044", Offset = "0x1A68044", Length = "0x44")]
	[Token(Token = "0x6001217")]
	private static RendererListStatus QueryRendererListStatus_Internal_Injected(ref ScriptableRenderContext _unity_self, in RendererList handle) { }

}

