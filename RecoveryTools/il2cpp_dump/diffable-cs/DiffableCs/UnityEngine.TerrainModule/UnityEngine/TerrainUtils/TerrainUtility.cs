namespace UnityEngine.TerrainUtils;

[MovedFrom("UnityEngine.Experimental.TerrainAPI")]
[Token(Token = "0x200000C")]
public static class TerrainUtility
{
	[CompilerGenerated]
	[Token(Token = "0x200000D")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000020")]
		public bool onlyAutoConnectedTerrains; //Field offset: 0x10

		[Address(RVA = "0x1AC64C4", Offset = "0x1AC64C4", Length = "0x8")]
		[Token(Token = "0x6000029")]
		public <>c__DisplayClass2_0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000E")]
	private sealed class <>c__DisplayClass2_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000021")]
		public Terrain t; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000022")]
		public <>c__DisplayClass2_0 CS$<>8__locals1; //Field offset: 0x18

		[Address(RVA = "0x1AC64CC", Offset = "0x1AC64CC", Length = "0x8")]
		[Token(Token = "0x600002A")]
		public <>c__DisplayClass2_1() { }

		[Address(RVA = "0x1AC69FC", Offset = "0x1AC69FC", Length = "0x74")]
		[Token(Token = "0x600002B")]
		internal bool <CollectTerrains>b__0(Terrain x) { }

	}


	[Address(RVA = "0x1AC64D4", Offset = "0x1AC64D4", Length = "0x528")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000028")]
	public static void AutoConnect() { }

	[Address(RVA = "0x1AC61A8", Offset = "0x1AC61A8", Length = "0x9C")]
	[Token(Token = "0x6000026")]
	internal static void ClearConnectivity() { }

	[Address(RVA = "0x1AC6244", Offset = "0x1AC6244", Length = "0x280")]
	[Token(Token = "0x6000027")]
	internal static Dictionary<Int32, TerrainMap> CollectTerrains(bool onlyAutoConnectedTerrains = true) { }

	[Address(RVA = "0x1AC6148", Offset = "0x1AC6148", Length = "0x60")]
	[Token(Token = "0x6000025")]
	internal static bool ValidTerrainsExist() { }

}

