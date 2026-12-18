namespace UnityEngine;

[NativeHeader("TerrainScriptingClasses.h")]
[NativeHeader("Runtime/Interfaces/ITerrainManager.h")]
[NativeHeader("Modules/Terrain/Public/Terrain.h")]
[StaticAccessor("GetITerrainManager()", StaticAccessorType::Arrow (1))]
[Token(Token = "0x2000002")]
[UsedByNativeCode]
public sealed class Terrain : Behaviour
{

	[NativeProperty("ActiveTerrainsScriptingArray")]
	[Token(Token = "0x17000004")]
	public static Terrain[] activeTerrains
	{
		[Address(RVA = "0x1AC4704", Offset = "0x1AC4704", Length = "0x28")]
		[Token(Token = "0x6000005")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000002")]
	public bool allowAutoConnect
	{
		[Address(RVA = "0x1AC4414", Offset = "0x1AC4414", Length = "0x78")]
		[Token(Token = "0x6000002")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000003")]
	public int groupingID
	{
		[Address(RVA = "0x1AC44C8", Offset = "0x1AC44C8", Length = "0x78")]
		[Token(Token = "0x6000003")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000001")]
	public TerrainData terrainData
	{
		[Address(RVA = "0x1AC4344", Offset = "0x1AC4344", Length = "0x94")]
		[Token(Token = "0x6000001")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x1AC472C", Offset = "0x1AC472C", Length = "0x8")]
	[Token(Token = "0x6000006")]
	public Terrain() { }

	[Address(RVA = "0x1AC4704", Offset = "0x1AC4704", Length = "0x28")]
	[Token(Token = "0x6000005")]
	public static Terrain[] get_activeTerrains() { }

	[Address(RVA = "0x1AC4414", Offset = "0x1AC4414", Length = "0x78")]
	[Token(Token = "0x6000002")]
	public bool get_allowAutoConnect() { }

	[Address(RVA = "0x1AC448C", Offset = "0x1AC448C", Length = "0x3C")]
	[Token(Token = "0x6000008")]
	private static bool get_allowAutoConnect_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AC44C8", Offset = "0x1AC44C8", Length = "0x78")]
	[Token(Token = "0x6000003")]
	public int get_groupingID() { }

	[Address(RVA = "0x1AC4540", Offset = "0x1AC4540", Length = "0x3C")]
	[Token(Token = "0x6000009")]
	private static int get_groupingID_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AC4344", Offset = "0x1AC4344", Length = "0x94")]
	[Token(Token = "0x6000001")]
	public TerrainData get_terrainData() { }

	[Address(RVA = "0x1AC43D8", Offset = "0x1AC43D8", Length = "0x3C")]
	[Token(Token = "0x6000007")]
	private static IntPtr get_terrainData_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AC457C", Offset = "0x1AC457C", Length = "0x11C")]
	[Token(Token = "0x6000004")]
	public void SetNeighbors(Terrain left, Terrain top, Terrain right, Terrain bottom) { }

	[Address(RVA = "0x1AC4698", Offset = "0x1AC4698", Length = "0x6C")]
	[Token(Token = "0x600000A")]
	private static void SetNeighbors_Injected(IntPtr _unity_self, IntPtr left, IntPtr top, IntPtr right, IntPtr bottom) { }

}

