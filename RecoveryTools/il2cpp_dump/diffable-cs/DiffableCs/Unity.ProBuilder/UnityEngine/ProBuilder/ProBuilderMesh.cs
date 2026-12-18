namespace UnityEngine.ProBuilder;

[AddComponentMenu("//ProBuilder MeshFilter")]
[DisallowMultipleComponent]
[ExcludeFromObjectFactory]
[ExcludeFromPreset]
[ExecuteInEditMode]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.probuilder@latest")]
[RequireComponent(typeof(MeshRenderer))]
[Token(Token = "0x2000052")]
public sealed class ProBuilderMesh : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000055")]
	private sealed class <>c
	{
		[Token(Token = "0x40001E7")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40001E8")]
		public static Func<Vector4, Vector2> <>9__120_0; //Field offset: 0x8
		[Token(Token = "0x40001E9")]
		public static Func<Vector4, Vector2> <>9__120_1; //Field offset: 0x10
		[Token(Token = "0x40001EA")]
		public static Func<Face, Int32> <>9__128_0; //Field offset: 0x18
		[Token(Token = "0x40001EB")]
		public static Func<Face, Int32> <>9__130_0; //Field offset: 0x20
		[Token(Token = "0x40001EC")]
		public static Func<Face, Face> <>9__173_0; //Field offset: 0x28

		[Address(RVA = "0x18175C8", Offset = "0x18175C8", Length = "0x5C")]
		[Token(Token = "0x60002C7")]
		private static <>c() { }

		[Address(RVA = "0x1817624", Offset = "0x1817624", Length = "0x8")]
		[Token(Token = "0x60002C8")]
		public <>c() { }

		[Address(RVA = "0x1817674", Offset = "0x1817674", Length = "0x5C")]
		[Token(Token = "0x60002CD")]
		internal Face <CopyFrom>b__173_0(Face x) { }

		[Address(RVA = "0x1817634", Offset = "0x1817634", Length = "0x20")]
		[Token(Token = "0x60002CB")]
		internal int <get_indexCount>b__128_0(Face x) { }

		[Address(RVA = "0x1817654", Offset = "0x1817654", Length = "0x20")]
		[Token(Token = "0x60002CC")]
		internal int <get_triangleCount>b__130_0(Face x) { }

		[Address(RVA = "0x181762C", Offset = "0x181762C", Length = "0x4")]
		[Token(Token = "0x60002C9")]
		internal Vector2 <SetUVs>b__120_0(Vector4 x) { }

		[Address(RVA = "0x1817630", Offset = "0x1817630", Length = "0x4")]
		[Token(Token = "0x60002CA")]
		internal Vector2 <SetUVs>b__120_1(Vector4 x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000056")]
	private sealed class <>c__DisplayClass176_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001ED")]
		public int i; //Field offset: 0x10

		[Address(RVA = "0x1814014", Offset = "0x1814014", Length = "0x8")]
		[Token(Token = "0x60002CE")]
		public <>c__DisplayClass176_0() { }

		[Address(RVA = "0x18176D0", Offset = "0x18176D0", Length = "0x20")]
		[Token(Token = "0x60002CF")]
		internal bool <GetUnusedTextureGroup>b__0(Face element) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000057")]
	private sealed class <>c__DisplayClass178_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001EE")]
		public int i; //Field offset: 0x10

		[Address(RVA = "0x1814118", Offset = "0x1814118", Length = "0x8")]
		[Token(Token = "0x60002D0")]
		public <>c__DisplayClass178_0() { }

		[Address(RVA = "0x18176F0", Offset = "0x18176F0", Length = "0x20")]
		[Token(Token = "0x60002D1")]
		internal bool <UnusedElementGroup>b__0(Face element) { }

	}

	[Flags]
	[Token(Token = "0x2000053")]
	private enum CacheValidState
	{
		SharedVertex = 1,
		SharedTexture = 2,
	}

	[Token(Token = "0x2000054")]
	public struct NonVersionedEditScope : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001E5")]
		private readonly ProBuilderMesh m_Mesh; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001E6")]
		private readonly ushort m_VersionIndex; //Field offset: 0x8

		[Address(RVA = "0x1811C14", Offset = "0x1811C14", Length = "0x1C")]
		[Token(Token = "0x60002C5")]
		public NonVersionedEditScope(ProBuilderMesh mesh) { }

		[Address(RVA = "0x18175A8", Offset = "0x18175A8", Length = "0x20")]
		[Token(Token = "0x60002C6")]
		public override void Dispose() { }

	}

	[Token(Token = "0x40001B3")]
	internal const HideFlags k_MeshFilterHideFlags = 10; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x40001D3")]
	private static Action<ProBuilderMesh> meshWillBeDestroyed; //Field offset: 0x0
	[Token(Token = "0x40001BA")]
	public const uint maxVertexCount = 65535; //Field offset: 0x0
	[Token(Token = "0x40001B9")]
	internal const int k_MeshFormatVersionAutoUVScaleOffset = 2; //Field offset: 0x0
	[Token(Token = "0x40001B8")]
	internal const int k_MeshFormatVersionSubmeshMaterialRefactor = 1; //Field offset: 0x0
	[Token(Token = "0x40001D0")]
	internal const ushort k_UnitializedVersionIndex = 0; //Field offset: 0x0
	[Token(Token = "0x40001B6")]
	private const int k_UVChannelCount = 4; //Field offset: 0x0
	[Token(Token = "0x40001B5")]
	private const string k_IconPath = "Packages/com.unity.probuilder/Content/Icons/EditableMesh/EditableMesh.png"; //Field offset: 0x0
	[Token(Token = "0x40001B4")]
	private const string k_HelpUrl = "https://docs.unity3d.com/Packages/com.unity.probuilder@latest"; //Field offset: 0x0
	[Token(Token = "0x40001B7")]
	internal const int k_MeshFormatVersion = 2; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x40001D4")]
	private static Action<ProBuilderMesh> meshWasInitialized; //Field offset: 0x8
	[CompilerGenerated]
	[Token(Token = "0x40001D5")]
	private static Action<ProBuilderMesh> componentWillBeDestroyed; //Field offset: 0x10
	[CompilerGenerated]
	[Token(Token = "0x40001D6")]
	private static Action<ProBuilderMesh> componentHasBeenReset; //Field offset: 0x18
	[CompilerGenerated]
	[Token(Token = "0x40001D7")]
	private static Action<ProBuilderMesh> elementSelectionChanged; //Field offset: 0x20
	[Token(Token = "0x40001D8")]
	private static HashSet<Int32> s_CachedHashSet; //Field offset: 0x28
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40001BB")]
	private int m_MeshFormatVersion; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[FormerlySerializedAs("_quads")]
	[SerializeField]
	[Token(Token = "0x40001BC")]
	private Face[] m_Faces; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[FormerlySerializedAs("_sharedIndices")]
	[FormerlySerializedAs("m_SharedVertexes")]
	[SerializeField]
	[Token(Token = "0x40001BD")]
	private SharedVertex[] m_SharedVertices; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001BE")]
	private CacheValidState m_CacheValid; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001BF")]
	private Dictionary<Int32, Int32> m_SharedVertexLookup; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[FormerlySerializedAs("_sharedIndicesUV")]
	[SerializeField]
	[Token(Token = "0x40001C0")]
	private SharedVertex[] m_SharedTextures; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001C1")]
	private Dictionary<Int32, Int32> m_SharedTextureLookup; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[FormerlySerializedAs("_vertices")]
	[SerializeField]
	[Token(Token = "0x40001C2")]
	private Vector3[] m_Positions; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[FormerlySerializedAs("_uv")]
	[SerializeField]
	[Token(Token = "0x40001C3")]
	private Vector2[] m_Textures0; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[FormerlySerializedAs("_uv3")]
	[SerializeField]
	[Token(Token = "0x40001C4")]
	private List<Vector4> m_Textures2; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[FormerlySerializedAs("_uv4")]
	[SerializeField]
	[Token(Token = "0x40001C5")]
	private List<Vector4> m_Textures3; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[FormerlySerializedAs("_tangents")]
	[SerializeField]
	[Token(Token = "0x40001C6")]
	private Vector4[] m_Tangents; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40001C7")]
	private Vector3[] m_Normals; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[FormerlySerializedAs("_colors")]
	[SerializeField]
	[Token(Token = "0x40001C8")]
	private Color[] m_Colors; //Field offset: 0x88
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40001C9")]
	private bool <userCollisions>k__BackingField; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[FormerlySerializedAs("unwrapParameters")]
	[SerializeField]
	[Token(Token = "0x40001CA")]
	private UnwrapParameters m_UnwrapParameters; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[FormerlySerializedAs("dontDestroyMeshOnDelete")]
	[SerializeField]
	[Token(Token = "0x40001CB")]
	private bool m_PreserveMeshAssetOnDestroy; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	[Token(Token = "0x40001CC")]
	internal string assetGuid; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	[Token(Token = "0x40001CD")]
	private Mesh m_Mesh; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40001CE")]
	private MeshRenderer m_MeshRenderer; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40001CF")]
	private MeshFilter m_MeshFilter; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	[Token(Token = "0x40001D1")]
	private ushort m_VersionIndex; //Field offset: 0xC8
	[FieldOffset(Offset = "0xCA")]
	[Token(Token = "0x40001D2")]
	private ushort m_InstanceVersionIndex; //Field offset: 0xCA
	[FieldOffset(Offset = "0xCC")]
	[SerializeField]
	[Token(Token = "0x40001D9")]
	private bool m_IsSelectable; //Field offset: 0xCC
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	[Token(Token = "0x40001DA")]
	private Int32[] m_SelectedFaces; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[Token(Token = "0x40001DB")]
	private Edge[] m_SelectedEdges; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[Token(Token = "0x40001DC")]
	private Int32[] m_SelectedVertices; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40001DD")]
	private bool m_SelectedCacheDirty; //Field offset: 0xE8
	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x40001DE")]
	private int m_SelectedSharedVerticesCount; //Field offset: 0xEC
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40001DF")]
	private int m_SelectedCoincidentVertexCount; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40001E0")]
	private HashSet<Int32> m_SelectedSharedVertices; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40001E1")]
	private List<Int32> m_SelectedCoincidentVertices; //Field offset: 0x100

	[Token(Token = "0x14000004")]
	internal static event Action<ProBuilderMesh> componentHasBeenReset
	{
		[Address(RVA = "0x181133C", Offset = "0x181133C", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x600026D")]
		internal add { } //Length: 244
		[Address(RVA = "0x1811430", Offset = "0x1811430", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x600026E")]
		internal remove { } //Length: 244
	}

	[Token(Token = "0x14000003")]
	internal static event Action<ProBuilderMesh> componentWillBeDestroyed
	{
		[Address(RVA = "0x1811154", Offset = "0x1811154", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x600026B")]
		internal add { } //Length: 244
		[Address(RVA = "0x1811248", Offset = "0x1811248", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x600026C")]
		internal remove { } //Length: 244
	}

	[Token(Token = "0x14000005")]
	public static event Action<ProBuilderMesh> elementSelectionChanged
	{
		[Address(RVA = "0x1811524", Offset = "0x1811524", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x600026F")]
		 add { } //Length: 244
		[Address(RVA = "0x1811618", Offset = "0x1811618", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x6000270")]
		 remove { } //Length: 244
	}

	[Token(Token = "0x14000002")]
	internal static event Action<ProBuilderMesh> meshWasInitialized
	{
		[Address(RVA = "0x1810F6C", Offset = "0x1810F6C", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x6000269")]
		internal add { } //Length: 244
		[Address(RVA = "0x1811060", Offset = "0x1811060", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x600026A")]
		internal remove { } //Length: 244
	}

	[Token(Token = "0x14000001")]
	public static event Action<ProBuilderMesh> meshWillBeDestroyed
	{
		[Address(RVA = "0x1810D8C", Offset = "0x1810D8C", Length = "0xF0")]
		[CompilerGenerated]
		[Token(Token = "0x6000267")]
		 add { } //Length: 240
		[Address(RVA = "0x1810E7C", Offset = "0x1810E7C", Length = "0xF0")]
		[CompilerGenerated]
		[Token(Token = "0x6000268")]
		 remove { } //Length: 240
	}

	[Token(Token = "0x1700005D")]
	public IList<Color> colors
	{
		[Address(RVA = "0x181004C", Offset = "0x181004C", Length = "0x80")]
		[Token(Token = "0x600024F")]
		 get { } //Length: 128
		[Address(RVA = "0x18100CC", Offset = "0x18100CC", Length = "0x198")]
		[Token(Token = "0x6000250")]
		 set { } //Length: 408
	}

	[Token(Token = "0x1700005C")]
	internal Color[] colorsInternal
	{
		[Address(RVA = "0x181003C", Offset = "0x181003C", Length = "0x8")]
		[Token(Token = "0x600024D")]
		internal get { } //Length: 8
		[Address(RVA = "0x1810044", Offset = "0x1810044", Length = "0x8")]
		[Token(Token = "0x600024E")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000066")]
	public int edgeCount
	{
		[Address(RVA = "0x1810AD4", Offset = "0x1810AD4", Length = "0x90")]
		[Token(Token = "0x6000264")]
		 get { } //Length: 144
	}

	[Token(Token = "0x17000064")]
	public int faceCount
	{
		[Address(RVA = "0x180CF1C", Offset = "0x180CF1C", Length = "0x18")]
		[Token(Token = "0x6000262")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000052")]
	public IList<Face> faces
	{
		[Address(RVA = "0x180E80C", Offset = "0x180E80C", Length = "0x7C")]
		[Token(Token = "0x6000232")]
		 get { } //Length: 124
		[Address(RVA = "0x180E888", Offset = "0x180E888", Length = "0xA0")]
		[Token(Token = "0x6000233")]
		 set { } //Length: 160
	}

	[Token(Token = "0x17000051")]
	internal Face[] facesInternal
	{
		[Address(RVA = "0x180E7FC", Offset = "0x180E7FC", Length = "0x8")]
		[Token(Token = "0x6000230")]
		internal get { } //Length: 8
		[Address(RVA = "0x180E804", Offset = "0x180E804", Length = "0x8")]
		[Token(Token = "0x6000231")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700004D")]
	internal MeshFilter filter
	{
		[Address(RVA = "0x180E72C", Offset = "0x180E72C", Length = "0xB0")]
		[Token(Token = "0x600022A")]
		internal get { } //Length: 176
	}

	[Obsolete("InstanceID is not used to track mesh references as of 2023/04/12")]
	[Token(Token = "0x1700006A")]
	internal int id
	{
		[Address(RVA = "0x1811714", Offset = "0x1811714", Length = "0x18")]
		[Token(Token = "0x6000273")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000067")]
	public int indexCount
	{
		[Address(RVA = "0x1810B64", Offset = "0x1810B64", Length = "0x10C")]
		[Token(Token = "0x6000265")]
		 get { } //Length: 268
	}

	[Token(Token = "0x17000069")]
	internal Mesh mesh
	{
		[Address(RVA = "0x180BB34", Offset = "0x180BB34", Length = "0xBC")]
		[Token(Token = "0x6000271")]
		internal get { } //Length: 188
		[Address(RVA = "0x181170C", Offset = "0x181170C", Length = "0x8")]
		[Token(Token = "0x6000272")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700006C")]
	internal int meshFormatVersion
	{
		[Address(RVA = "0x18117E8", Offset = "0x18117E8", Length = "0x8")]
		[Token(Token = "0x6000275")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700006B")]
	public MeshSyncState meshSyncState
	{
		[Address(RVA = "0x181172C", Offset = "0x181172C", Length = "0xBC")]
		[Token(Token = "0x6000274")]
		 get { } //Length: 188
	}

	[Token(Token = "0x1700004F")]
	internal ushort nonSerializedVersionIndex
	{
		[Address(RVA = "0x180E7E4", Offset = "0x180E7E4", Length = "0x8")]
		[Token(Token = "0x600022C")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700005A")]
	public IList<Vector3> normals
	{
		[Address(RVA = "0x180FFAC", Offset = "0x180FFAC", Length = "0x80")]
		[Token(Token = "0x6000249")]
		 get { } //Length: 128
	}

	[Token(Token = "0x1700005B")]
	internal Vector3[] normalsInternal
	{
		[Address(RVA = "0x181002C", Offset = "0x181002C", Length = "0x8")]
		[Token(Token = "0x600024A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1810034", Offset = "0x1810034", Length = "0x8")]
		[Token(Token = "0x600024B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000059")]
	public IList<Vector3> positions
	{
		[Address(RVA = "0x180F25C", Offset = "0x180F25C", Length = "0x7C")]
		[Token(Token = "0x6000244")]
		 get { } //Length: 124
		[Address(RVA = "0x180F2D8", Offset = "0x180F2D8", Length = "0xA0")]
		[Token(Token = "0x6000245")]
		 set { } //Length: 160
	}

	[Token(Token = "0x17000058")]
	internal Vector3[] positionsInternal
	{
		[Address(RVA = "0x180F24C", Offset = "0x180F24C", Length = "0x8")]
		[Token(Token = "0x6000242")]
		internal get { } //Length: 8
		[Address(RVA = "0x180F254", Offset = "0x180F254", Length = "0x8")]
		[Token(Token = "0x6000243")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000050")]
	public bool preserveMeshAssetOnDestroy
	{
		[Address(RVA = "0x180E7EC", Offset = "0x180E7EC", Length = "0x8")]
		[Token(Token = "0x600022D")]
		 get { } //Length: 8
		[Address(RVA = "0x180E7F4", Offset = "0x180E7F4", Length = "0x8")]
		[Token(Token = "0x600022E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004C")]
	internal MeshRenderer renderer
	{
		[Address(RVA = "0x180B964", Offset = "0x180B964", Length = "0x70")]
		[Token(Token = "0x6000229")]
		internal get { } //Length: 112
	}

	[Token(Token = "0x1700006D")]
	public bool selectable
	{
		[Address(RVA = "0x1816498", Offset = "0x1816498", Length = "0x8")]
		[Token(Token = "0x600029F")]
		 get { } //Length: 8
		[Address(RVA = "0x18164A0", Offset = "0x18164A0", Length = "0x8")]
		[Token(Token = "0x60002A0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000072")]
	internal int selectedCoincidentVertexCount
	{
		[Address(RVA = "0x1816820", Offset = "0x1816820", Length = "0x18")]
		[Token(Token = "0x60002A5")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000074")]
	internal IEnumerable<Int32> selectedCoincidentVertices
	{
		[Address(RVA = "0x1816850", Offset = "0x1816850", Length = "0x18")]
		[Token(Token = "0x60002A7")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000070")]
	public int selectedEdgeCount
	{
		[Address(RVA = "0x18164D8", Offset = "0x18164D8", Length = "0x18")]
		[Token(Token = "0x60002A3")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000077")]
	public ReadOnlyCollection<Edge> selectedEdges
	{
		[Address(RVA = "0x1816A28", Offset = "0x1816A28", Length = "0x7C")]
		[Token(Token = "0x60002AC")]
		 get { } //Length: 124
	}

	[Token(Token = "0x1700007A")]
	internal Edge[] selectedEdgesInternal
	{
		[Address(RVA = "0x1816B80", Offset = "0x1816B80", Length = "0x8")]
		[Token(Token = "0x60002B1")]
		internal get { } //Length: 8
		[Address(RVA = "0x1816B88", Offset = "0x1816B88", Length = "0x8")]
		[Token(Token = "0x60002B2")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700006E")]
	public int selectedFaceCount
	{
		[Address(RVA = "0x18164A8", Offset = "0x18164A8", Length = "0x18")]
		[Token(Token = "0x60002A1")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000075")]
	public ReadOnlyCollection<Int32> selectedFaceIndexes
	{
		[Address(RVA = "0x1816930", Offset = "0x1816930", Length = "0x7C")]
		[Token(Token = "0x60002AA")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000079")]
	internal Int32[] selectedFaceIndicesInternal
	{
		[Address(RVA = "0x1816B70", Offset = "0x1816B70", Length = "0x8")]
		[Token(Token = "0x60002AF")]
		internal get { } //Length: 8
		[Address(RVA = "0x1816B78", Offset = "0x1816B78", Length = "0x8")]
		[Token(Token = "0x60002B0")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000078")]
	internal Face[] selectedFacesInternal
	{
		[Address(RVA = "0x1816AA4", Offset = "0x1816AA4", Length = "0x4")]
		[Token(Token = "0x60002AD")]
		internal get { } //Length: 4
		[Address(RVA = "0x1816AA8", Offset = "0x1816AA8", Length = "0xC8")]
		[Token(Token = "0x60002AE")]
		internal set { } //Length: 200
	}

	[Token(Token = "0x1700007B")]
	internal Int32[] selectedIndexesInternal
	{
		[Address(RVA = "0x1816B90", Offset = "0x1816B90", Length = "0x8")]
		[Token(Token = "0x60002B3")]
		internal get { } //Length: 8
		[Address(RVA = "0x1816B98", Offset = "0x1816B98", Length = "0x8")]
		[Token(Token = "0x60002B4")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000073")]
	internal IEnumerable<Int32> selectedSharedVertices
	{
		[Address(RVA = "0x1816838", Offset = "0x1816838", Length = "0x18")]
		[Token(Token = "0x60002A6")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000071")]
	internal int selectedSharedVerticesCount
	{
		[Address(RVA = "0x18164F0", Offset = "0x18164F0", Length = "0x18")]
		[Token(Token = "0x60002A4")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x1700006F")]
	public int selectedVertexCount
	{
		[Address(RVA = "0x18164C0", Offset = "0x18164C0", Length = "0x18")]
		[Token(Token = "0x60002A2")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000076")]
	public ReadOnlyCollection<Int32> selectedVertices
	{
		[Address(RVA = "0x18169AC", Offset = "0x18169AC", Length = "0x7C")]
		[Token(Token = "0x60002AB")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000057")]
	internal Dictionary<Int32, Int32> sharedTextureLookup
	{
		[Address(RVA = "0x180F140", Offset = "0x180F140", Length = "0x98")]
		[Token(Token = "0x6000240")]
		internal get { } //Length: 152
	}

	[Token(Token = "0x17000056")]
	internal SharedVertex[] sharedTextures
	{
		[Address(RVA = "0x180F130", Offset = "0x180F130", Length = "0x8")]
		[Token(Token = "0x600023E")]
		internal get { } //Length: 8
		[Address(RVA = "0x180F138", Offset = "0x180F138", Length = "0x8")]
		[Token(Token = "0x600023F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000055")]
	internal Dictionary<Int32, Int32> sharedVertexLookup
	{
		[Address(RVA = "0x180F020", Offset = "0x180F020", Length = "0x9C")]
		[Token(Token = "0x600023C")]
		internal get { } //Length: 156
	}

	[Token(Token = "0x17000054")]
	public IList<SharedVertex> sharedVertices
	{
		[Address(RVA = "0x180ED88", Offset = "0x180ED88", Length = "0x7C")]
		[Token(Token = "0x600023A")]
		 get { } //Length: 124
		[Address(RVA = "0x180EE04", Offset = "0x180EE04", Length = "0x21C")]
		[Token(Token = "0x600023B")]
		 set { } //Length: 540
	}

	[Token(Token = "0x17000053")]
	internal SharedVertex[] sharedVerticesInternal
	{
		[Address(RVA = "0x180ED78", Offset = "0x180ED78", Length = "0x8")]
		[Token(Token = "0x6000238")]
		internal get { } //Length: 8
		[Address(RVA = "0x180ED80", Offset = "0x180ED80", Length = "0x8")]
		[Token(Token = "0x6000239")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700005E")]
	public IList<Vector4> tangents
	{
		[Address(RVA = "0x1810314", Offset = "0x1810314", Length = "0x98")]
		[Token(Token = "0x6000252")]
		 get { } //Length: 152
		[Address(RVA = "0x18103AC", Offset = "0x18103AC", Length = "0x13C")]
		[Token(Token = "0x6000253")]
		 set { } //Length: 316
	}

	[Token(Token = "0x1700005F")]
	internal Vector4[] tangentsInternal
	{
		[Address(RVA = "0x18104E8", Offset = "0x18104E8", Length = "0x8")]
		[Token(Token = "0x6000254")]
		internal get { } //Length: 8
		[Address(RVA = "0x18104F0", Offset = "0x18104F0", Length = "0x8")]
		[Token(Token = "0x6000255")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000063")]
	public IList<Vector2> textures
	{
		[Address(RVA = "0x1810528", Offset = "0x1810528", Length = "0x80")]
		[Token(Token = "0x600025D")]
		 get { } //Length: 128
		[Address(RVA = "0x18105A8", Offset = "0x18105A8", Length = "0x128")]
		[Token(Token = "0x600025E")]
		 set { } //Length: 296
	}

	[Token(Token = "0x17000061")]
	internal List<Vector4> textures2Internal
	{
		[Address(RVA = "0x1810508", Offset = "0x1810508", Length = "0x8")]
		[Token(Token = "0x6000259")]
		internal get { } //Length: 8
		[Address(RVA = "0x1810510", Offset = "0x1810510", Length = "0x8")]
		[Token(Token = "0x600025A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000062")]
	internal List<Vector4> textures3Internal
	{
		[Address(RVA = "0x1810518", Offset = "0x1810518", Length = "0x8")]
		[Token(Token = "0x600025B")]
		internal get { } //Length: 8
		[Address(RVA = "0x1810520", Offset = "0x1810520", Length = "0x8")]
		[Token(Token = "0x600025C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000060")]
	internal Vector2[] texturesInternal
	{
		[Address(RVA = "0x18104F8", Offset = "0x18104F8", Length = "0x8")]
		[Token(Token = "0x6000257")]
		internal get { } //Length: 8
		[Address(RVA = "0x1810500", Offset = "0x1810500", Length = "0x8")]
		[Token(Token = "0x6000258")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000068")]
	public int triangleCount
	{
		[Address(RVA = "0x1810C70", Offset = "0x1810C70", Length = "0x11C")]
		[Token(Token = "0x6000266")]
		 get { } //Length: 284
	}

	[Token(Token = "0x1700004B")]
	public UnwrapParameters unwrapParameters
	{
		[Address(RVA = "0x180E71C", Offset = "0x180E71C", Length = "0x8")]
		[Token(Token = "0x6000227")]
		 get { } //Length: 8
		[Address(RVA = "0x180E724", Offset = "0x180E724", Length = "0x8")]
		[Token(Token = "0x6000228")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004A")]
	public bool userCollisions
	{
		[Address(RVA = "0x180E70C", Offset = "0x180E70C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000225")]
		 get { } //Length: 8
		[Address(RVA = "0x180E714", Offset = "0x180E714", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000226")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004E")]
	internal ushort versionIndex
	{
		[Address(RVA = "0x180E7DC", Offset = "0x180E7DC", Length = "0x8")]
		[Token(Token = "0x600022B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000065")]
	public int vertexCount
	{
		[Address(RVA = "0x180AF68", Offset = "0x180AF68", Length = "0x18")]
		[Token(Token = "0x6000263")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x18173FC", Offset = "0x18173FC", Length = "0x8C")]
	[Token(Token = "0x60002C0")]
	private static ProBuilderMesh() { }

	[Address(RVA = "0x18172C4", Offset = "0x18172C4", Length = "0x138")]
	[Token(Token = "0x60002BF")]
	public ProBuilderMesh() { }

	[Address(RVA = "0x1817488", Offset = "0x1817488", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x60002C1")]
	private int <set_selectedFacesInternal>b__233_0(Face x) { }

	[Address(RVA = "0x18174E0", Offset = "0x18174E0", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x60002C2")]
	private int <SetSelectedFaces>b__247_0(Face x) { }

	[Address(RVA = "0x1817538", Offset = "0x1817538", Length = "0x38")]
	[CompilerGenerated]
	[Token(Token = "0x60002C3")]
	private IEnumerable<Int32> <SetSelectedFaces>b__248_0(int x) { }

	[Address(RVA = "0x1817570", Offset = "0x1817570", Length = "0x38")]
	[CompilerGenerated]
	[Token(Token = "0x60002C4")]
	private IEnumerable<Edge> <SetSelectedFaces>b__248_1(int x) { }

	[Address(RVA = "0x181133C", Offset = "0x181133C", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x600026D")]
	internal static void add_componentHasBeenReset(Action<ProBuilderMesh> value) { }

	[Address(RVA = "0x1811154", Offset = "0x1811154", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x600026B")]
	internal static void add_componentWillBeDestroyed(Action<ProBuilderMesh> value) { }

	[Address(RVA = "0x1811524", Offset = "0x1811524", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x600026F")]
	public static void add_elementSelectionChanged(Action<ProBuilderMesh> value) { }

	[Address(RVA = "0x1810F6C", Offset = "0x1810F6C", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x6000269")]
	internal static void add_meshWasInitialized(Action<ProBuilderMesh> value) { }

	[Address(RVA = "0x1810D8C", Offset = "0x1810D8C", Length = "0xF0")]
	[CompilerGenerated]
	[Token(Token = "0x6000267")]
	public static void add_meshWillBeDestroyed(Action<ProBuilderMesh> value) { }

	[Address(RVA = "0x18163EC", Offset = "0x18163EC", Length = "0xAC")]
	[Token(Token = "0x600029E")]
	internal void AddSharedVertex(SharedVertex vertex) { }

	[Address(RVA = "0x1816CB0", Offset = "0x1816CB0", Length = "0x70")]
	[Token(Token = "0x60002B8")]
	internal void AddToFaceSelection(int index) { }

	[Address(RVA = "0x181635C", Offset = "0x181635C", Length = "0x90")]
	[Token(Token = "0x600029D")]
	internal void AddToSharedVertex(int sharedVertexHandle, int vertex) { }

	[Address(RVA = "0x18117F0", Offset = "0x18117F0", Length = "0x164")]
	[Token(Token = "0x6000276")]
	private void Awake() { }

	[Address(RVA = "0x1816508", Offset = "0x1816508", Length = "0x318")]
	[Token(Token = "0x60002A8")]
	private void CacheSelection() { }

	[Address(RVA = "0x180FE64", Offset = "0x180FE64", Length = "0x128")]
	[Token(Token = "0x600027B")]
	public void Clear() { }

	[Address(RVA = "0x1811B78", Offset = "0x1811B78", Length = "0x9C")]
	[Token(Token = "0x60002BE")]
	public void ClearSelection() { }

	[Address(RVA = "0x18135F4", Offset = "0x18135F4", Length = "0x2E0")]
	[Token(Token = "0x6000287")]
	public void CopyFrom(ProBuilderMesh other) { }

	[Address(RVA = "0x18122A4", Offset = "0x18122A4", Length = "0x90")]
	[Token(Token = "0x600027E")]
	public static ProBuilderMesh Create() { }

	[Address(RVA = "0x1812334", Offset = "0x1812334", Length = "0xD0")]
	[Token(Token = "0x600027F")]
	public static ProBuilderMesh Create(IEnumerable<Vector3> positions, IEnumerable<Face> faces) { }

	[Address(RVA = "0x1812514", Offset = "0x1812514", Length = "0x198")]
	[Token(Token = "0x6000280")]
	public static ProBuilderMesh Create(IList<Vertex> vertices, IList<Face> faces, IList<SharedVertex> sharedVertices = null, IList<SharedVertex> sharedTextures = null, IList<Material> materials = null) { }

	[Address(RVA = "0x1811F98", Offset = "0x1811F98", Length = "0x118")]
	[Token(Token = "0x600027D")]
	internal static ProBuilderMesh CreateInstanceWithPoints(Vector3[] positions) { }

	[Address(RVA = "0x1811E74", Offset = "0x1811E74", Length = "0x124")]
	[Token(Token = "0x6000279")]
	internal void DestroyUnityMesh() { }

	[Address(RVA = "0x1811A78", Offset = "0x1811A78", Length = "0x100")]
	[Token(Token = "0x6000289")]
	internal void EnsureMeshColliderIsAssigned() { }

	[Address(RVA = "0x1811954", Offset = "0x1811954", Length = "0x124")]
	[Token(Token = "0x600027C")]
	internal void EnsureMeshFilterIsAssigned() { }

	[Address(RVA = "0x18133F0", Offset = "0x18133F0", Length = "0x48")]
	[Token(Token = "0x6000285")]
	private void FinalizeToMesh(bool usedInParticleSystem) { }

	[Address(RVA = "0x18120B0", Offset = "0x18120B0", Length = "0x1F4")]
	[Token(Token = "0x6000281")]
	internal void GeometryWithPoints(Vector3[] points) { }

	[Address(RVA = "0x181004C", Offset = "0x181004C", Length = "0x80")]
	[Token(Token = "0x600024F")]
	public IList<Color> get_colors() { }

	[Address(RVA = "0x181003C", Offset = "0x181003C", Length = "0x8")]
	[Token(Token = "0x600024D")]
	internal Color[] get_colorsInternal() { }

	[Address(RVA = "0x1810AD4", Offset = "0x1810AD4", Length = "0x90")]
	[Token(Token = "0x6000264")]
	public int get_edgeCount() { }

	[Address(RVA = "0x180CF1C", Offset = "0x180CF1C", Length = "0x18")]
	[Token(Token = "0x6000262")]
	public int get_faceCount() { }

	[Address(RVA = "0x180E80C", Offset = "0x180E80C", Length = "0x7C")]
	[Token(Token = "0x6000232")]
	public IList<Face> get_faces() { }

	[Address(RVA = "0x180E7FC", Offset = "0x180E7FC", Length = "0x8")]
	[Token(Token = "0x6000230")]
	internal Face[] get_facesInternal() { }

	[Address(RVA = "0x180E72C", Offset = "0x180E72C", Length = "0xB0")]
	[Token(Token = "0x600022A")]
	internal MeshFilter get_filter() { }

	[Address(RVA = "0x1811714", Offset = "0x1811714", Length = "0x18")]
	[Token(Token = "0x6000273")]
	internal int get_id() { }

	[Address(RVA = "0x1810B64", Offset = "0x1810B64", Length = "0x10C")]
	[Token(Token = "0x6000265")]
	public int get_indexCount() { }

	[Address(RVA = "0x180BB34", Offset = "0x180BB34", Length = "0xBC")]
	[Token(Token = "0x6000271")]
	internal Mesh get_mesh() { }

	[Address(RVA = "0x18117E8", Offset = "0x18117E8", Length = "0x8")]
	[Token(Token = "0x6000275")]
	internal int get_meshFormatVersion() { }

	[Address(RVA = "0x181172C", Offset = "0x181172C", Length = "0xBC")]
	[Token(Token = "0x6000274")]
	public MeshSyncState get_meshSyncState() { }

	[Address(RVA = "0x180E7E4", Offset = "0x180E7E4", Length = "0x8")]
	[Token(Token = "0x600022C")]
	internal ushort get_nonSerializedVersionIndex() { }

	[Address(RVA = "0x180FFAC", Offset = "0x180FFAC", Length = "0x80")]
	[Token(Token = "0x6000249")]
	public IList<Vector3> get_normals() { }

	[Address(RVA = "0x181002C", Offset = "0x181002C", Length = "0x8")]
	[Token(Token = "0x600024A")]
	internal Vector3[] get_normalsInternal() { }

	[Address(RVA = "0x180F25C", Offset = "0x180F25C", Length = "0x7C")]
	[Token(Token = "0x6000244")]
	public IList<Vector3> get_positions() { }

	[Address(RVA = "0x180F24C", Offset = "0x180F24C", Length = "0x8")]
	[Token(Token = "0x6000242")]
	internal Vector3[] get_positionsInternal() { }

	[Address(RVA = "0x180E7EC", Offset = "0x180E7EC", Length = "0x8")]
	[Token(Token = "0x600022D")]
	public bool get_preserveMeshAssetOnDestroy() { }

	[Address(RVA = "0x180B964", Offset = "0x180B964", Length = "0x70")]
	[Token(Token = "0x6000229")]
	internal MeshRenderer get_renderer() { }

	[Address(RVA = "0x1816498", Offset = "0x1816498", Length = "0x8")]
	[Token(Token = "0x600029F")]
	public bool get_selectable() { }

	[Address(RVA = "0x1816820", Offset = "0x1816820", Length = "0x18")]
	[Token(Token = "0x60002A5")]
	internal int get_selectedCoincidentVertexCount() { }

	[Address(RVA = "0x1816850", Offset = "0x1816850", Length = "0x18")]
	[Token(Token = "0x60002A7")]
	internal IEnumerable<Int32> get_selectedCoincidentVertices() { }

	[Address(RVA = "0x18164D8", Offset = "0x18164D8", Length = "0x18")]
	[Token(Token = "0x60002A3")]
	public int get_selectedEdgeCount() { }

	[Address(RVA = "0x1816A28", Offset = "0x1816A28", Length = "0x7C")]
	[Token(Token = "0x60002AC")]
	public ReadOnlyCollection<Edge> get_selectedEdges() { }

	[Address(RVA = "0x1816B80", Offset = "0x1816B80", Length = "0x8")]
	[Token(Token = "0x60002B1")]
	internal Edge[] get_selectedEdgesInternal() { }

	[Address(RVA = "0x18164A8", Offset = "0x18164A8", Length = "0x18")]
	[Token(Token = "0x60002A1")]
	public int get_selectedFaceCount() { }

	[Address(RVA = "0x1816930", Offset = "0x1816930", Length = "0x7C")]
	[Token(Token = "0x60002AA")]
	public ReadOnlyCollection<Int32> get_selectedFaceIndexes() { }

	[Address(RVA = "0x1816B70", Offset = "0x1816B70", Length = "0x8")]
	[Token(Token = "0x60002AF")]
	internal Int32[] get_selectedFaceIndicesInternal() { }

	[Address(RVA = "0x1816AA4", Offset = "0x1816AA4", Length = "0x4")]
	[Token(Token = "0x60002AD")]
	internal Face[] get_selectedFacesInternal() { }

	[Address(RVA = "0x1816B90", Offset = "0x1816B90", Length = "0x8")]
	[Token(Token = "0x60002B3")]
	internal Int32[] get_selectedIndexesInternal() { }

	[Address(RVA = "0x1816838", Offset = "0x1816838", Length = "0x18")]
	[Token(Token = "0x60002A6")]
	internal IEnumerable<Int32> get_selectedSharedVertices() { }

	[Address(RVA = "0x18164F0", Offset = "0x18164F0", Length = "0x18")]
	[Token(Token = "0x60002A4")]
	internal int get_selectedSharedVerticesCount() { }

	[Address(RVA = "0x18164C0", Offset = "0x18164C0", Length = "0x18")]
	[Token(Token = "0x60002A2")]
	public int get_selectedVertexCount() { }

	[Address(RVA = "0x18169AC", Offset = "0x18169AC", Length = "0x7C")]
	[Token(Token = "0x60002AB")]
	public ReadOnlyCollection<Int32> get_selectedVertices() { }

	[Address(RVA = "0x180F140", Offset = "0x180F140", Length = "0x98")]
	[Token(Token = "0x6000240")]
	internal Dictionary<Int32, Int32> get_sharedTextureLookup() { }

	[Address(RVA = "0x180F130", Offset = "0x180F130", Length = "0x8")]
	[Token(Token = "0x600023E")]
	internal SharedVertex[] get_sharedTextures() { }

	[Address(RVA = "0x180F020", Offset = "0x180F020", Length = "0x9C")]
	[Token(Token = "0x600023C")]
	internal Dictionary<Int32, Int32> get_sharedVertexLookup() { }

	[Address(RVA = "0x180ED88", Offset = "0x180ED88", Length = "0x7C")]
	[Token(Token = "0x600023A")]
	public IList<SharedVertex> get_sharedVertices() { }

	[Address(RVA = "0x180ED78", Offset = "0x180ED78", Length = "0x8")]
	[Token(Token = "0x6000238")]
	internal SharedVertex[] get_sharedVerticesInternal() { }

	[Address(RVA = "0x1810314", Offset = "0x1810314", Length = "0x98")]
	[Token(Token = "0x6000252")]
	public IList<Vector4> get_tangents() { }

	[Address(RVA = "0x18104E8", Offset = "0x18104E8", Length = "0x8")]
	[Token(Token = "0x6000254")]
	internal Vector4[] get_tangentsInternal() { }

	[Address(RVA = "0x1810528", Offset = "0x1810528", Length = "0x80")]
	[Token(Token = "0x600025D")]
	public IList<Vector2> get_textures() { }

	[Address(RVA = "0x1810508", Offset = "0x1810508", Length = "0x8")]
	[Token(Token = "0x6000259")]
	internal List<Vector4> get_textures2Internal() { }

	[Address(RVA = "0x1810518", Offset = "0x1810518", Length = "0x8")]
	[Token(Token = "0x600025B")]
	internal List<Vector4> get_textures3Internal() { }

	[Address(RVA = "0x18104F8", Offset = "0x18104F8", Length = "0x8")]
	[Token(Token = "0x6000257")]
	internal Vector2[] get_texturesInternal() { }

	[Address(RVA = "0x1810C70", Offset = "0x1810C70", Length = "0x11C")]
	[Token(Token = "0x6000266")]
	public int get_triangleCount() { }

	[Address(RVA = "0x180E71C", Offset = "0x180E71C", Length = "0x8")]
	[Token(Token = "0x6000227")]
	public UnwrapParameters get_unwrapParameters() { }

	[Address(RVA = "0x180E70C", Offset = "0x180E70C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000225")]
	public bool get_userCollisions() { }

	[Address(RVA = "0x180E7DC", Offset = "0x180E7DC", Length = "0x8")]
	[Token(Token = "0x600022B")]
	internal ushort get_versionIndex() { }

	[Address(RVA = "0x180AF68", Offset = "0x180AF68", Length = "0x18")]
	[Token(Token = "0x6000263")]
	public int get_vertexCount() { }

	[Address(RVA = "0x1816BF8", Offset = "0x1816BF8", Length = "0x84")]
	[Token(Token = "0x60002B6")]
	internal Edge GetActiveEdge() { }

	[Address(RVA = "0x1816BA0", Offset = "0x1816BA0", Length = "0x58")]
	[Token(Token = "0x60002B5")]
	internal Face GetActiveFace() { }

	[Address(RVA = "0x1816C7C", Offset = "0x1816C7C", Length = "0x34")]
	[Token(Token = "0x60002B7")]
	internal int GetActiveVertex() { }

	[Address(RVA = "0x1814F10", Offset = "0x1814F10", Length = "0xCC")]
	[Token(Token = "0x6000296")]
	public List<Int32> GetCoincidentVertices(IEnumerable<Int32> vertices) { }

	[Address(RVA = "0x18154F0", Offset = "0x18154F0", Length = "0x5CC")]
	[Token(Token = "0x6000297")]
	public void GetCoincidentVertices(IEnumerable<Face> faces, List<Int32> coincident) { }

	[Address(RVA = "0x1815ABC", Offset = "0x1815ABC", Length = "0x614")]
	[Token(Token = "0x6000298")]
	public void GetCoincidentVertices(IEnumerable<Edge> edges, List<Int32> coincident) { }

	[Address(RVA = "0x1814FDC", Offset = "0x1814FDC", Length = "0x514")]
	[Token(Token = "0x6000299")]
	public void GetCoincidentVertices(IEnumerable<Int32> vertices, List<Int32> coincident) { }

	[Address(RVA = "0x18160D0", Offset = "0x18160D0", Length = "0x18C")]
	[Token(Token = "0x600029A")]
	public void GetCoincidentVertices(int vertex, List<Int32> coincident) { }

	[Address(RVA = "0x1810264", Offset = "0x1810264", Length = "0xB0")]
	[Token(Token = "0x6000251")]
	public Color[] GetColors() { }

	[Address(RVA = "0x180A68C", Offset = "0x180A68C", Length = "0x88")]
	[Token(Token = "0x600024C")]
	public Vector3[] GetNormals() { }

	[Address(RVA = "0x1816868", Offset = "0x1816868", Length = "0xC8")]
	[Token(Token = "0x60002A9")]
	public Face[] GetSelectedFaces() { }

	[Address(RVA = "0x1814A48", Offset = "0x1814A48", Length = "0x164")]
	[Token(Token = "0x6000294")]
	internal int GetSharedVertexHandle(int vertex) { }

	[Address(RVA = "0x1814BAC", Offset = "0x1814BAC", Length = "0x364")]
	[Token(Token = "0x6000295")]
	internal HashSet<Int32> GetSharedVertexHandles(IEnumerable<Int32> vertices) { }

	[Address(RVA = "0x180A714", Offset = "0x180A714", Length = "0x88")]
	[Token(Token = "0x6000256")]
	public Vector4[] GetTangents() { }

	[Address(RVA = "0x1813F24", Offset = "0x1813F24", Length = "0xF0")]
	[Token(Token = "0x600028A")]
	internal int GetUnusedTextureGroup(int i = 1) { }

	[Address(RVA = "0x18106D0", Offset = "0x18106D0", Length = "0x124")]
	[Token(Token = "0x6000260")]
	internal ReadOnlyCollection<Vector2> GetUVs(int channel) { }

	[Address(RVA = "0x180A3B4", Offset = "0x180A3B4", Length = "0x2D8")]
	[Token(Token = "0x600025F")]
	public void GetUVs(int channel, List<Vector4> uvs) { }

	[Address(RVA = "0x180AFBC", Offset = "0x180AFBC", Length = "0x630")]
	[Token(Token = "0x6000246")]
	public Vertex[] GetVertices(IList<Int32> indexes = null) { }

	[Address(RVA = "0x180F378", Offset = "0x180F378", Length = "0x824")]
	[Token(Token = "0x6000247")]
	internal void GetVerticesInList(IList<Vertex> vertices) { }

	[Address(RVA = "0x180A1D4", Offset = "0x180A1D4", Length = "0x1E0")]
	[Token(Token = "0x600022F")]
	public bool HasArrays(MeshArrays channels) { }

	[Address(RVA = "0x180FF8C", Offset = "0x180FF8C", Length = "0x20")]
	[Token(Token = "0x600027A")]
	private void IncrementVersionIndex() { }

	[Address(RVA = "0x180ED4C", Offset = "0x180ED4C", Length = "0x2C")]
	[Token(Token = "0x6000237")]
	internal void InvalidateCaches() { }

	[Address(RVA = "0x180EA78", Offset = "0x180EA78", Length = "0x2D4")]
	[Token(Token = "0x6000236")]
	internal void InvalidateFaces() { }

	[Address(RVA = "0x180E9D0", Offset = "0x180E9D0", Length = "0xA8")]
	[Token(Token = "0x6000235")]
	internal void InvalidateSharedTextureLookup() { }

	[Address(RVA = "0x180E928", Offset = "0x180E928", Length = "0xA8")]
	[Token(Token = "0x6000234")]
	internal void InvalidateSharedVertexLookup() { }

	[Address(RVA = "0x181401C", Offset = "0x181401C", Length = "0xC")]
	[Token(Token = "0x600028B")]
	private static bool IsValidTextureGroup(int group) { }

	[Address(RVA = "0x1813438", Offset = "0x1813438", Length = "0x1BC")]
	[Token(Token = "0x6000286")]
	public void MakeUnique() { }

	[Address(RVA = "0x1811CF0", Offset = "0x1811CF0", Length = "0x184")]
	[Token(Token = "0x6000278")]
	private void OnDestroy() { }

	[Address(RVA = "0x180AF80", Offset = "0x180AF80", Length = "0x20")]
	[Token(Token = "0x6000283")]
	internal void Rebuild() { }

	[Address(RVA = "0x1812404", Offset = "0x1812404", Length = "0x110")]
	[Token(Token = "0x6000282")]
	public void RebuildWithPositionsAndFaces(IEnumerable<Vector3> vertices, IEnumerable<Face> faces) { }

	[Address(RVA = "0x18132E0", Offset = "0x18132E0", Length = "0x110")]
	[Token(Token = "0x6000288")]
	public void Refresh(RefreshMask mask = 31) { }

	[Address(RVA = "0x1813E14", Offset = "0x1813E14", Length = "0x30")]
	[Token(Token = "0x600028F")]
	private void RefreshColors() { }

	[Address(RVA = "0x1813E44", Offset = "0x1813E44", Length = "0x70")]
	[Token(Token = "0x6000292")]
	private void RefreshNormals() { }

	[Address(RVA = "0x1813EB4", Offset = "0x1813EB4", Length = "0x70")]
	[Token(Token = "0x6000293")]
	private void RefreshTangents() { }

	[Address(RVA = "0x18138D4", Offset = "0x18138D4", Length = "0x540")]
	[Token(Token = "0x600028D")]
	public void RefreshUV(IEnumerable<Face> facesToRefresh) { }

	[Address(RVA = "0x1811430", Offset = "0x1811430", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x600026E")]
	internal static void remove_componentHasBeenReset(Action<ProBuilderMesh> value) { }

	[Address(RVA = "0x1811248", Offset = "0x1811248", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x600026C")]
	internal static void remove_componentWillBeDestroyed(Action<ProBuilderMesh> value) { }

	[Address(RVA = "0x1811618", Offset = "0x1811618", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x6000270")]
	public static void remove_elementSelectionChanged(Action<ProBuilderMesh> value) { }

	[Address(RVA = "0x1811060", Offset = "0x1811060", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x600026A")]
	internal static void remove_meshWasInitialized(Action<ProBuilderMesh> value) { }

	[Address(RVA = "0x1810E7C", Offset = "0x1810E7C", Length = "0xF0")]
	[CompilerGenerated]
	[Token(Token = "0x6000268")]
	public static void remove_meshWillBeDestroyed(Action<ProBuilderMesh> value) { }

	[Address(RVA = "0x1817260", Offset = "0x1817260", Length = "0x64")]
	[Token(Token = "0x60002BD")]
	internal void RemoveFromFaceSelectionAtIndex(int index) { }

	[Address(RVA = "0x1811C30", Offset = "0x1811C30", Length = "0xC0")]
	[Token(Token = "0x6000277")]
	private void Reset() { }

	[Address(RVA = "0x18100CC", Offset = "0x18100CC", Length = "0x198")]
	[Token(Token = "0x6000250")]
	public void set_colors(IList<Color> value) { }

	[Address(RVA = "0x1810044", Offset = "0x1810044", Length = "0x8")]
	[Token(Token = "0x600024E")]
	internal void set_colorsInternal(Color[] value) { }

	[Address(RVA = "0x180E888", Offset = "0x180E888", Length = "0xA0")]
	[Token(Token = "0x6000233")]
	public void set_faces(IList<Face> value) { }

	[Address(RVA = "0x180E804", Offset = "0x180E804", Length = "0x8")]
	[Token(Token = "0x6000231")]
	internal void set_facesInternal(Face[] value) { }

	[Address(RVA = "0x181170C", Offset = "0x181170C", Length = "0x8")]
	[Token(Token = "0x6000272")]
	internal void set_mesh(Mesh value) { }

	[Address(RVA = "0x1810034", Offset = "0x1810034", Length = "0x8")]
	[Token(Token = "0x600024B")]
	internal void set_normalsInternal(Vector3[] value) { }

	[Address(RVA = "0x180F2D8", Offset = "0x180F2D8", Length = "0xA0")]
	[Token(Token = "0x6000245")]
	public void set_positions(IList<Vector3> value) { }

	[Address(RVA = "0x180F254", Offset = "0x180F254", Length = "0x8")]
	[Token(Token = "0x6000243")]
	internal void set_positionsInternal(Vector3[] value) { }

	[Address(RVA = "0x180E7F4", Offset = "0x180E7F4", Length = "0x8")]
	[Token(Token = "0x600022E")]
	public void set_preserveMeshAssetOnDestroy(bool value) { }

	[Address(RVA = "0x18164A0", Offset = "0x18164A0", Length = "0x8")]
	[Token(Token = "0x60002A0")]
	public void set_selectable(bool value) { }

	[Address(RVA = "0x1816B88", Offset = "0x1816B88", Length = "0x8")]
	[Token(Token = "0x60002B2")]
	internal void set_selectedEdgesInternal(Edge[] value) { }

	[Address(RVA = "0x1816B78", Offset = "0x1816B78", Length = "0x8")]
	[Token(Token = "0x60002B0")]
	internal void set_selectedFaceIndicesInternal(Int32[] value) { }

	[Address(RVA = "0x1816AA8", Offset = "0x1816AA8", Length = "0xC8")]
	[Token(Token = "0x60002AE")]
	internal void set_selectedFacesInternal(Face[] value) { }

	[Address(RVA = "0x1816B98", Offset = "0x1816B98", Length = "0x8")]
	[Token(Token = "0x60002B4")]
	internal void set_selectedIndexesInternal(Int32[] value) { }

	[Address(RVA = "0x180F138", Offset = "0x180F138", Length = "0x8")]
	[Token(Token = "0x600023F")]
	internal void set_sharedTextures(SharedVertex[] value) { }

	[Address(RVA = "0x180EE04", Offset = "0x180EE04", Length = "0x21C")]
	[Token(Token = "0x600023B")]
	public void set_sharedVertices(IList<SharedVertex> value) { }

	[Address(RVA = "0x180ED80", Offset = "0x180ED80", Length = "0x8")]
	[Token(Token = "0x6000239")]
	internal void set_sharedVerticesInternal(SharedVertex[] value) { }

	[Address(RVA = "0x18103AC", Offset = "0x18103AC", Length = "0x13C")]
	[Token(Token = "0x6000253")]
	public void set_tangents(IList<Vector4> value) { }

	[Address(RVA = "0x18104F0", Offset = "0x18104F0", Length = "0x8")]
	[Token(Token = "0x6000255")]
	internal void set_tangentsInternal(Vector4[] value) { }

	[Address(RVA = "0x18105A8", Offset = "0x18105A8", Length = "0x128")]
	[Token(Token = "0x600025E")]
	public void set_textures(IList<Vector2> value) { }

	[Address(RVA = "0x1810510", Offset = "0x1810510", Length = "0x8")]
	[Token(Token = "0x600025A")]
	internal void set_textures2Internal(List<Vector4> value) { }

	[Address(RVA = "0x1810520", Offset = "0x1810520", Length = "0x8")]
	[Token(Token = "0x600025C")]
	internal void set_textures3Internal(List<Vector4> value) { }

	[Address(RVA = "0x1810500", Offset = "0x1810500", Length = "0x8")]
	[Token(Token = "0x6000258")]
	internal void set_texturesInternal(Vector2[] value) { }

	[Address(RVA = "0x180E724", Offset = "0x180E724", Length = "0x8")]
	[Token(Token = "0x6000228")]
	public void set_unwrapParameters(UnwrapParameters value) { }

	[Address(RVA = "0x180E714", Offset = "0x180E714", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000226")]
	public void set_userCollisions(bool value) { }

	[Address(RVA = "0x18141E4", Offset = "0x18141E4", Length = "0x338")]
	[Token(Token = "0x6000290")]
	public void SetFaceColor(Face face, Color color) { }

	[Address(RVA = "0x1814120", Offset = "0x1814120", Length = "0xC4")]
	[Token(Token = "0x600028E")]
	internal void SetGroupUV(AutoUnwrapSettings settings, int group) { }

	[Address(RVA = "0x181451C", Offset = "0x181451C", Length = "0x52C")]
	[Token(Token = "0x6000291")]
	public void SetMaterial(IEnumerable<Face> faces, Material material) { }

	[Address(RVA = "0x1816FF0", Offset = "0x1816FF0", Length = "0x118")]
	[Token(Token = "0x60002BB")]
	public void SetSelectedEdges(IEnumerable<Edge> edges) { }

	[Address(RVA = "0x1816F34", Offset = "0x1816F34", Length = "0xBC")]
	[Token(Token = "0x60002B9")]
	public void SetSelectedFaces(IEnumerable<Face> selected) { }

	[Address(RVA = "0x1816D20", Offset = "0x1816D20", Length = "0x214")]
	[Token(Token = "0x60002BA")]
	internal void SetSelectedFaces(IEnumerable<Int32> selected) { }

	[Address(RVA = "0x1817108", Offset = "0x1817108", Length = "0x158")]
	[Token(Token = "0x60002BC")]
	public void SetSelectedVertices(IEnumerable<Int32> vertices) { }

	[Address(RVA = "0x180F1D8", Offset = "0x180F1D8", Length = "0x74")]
	[Token(Token = "0x6000241")]
	internal void SetSharedTextures(IEnumerable<KeyValuePair`2<Int32, Int32>> indexes) { }

	[Address(RVA = "0x180F0BC", Offset = "0x180F0BC", Length = "0x74")]
	[Token(Token = "0x600023D")]
	internal void SetSharedVertices(IEnumerable<KeyValuePair`2<Int32, Int32>> indexes) { }

	[Address(RVA = "0x1816318", Offset = "0x1816318", Length = "0x44")]
	[Token(Token = "0x600029C")]
	internal void SetTexturesCoincident(IEnumerable<Int32> vertices) { }

	[Address(RVA = "0x18107F4", Offset = "0x18107F4", Length = "0x2E0")]
	[Token(Token = "0x6000261")]
	public void SetUVs(int channel, List<Vector4> uvs) { }

	[Address(RVA = "0x180FB9C", Offset = "0x180FB9C", Length = "0x2C8")]
	[Token(Token = "0x6000248")]
	public void SetVertices(IList<Vertex> vertices, bool applyMesh = false) { }

	[Address(RVA = "0x181625C", Offset = "0x181625C", Length = "0xBC")]
	[Token(Token = "0x600029B")]
	public void SetVerticesCoincident(IEnumerable<Int32> vertices) { }

	[Address(RVA = "0x18126AC", Offset = "0x18126AC", Length = "0xC34")]
	[Token(Token = "0x6000284")]
	public void ToMesh(MeshTopology preferredTopology = 0) { }

	[Address(RVA = "0x1814028", Offset = "0x1814028", Length = "0xF0")]
	[Token(Token = "0x600028C")]
	internal int UnusedElementGroup(int i = 1) { }

}

