namespace UnityEngine;

[NativeHeader("TerrainScriptingClasses.h")]
[NativeHeader("Modules/Terrain/Public/TerrainDataScriptingInterface.h")]
[Token(Token = "0x2000006")]
[UsedByNativeCode]
public sealed class TerrainData : object
{
	[Token(Token = "0x2000007")]
	private enum BoundaryValueType
	{
		MaxHeightmapRes = 0,
		MinDetailResPerPatch = 1,
		MaxDetailResPerPatch = 2,
		MaxDetailPatchCount = 3,
		MaxCoveragePerRes = 4,
		MinAlphamapRes = 5,
		MaxAlphamapRes = 6,
		MinBaseMapRes = 7,
		MaxBaseMapRes = 8,
	}

	[Token(Token = "0x4000003")]
	internal static readonly int k_MaximumResolution; //Field offset: 0x0
	[Token(Token = "0x4000004")]
	internal static readonly int k_MinimumDetailResolutionPerPatch; //Field offset: 0x4
	[Token(Token = "0x4000005")]
	internal static readonly int k_MaximumDetailResolutionPerPatch; //Field offset: 0x8
	[Token(Token = "0x4000006")]
	internal static readonly int k_MaximumDetailPatchCount; //Field offset: 0xC
	[Token(Token = "0x4000007")]
	internal static readonly int k_MinimumAlphamapResolution; //Field offset: 0x10
	[Token(Token = "0x4000008")]
	internal static readonly int k_MaximumAlphamapResolution; //Field offset: 0x14
	[Token(Token = "0x4000009")]
	internal static readonly int k_MinimumBaseMapResolution; //Field offset: 0x18
	[Token(Token = "0x400000A")]
	internal static readonly int k_MaximumBaseMapResolution; //Field offset: 0x1C

	[Token(Token = "0x17000005")]
	public Vector3 size
	{
		[Address(RVA = "0x1AC4B54", Offset = "0x1AC4B54", Length = "0xBC")]
		[NativeName("GetHeightmap().GetSize")]
		[Token(Token = "0x6000012")]
		 get { } //Length: 188
	}

	[Token(Token = "0x17000006")]
	internal Terrain[] users
	{
		[Address(RVA = "0x1AC481C", Offset = "0x1AC481C", Length = "0x9C")]
		[Token(Token = "0x6000014")]
		internal get { } //Length: 156
	}

	[Address(RVA = "0x1AC4D68", Offset = "0x1AC4D68", Length = "0x1C0")]
	[Token(Token = "0x6000015")]
	private static TerrainData() { }

	[Address(RVA = "0x1AC4B54", Offset = "0x1AC4B54", Length = "0xBC")]
	[NativeName("GetHeightmap().GetSize")]
	[Token(Token = "0x6000012")]
	public Vector3 get_size() { }

	[Address(RVA = "0x1AC4C10", Offset = "0x1AC4C10", Length = "0x44")]
	[Token(Token = "0x6000016")]
	private static void get_size_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x1AC481C", Offset = "0x1AC481C", Length = "0x9C")]
	[Token(Token = "0x6000014")]
	internal Terrain[] get_users() { }

	[Address(RVA = "0x1AC4D2C", Offset = "0x1AC4D2C", Length = "0x3C")]
	[Token(Token = "0x6000018")]
	private static Terrain[] get_users_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AC4C54", Offset = "0x1AC4C54", Length = "0x9C")]
	[NativeName("GetSplatDatabase().GetAlphamapResolution")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000013")]
	internal float GetAlphamapResolutionInternal() { }

	[Address(RVA = "0x1AC4CF0", Offset = "0x1AC4CF0", Length = "0x3C")]
	[Token(Token = "0x6000017")]
	private static float GetAlphamapResolutionInternal_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AC4B18", Offset = "0x1AC4B18", Length = "0x3C")]
	[StaticAccessor("TerrainDataScriptingInterface", StaticAccessorType::DoubleColon (2))]
	[ThreadSafe]
	[Token(Token = "0x6000011")]
	private static int GetBoundaryValue(BoundaryValueType type) { }

}

