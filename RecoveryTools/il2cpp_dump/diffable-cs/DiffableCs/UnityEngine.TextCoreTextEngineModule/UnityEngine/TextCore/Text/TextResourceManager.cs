namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000066")]
internal class TextResourceManager
{
	[Token(Token = "0x2000067")]
	private struct FontAssetRef
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000432")]
		public int nameHashCode; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000433")]
		public int familyNameHashCode; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000434")]
		public int styleNameHashCode; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000435")]
		public long familyNameAndStyleHashCode; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000436")]
		public readonly FontAsset fontAsset; //Field offset: 0x18

		[Address(RVA = "0x1B074D0", Offset = "0x1B074D0", Length = "0x20")]
		[Token(Token = "0x60002E2")]
		public FontAssetRef(int nameHashCode, int familyNameHashCode, int styleNameHashCode, FontAsset fontAsset) { }

	}

	[Token(Token = "0x400042D")]
	private static readonly Dictionary<Int32, FontAssetRef> s_FontAssetReferences; //Field offset: 0x0
	[Token(Token = "0x400042E")]
	private static readonly Dictionary<Int32, FontAsset> s_FontAssetNameReferenceLookup; //Field offset: 0x8
	[Token(Token = "0x400042F")]
	private static readonly Dictionary<Int64, FontAsset> s_FontAssetFamilyNameAndStyleReferenceLookup; //Field offset: 0x10
	[Token(Token = "0x4000430")]
	private static readonly List<Int32> s_FontAssetRemovalList; //Field offset: 0x18
	[Token(Token = "0x4000431")]
	private static readonly int k_RegularStyleHashCode; //Field offset: 0x20

	[Address(RVA = "0x1B074F0", Offset = "0x1B074F0", Length = "0x1A8")]
	[Token(Token = "0x60002E1")]
	private static TextResourceManager() { }

	[Address(RVA = "0x1B06F90", Offset = "0x1B06F90", Length = "0x540")]
	[Token(Token = "0x60002E0")]
	internal static void AddFontAsset(FontAsset fontAsset) { }

}

