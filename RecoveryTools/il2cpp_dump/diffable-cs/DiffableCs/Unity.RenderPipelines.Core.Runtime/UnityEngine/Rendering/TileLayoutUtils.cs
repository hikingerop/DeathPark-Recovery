namespace UnityEngine.Rendering;

[Token(Token = "0x20001E0")]
public static class TileLayoutUtils
{

	[Address(RVA = "0x1955B64", Offset = "0x1955B64", Length = "0x60")]
	[Token(Token = "0x6000DD0")]
	public static bool TryLayoutByCol(RectInt src, uint tileSize, out RectInt main, out RectInt other) { }

	[Address(RVA = "0x1955B04", Offset = "0x1955B04", Length = "0x60")]
	[Token(Token = "0x6000DCF")]
	public static bool TryLayoutByRow(RectInt src, uint tileSize, out RectInt main, out RectInt other) { }

	[Address(RVA = "0x1955A78", Offset = "0x1955A78", Length = "0x8C")]
	[Token(Token = "0x6000DCE")]
	public static bool TryLayoutByTiles(RectInt src, uint tileSize, out RectInt main, out RectInt topRow, out RectInt rightCol, out RectInt topRight) { }

}

