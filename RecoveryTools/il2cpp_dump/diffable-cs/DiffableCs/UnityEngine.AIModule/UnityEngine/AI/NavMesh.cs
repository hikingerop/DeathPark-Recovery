namespace UnityEngine.AI;

[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/NavMeshManager.h")]
[NativeHeader("Modules/AI/NavMesh/NavMesh.bindings.h")]
[StaticAccessor("NavMeshBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000009")]
public static class NavMesh
{
	[Token(Token = "0x200000A")]
	internal sealed class OnNavMeshPreUpdate : MulticastDelegate
	{

		[Address(RVA = "0x19CD028", Offset = "0x19CD028", Length = "0x88")]
		[Token(Token = "0x600004B")]
		public OnNavMeshPreUpdate(object object, IntPtr method) { }

		[Address(RVA = "0x19CD0B0", Offset = "0x19CD0B0", Length = "0x14")]
		[Token(Token = "0x600004C")]
		public override void Invoke() { }

	}

	[Token(Token = "0x400000A")]
	public static OnNavMeshPreUpdate onPreUpdate; //Field offset: 0x0

	[Address(RVA = "0x19CCBD4", Offset = "0x19CCBD4", Length = "0x2C")]
	[Token(Token = "0x600003D")]
	public static NavMeshLinkInstance AddLink(NavMeshLinkData link, Vector3 position, Quaternion rotation) { }

	[Address(RVA = "0x19CCC00", Offset = "0x19CCC00", Length = "0x60")]
	[NativeName("AddLink")]
	[StaticAccessor("GetNavMeshManager()")]
	[Token(Token = "0x6000043")]
	internal static int AddLinkInternal(NavMeshLinkData link, Vector3 position, Quaternion rotation) { }

	[Address(RVA = "0x19CCF24", Offset = "0x19CCF24", Length = "0x54")]
	[Token(Token = "0x6000049")]
	private static int AddLinkInternal_Injected(in NavMeshLinkData link, in Vector3 position, in Quaternion rotation) { }

	[Address(RVA = "0x19CC958", Offset = "0x19CC958", Length = "0x108")]
	[Token(Token = "0x6000036")]
	public static NavMeshDataInstance AddNavMeshData(NavMeshData navMeshData, Vector3 position, Quaternion rotation) { }

	[Address(RVA = "0x19CCA60", Offset = "0x19CCA60", Length = "0xA0")]
	[NativeName("LoadData")]
	[StaticAccessor("GetNavMeshManager()")]
	[Token(Token = "0x600003B")]
	internal static int AddNavMeshDataTransformedInternal(NavMeshData navMeshData, Vector3 position, Quaternion rotation) { }

	[Address(RVA = "0x19CCB80", Offset = "0x19CCB80", Length = "0x54")]
	[Token(Token = "0x6000048")]
	private static int AddNavMeshDataTransformedInternal_Injected(IntPtr navMeshData, in Vector3 position, in Quaternion rotation) { }

	[Address(RVA = "0x19CC8AC", Offset = "0x19CC8AC", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	[Token(Token = "0x6000034")]
	private static void ClearPreUpdateListeners() { }

	[Address(RVA = "0x19CCF78", Offset = "0x19CCF78", Length = "0x6C")]
	[Token(Token = "0x6000047")]
	public static NavMeshBuildSettings GetSettingsByID(int agentTypeID) { }

	[Address(RVA = "0x19CCFE4", Offset = "0x19CCFE4", Length = "0x44")]
	[Token(Token = "0x600004A")]
	private static void GetSettingsByID_Injected(int agentTypeID, out NavMeshBuildSettings ret) { }

	[Address(RVA = "0x19CC8F4", Offset = "0x19CC8F4", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000035")]
	private static void Internal_CallOnNavMeshPreUpdate() { }

	[Address(RVA = "0x19CCB3C", Offset = "0x19CCB3C", Length = "0x44")]
	[NativeName("SetLinkUserID")]
	[StaticAccessor("GetNavMeshManager()")]
	[Token(Token = "0x600003A")]
	internal static bool InternalSetLinkOwner(int linkID, int ownerID) { }

	[Address(RVA = "0x19CC814", Offset = "0x19CC814", Length = "0x44")]
	[NativeName("SetSurfaceUserID")]
	[StaticAccessor("GetNavMeshManager()")]
	[Token(Token = "0x6000039")]
	internal static bool InternalSetOwner(int dataID, int ownerID) { }

	[Address(RVA = "0x19CCD60", Offset = "0x19CCD60", Length = "0x3C")]
	[Token(Token = "0x6000040")]
	public static bool IsLinkOccupied(NavMeshLinkInstance handle) { }

	[Address(RVA = "0x19CCDD8", Offset = "0x19CCDD8", Length = "0x3C")]
	[Token(Token = "0x6000041")]
	public static bool IsLinkValid(NavMeshLinkInstance handle) { }

	[Address(RVA = "0x19CCD9C", Offset = "0x19CCD9C", Length = "0x3C")]
	[StaticAccessor("GetNavMeshManager()")]
	[Token(Token = "0x6000045")]
	internal static bool IsOffMeshConnectionOccupied(int handle) { }

	[Address(RVA = "0x19CCB00", Offset = "0x19CCB00", Length = "0x3C")]
	[StaticAccessor("GetNavMeshManager()")]
	[Token(Token = "0x6000038")]
	internal static bool IsValidLinkHandle(int handle) { }

	[Address(RVA = "0x19CC63C", Offset = "0x19CC63C", Length = "0x3C")]
	[NativeName("IsValidSurfaceID")]
	[StaticAccessor("GetNavMeshManager()")]
	[Token(Token = "0x6000037")]
	internal static bool IsValidNavMeshDataHandle(int handle) { }

	[Address(RVA = "0x19CCC60", Offset = "0x19CCC60", Length = "0x3C")]
	[Token(Token = "0x600003E")]
	public static void RemoveLink(NavMeshLinkInstance handle) { }

	[Address(RVA = "0x19CCC9C", Offset = "0x19CCC9C", Length = "0x3C")]
	[NativeName("RemoveLink")]
	[StaticAccessor("GetNavMeshManager()")]
	[Token(Token = "0x6000044")]
	internal static void RemoveLinkInternal(int handle) { }

	[Address(RVA = "0x19CC6C4", Offset = "0x19CC6C4", Length = "0x3C")]
	[NativeName("UnloadData")]
	[StaticAccessor("GetNavMeshManager()")]
	[Token(Token = "0x600003C")]
	internal static void RemoveNavMeshDataInternal(int handle) { }

	[Address(RVA = "0x19CCCD8", Offset = "0x19CCCD8", Length = "0x44")]
	[Token(Token = "0x600003F")]
	public static void SetLinkActive(NavMeshLinkInstance handle, bool value) { }

	[Address(RVA = "0x19CCE14", Offset = "0x19CCE14", Length = "0x110")]
	[Token(Token = "0x6000042")]
	public static void SetLinkOwner(NavMeshLinkInstance handle, object owner) { }

	[Address(RVA = "0x19CCD1C", Offset = "0x19CCD1C", Length = "0x44")]
	[StaticAccessor("GetNavMeshManager()")]
	[Token(Token = "0x6000046")]
	internal static void SetOffMeshConnectionActive(int linkHandle, bool activated) { }

}

