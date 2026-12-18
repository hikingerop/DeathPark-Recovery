namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000061")]
internal static class SelectionPickerRenderer
{
	[CompilerGenerated]
	[Token(Token = "0x2000065")]
	private sealed class <>c
	{
		[Token(Token = "0x4000209")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400020A")]
		public static Func<Face, IEnumerable`1<Int32>> <>9__24_0; //Field offset: 0x8

		[Address(RVA = "0x1822120", Offset = "0x1822120", Length = "0x5C")]
		[Token(Token = "0x6000311")]
		private static <>c() { }

		[Address(RVA = "0x182217C", Offset = "0x182217C", Length = "0x8")]
		[Token(Token = "0x6000312")]
		public <>c() { }

		[Address(RVA = "0x1822184", Offset = "0x1822184", Length = "0x14")]
		[Token(Token = "0x6000313")]
		internal IEnumerable<Int32> <GenerateFacePickingObjects>b__24_0(Face x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000066")]
	private sealed class <>c__DisplayClass19_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400020B")]
		public Vector3[] positions; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400020C")]
		public SharedVertex[] sharedVertices; //Field offset: 0x18

		[Address(RVA = "0x1822198", Offset = "0x1822198", Length = "0x8")]
		[Token(Token = "0x6000314")]
		public <>c__DisplayClass19_0() { }

		[Address(RVA = "0x18221A0", Offset = "0x18221A0", Length = "0x64")]
		[Token(Token = "0x6000315")]
		internal int <PickVerticesInRect>b__0(int x) { }

	}

	[Token(Token = "0x2000062")]
	public interface ISelectionPickerRenderer
	{

		[Token(Token = "0x600030C")]
		public Texture2D RenderLookupTexture(Camera camera, Shader shader, string tag, int width, int height) { }

	}

	[Token(Token = "0x2000063")]
	public class SelectionPickerRendererHDRP : ISelectionPickerRenderer
	{

		[Address(RVA = "0x1821D1C", Offset = "0x1821D1C", Length = "0x8")]
		[Token(Token = "0x600030E")]
		public SelectionPickerRendererHDRP() { }

		[Address(RVA = "0x1821D14", Offset = "0x1821D14", Length = "0x8")]
		[Token(Token = "0x600030D")]
		public override Texture2D RenderLookupTexture(Camera camera, Shader shader, string tag, int width = -1, int height = -1) { }

	}

	[Token(Token = "0x2000064")]
	public class SelectionPickerRendererStandard : ISelectionPickerRenderer
	{

		[Address(RVA = "0x1822118", Offset = "0x1822118", Length = "0x8")]
		[Token(Token = "0x6000310")]
		public SelectionPickerRendererStandard() { }

		[Address(RVA = "0x1821D24", Offset = "0x1821D24", Length = "0x3F4")]
		[Token(Token = "0x600030F")]
		public override Texture2D RenderLookupTexture(Camera camera, Shader shader, string tag, int width = -1, int height = -1) { }

	}

	[Token(Token = "0x40001FE")]
	private const string k_FacePickerOcclusionTintUniform = "_Tint"; //Field offset: 0x0
	[Token(Token = "0x40001FF")]
	private static readonly Color k_Blackf; //Field offset: 0x0
	[Token(Token = "0x4000201")]
	private const uint k_PickerHashNone = 0; //Field offset: 0x0
	[Token(Token = "0x4000202")]
	private const uint k_PickerHashMin = 1; //Field offset: 0x0
	[Token(Token = "0x4000203")]
	private const uint k_PickerHashMax = 16777215; //Field offset: 0x0
	[Token(Token = "0x4000204")]
	private const uint k_MinEdgePixelsForValidSelection = 1; //Field offset: 0x0
	[Token(Token = "0x4000200")]
	private static readonly Color k_Whitef; //Field offset: 0x10
	[Token(Token = "0x4000205")]
	private static bool s_Initialized; //Field offset: 0x20
	[Token(Token = "0x4000206")]
	private static ISelectionPickerRenderer s_PickerRenderer; //Field offset: 0x28
	[Token(Token = "0x4000207")]
	private static RenderTextureFormat s_RenderTextureFormat; //Field offset: 0x30
	[Token(Token = "0x4000208")]
	private static RenderTextureFormat[] s_PreferredFormats; //Field offset: 0x38

	[Token(Token = "0x17000081")]
	private static ISelectionPickerRenderer pickerRenderer
	{
		[Address(RVA = "0x181F8DC", Offset = "0x181F8DC", Length = "0xD0")]
		[Token(Token = "0x60002FC")]
		private get { } //Length: 208
	}

	[Token(Token = "0x1700007F")]
	private static RenderTextureFormat renderTextureFormat
	{
		[Address(RVA = "0x181F78C", Offset = "0x181F78C", Length = "0x148")]
		[Token(Token = "0x60002FA")]
		private get { } //Length: 328
	}

	[Token(Token = "0x17000080")]
	private static TextureFormat textureFormat
	{
		[Address(RVA = "0x181F8D4", Offset = "0x181F8D4", Length = "0x8")]
		[Token(Token = "0x60002FB")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1821C54", Offset = "0x1821C54", Length = "0xC0")]
	[Token(Token = "0x600030B")]
	private static SelectionPickerRenderer() { }

	[Address(RVA = "0x1821774", Offset = "0x1821774", Length = "0x4E0")]
	[Token(Token = "0x6000307")]
	private static Mesh BuildEdgeMesh(ProBuilderMesh pb, Dictionary<UInt32, SimpleTuple`2<ProBuilderMesh, Edge>> map, ref uint index) { }

