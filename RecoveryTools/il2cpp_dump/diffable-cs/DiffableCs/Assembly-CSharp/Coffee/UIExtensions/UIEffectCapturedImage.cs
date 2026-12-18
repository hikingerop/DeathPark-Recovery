namespace Coffee.UIExtensions;

[AddComponentMenu("UI/UIEffect/UIEffectCapturedImage", 200)]
[Token(Token = "0x2000270")]
public class UIEffectCapturedImage : RawImage
{
	[CompilerGenerated]
	[Token(Token = "0x2000272")]
	private sealed class <_CoUpdateTextureOnNextFrame>d__92 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009EA")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009EB")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009EC")]
		public UIEffectCapturedImage <>4__this; //Field offset: 0x20

		[Token(Token = "0x1700026B")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE8BA30", Offset = "0xE8BA30", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000D08")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700026C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE8BA70", Offset = "0xE8BA70", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000D0A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE8B888", Offset = "0xE8B888", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000D05")]
		public <_CoUpdateTextureOnNextFrame>d__92(int <>1__state) { }

		[Address(RVA = "0xE8B994", Offset = "0xE8B994", Length = "0x9C")]
		[Token(Token = "0x6000D07")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE8BA30", Offset = "0xE8BA30", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000D08")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE8BA70", Offset = "0xE8BA70", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000D0A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE8BA38", Offset = "0xE8BA38", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000D09")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE8B990", Offset = "0xE8B990", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000D06")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000271")]
	internal enum DesamplingRate
	{
		None = 0,
		x1 = 1,
		x2 = 2,
		x4 = 4,
		x8 = 8,
	}

	[Token(Token = "0x40009CD")]
	public const string shaderName = "UI/Hidden/UI-EffectCapture"; //Field offset: 0x0
	[Token(Token = "0x40009DE")]
	private static int s_CopyId; //Field offset: 0x0
	[Token(Token = "0x40009DF")]
	private static int s_EffectId1; //Field offset: 0x4
	[Token(Token = "0x40009E0")]
	private static int s_EffectId2; //Field offset: 0x8
	[Token(Token = "0x40009E1")]
	private static int s_EffectFactorId; //Field offset: 0xC
	[Token(Token = "0x40009E2")]
	private static int s_ColorFactorId; //Field offset: 0x10
	[Token(Token = "0x40009E3")]
	private static CommandBuffer s_CommandBuffer; //Field offset: 0x18
	[FieldOffset(Offset = "0xF0")]
	[FormerlySerializedAs("m_ToneLevel")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40009CE")]
	[Tooltip("Effect factor between 0(no effect) and 1(complete effect).")]
	private float m_EffectFactor; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF4")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40009CF")]
	[Tooltip("Color effect factor between 0(no effect) and 1(complete effect).")]
	private float m_ColorFactor; //Field offset: 0xF4
	[FieldOffset(Offset = "0xF8")]
	[FormerlySerializedAs("m_Blur")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40009D0")]
	[Tooltip("How far is the blurring from the graphic.")]
	private float m_BlurFactor; //Field offset: 0xF8
	[FieldOffset(Offset = "0xFC")]
	[FormerlySerializedAs("m_ToneMode")]
	[SerializeField]
	[Token(Token = "0x40009D1")]
	[Tooltip("Effect mode.")]
	private EffectMode m_EffectMode; //Field offset: 0xFC
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	[Token(Token = "0x40009D2")]
	[Tooltip("Color effect mode.")]
	private ColorMode m_ColorMode; //Field offset: 0x100
	[FieldOffset(Offset = "0x104")]
	[SerializeField]
	[Token(Token = "0x40009D3")]
	[Tooltip("Blur effect mode.")]
	private BlurMode m_BlurMode; //Field offset: 0x104
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[Token(Token = "0x40009D4")]
	[Tooltip("Color for the color effect.")]
	private Color m_EffectColor; //Field offset: 0x108
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	[Token(Token = "0x40009D5")]
	[Tooltip("Desampling rate of the generated RenderTexture.")]
	private DesamplingRate m_DesamplingRate; //Field offset: 0x118
	[FieldOffset(Offset = "0x11C")]
	[SerializeField]
	[Token(Token = "0x40009D6")]
	[Tooltip("Desampling rate of reduction buffer to apply effect.")]
	private DesamplingRate m_ReductionRate; //Field offset: 0x11C
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	[Token(Token = "0x40009D7")]
	[Tooltip("FilterMode for capturing.")]
	private FilterMode m_FilterMode; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	[Token(Token = "0x40009D8")]
	[Tooltip("Effect material.")]
	private Material m_EffectMaterial; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[FormerlySerializedAs("m_Iterations")]
	[Range(1, 8)]
	[SerializeField]
	[Token(Token = "0x40009D9")]
	[Tooltip("Blur iterations.")]
	private int m_BlurIterations; //Field offset: 0x130
	[FieldOffset(Offset = "0x134")]
	[FormerlySerializedAs("m_KeepCanvasSize")]
	[SerializeField]
	[Token(Token = "0x40009DA")]
	[Tooltip("Fits graphic size to screen on captured.")]
	private bool m_FitToScreen; //Field offset: 0x134
	[FieldOffset(Offset = "0x135")]
	[SerializeField]
	[Token(Token = "0x40009DB")]
	[Tooltip("Capture automatically on enable.")]
	private bool m_CaptureOnEnable; //Field offset: 0x135
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x40009DC")]
	private RenderTexture _rt; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x40009DD")]
	private RenderTargetIdentifier _rtId; //Field offset: 0x140

	[Obsolete("Use blurFactor instead (UnityUpgradable) -> blurFactor")]
	[Token(Token = "0x17000259")]
	public float blur
	{
		[Address(RVA = "0xE8A83C", Offset = "0xE8A83C", Length = "0x8")]
		[Token(Token = "0x6000CD9")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A844", Offset = "0xE8A844", Length = "0x20")]
		[Token(Token = "0x6000CDA")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700025A")]
	public float blurFactor
	{
		[Address(RVA = "0xE8A864", Offset = "0xE8A864", Length = "0x8")]
		[Token(Token = "0x6000CDB")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A86C", Offset = "0xE8A86C", Length = "0x20")]
		[Token(Token = "0x6000CDC")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000266")]
	public int blurIterations
	{
		[Address(RVA = "0xE8A924", Offset = "0xE8A924", Length = "0x8")]
		[Token(Token = "0x6000CED")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A92C", Offset = "0xE8A92C", Length = "0x8")]
		[Token(Token = "0x6000CEE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700025E")]
	public BlurMode blurMode
	{
		[Address(RVA = "0xE8A8A4", Offset = "0xE8A8A4", Length = "0x8")]
		[Token(Token = "0x6000CE0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000264")]
	public RenderTexture capturedTexture
	{
		[Address(RVA = "0xE8A90C", Offset = "0xE8A90C", Length = "0x8")]
		[Token(Token = "0x6000CEA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700026A")]
	public bool captureOnEnable
	{
		[Address(RVA = "0xE8A960", Offset = "0xE8A960", Length = "0x8")]
		[Token(Token = "0x6000CF5")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A968", Offset = "0xE8A968", Length = "0x8")]
		[Token(Token = "0x6000CF6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000258")]
	public float colorFactor
	{
		[Address(RVA = "0xE8A814", Offset = "0xE8A814", Length = "0x8")]
		[Token(Token = "0x6000CD7")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A81C", Offset = "0xE8A81C", Length = "0x20")]
		[Token(Token = "0x6000CD8")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700025D")]
	public ColorMode colorMode
	{
		[Address(RVA = "0xE8A89C", Offset = "0xE8A89C", Length = "0x8")]
		[Token(Token = "0x6000CDF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000261")]
	public DesamplingRate desamplingRate
	{
		[Address(RVA = "0xE8A8DC", Offset = "0xE8A8DC", Length = "0x8")]
		[Token(Token = "0x6000CE4")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A8E4", Offset = "0xE8A8E4", Length = "0x8")]
		[Token(Token = "0x6000CE5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700025F")]
	public Color effectColor
	{
		[Address(RVA = "0xE8A8AC", Offset = "0xE8A8AC", Length = "0x14")]
		[Token(Token = "0x6000CE1")]
		 get { } //Length: 20
		[Address(RVA = "0xE8A8C0", Offset = "0xE8A8C0", Length = "0x14")]
		[Token(Token = "0x6000CE2")]
		 set { } //Length: 20
	}

	[Token(Token = "0x17000257")]
	public float effectFactor
	{
		[Address(RVA = "0xE8A7EC", Offset = "0xE8A7EC", Length = "0x8")]
		[Token(Token = "0x6000CD5")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A7F4", Offset = "0xE8A7F4", Length = "0x20")]
		[Token(Token = "0x6000CD6")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000260")]
	public override Material effectMaterial
	{
		[Address(RVA = "0xE8A8D4", Offset = "0xE8A8D4", Length = "0x8")]
		[Token(Token = "0x6000CE3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700025C")]
	public EffectMode effectMode
	{
		[Address(RVA = "0xE8A894", Offset = "0xE8A894", Length = "0x8")]
		[Token(Token = "0x6000CDE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000263")]
	public FilterMode filterMode
	{
		[Address(RVA = "0xE8A8FC", Offset = "0xE8A8FC", Length = "0x8")]
		[Token(Token = "0x6000CE8")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A904", Offset = "0xE8A904", Length = "0x8")]
		[Token(Token = "0x6000CE9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000268")]
	public bool fitToScreen
	{
		[Address(RVA = "0xE8A944", Offset = "0xE8A944", Length = "0x8")]
		[Token(Token = "0x6000CF1")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A94C", Offset = "0xE8A94C", Length = "0x8")]
		[Token(Token = "0x6000CF2")]
		 set { } //Length: 8
	}

	[Obsolete("Use blurIterations instead (UnityUpgradable) -> blurIterations")]
	[Token(Token = "0x17000265")]
	public int iterations
	{
		[Address(RVA = "0xE8A914", Offset = "0xE8A914", Length = "0x8")]
		[Token(Token = "0x6000CEB")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A91C", Offset = "0xE8A91C", Length = "0x8")]
		[Token(Token = "0x6000CEC")]
		 set { } //Length: 8
	}

	[Obsolete("Use fitToScreen instead (UnityUpgradable) -> fitToScreen")]
	[Token(Token = "0x17000267")]
	public bool keepCanvasSize
	{
		[Address(RVA = "0xE8A934", Offset = "0xE8A934", Length = "0x8")]
		[Token(Token = "0x6000CEF")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A93C", Offset = "0xE8A93C", Length = "0x8")]
		[Token(Token = "0x6000CF0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000262")]
	public DesamplingRate reductionRate
	{
		[Address(RVA = "0xE8A8EC", Offset = "0xE8A8EC", Length = "0x8")]
		[Token(Token = "0x6000CE6")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A8F4", Offset = "0xE8A8F4", Length = "0x8")]
		[Token(Token = "0x6000CE7")]
		 set { } //Length: 8
	}

	[Obsolete]
	[Token(Token = "0x17000269")]
	public RenderTexture targetTexture
	{
		[Address(RVA = "0xE8A954", Offset = "0xE8A954", Length = "0x8")]
		[Token(Token = "0x6000CF3")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A95C", Offset = "0xE8A95C", Length = "0x4")]
		[Token(Token = "0x6000CF4")]
		 set { } //Length: 4
	}

	[Obsolete("Use effectFactor instead (UnityUpgradable) -> effectFactor")]
	[Token(Token = "0x17000256")]
	public float toneLevel
	{
		[Address(RVA = "0xE8A7C4", Offset = "0xE8A7C4", Length = "0x8")]
		[Token(Token = "0x6000CD3")]
		 get { } //Length: 8
		[Address(RVA = "0xE8A7CC", Offset = "0xE8A7CC", Length = "0x20")]
		[Token(Token = "0x6000CD4")]
		 set { } //Length: 32
	}

	[Obsolete("Use effectMode instead (UnityUpgradable) -> effectMode")]
	[Token(Token = "0x1700025B")]
	public EffectMode toneMode
	{
		[Address(RVA = "0xE8A88C", Offset = "0xE8A88C", Length = "0x8")]
		[Token(Token = "0x6000CDD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE8B824", Offset = "0xE8B824", Length = "0x60")]
	[IteratorStateMachine(typeof(<_CoUpdateTextureOnNextFrame>d__92))]
	[Token(Token = "0x6000D02")]
	private IEnumerator _CoUpdateTextureOnNextFrame() { }

	[Address(RVA = "0xE8B288", Offset = "0xE8B288", Length = "0x88")]
	[Token(Token = "0x6000D01")]
	private void _Release(ref RenderTexture obj) { }

	[Address(RVA = "0xE8AE30", Offset = "0xE8AE30", Length = "0xA4")]
	[Token(Token = "0x6000CFF")]
	private void _Release(bool releaseRT) { }

	[Address(RVA = "0xE8B884", Offset = "0xE8B884", Length = "0x4")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x6000D00")]
	private void _SetDirty() { }

	[Address(RVA = "0xE8B94C", Offset = "0xE8B94C", Length = "0x44")]
	[Token(Token = "0x6000D04")]
	public UIEffectCapturedImage() { }

	[Address(RVA = "0xE8A9F0", Offset = "0xE8A9F0", Length = "0x3AC")]
	[Token(Token = "0x6000CFC")]
	public void Capture() { }

	[Address(RVA = "0xE8A83C", Offset = "0xE8A83C", Length = "0x8")]
	[Token(Token = "0x6000CD9")]
	public float get_blur() { }

	[Address(RVA = "0xE8A864", Offset = "0xE8A864", Length = "0x8")]
	[Token(Token = "0x6000CDB")]
	public float get_blurFactor() { }

	[Address(RVA = "0xE8A924", Offset = "0xE8A924", Length = "0x8")]
	[Token(Token = "0x6000CED")]
	public int get_blurIterations() { }

	[Address(RVA = "0xE8A8A4", Offset = "0xE8A8A4", Length = "0x8")]
	[Token(Token = "0x6000CE0")]
	public BlurMode get_blurMode() { }

	[Address(RVA = "0xE8A90C", Offset = "0xE8A90C", Length = "0x8")]
	[Token(Token = "0x6000CEA")]
	public RenderTexture get_capturedTexture() { }

	[Address(RVA = "0xE8A960", Offset = "0xE8A960", Length = "0x8")]
	[Token(Token = "0x6000CF5")]
	public bool get_captureOnEnable() { }

	[Address(RVA = "0xE8A814", Offset = "0xE8A814", Length = "0x8")]
	[Token(Token = "0x6000CD7")]
	public float get_colorFactor() { }

	[Address(RVA = "0xE8A89C", Offset = "0xE8A89C", Length = "0x8")]
	[Token(Token = "0x6000CDF")]
	public ColorMode get_colorMode() { }

	[Address(RVA = "0xE8A8DC", Offset = "0xE8A8DC", Length = "0x8")]
	[Token(Token = "0x6000CE4")]
	public DesamplingRate get_desamplingRate() { }

	[Address(RVA = "0xE8A8AC", Offset = "0xE8A8AC", Length = "0x14")]
	[Token(Token = "0x6000CE1")]
	public Color get_effectColor() { }

	[Address(RVA = "0xE8A7EC", Offset = "0xE8A7EC", Length = "0x8")]
	[Token(Token = "0x6000CD5")]
	public float get_effectFactor() { }

	[Address(RVA = "0xE8A8D4", Offset = "0xE8A8D4", Length = "0x8")]
	[Token(Token = "0x6000CE3")]
	public override Material get_effectMaterial() { }

	[Address(RVA = "0xE8A894", Offset = "0xE8A894", Length = "0x8")]
	[Token(Token = "0x6000CDE")]
	public EffectMode get_effectMode() { }

	[Address(RVA = "0xE8A8FC", Offset = "0xE8A8FC", Length = "0x8")]
	[Token(Token = "0x6000CE8")]
	public FilterMode get_filterMode() { }

	[Address(RVA = "0xE8A944", Offset = "0xE8A944", Length = "0x8")]
	[Token(Token = "0x6000CF1")]
	public bool get_fitToScreen() { }

	[Address(RVA = "0xE8A914", Offset = "0xE8A914", Length = "0x8")]
	[Token(Token = "0x6000CEB")]
	public int get_iterations() { }

	[Address(RVA = "0xE8A934", Offset = "0xE8A934", Length = "0x8")]
	[Token(Token = "0x6000CEF")]
	public bool get_keepCanvasSize() { }

	[Address(RVA = "0xE8A8EC", Offset = "0xE8A8EC", Length = "0x8")]
	[Token(Token = "0x6000CE6")]
	public DesamplingRate get_reductionRate() { }

	[Address(RVA = "0xE8A954", Offset = "0xE8A954", Length = "0x8")]
	[Token(Token = "0x6000CF3")]
	public RenderTexture get_targetTexture() { }

	[Address(RVA = "0xE8A7C4", Offset = "0xE8A7C4", Length = "0x8")]
	[Token(Token = "0x6000CD3")]
	public float get_toneLevel() { }

	[Address(RVA = "0xE8A88C", Offset = "0xE8A88C", Length = "0x8")]
	[Token(Token = "0x6000CDD")]
	public EffectMode get_toneMode() { }

	[Address(RVA = "0xE8B110", Offset = "0xE8B110", Length = "0x178")]
	[Token(Token = "0x6000CFB")]
	public void GetDesamplingSize(DesamplingRate rate, out int w, out int h) { }

	[Address(RVA = "0xE8AED4", Offset = "0xE8AED4", Length = "0x30")]
	[Token(Token = "0x6000CF9")]
	protected virtual void OnDestroy() { }

	[Address(RVA = "0xE8AD9C", Offset = "0xE8AD9C", Length = "0x94")]
	[Token(Token = "0x6000CF8")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0xE8A970", Offset = "0xE8A970", Length = "0x80")]
	[Token(Token = "0x6000CF7")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0xE8AF28", Offset = "0xE8AF28", Length = "0x1E8")]
	[Token(Token = "0x6000CFA")]
	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	[Address(RVA = "0xE8AF04", Offset = "0xE8AF04", Length = "0x24")]
	[Token(Token = "0x6000CFE")]
	public void Release() { }

	[Address(RVA = "0xE8A844", Offset = "0xE8A844", Length = "0x20")]
	[Token(Token = "0x6000CDA")]
	public void set_blur(float value) { }

	[Address(RVA = "0xE8A86C", Offset = "0xE8A86C", Length = "0x20")]
	[Token(Token = "0x6000CDC")]
	public void set_blurFactor(float value) { }

	[Address(RVA = "0xE8A92C", Offset = "0xE8A92C", Length = "0x8")]
	[Token(Token = "0x6000CEE")]
	public void set_blurIterations(int value) { }

	[Address(RVA = "0xE8A968", Offset = "0xE8A968", Length = "0x8")]
	[Token(Token = "0x6000CF6")]
	public void set_captureOnEnable(bool value) { }

	[Address(RVA = "0xE8A81C", Offset = "0xE8A81C", Length = "0x20")]
	[Token(Token = "0x6000CD8")]
	public void set_colorFactor(float value) { }

	[Address(RVA = "0xE8A8E4", Offset = "0xE8A8E4", Length = "0x8")]
	[Token(Token = "0x6000CE5")]
	public void set_desamplingRate(DesamplingRate value) { }

	[Address(RVA = "0xE8A8C0", Offset = "0xE8A8C0", Length = "0x14")]
	[Token(Token = "0x6000CE2")]
	public void set_effectColor(Color value) { }

	[Address(RVA = "0xE8A7F4", Offset = "0xE8A7F4", Length = "0x20")]
	[Token(Token = "0x6000CD6")]
	public void set_effectFactor(float value) { }

	[Address(RVA = "0xE8A904", Offset = "0xE8A904", Length = "0x8")]
	[Token(Token = "0x6000CE9")]
	public void set_filterMode(FilterMode value) { }

	[Address(RVA = "0xE8A94C", Offset = "0xE8A94C", Length = "0x8")]
	[Token(Token = "0x6000CF2")]
	public void set_fitToScreen(bool value) { }

	[Address(RVA = "0xE8A91C", Offset = "0xE8A91C", Length = "0x8")]
	[Token(Token = "0x6000CEC")]
	public void set_iterations(int value) { }

	[Address(RVA = "0xE8A93C", Offset = "0xE8A93C", Length = "0x8")]
	[Token(Token = "0x6000CF0")]
	public void set_keepCanvasSize(bool value) { }

	[Address(RVA = "0xE8A8F4", Offset = "0xE8A8F4", Length = "0x8")]
	[Token(Token = "0x6000CE7")]
	public void set_reductionRate(DesamplingRate value) { }

	[Address(RVA = "0xE8A95C", Offset = "0xE8A95C", Length = "0x4")]
	[Token(Token = "0x6000CF4")]
	public void set_targetTexture(RenderTexture value) { }

	[Address(RVA = "0xE8A7CC", Offset = "0xE8A7CC", Length = "0x20")]
	[Token(Token = "0x6000CD4")]
	public void set_toneLevel(float value) { }

	[Address(RVA = "0xE8B310", Offset = "0xE8B310", Length = "0x514")]
	[Token(Token = "0x6000CFD")]
	private void SetupCommandBuffer() { }

	[Address(RVA = "0xE8B8B0", Offset = "0xE8B8B0", Length = "0x9C")]
	[Token(Token = "0x6000D03")]
	private void UpdateTexture() { }

}

