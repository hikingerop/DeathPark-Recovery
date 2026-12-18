namespace UnityEngine.TextCore.Text;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000030")]
internal class FontAssetFactory
{
	[Token(Token = "0x400013C")]
	private static readonly HashSet<FontAsset> visitedFontAssets; //Field offset: 0x0

	[Address(RVA = "0x1ADF6EC", Offset = "0x1ADF6EC", Length = "0x8C")]
	[Token(Token = "0x600011C")]
	private static FontAssetFactory() { }

	[Address(RVA = "0x1ADF538", Offset = "0x1ADF538", Length = "0x114")]
	[Token(Token = "0x6000119")]
	internal static FontAsset ConvertFontToFontAsset(Font font) { }

	[Address(RVA = "0x1AD3F2C", Offset = "0x1AD3F2C", Length = "0xBC")]
	[Token(Token = "0x600011B")]
	public static void SetHideFlags(FontAsset fontAsset) { }

	[Address(RVA = "0x1ADF64C", Offset = "0x1ADF64C", Length = "0xA0")]
	[Token(Token = "0x600011A")]
	internal static void SetupFontAssetSettings(FontAsset fontAsset) { }

}

