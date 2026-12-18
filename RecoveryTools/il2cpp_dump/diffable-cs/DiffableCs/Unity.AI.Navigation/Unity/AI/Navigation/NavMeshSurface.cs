namespace Unity.AI.Navigation;

[AddComponentMenu("Navigation/NavMesh Surface", 30)]
[DefaultExecutionOrder(-102)]
[ExecuteAlways]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshSurface.html")]
[Token(Token = "0x2000009")]
public class NavMeshSurface : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200000A")]
	private sealed class <>c
	{
		[Token(Token = "0x400004B")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400004C")]
		public static Predicate<NavMeshModifierVolume> <>9__86_0; //Field offset: 0x8
		[Token(Token = "0x400004D")]
		public static Predicate<NavMeshModifier> <>9__87_0; //Field offset: 0x10
		[Token(Token = "0x400004E")]
		public static Predicate<NavMeshBuildSource> <>9__87_1; //Field offset: 0x18
		[Token(Token = "0x400004F")]
		public static Predicate<NavMeshBuildSource> <>9__87_2; //Field offset: 0x20

		[Address(RVA = "0x17A40E8", Offset = "0x17A40E8", Length = "0x5C")]
		[Token(Token = "0x600008E")]
		private static <>c() { }

		[Address(RVA = "0x17A4144", Offset = "0x17A4144", Length = "0x8")]
		[Token(Token = "0x600008F")]
		public <>c() { }

		[Address(RVA = "0x17A414C", Offset = "0x17A414C", Length = "0x28")]
		[Token(Token = "0x6000090")]
		internal bool <AppendModifierVolumes>b__86_0(NavMeshModifierVolume x) { }

		[Address(RVA = "0x17A4174", Offset = "0x17A4174", Length = "0x28")]
		[Token(Token = "0x6000091")]
		internal bool <CollectSources>b__87_0(NavMeshModifier x) { }

		[Address(RVA = "0x17A419C", Offset = "0x17A419C", Length = "0xF0")]
		[Token(Token = "0x6000092")]
		internal bool <CollectSources>b__87_1(NavMeshBuildSource x) { }

		[Address(RVA = "0x17A428C", Offset = "0x17A428C", Length = "0xF0")]
		[Token(Token = "0x6000093")]
		internal bool <CollectSources>b__87_2(NavMeshBuildSource x) { }

	}

	[Token(Token = "0x400004A")]
	private static readonly List<NavMeshSurface> s_NavMeshSurfaces; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000035")]
	private byte m_SerializedVersion; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x4000036")]
	private int m_AgentTypeID; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000037")]
	private CollectObjects m_CollectObjects; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x4000038")]
	private Vector3 m_Size; //Field offset: 0x2C
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000039")]
	private Vector3 m_Center; //Field offset: 0x38
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	[Token(Token = "0x400003A")]
	private LayerMask m_LayerMask; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x400003B")]
	private NavMeshCollectGeometry m_UseGeometry; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	[Token(Token = "0x400003C")]
	private int m_DefaultArea; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x400003D")]
	private bool m_GenerateLinks; //Field offset: 0x50
	[FieldOffset(Offset = "0x51")]
	[SerializeField]
	[Token(Token = "0x400003E")]
	private bool m_IgnoreNavMeshAgent; //Field offset: 0x51
	[FieldOffset(Offset = "0x52")]
	[SerializeField]
	[Token(Token = "0x400003F")]
	private bool m_IgnoreNavMeshObstacle; //Field offset: 0x52
	[FieldOffset(Offset = "0x53")]
	[SerializeField]
	[Token(Token = "0x4000040")]
	private bool m_OverrideTileSize; //Field offset: 0x53
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	[Token(Token = "0x4000041")]
	private int m_TileSize; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000042")]
	private bool m_OverrideVoxelSize; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	[Token(Token = "0x4000043")]
	private float m_VoxelSize; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000044")]
	private float m_MinRegionArea; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[FormerlySerializedAs("m_BakedNavMeshData")]
	[SerializeField]
	[Token(Token = "0x4000045")]
	private NavMeshData m_NavMeshData; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x4000046")]
	private bool m_BuildHeightMesh; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000047")]
	private NavMeshDataInstance m_NavMeshDataInstance; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000048")]
	private Vector3 m_LastPosition; //Field offset: 0x78
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000049")]
	private Quaternion m_LastRotation; //Field offset: 0x84

	[Token(Token = "0x1700002C")]
	public static List<NavMeshSurface> activeSurfaces
	{
		[Address(RVA = "0x17A174C", Offset = "0x17A174C", Length = "0x58")]
		[Token(Token = "0x6000076")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700001B")]
	public int agentTypeID
	{
		[Address(RVA = "0x17A1634", Offset = "0x17A1634", Length = "0x8")]
		[Token(Token = "0x6000055")]
		 get { } //Length: 8
		[Address(RVA = "0x17A163C", Offset = "0x17A163C", Length = "0x8")]
		[Token(Token = "0x6000056")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000029")]
	public bool buildHeightMesh
	{
		[Address(RVA = "0x17A1724", Offset = "0x17A1724", Length = "0x8")]
		[Token(Token = "0x6000071")]
		 get { } //Length: 8
		[Address(RVA = "0x17A172C", Offset = "0x17A172C", Length = "0x8")]
		[Token(Token = "0x6000072")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public Vector3 center
	{
		[Address(RVA = "0x17A166C", Offset = "0x17A166C", Length = "0xC")]
		[Token(Token = "0x600005B")]
		 get { } //Length: 12
		[Address(RVA = "0x17A1678", Offset = "0x17A1678", Length = "0xC")]
		[Token(Token = "0x600005C")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700001C")]
	public CollectObjects collectObjects
	{
		[Address(RVA = "0x17A1644", Offset = "0x17A1644", Length = "0x8")]
		[Token(Token = "0x6000057")]
		 get { } //Length: 8
		[Address(RVA = "0x17A164C", Offset = "0x17A164C", Length = "0x8")]
		[Token(Token = "0x6000058")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000021")]
	public int defaultArea
	{
		[Address(RVA = "0x17A16A4", Offset = "0x17A16A4", Length = "0x8")]
		[Token(Token = "0x6000061")]
		 get { } //Length: 8
		[Address(RVA = "0x17A16AC", Offset = "0x17A16AC", Length = "0x8")]
		[Token(Token = "0x6000062")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000022")]
	public bool ignoreNavMeshAgent
	{
		[Address(RVA = "0x17A16B4", Offset = "0x17A16B4", Length = "0x8")]
		[Token(Token = "0x6000063")]
		 get { } //Length: 8
		[Address(RVA = "0x17A16BC", Offset = "0x17A16BC", Length = "0x8")]
		[Token(Token = "0x6000064")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000023")]
	public bool ignoreNavMeshObstacle
	{
		[Address(RVA = "0x17A16C4", Offset = "0x17A16C4", Length = "0x8")]
		[Token(Token = "0x6000065")]
		 get { } //Length: 8
		[Address(RVA = "0x17A16CC", Offset = "0x17A16CC", Length = "0x8")]
		[Token(Token = "0x6000066")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public LayerMask layerMask
	{
		[Address(RVA = "0x17A1684", Offset = "0x17A1684", Length = "0x8")]
		[Token(Token = "0x600005D")]
		 get { } //Length: 8
		[Address(RVA = "0x17A168C", Offset = "0x17A168C", Length = "0x8")]
		[Token(Token = "0x600005E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000028")]
	public float minRegionArea
	{
		[Address(RVA = "0x17A1714", Offset = "0x17A1714", Length = "0x8")]
		[Token(Token = "0x600006F")]
		 get { } //Length: 8
		[Address(RVA = "0x17A171C", Offset = "0x17A171C", Length = "0x8")]
		[Token(Token = "0x6000070")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	public NavMeshData navMeshData
	{
		[Address(RVA = "0x17A1734", Offset = "0x17A1734", Length = "0x8")]
		[Token(Token = "0x6000073")]
		 get { } //Length: 8
		[Address(RVA = "0x17A173C", Offset = "0x17A173C", Length = "0x8")]
		[Token(Token = "0x6000074")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	internal NavMeshDataInstance navMeshDataInstance
	{
		[Address(RVA = "0x17A1744", Offset = "0x17A1744", Length = "0x8")]
		[Token(Token = "0x6000075")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	public bool overrideTileSize
	{
		[Address(RVA = "0x17A16D4", Offset = "0x17A16D4", Length = "0x8")]
		[Token(Token = "0x6000067")]
		 get { } //Length: 8
		[Address(RVA = "0x17A16DC", Offset = "0x17A16DC", Length = "0x8")]
		[Token(Token = "0x6000068")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000026")]
	public bool overrideVoxelSize
	{
		[Address(RVA = "0x17A16F4", Offset = "0x17A16F4", Length = "0x8")]
		[Token(Token = "0x600006B")]
		 get { } //Length: 8
		[Address(RVA = "0x17A16FC", Offset = "0x17A16FC", Length = "0x8")]
		[Token(Token = "0x600006C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public Vector3 size
	{
		[Address(RVA = "0x17A1654", Offset = "0x17A1654", Length = "0xC")]
		[Token(Token = "0x6000059")]
		 get { } //Length: 12
		[Address(RVA = "0x17A1660", Offset = "0x17A1660", Length = "0xC")]
		[Token(Token = "0x600005A")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000025")]
	public int tileSize
	{
		[Address(RVA = "0x17A16E4", Offset = "0x17A16E4", Length = "0x8")]
		[Token(Token = "0x6000069")]
		 get { } //Length: 8
		[Address(RVA = "0x17A16EC", Offset = "0x17A16EC", Length = "0x8")]
		[Token(Token = "0x600006A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000020")]
	public NavMeshCollectGeometry useGeometry
	{
		[Address(RVA = "0x17A1694", Offset = "0x17A1694", Length = "0x8")]
		[Token(Token = "0x600005F")]
		 get { } //Length: 8
		[Address(RVA = "0x17A169C", Offset = "0x17A169C", Length = "0x8")]
		[Token(Token = "0x6000060")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	public float voxelSize
	{
		[Address(RVA = "0x17A1704", Offset = "0x17A1704", Length = "0x8")]
		[Token(Token = "0x600006D")]
		 get { } //Length: 8
		[Address(RVA = "0x17A170C", Offset = "0x17A170C", Length = "0x8")]
		[Token(Token = "0x600006E")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17A405C", Offset = "0x17A405C", Length = "0x8C")]
	[Token(Token = "0x600008D")]
	private static NavMeshSurface() { }

	[Address(RVA = "0x17A3F84", Offset = "0x17A3F84", Length = "0xD8")]
	[Token(Token = "0x600008C")]
	public NavMeshSurface() { }

	[Address(RVA = "0x17A2B7C", Offset = "0x17A2B7C", Length = "0x10")]
	[Token(Token = "0x6000085")]
	private static Vector3 Abs(Vector3 v) { }

	[Address(RVA = "0x17A1C14", Offset = "0x17A1C14", Length = "0x158")]
	[Token(Token = "0x600007B")]
	public void AddData() { }

	[Address(RVA = "0x17A3660", Offset = "0x17A3660", Length = "0x5E8")]
	[Token(Token = "0x6000083")]
	private void AppendModifierVolumes(ref List<NavMeshBuildSource>& sources) { }

	[Address(RVA = "0x17A20E0", Offset = "0x17A20E0", Length = "0x224")]
	[Token(Token = "0x600007E")]
	public void BuildNavMesh() { }

	[Address(RVA = "0x17A2B8C", Offset = "0x17A2B8C", Length = "0x8B4")]
	[Token(Token = "0x6000087")]
	private Bounds CalculateWorldBounds(List<NavMeshBuildSource> sources) { }

	[Address(RVA = "0x17A1864", Offset = "0x17A1864", Length = "0x184")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	[Token(Token = "0x6000078")]
	private static void ClearNavMeshSurfaces() { }

	[Address(RVA = "0x17A2304", Offset = "0x17A2304", Length = "0x878")]
	[Token(Token = "0x6000084")]
	private List<NavMeshBuildSource> CollectSources() { }

	[Address(RVA = "0x17A3C48", Offset = "0x17A3C48", Length = "0x2C")]
	[Token(Token = "0x600008B")]
	private void CollectSourcesInHierarchy(Transform root, int includedLayerMask, NavMeshCollectGeometry geometry, int areaByDefault, bool generateLinksByDefault, List<NavMeshBuildMarkup> markups, bool includeOnlyMarkedObjects, List<NavMeshBuildSource> results) { }

	[Address(RVA = "0x17A3E70", Offset = "0x17A3E70", Length = "0x50")]
	[Token(Token = "0x600008A")]
	private void CollectSourcesInVolume(Bounds includedWorldBounds, int includedLayerMask, NavMeshCollectGeometry geometry, int areaByDefault, bool generateLinksByDefault, List<NavMeshBuildMarkup> markups, bool includeOnlyMarkedObjects, List<NavMeshBuildSource> results) { }

	[Address(RVA = "0x17A174C", Offset = "0x17A174C", Length = "0x58")]
	[Token(Token = "0x6000076")]
	public static List<NavMeshSurface> get_activeSurfaces() { }

	[Address(RVA = "0x17A1634", Offset = "0x17A1634", Length = "0x8")]
	[Token(Token = "0x6000055")]
	public int get_agentTypeID() { }

	[Address(RVA = "0x17A1724", Offset = "0x17A1724", Length = "0x8")]
	[Token(Token = "0x6000071")]
	public bool get_buildHeightMesh() { }

	[Address(RVA = "0x17A166C", Offset = "0x17A166C", Length = "0xC")]
	[Token(Token = "0x600005B")]
	public Vector3 get_center() { }

	[Address(RVA = "0x17A1644", Offset = "0x17A1644", Length = "0x8")]
	[Token(Token = "0x6000057")]
	public CollectObjects get_collectObjects() { }

	[Address(RVA = "0x17A16A4", Offset = "0x17A16A4", Length = "0x8")]
	[Token(Token = "0x6000061")]
	public int get_defaultArea() { }

	[Address(RVA = "0x17A16B4", Offset = "0x17A16B4", Length = "0x8")]
	[Token(Token = "0x6000063")]
	public bool get_ignoreNavMeshAgent() { }

	[Address(RVA = "0x17A16C4", Offset = "0x17A16C4", Length = "0x8")]
	[Token(Token = "0x6000065")]
	public bool get_ignoreNavMeshObstacle() { }

	[Address(RVA = "0x17A1684", Offset = "0x17A1684", Length = "0x8")]
	[Token(Token = "0x600005D")]
	public LayerMask get_layerMask() { }

	[Address(RVA = "0x17A1714", Offset = "0x17A1714", Length = "0x8")]
	[Token(Token = "0x600006F")]
	public float get_minRegionArea() { }

	[Address(RVA = "0x17A1734", Offset = "0x17A1734", Length = "0x8")]
	[Token(Token = "0x6000073")]
	public NavMeshData get_navMeshData() { }

	[Address(RVA = "0x17A1744", Offset = "0x17A1744", Length = "0x8")]
	[Token(Token = "0x6000075")]
	internal NavMeshDataInstance get_navMeshDataInstance() { }

	[Address(RVA = "0x17A16D4", Offset = "0x17A16D4", Length = "0x8")]
	[Token(Token = "0x6000067")]
	public bool get_overrideTileSize() { }

	[Address(RVA = "0x17A16F4", Offset = "0x17A16F4", Length = "0x8")]
	[Token(Token = "0x600006B")]
	public bool get_overrideVoxelSize() { }

	[Address(RVA = "0x17A1654", Offset = "0x17A1654", Length = "0xC")]
	[Token(Token = "0x6000059")]
	public Vector3 get_size() { }

	[Address(RVA = "0x17A16E4", Offset = "0x17A16E4", Length = "0x8")]
	[Token(Token = "0x6000069")]
	public int get_tileSize() { }

	[Address(RVA = "0x17A1694", Offset = "0x17A1694", Length = "0x8")]
	[Token(Token = "0x600005F")]
	public NavMeshCollectGeometry get_useGeometry() { }

	[Address(RVA = "0x17A1704", Offset = "0x17A1704", Length = "0x8")]
	[Token(Token = "0x600006D")]
	public float get_voxelSize() { }

	[Address(RVA = "0x17A1F54", Offset = "0x17A1F54", Length = "0x18C")]
	[Token(Token = "0x600007D")]
	public NavMeshBuildSettings GetBuildSettings() { }

	[Address(RVA = "0x17A17A4", Offset = "0x17A17A4", Length = "0xC0")]
	[Token(Token = "0x6000077")]
	private Bounds GetInflatedBounds() { }

	[Address(RVA = "0x17A3C74", Offset = "0x17A3C74", Length = "0x1FC")]
	[Token(Token = "0x6000086")]
	private static Bounds GetWorldBounds(Matrix4x4 mat, Bounds bounds) { }

	[Address(RVA = "0x17A3EC0", Offset = "0x17A3EC0", Length = "0xC4")]
	[Token(Token = "0x6000088")]
	private bool HasTransformChanged() { }

	[Address(RVA = "0x17A1D6C", Offset = "0x17A1D6C", Length = "0x64")]
	[Token(Token = "0x600007A")]
	private void OnDisable() { }

	[Address(RVA = "0x17A19E8", Offset = "0x17A19E8", Length = "0x5C")]
	[Token(Token = "0x6000079")]
	private void OnEnable() { }

	[Address(RVA = "0x17A1A44", Offset = "0x17A1A44", Length = "0x1D0")]
	[Token(Token = "0x6000080")]
	private static void Register(NavMeshSurface surface) { }

	[Address(RVA = "0x17A1DD0", Offset = "0x17A1DD0", Length = "0x20")]
	[Token(Token = "0x600007C")]
	public void RemoveData() { }

	[Address(RVA = "0x17A163C", Offset = "0x17A163C", Length = "0x8")]
	[Token(Token = "0x6000056")]
	public void set_agentTypeID(int value) { }

	[Address(RVA = "0x17A172C", Offset = "0x17A172C", Length = "0x8")]
	[Token(Token = "0x6000072")]
	public void set_buildHeightMesh(bool value) { }

	[Address(RVA = "0x17A1678", Offset = "0x17A1678", Length = "0xC")]
	[Token(Token = "0x600005C")]
	public void set_center(Vector3 value) { }

	[Address(RVA = "0x17A164C", Offset = "0x17A164C", Length = "0x8")]
	[Token(Token = "0x6000058")]
	public void set_collectObjects(CollectObjects value) { }

	[Address(RVA = "0x17A16AC", Offset = "0x17A16AC", Length = "0x8")]
	[Token(Token = "0x6000062")]
	public void set_defaultArea(int value) { }

	[Address(RVA = "0x17A16BC", Offset = "0x17A16BC", Length = "0x8")]
	[Token(Token = "0x6000064")]
	public void set_ignoreNavMeshAgent(bool value) { }

	[Address(RVA = "0x17A16CC", Offset = "0x17A16CC", Length = "0x8")]
	[Token(Token = "0x6000066")]
	public void set_ignoreNavMeshObstacle(bool value) { }

	[Address(RVA = "0x17A168C", Offset = "0x17A168C", Length = "0x8")]
	[Token(Token = "0x600005E")]
	public void set_layerMask(LayerMask value) { }

	[Address(RVA = "0x17A171C", Offset = "0x17A171C", Length = "0x8")]
	[Token(Token = "0x6000070")]
	public void set_minRegionArea(float value) { }

	[Address(RVA = "0x17A173C", Offset = "0x17A173C", Length = "0x8")]
	[Token(Token = "0x6000074")]
	public void set_navMeshData(NavMeshData value) { }

	[Address(RVA = "0x17A16DC", Offset = "0x17A16DC", Length = "0x8")]
	[Token(Token = "0x6000068")]
	public void set_overrideTileSize(bool value) { }

	[Address(RVA = "0x17A16FC", Offset = "0x17A16FC", Length = "0x8")]
	[Token(Token = "0x600006C")]
	public void set_overrideVoxelSize(bool value) { }

	[Address(RVA = "0x17A1660", Offset = "0x17A1660", Length = "0xC")]
	[Token(Token = "0x600005A")]
	public void set_size(Vector3 value) { }

	[Address(RVA = "0x17A16EC", Offset = "0x17A16EC", Length = "0x8")]
	[Token(Token = "0x600006A")]
	public void set_tileSize(int value) { }

	[Address(RVA = "0x17A169C", Offset = "0x17A169C", Length = "0x8")]
	[Token(Token = "0x6000060")]
	public void set_useGeometry(NavMeshCollectGeometry value) { }

	[Address(RVA = "0x17A170C", Offset = "0x17A170C", Length = "0x8")]
	[Token(Token = "0x600006E")]
	public void set_voxelSize(float value) { }

	[Address(RVA = "0x17A1DF0", Offset = "0x17A1DF0", Length = "0x164")]
	[Token(Token = "0x6000081")]
	private static void Unregister(NavMeshSurface surface) { }

	[Address(RVA = "0x17A3550", Offset = "0x17A3550", Length = "0xDC")]
	[Token(Token = "0x6000082")]
	private static void UpdateActive() { }

	[Address(RVA = "0x17A362C", Offset = "0x17A362C", Length = "0x34")]
	[Token(Token = "0x6000089")]
	private void UpdateDataIfTransformChanged() { }

	[Address(RVA = "0x17A3440", Offset = "0x17A3440", Length = "0x110")]
	[Token(Token = "0x600007F")]
	public AsyncOperation UpdateNavMesh(NavMeshData data) { }

}

