namespace UnityEngine.TerrainUtils;

[IsReadOnly]
[Token(Token = "0x2000009")]
public struct TerrainTileCoord
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001A")]
	public readonly int tileX; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400001B")]
	public readonly int tileZ; //Field offset: 0x4

	[Address(RVA = "0x1AC4F28", Offset = "0x1AC4F28", Length = "0x8")]
	[Token(Token = "0x6000019")]
	public TerrainTileCoord(int tileX, int tileZ) { }

}

