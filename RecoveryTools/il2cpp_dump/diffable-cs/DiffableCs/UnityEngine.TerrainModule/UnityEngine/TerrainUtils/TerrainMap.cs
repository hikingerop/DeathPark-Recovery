namespace UnityEngine.TerrainUtils;

[Token(Token = "0x200000A")]
public class TerrainMap
{
	[CompilerGenerated]
	[Token(Token = "0x200000B")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001F")]
		public int groupID; //Field offset: 0x10

		[Address(RVA = "0x1AC51D4", Offset = "0x1AC51D4", Length = "0x8")]
		[Token(Token = "0x6000023")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x1AC611C", Offset = "0x1AC611C", Length = "0x2C")]
		[Token(Token = "0x6000024")]
		internal bool <CreateFromPlacement>b__0(Terrain x) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001C")]
	private Vector3 m_patchSize; //Field offset: 0x10
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400001D")]
	private TerrainMapStatusCode m_errorCode; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001E")]
	private Dictionary<TerrainTileCoord, Terrain> m_terrainTiles; //Field offset: 0x20

	[Token(Token = "0x17000007")]
	public Dictionary<TerrainTileCoord, Terrain> terrainTiles
	{
		[Address(RVA = "0x1AC58F4", Offset = "0x1AC58F4", Length = "0x8")]
		[Token(Token = "0x600001D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1AC5594", Offset = "0x1AC5594", Length = "0x84")]
	[Token(Token = "0x600001E")]
	public TerrainMap() { }

	[Address(RVA = "0x1AC58FC", Offset = "0x1AC58FC", Length = "0x124")]
	[Token(Token = "0x600001F")]
	private void AddTerrainInternal(int x, int z, Terrain terrain) { }

	[Address(RVA = "0x1AC4FB4", Offset = "0x1AC4FB4", Length = "0x220")]
	[Token(Token = "0x600001B")]
	public static TerrainMap CreateFromPlacement(Terrain originTerrain, Predicate<Terrain> filter = null, bool fullValidation = true) { }

	[Address(RVA = "0x1AC51DC", Offset = "0x1AC51DC", Length = "0x3B8")]
	[Token(Token = "0x600001C")]
	public static TerrainMap CreateFromPlacement(Vector2 gridOrigin, Vector2 gridSize, Predicate<Terrain> filter = null, bool fullValidation = true) { }

	[Address(RVA = "0x1AC58F4", Offset = "0x1AC58F4", Length = "0x8")]
	[Token(Token = "0x600001D")]
	public Dictionary<TerrainTileCoord, Terrain> get_terrainTiles() { }

	[Address(RVA = "0x1AC4F30", Offset = "0x1AC4F30", Length = "0x84")]
	[Token(Token = "0x600001A")]
	public Terrain GetTerrain(int tileX, int tileZ) { }

	[Address(RVA = "0x1AC5618", Offset = "0x1AC5618", Length = "0x114")]
	[Token(Token = "0x6000020")]
	private bool TryToAddTerrain(int tileX, int tileZ, Terrain terrain) { }

	[Address(RVA = "0x1AC572C", Offset = "0x1AC572C", Length = "0x1C8")]
	[Token(Token = "0x6000022")]
	private TerrainMapStatusCode Validate() { }

	[Address(RVA = "0x1AC5A20", Offset = "0x1AC5A20", Length = "0x6FC")]
	[Token(Token = "0x6000021")]
	private void ValidateTerrain(int tileX, int tileZ) { }

}

