namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000537")]
internal class MeshGenerator : IMeshGenerator, IDisposable
{
	[Token(Token = "0x2000539")]
	internal struct BackgroundRepeatInstance
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011A2")]
		public Rect rect; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011A3")]
		public Rect backgroundRepeatRect; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40011A4")]
		public Rect uv; //Field offset: 0x20

	}

	[Token(Token = "0x200053A")]
	internal struct BorderParams
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011A5")]
		public Rect rect; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011A6")]
		public Color playmodeTintColor; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40011A7")]
		public Color leftColor; //Field offset: 0x20
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40011A8")]
		public Color topColor; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40011A9")]
		public Color rightColor; //Field offset: 0x40
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40011AA")]
		public Color bottomColor; //Field offset: 0x50
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40011AB")]
		public float leftWidth; //Field offset: 0x60
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40011AC")]
		public float topWidth; //Field offset: 0x64
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40011AD")]
		public float rightWidth; //Field offset: 0x68
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40011AE")]
		public float bottomWidth; //Field offset: 0x6C
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40011AF")]
		public Vector2 topLeftRadius; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40011B0")]
		public Vector2 topRightRadius; //Field offset: 0x78
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40011B1")]
		public Vector2 bottomRightRadius; //Field offset: 0x80
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40011B2")]
		public Vector2 bottomLeftRadius; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40011B3")]
		internal ColorPage leftColorPage; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40011B4")]
		internal ColorPage topColorPage; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40011B5")]
		internal ColorPage rightColorPage; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40011B6")]
		internal ColorPage bottomColorPage; //Field offset: 0xA8

		[Address(RVA = "0x1BD3A5C", Offset = "0x1BD3A5C", Length = "0xCC")]
		[Token(Token = "0x6002547")]
		internal NativeBorderParams ToNativeParams() { }

	}

	[Token(Token = "0x200053B")]
	internal struct RectangleParams
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011B7")]
		public Rect rect; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011B8")]
		public Rect uv; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40011B9")]
		public Color color; //Field offset: 0x20
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40011BA")]
		public Rect subRect; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40011BB")]
		public Rect backgroundRepeatRect; //Field offset: 0x40
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40011BC")]
		public NativePagedList<BackgroundRepeatInstance> backgroundRepeatInstanceList; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40011BD")]
		public int backgroundRepeatInstanceListStartIndex; //Field offset: 0x58
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40011BE")]
		public int backgroundRepeatInstanceListEndIndex; //Field offset: 0x5C
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40011BF")]
		public BackgroundPosition backgroundPositionX; //Field offset: 0x60
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40011C0")]
		public BackgroundPosition backgroundPositionY; //Field offset: 0x6C
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40011C1")]
		public BackgroundRepeat backgroundRepeat; //Field offset: 0x78
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40011C2")]
		public BackgroundSize backgroundSize; //Field offset: 0x80
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40011C3")]
		public Texture texture; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40011C4")]
		public Sprite sprite; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40011C5")]
		public VectorImage vectorImage; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40011C6")]
		public ScaleMode scaleMode; //Field offset: 0xB0
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x40011C7")]
		public Color playmodeTintColor; //Field offset: 0xB4
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x40011C8")]
		public Vector2 topLeftRadius; //Field offset: 0xC4
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x40011C9")]
		public Vector2 topRightRadius; //Field offset: 0xCC
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x40011CA")]
		public Vector2 bottomRightRadius; //Field offset: 0xD4
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x40011CB")]
		public Vector2 bottomLeftRadius; //Field offset: 0xDC
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x40011CC")]
		public Vector2 contentSize; //Field offset: 0xE4
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x40011CD")]
		public Vector2 textureSize; //Field offset: 0xEC
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x40011CE")]
		public int leftSlice; //Field offset: 0xF4
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x40011CF")]
		public int topSlice; //Field offset: 0xF8
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x40011D0")]
		public int rightSlice; //Field offset: 0xFC
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x40011D1")]
		public int bottomSlice; //Field offset: 0x100
		[FieldOffset(Offset = "0x104")]
		[Token(Token = "0x40011D2")]
		public float sliceScale; //Field offset: 0x104
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x40011D3")]
		internal Rect spriteGeomRect; //Field offset: 0x108
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x40011D4")]
		public Vector4 rectInset; //Field offset: 0x118
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x40011D5")]
		internal ColorPage colorPage; //Field offset: 0x128
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x40011D6")]
		internal MeshFlags meshFlags; //Field offset: 0x130

		[Address(RVA = "0x1BD3CC4", Offset = "0x1BD3CC4", Length = "0x2E8")]
		[Token(Token = "0x6002549")]
		private static void AdjustSpriteUVsForScaleMode(Rect containerRect, Rect srcRect, Rect spriteGeomRect, Sprite sprite, ScaleMode scaleMode, out Rect rectOut, out Rect uvOut) { }

		[Address(RVA = "0x1BD3B28", Offset = "0x1BD3B28", Length = "0x19C")]
		[Token(Token = "0x6002548")]
		private static void AdjustUVsForScaleMode(Rect rect, Rect uv, Texture texture, ScaleMode scaleMode, out Rect rectOut, out Rect uvOut) { }

		[Address(RVA = "0x1BD410C", Offset = "0x1BD410C", Length = "0x50")]
		[Token(Token = "0x600254D")]
		private static Rect ApplyPackingRotation(Rect uv, SpritePackingRotation rotation) { }

		[Address(RVA = "0x1BD3FAC", Offset = "0x1BD3FAC", Length = "0xB0")]
		[Token(Token = "0x600254B")]
		private static Rect ComputeGeomRect(Sprite sprite) { }

		[Address(RVA = "0x1BD405C", Offset = "0x1BD405C", Length = "0xB0")]
		[Token(Token = "0x600254C")]
		private static Rect ComputeUVRect(Sprite sprite) { }

		[Address(RVA = "0x1BD4C3C", Offset = "0x1BD4C3C", Length = "0x74")]
		[Token(Token = "0x6002551")]
		internal bool HasRadius(float epsilon) { }

		[Address(RVA = "0x1BD312C", Offset = "0x1BD312C", Length = "0x4C")]
		[Token(Token = "0x6002552")]
		internal bool HasSlices(float epsilon) { }

		[Address(RVA = "0x1BD4260", Offset = "0x1BD4260", Length = "0x8DC")]
		[Token(Token = "0x600254F")]
		public static RectangleParams MakeSprite(Rect containerRect, Rect subRect, Sprite sprite, ScaleMode scaleMode, Color playModeTintColor, bool hasRadius, ref Vector4 slices, bool useForRepeat = false) { }

		[Address(RVA = "0x1BD415C", Offset = "0x1BD415C", Length = "0x104")]
		[Token(Token = "0x600254E")]
		public static RectangleParams MakeTextured(Rect rect, Rect uv, Texture texture, ScaleMode scaleMode, Color playModeTintColor) { }

		[Address(RVA = "0x1BD4B3C", Offset = "0x1BD4B3C", Length = "0x100")]
		[Token(Token = "0x6002550")]
		public static RectangleParams MakeVectorTextured(Rect rect, Rect uv, VectorImage vectorImage, ScaleMode scaleMode, Color playModeTintColor) { }

		[Address(RVA = "0x1BD3178", Offset = "0x1BD3178", Length = "0xD0")]
		[Token(Token = "0x600254A")]
		internal static Rect RectIntersection(Rect a, Rect b) { }

		[Address(RVA = "0x1BD1480", Offset = "0x1BD1480", Length = "0x128")]
		[Token(Token = "0x6002553")]
		internal NativeRectParams ToNativeParams() { }

	}

	[Token(Token = "0x2000538")]
	private struct RepeatRectUV
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011A0")]
		public Rect rect; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011A1")]
		public Rect uv; //Field offset: 0x10

	}

	[Token(Token = "0x200053D")]
	private struct TessellationJob : IJobParallelFor
	{
		[FieldOffset(Offset = "0x0")]
		[ReadOnly]
		[Token(Token = "0x40011DB")]
		public TempMeshAllocator allocator; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[ReadOnly]
		[Token(Token = "0x40011DC")]
		public NativeSlice<TessellationJobParameters> jobParameters; //Field offset: 0x8

		[Address(RVA = "0x1BD4E04", Offset = "0x1BD4E04", Length = "0x2A4")]
		[Token(Token = "0x6002556")]
		private void DrawBorder(UnsafeMeshGenerationNode node, ref BorderParams borderParams) { }

		[Address(RVA = "0x1BD57F8", Offset = "0x1BD57F8", Length = "0xA64")]
		[Token(Token = "0x6002557")]
		private void DrawRectangle(UnsafeMeshGenerationNode node, ref NativeRectParams rectParams, Texture tex) { }

		[Address(RVA = "0x1BD5508", Offset = "0x1BD5508", Length = "0x2F0")]
		[Token(Token = "0x6002558")]
		private void DrawSprite(UnsafeMeshGenerationNode node, ref NativeRectParams rectParams, Sprite sprite) { }

		[Address(RVA = "0x1BD50A8", Offset = "0x1BD50A8", Length = "0x460")]
		[Token(Token = "0x6002559")]
		private void DrawVectorImage(UnsafeMeshGenerationNode node, ref NativeRectParams rectParams, VectorImage vi) { }

		[Address(RVA = "0x1BD4CB0", Offset = "0x1BD4CB0", Length = "0x154")]
		[Token(Token = "0x6002554")]
		public override void Execute(int i) { }

		[Address(RVA = "0xF6247C", Offset = "0xF6247C", Length = "0x98")]
		[Token(Token = "0x6002555")]
		private T ExtractHandle(IntPtr handlePtr) { }

	}

	[Token(Token = "0x200053C")]
	private struct TessellationJobParameters
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011D7")]
		public bool isBorderJob; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40011D8")]
		public NativeRectParams rectParams; //Field offset: 0x8
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x40011D9")]
		public BorderParams borderParams; //Field offset: 0x120
		[FieldOffset(Offset = "0x1D0")]
		[Token(Token = "0x40011DA")]
		public UnsafeMeshGenerationNode node; //Field offset: 0x1D0

	}

	[Token(Token = "0x400118B")]
	private static readonly ProfilerMarker k_MarkerDrawRectangle; //Field offset: 0x0
	[Token(Token = "0x400118C")]
	private static readonly ProfilerMarker k_MarkerDrawBorder; //Field offset: 0x8
	[Token(Token = "0x400118D")]
	private static readonly ProfilerMarker k_MarkerDrawVectorImage; //Field offset: 0x10
	[Token(Token = "0x400118E")]
	private static readonly ProfilerMarker k_MarkerDrawRectangleRepeat; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400118F")]
	private MeshGenerationContext m_MeshGenerationContext; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001190")]
	private List<RepeatRectUV>[] m_RepeatRectUVList; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001191")]
	private NativePagedList<BackgroundRepeatInstance> m_BackgroundRepeatInstanceList; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001192")]
	private GCHandlePool m_GCHandlePool; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001193")]
	private NativeArray<TessellationJobParameters> m_JobParameters; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001194")]
	private VisualElement <currentElement>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001195")]
	private TextJobSystem <textJobSystem>k__BackingField; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001196")]
	private TextInfo m_TextInfo; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001197")]
	private TextGenerationSettings m_Settings; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001198")]
	private List<NativeSlice`1<Vertex>> m_VerticesArray; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001199")]
	private List<NativeSlice`1<UInt16>> m_IndicesArray; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400119A")]
	private List<Texture2D> m_Atlases; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400119B")]
	private List<Single> m_SdfScales; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400119C")]
	private List<GlyphRenderMode> m_RenderModes; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400119D")]
	private MeshGenerationCallback m_OnMeshGenerationDelegate; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400119E")]
	private List<TessellationJobParameters> m_TesselationJobParameters; //Field offset: 0x90
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400119F")]
	private bool <disposed>k__BackingField; //Field offset: 0x98

	[Token(Token = "0x1700098C")]
	public override VisualElement currentElement
	{
		[Address(RVA = "0x1BD029C", Offset = "0x1BD029C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002530")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700098E")]
	internal bool disposed
	{
		[Address(RVA = "0x1BD3814", Offset = "0x1BD3814", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002542")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BD381C", Offset = "0x1BD381C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002543")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700098D")]
	public override TextJobSystem textJobSystem
	{
		[Address(RVA = "0x1BD02A4", Offset = "0x1BD02A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002531")]
		 get { } //Length: 8
		[Address(RVA = "0x1BD02AC", Offset = "0x1BD02AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002532")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1BD3924", Offset = "0x1BD3924", Length = "0x138")]
	[Token(Token = "0x6002546")]
	private static MeshGenerator() { }

	[Address(RVA = "0x1BCFF8C", Offset = "0x1BCFF8C", Length = "0x310")]
	[Token(Token = "0x600252F")]
	public MeshGenerator(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1BD05B4", Offset = "0x1BD05B4", Length = "0x420")]
	[Token(Token = "0x6002535")]
	public static void AdjustBackgroundSizeForBorders(VisualElement visualElement, ref RectangleParams rectParams) { }

	[Address(RVA = "0x1BD3248", Offset = "0x1BD3248", Length = "0x300")]
	[Token(Token = "0x600253F")]
	private static void AdjustSpriteWinding(Vector2[] vertices, UInt16[] indices, NativeSlice<UInt16> newIndices) { }

	[Address(RVA = "0x1BD02B4", Offset = "0x1BD02B4", Length = "0x3C")]
	[Token(Token = "0x6002533")]
	private static Vector2 ConvertBorderRadiusPercentToPoints(Vector2 borderRectSize, Length length) { }

	[Address(RVA = "0x1BD0FD0", Offset = "0x1BD0FD0", Length = "0x7C")]
	[Token(Token = "0x6002538")]
	internal static Vertex ConvertTextVertexToUIRVertex(TextCoreVertex vertex, Vector2 posOffset, bool isDynamicColor = false, bool isColorGlyph = false) { }

	[Address(RVA = "0x1BD3824", Offset = "0x1BD3824", Length = "0x64")]
	[Token(Token = "0x6002544")]
	public override void Dispose() { }

	[Address(RVA = "0x1BD3888", Offset = "0x1BD3888", Length = "0x9C")]
	[Token(Token = "0x6002545")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1BD16B0", Offset = "0x1BD16B0", Length = "0x16C4")]
	[Token(Token = "0x600253D")]
	private void DoDrawRectangleRepeat(ref RectangleParams rectParams, Rect totalRect, float scaledPixelsPerPoint) { }

	[Address(RVA = "0x1BD15A8", Offset = "0x1BD15A8", Length = "0x100")]
	[Token(Token = "0x600253B")]
	public override void DrawBorder(BorderParams borderParams) { }

	[Address(RVA = "0x1BD104C", Offset = "0x1BD104C", Length = "0x434")]
	[Token(Token = "0x600253A")]
	public override void DrawRectangle(RectangleParams rectParams) { }

	[Address(RVA = "0x1BD16A8", Offset = "0x1BD16A8", Length = "0x8")]
	[Token(Token = "0x600253C")]
	public override void DrawRectangleRepeat(RectangleParams rectParams, Rect totalRect, float scaledPixelsPerPoint) { }

	[Address(RVA = "0x1BD0D10", Offset = "0x1BD0D10", Length = "0x270")]
	[Token(Token = "0x6002537")]
	public override void DrawText(List<NativeSlice`1<Vertex>> vertices, List<NativeSlice`1<UInt16>> indices, List<Texture2D> atlases, List<GlyphRenderMode> renderModes, List<Single> sdfScales) { }

	[Address(RVA = "0x1BD09D4", Offset = "0x1BD09D4", Length = "0x33C")]
	[Token(Token = "0x6002536")]
	public override void DrawText(List<NativeSlice`1<Vertex>> vertices, List<NativeSlice`1<UInt16>> indices, List<Material> materials, List<GlyphRenderMode> renderModes) { }

	[Address(RVA = "0x1BD3814", Offset = "0x1BD3814", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002542")]
	internal bool get_disposed() { }

	[Address(RVA = "0x1BD02A4", Offset = "0x1BD02A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002531")]
	public override TextJobSystem get_textJobSystem() { }

	[Address(RVA = "0x1BD02F0", Offset = "0x1BD02F0", Length = "0x2C4")]
	[Token(Token = "0x6002534")]
	public static void GetVisualElementRadii(VisualElement ve, out Vector2 topLeft, out Vector2 bottomLeft, out Vector2 topRight, out Vector2 bottomRight) { }

	[Address(RVA = "0x1BD0F80", Offset = "0x1BD0F80", Length = "0x50")]
	[Token(Token = "0x6002539")]
	private void MakeText(Texture texture, NativeSlice<Vertex> vertices, NativeSlice<UInt16> indices, bool isSdf, float sdfScale, float sharpness, bool multiChannel) { }

	[Address(RVA = "0x1BD37B4", Offset = "0x1BD37B4", Length = "0x60")]
	[Token(Token = "0x6002541")]
	private void OnMeshGeneration(MeshGenerationContext ctx, object data) { }

	[Address(RVA = "0x1BD3548", Offset = "0x1BD3548", Length = "0x26C")]
	[Token(Token = "0x6002540")]
	public override void ScheduleJobs(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1BD029C", Offset = "0x1BD029C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002530")]
	public override void set_currentElement(VisualElement value) { }

	[Address(RVA = "0x1BD381C", Offset = "0x1BD381C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002543")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1BD02AC", Offset = "0x1BD02AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002532")]
	public override void set_textJobSystem(TextJobSystem value) { }

	[Address(RVA = "0x1BD2D74", Offset = "0x1BD2D74", Length = "0x3B8")]
	[Token(Token = "0x600253E")]
	private void StampRectangleWithSubRect(RectangleParams rectParams, Rect targetRect, Rect totalRect, Rect targetUV, ref NativePagedList<BackgroundRepeatInstance>& backgroundRepeatInstanceList) { }

}

