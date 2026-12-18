namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200005F")]
public sealed class PostProcessDebugLayer
{
	[Token(Token = "0x2000060")]
	internal class OverlaySettings
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000188")]
		public bool linearDepth; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Range(0, 16)]
		[Token(Token = "0x4000189")]
		public float motionColorIntensity; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Range(4, 128)]
		[Token(Token = "0x400018A")]
		public int motionGridSize; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400018B")]
		public ColorBlindnessType colorBlindnessType; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Range(0, 1)]
		[Token(Token = "0x400018C")]
		public float colorBlindnessStrength; //Field offset: 0x20

		[Address(RVA = "0x17C2694", Offset = "0x17C2694", Length = "0x1C")]
		[Token(Token = "0x600010B")]
		public OverlaySettings() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400017D")]
	public LightMeterMonitor lightMeter; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400017E")]
	public HistogramMonitor histogram; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400017F")]
	public WaveformMonitor waveform; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000180")]
	public VectorscopeMonitor vectorscope; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000181")]
	private Dictionary<MonitorType, Monitor> m_Monitors; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000182")]
	private int frameWidth; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000183")]
	private int frameHeight; //Field offset: 0x3C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000184")]
	private RenderTexture <debugOverlayTarget>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000185")]
	private bool <debugOverlayActive>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000186")]
	private DebugOverlay <debugOverlay>k__BackingField; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000187")]
	public OverlaySettings overlaySettings; //Field offset: 0x50

	[Token(Token = "0x17000009")]
	public private DebugOverlay debugOverlay
	{
		[Address(RVA = "0x17C1170", Offset = "0x17C1170", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000FD")]
		 get { } //Length: 8
		[Address(RVA = "0x17C1178", Offset = "0x17C1178", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000FE")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	public private bool debugOverlayActive
	{
		[Address(RVA = "0x17C1160", Offset = "0x17C1160", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000FB")]
		 get { } //Length: 8
		[Address(RVA = "0x17C1168", Offset = "0x17C1168", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000FC")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	public private RenderTexture debugOverlayTarget
	{
		[Address(RVA = "0x17C1150", Offset = "0x17C1150", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F9")]
		 get { } //Length: 8
		[Address(RVA = "0x17C1158", Offset = "0x17C1158", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000FA")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x17C268C", Offset = "0x17C268C", Length = "0x8")]
	[Token(Token = "0x600010A")]
	public PostProcessDebugLayer() { }

	[Address(RVA = "0x17C17C4", Offset = "0x17C17C4", Length = "0x60")]
	[Token(Token = "0x6000101")]
	private void DestroyDebugOverlayTarget() { }

	[Address(RVA = "0x17C242C", Offset = "0x17C242C", Length = "0x260")]
	[Token(Token = "0x6000109")]
	internal void EndFrame() { }

	[Address(RVA = "0x17C1170", Offset = "0x17C1170", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000FD")]
	public DebugOverlay get_debugOverlay() { }

	[Address(RVA = "0x17C1160", Offset = "0x17C1160", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000FB")]
	public bool get_debugOverlayActive() { }

	[Address(RVA = "0x17C1150", Offset = "0x17C1150", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F9")]
	public RenderTexture get_debugOverlayTarget() { }

	[Address(RVA = "0x17C1A84", Offset = "0x17C1A84", Length = "0x28")]
	[Token(Token = "0x6000106")]
	internal DepthTextureMode GetCameraFlags() { }

	[Address(RVA = "0x17C1568", Offset = "0x17C1568", Length = "0x25C")]
	[Token(Token = "0x6000100")]
	internal void OnDisable() { }

	[Address(RVA = "0x17C1180", Offset = "0x17C1180", Length = "0x3E8")]
	[Token(Token = "0x60000FF")]
	internal void OnEnable() { }

	[Address(RVA = "0x17C1830", Offset = "0x17C1830", Length = "0x254")]
	[Token(Token = "0x6000105")]
	public void PushDebugOverlay(CommandBuffer cmd, RenderTargetIdentifier source, PropertySheet sheet, int pass) { }

	[Address(RVA = "0x17C1AAC", Offset = "0x17C1AAC", Length = "0x61C")]
	[Token(Token = "0x6000107")]
	internal void RenderMonitors(PostProcessRenderContext context) { }

	[Address(RVA = "0x17C20C8", Offset = "0x17C20C8", Length = "0x364")]
	[Token(Token = "0x6000108")]
	internal void RenderSpecialOverlays(PostProcessRenderContext context) { }

	[Address(RVA = "0x17C0E14", Offset = "0x17C0E14", Length = "0x8")]
	[Token(Token = "0x6000103")]
	public void RequestDebugOverlay(DebugOverlay mode) { }

	[Address(RVA = "0x17C0D98", Offset = "0x17C0D98", Length = "0x7C")]
	[Token(Token = "0x6000102")]
	public void RequestMonitorPass(MonitorType monitor) { }

	[Address(RVA = "0x17C1178", Offset = "0x17C1178", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000FE")]
	private void set_debugOverlay(DebugOverlay value) { }

	[Address(RVA = "0x17C1168", Offset = "0x17C1168", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000FC")]
	private void set_debugOverlayActive(bool value) { }

	[Address(RVA = "0x17C1158", Offset = "0x17C1158", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000FA")]
	private void set_debugOverlayTarget(RenderTexture value) { }

	[Address(RVA = "0x17C1824", Offset = "0x17C1824", Length = "0xC")]
	[Token(Token = "0x6000104")]
	internal void SetFrameSize(int width, int height) { }

}

