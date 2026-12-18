namespace UnityEngine.AI;

[NativeHeader("Modules/AI/Builder/NavMeshBuilder.bindings.h")]
[StaticAccessor("NavMeshBuilderBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000002")]
public static class NavMeshBuilder
{

	[Address(RVA = "0x19CB6FC", Offset = "0x19CB6FC", Length = "0x164")]
	[Token(Token = "0x6000004")]
	public static NavMeshData BuildNavMeshData(NavMeshBuildSettings buildSettings, List<NavMeshBuildSource> sources, Bounds localBounds, Vector3 position, Quaternion rotation) { }

	[Address(RVA = "0x19CB020", Offset = "0x19CB020", Length = "0x244")]
	[Token(Token = "0x6000001")]
	public static void CollectSources(Bounds includedWorldBounds, int includedLayerMask, NavMeshCollectGeometry geometry, int defaultArea, bool generateLinksByDefault, List<NavMeshBuildMarkup> markups, bool includeOnlyMarkedObjects, List<NavMeshBuildSource> results) { }

	[Address(RVA = "0x19CB494", Offset = "0x19CB494", Length = "0x1C0")]
	[Token(Token = "0x6000002")]
	public static void CollectSources(Transform root, int includedLayerMask, NavMeshCollectGeometry geometry, int defaultArea, bool generateLinksByDefault, List<NavMeshBuildMarkup> markups, bool includeOnlyMarkedObjects, List<NavMeshBuildSource> results) { }

	[Address(RVA = "0x19CB264", Offset = "0x19CB264", Length = "0x230")]
	[Token(Token = "0x6000003")]
	private static NavMeshBuildSource[] CollectSourcesInternal(int includedLayerMask, Bounds includedWorldBounds, Transform root, bool useBounds, NavMeshCollectGeometry geometry, int defaultArea, bool generateLinksByDefault, NavMeshBuildMarkup[] markups, bool includeOnlyMarkedObjects) { }

	[Address(RVA = "0x19CB654", Offset = "0x19CB654", Length = "0xA8")]
	[Token(Token = "0x6000008")]
	private static void CollectSourcesInternal_Injected(int includedLayerMask, in Bounds includedWorldBounds, IntPtr root, bool useBounds, NavMeshCollectGeometry geometry, int defaultArea, bool generateLinksByDefault, ref ManagedSpanWrapper markups, bool includeOnlyMarkedObjects, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x19CBB18", Offset = "0x19CBB18", Length = "0x128")]
	[Token(Token = "0x6000006")]
	public static AsyncOperation UpdateNavMeshDataAsync(NavMeshData data, NavMeshBuildSettings buildSettings, List<NavMeshBuildSource> sources, Bounds localBounds) { }

	[Address(RVA = "0x19CBC40", Offset = "0x19CBC40", Length = "0xC4")]
	[Token(Token = "0x6000007")]
	private static AsyncOperation UpdateNavMeshDataAsyncListInternal(NavMeshData data, NavMeshBuildSettings buildSettings, object sources, Bounds localBounds) { }

	[Address(RVA = "0x19CBD04", Offset = "0x19CBD04", Length = "0x5C")]
	[Token(Token = "0x600000A")]
	private static IntPtr UpdateNavMeshDataAsyncListInternal_Injected(IntPtr data, in NavMeshBuildSettings buildSettings, object sources, in Bounds localBounds) { }

	[Address(RVA = "0x19CBA18", Offset = "0x19CBA18", Length = "0xA4")]
	[Token(Token = "0x6000005")]
	private static bool UpdateNavMeshDataListInternal(NavMeshData data, NavMeshBuildSettings buildSettings, object sources, Bounds localBounds) { }

	[Address(RVA = "0x19CBABC", Offset = "0x19CBABC", Length = "0x5C")]
	[Token(Token = "0x6000009")]
	private static bool UpdateNavMeshDataListInternal_Injected(IntPtr data, in NavMeshBuildSettings buildSettings, object sources, in Bounds localBounds) { }

}

