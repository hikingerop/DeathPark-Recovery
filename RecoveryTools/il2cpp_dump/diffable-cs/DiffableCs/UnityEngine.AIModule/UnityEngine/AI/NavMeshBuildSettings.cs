namespace UnityEngine.AI;

[NativeHeader("Modules/AI/Public/NavMeshBuildSettings.h")]
[Token(Token = "0x200000F")]
public struct NavMeshBuildSettings
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000024")]
	private int m_AgentTypeID; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000025")]
	private float m_AgentRadius; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000026")]
	private float m_AgentHeight; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000027")]
	private float m_AgentSlope; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000028")]
	private float m_AgentClimb; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000029")]
	private float m_LedgeDropHeight; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002A")]
	private float m_MaxJumpAcrossDistance; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400002B")]
	private float m_MinRegionArea; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400002C")]
	private int m_OverrideVoxelSize; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400002D")]
	private float m_VoxelSize; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400002E")]
	private int m_OverrideTileSize; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400002F")]
	private int m_TileSize; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000030")]
	private int m_BuildHeightMesh; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000031")]
	private uint m_MaxJobWorkers; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000032")]
	private int m_PreserveTilesOutsideBounds; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000033")]
	private NavMeshBuildDebugSettings m_Debug; //Field offset: 0x3C

	[Token(Token = "0x17000021")]
	public float agentRadius
	{
		[Address(RVA = "0x19CD35C", Offset = "0x19CD35C", Length = "0x8")]
		[Token(Token = "0x6000063")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000020")]
	public int agentTypeID
	{
		[Address(RVA = "0x19CB860", Offset = "0x19CB860", Length = "0x8")]
		[Token(Token = "0x6000061")]
		 get { } //Length: 8
		[Address(RVA = "0x19CD354", Offset = "0x19CD354", Length = "0x8")]
		[Token(Token = "0x6000062")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	public bool buildHeightMesh
	{
		[Address(RVA = "0x19CD394", Offset = "0x19CD394", Length = "0x324")]
		[Token(Token = "0x6000069")]
		 set { } //Length: 804
	}

	[Token(Token = "0x17000022")]
	public float minRegionArea
	{
		[Address(RVA = "0x19CD364", Offset = "0x19CD364", Length = "0x8")]
		[Token(Token = "0x6000064")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public bool overrideTileSize
	{
		[Address(RVA = "0x19CD380", Offset = "0x19CD380", Length = "0xC")]
		[Token(Token = "0x6000067")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000023")]
	public bool overrideVoxelSize
	{
		[Address(RVA = "0x19CD36C", Offset = "0x19CD36C", Length = "0xC")]
		[Token(Token = "0x6000065")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000026")]
	public int tileSize
	{
		[Address(RVA = "0x19CD38C", Offset = "0x19CD38C", Length = "0x8")]
		[Token(Token = "0x6000068")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	public float voxelSize
	{
		[Address(RVA = "0x19CD378", Offset = "0x19CD378", Length = "0x8")]
		[Token(Token = "0x6000066")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x19CD35C", Offset = "0x19CD35C", Length = "0x8")]
	[Token(Token = "0x6000063")]
	public float get_agentRadius() { }

	[Address(RVA = "0x19CB860", Offset = "0x19CB860", Length = "0x8")]
	[Token(Token = "0x6000061")]
	public int get_agentTypeID() { }

	[Address(RVA = "0x19CD354", Offset = "0x19CD354", Length = "0x8")]
	[Token(Token = "0x6000062")]
	public void set_agentTypeID(int value) { }

	[Address(RVA = "0x19CD394", Offset = "0x19CD394", Length = "0x324")]
	[Token(Token = "0x6000069")]
	public void set_buildHeightMesh(bool value) { }

	[Address(RVA = "0x19CD364", Offset = "0x19CD364", Length = "0x8")]
	[Token(Token = "0x6000064")]
	public void set_minRegionArea(float value) { }

	[Address(RVA = "0x19CD380", Offset = "0x19CD380", Length = "0xC")]
	[Token(Token = "0x6000067")]
	public void set_overrideTileSize(bool value) { }

	[Address(RVA = "0x19CD36C", Offset = "0x19CD36C", Length = "0xC")]
	[Token(Token = "0x6000065")]
	public void set_overrideVoxelSize(bool value) { }

	[Address(RVA = "0x19CD38C", Offset = "0x19CD38C", Length = "0x8")]
	[Token(Token = "0x6000068")]
	public void set_tileSize(int value) { }

	[Address(RVA = "0x19CD378", Offset = "0x19CD378", Length = "0x8")]
	[Token(Token = "0x6000066")]
	public void set_voxelSize(float value) { }

}

