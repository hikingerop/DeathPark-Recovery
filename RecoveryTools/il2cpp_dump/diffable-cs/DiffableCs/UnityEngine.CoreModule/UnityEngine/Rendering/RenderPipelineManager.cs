namespace UnityEngine.Rendering;

[Token(Token = "0x2000326")]
public static class RenderPipelineManager
{
	[Token(Token = "0x400098A")]
	private static bool s_CleanUpPipeline; //Field offset: 0x0
	[Token(Token = "0x400098B")]
	private static string s_CurrentPipelineType; //Field offset: 0x8
	[Token(Token = "0x400098C")]
	private static RenderPipelineAsset s_CurrentPipelineAsset; //Field offset: 0x10
	[Token(Token = "0x400098D")]
	private static RenderPipeline s_CurrentPipeline; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400098E")]
	private static Action activeRenderPipelineTypeChanged; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400098F")]
	private static Action<RenderPipelineAsset, RenderPipelineAsset> activeRenderPipelineAssetChanged; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000990")]
	private static Action activeRenderPipelineCreated; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000991")]
	private static Action activeRenderPipelineDisposed; //Field offset: 0x38

	[Token(Token = "0x170002BF")]
	public private static RenderPipeline currentPipeline
	{
		[Address(RVA = "0x1A6550C", Offset = "0x1A6550C", Length = "0x58")]
		[Token(Token = "0x60011CB")]
		 get { } //Length: 88
		[Address(RVA = "0x1A65564", Offset = "0x1A65564", Length = "0xA4")]
		[Token(Token = "0x60011CC")]
		private set { } //Length: 164
	}

	[Token(Token = "0x170002C0")]
	private static bool isCurrentPipelineValid
	{
		[Address(RVA = "0x1A65814", Offset = "0x1A65814", Length = "0xA0")]
		[Token(Token = "0x60011D5")]
		private get { } //Length: 160
	}

	[Address(RVA = "0x1A65FBC", Offset = "0x1A65FBC", Length = "0x68")]
	[Token(Token = "0x60011D7")]
	private static RenderPipelineManager() { }

	[Address(RVA = "0x1A64D94", Offset = "0x1A64D94", Length = "0x1B0")]
	[RequiredByNativeCode]
	[Token(Token = "0x60011D1")]
	internal static void CleanupRenderPipeline() { }

	[Address(RVA = "0x1A65968", Offset = "0x1A65968", Length = "0x300")]
	[RequiredByNativeCode]
	[Token(Token = "0x60011D3")]
	private static void DoRenderLoop_Internal(RenderPipelineAsset pipelineAsset, IntPtr loopPtr, object renderRequest) { }

	[Address(RVA = "0x1A6550C", Offset = "0x1A6550C", Length = "0x58")]
	[Token(Token = "0x60011CB")]
	public static RenderPipeline get_currentPipeline() { }

	[Address(RVA = "0x1A65814", Offset = "0x1A65814", Length = "0xA0")]
	[Token(Token = "0x60011D5")]
	private static bool get_isCurrentPipelineValid() { }

	[Address(RVA = "0x1A65910", Offset = "0x1A65910", Length = "0x58")]
	[RequiredByNativeCode]
	[Token(Token = "0x60011D2")]
	private static string GetCurrentPipelineAssetType() { }

	[Address(RVA = "0x1A65788", Offset = "0x1A65788", Length = "0x8C")]
	[RequiredByNativeCode]
	[Token(Token = "0x60011CF")]
	internal static void HandleRenderPipelineChange(RenderPipelineAsset pipelineAsset) { }

	[Address(RVA = "0x1A65E70", Offset = "0x1A65E70", Length = "0x14C")]
	[Token(Token = "0x60011D6")]
	private static bool IsPipelineRequireCreation() { }

	[Address(RVA = "0x1A6567C", Offset = "0x1A6567C", Length = "0x10C")]
	[RequiredByNativeCode]
	[Token(Token = "0x60011CE")]
	internal static void OnActiveRenderPipelineAssetChanged(ScriptableObject from, ScriptableObject to) { }

	[Address(RVA = "0x1A65608", Offset = "0x1A65608", Length = "0x74")]
	[RequiredByNativeCode]
	[Token(Token = "0x60011CD")]
	internal static void OnActiveRenderPipelineTypeChanged() { }

	[Address(RVA = "0x1A64C90", Offset = "0x1A64C90", Length = "0xB8")]
	[RequiredByNativeCode]
	[Token(Token = "0x60011D0")]
	internal static void RecreateCurrentPipeline(RenderPipelineAsset pipelineAsset) { }

	[Address(RVA = "0x1A65564", Offset = "0x1A65564", Length = "0xA4")]
	[Token(Token = "0x60011CC")]
	private static void set_currentPipeline(RenderPipeline value) { }

	[Address(RVA = "0x1A65C68", Offset = "0x1A65C68", Length = "0x134")]
	[Token(Token = "0x60011D4")]
	internal static bool TryPrepareRenderPipeline(RenderPipelineAsset pipelineAsset) { }

}

