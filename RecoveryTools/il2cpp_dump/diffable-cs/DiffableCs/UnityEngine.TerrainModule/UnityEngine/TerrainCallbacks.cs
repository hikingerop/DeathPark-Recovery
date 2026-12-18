namespace UnityEngine;

[MovedFrom("UnityEngine.Experimental.TerrainAPI")]
[Token(Token = "0x2000003")]
public static class TerrainCallbacks
{
	[Token(Token = "0x2000004")]
	internal sealed class HeightmapChangedCallback : MulticastDelegate
	{

		[Address(RVA = "0x1AC49B0", Offset = "0x1AC49B0", Length = "0xA0")]
		[Token(Token = "0x600000D")]
		public HeightmapChangedCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1AC4A50", Offset = "0x1AC4A50", Length = "0x14")]
		[Token(Token = "0x600000E")]
		public override void Invoke(Terrain terrain, RectInt heightRegion, bool synched) { }

	}

	[Token(Token = "0x2000005")]
	internal sealed class TextureChangedCallback : MulticastDelegate
	{

		[Address(RVA = "0x1AC4A64", Offset = "0x1AC4A64", Length = "0xA0")]
		[Token(Token = "0x600000F")]
		public TextureChangedCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1AC4B04", Offset = "0x1AC4B04", Length = "0x14")]
		[Token(Token = "0x6000010")]
		public override void Invoke(Terrain terrain, string textureName, RectInt texelRegion, bool synched) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000001")]
	private static HeightmapChangedCallback heightmapChanged; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000002")]
	private static TextureChangedCallback textureChanged; //Field offset: 0x8

	[Address(RVA = "0x1AC4734", Offset = "0x1AC4734", Length = "0xE8")]
	[RequiredByNativeCode]
	[Token(Token = "0x600000B")]
	internal static void InvokeHeightmapChangedCallback(TerrainData terrainData, RectInt heightRegion, bool synched) { }

	[Address(RVA = "0x1AC48B8", Offset = "0x1AC48B8", Length = "0xF8")]
	[RequiredByNativeCode]
	[Token(Token = "0x600000C")]
	internal static void InvokeTextureChangedCallback(TerrainData terrainData, string textureName, RectInt texelRegion, bool synched) { }

}