	[Address(RVA = "0x1820FF8", Offset = "0x1820FF8", Length = "0x77C")]
	[Token(Token = "0x6000306")]
	private static Mesh BuildVertexMesh(ProBuilderMesh pb, Dictionary<UInt32, SimpleTuple`2<ProBuilderMesh, Int32>> map, ref uint index) { }

	[Address(RVA = "0x181FC10", Offset = "0x181FC10", Length = "0x14")]
	[Token(Token = "0x6000308")]
	public static uint DecodeRGBA(Color32 color) { }

	[Address(RVA = "0x1820FE4", Offset = "0x1820FE4", Length = "0x14")]
	[Token(Token = "0x6000309")]
	public static Color32 EncodeRGBA(uint hash) { }

	[Address(RVA = "0x1820B9C", Offset = "0x1820B9C", Length = "0x448")]
	[Token(Token = "0x6000305")]
	private static void GenerateEdgePickingObjects(IList<ProBuilderMesh> selection, bool doDepthTest, out Dictionary<UInt32, SimpleTuple`2<ProBuilderMesh, Edge>>& map, out GameObject[] depthObjects, out GameObject[] pickerObjects) { }

	[Address(RVA = "0x18201D4", Offset = "0x18201D4", Length = "0x580")]
	[Token(Token = "0x6000303")]
	private static GameObject[] GenerateFacePickingObjects(IList<ProBuilderMesh> selection, out Dictionary<UInt32, SimpleTuple`2<ProBuilderMesh, Face>>& map) { }

	[Address(RVA = "0x1820754", Offset = "0x1820754", Length = "0x448")]
	[Token(Token = "0x6000304")]
	private static void GenerateVertexPickingObjects(IList<ProBuilderMesh> selection, bool doDepthTest, out Dictionary<UInt32, SimpleTuple`2<ProBuilderMesh, Int32>>& map, out GameObject[] depthObjects, out GameObject[] pickerObjects) { }

	[Address(RVA = "0x181F8DC", Offset = "0x181F8DC", Length = "0xD0")]
	[Token(Token = "0x60002FC")]
	private static ISelectionPickerRenderer get_pickerRenderer() { }

	[Address(RVA = "0x181F78C", Offset = "0x181F78C", Length = "0x148")]
	[Token(Token = "0x60002FA")]
	private static RenderTextureFormat get_renderTextureFormat() { }

	[Address(RVA = "0x181F8D4", Offset = "0x181F8D4", Length = "0x8")]
	[Token(Token = "0x60002FB")]
	private static TextureFormat get_textureFormat() { }

	[Address(RVA = "0x181E860", Offset = "0x181E860", Length = "0xB08")]
	[Token(Token = "0x60002FF")]
	public static Dictionary<ProBuilderMesh, HashSet`1<Edge>> PickEdgesInRect(Camera camera, Rect pickerRect, IList<ProBuilderMesh> selection, bool doDepthTest, int renderTextureWidth = -1, int renderTextureHeight = -1) { }

	[Address(RVA = "0x181D7DC", Offset = "0x181D7DC", Length = "0x7A8")]
	[Token(Token = "0x60002FD")]
	public static Dictionary<ProBuilderMesh, HashSet`1<Face>> PickFacesInRect(Camera camera, Rect pickerRect, IList<ProBuilderMesh> selection, int renderTextureWidth = -1, int renderTextureHeight = -1) { }

	[Address(RVA = "0x181BAD8", Offset = "0x181BAD8", Length = "0xDC0")]
	[Token(Token = "0x60002FE")]
	public static Dictionary<ProBuilderMesh, HashSet`1<Int32>> PickVerticesInRect(Camera camera, Rect pickerRect, IList<ProBuilderMesh> selection, bool doDepthTest, int renderTextureWidth = -1, int renderTextureHeight = -1) { }

	[Address(RVA = "0x181FC24", Offset = "0x181FC24", Length = "0x2D8")]
	[Token(Token = "0x6000301")]
	internal static Texture2D RenderSelectionPickerTexture(Camera camera, IList<ProBuilderMesh> selection, bool doDepthTest, out Dictionary<UInt32, SimpleTuple`2<ProBuilderMesh, Int32>>& map, int width = -1, int height = -1) { }

	[Address(RVA = "0x181F9B4", Offset = "0x181F9B4", Length = "0x25C")]
	[Token(Token = "0x6000300")]
	internal static Texture2D RenderSelectionPickerTexture(Camera camera, IList<ProBuilderMesh> selection, out Dictionary<UInt32, SimpleTuple`2<ProBuilderMesh, Face>>& map, int width = -1, int height = -1) { }

	[Address(RVA = "0x181FEFC", Offset = "0x181FEFC", Length = "0x2D8")]
	[Token(Token = "0x6000302")]
	internal static Texture2D RenderSelectionPickerTexture(Camera camera, IList<ProBuilderMesh> selection, bool doDepthTest, out Dictionary<UInt32, SimpleTuple`2<ProBuilderMesh, Edge>>& map, int width = -1, int height = -1) { }

	[Address(RVA = "0x181F9AC", Offset = "0x181F9AC", Length = "0x8")]
	[Token(Token = "0x600030A")]
	private static bool ShouldUseHDRP() { }

}

