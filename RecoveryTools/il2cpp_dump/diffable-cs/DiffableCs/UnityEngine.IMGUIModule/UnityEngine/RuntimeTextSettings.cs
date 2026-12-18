namespace UnityEngine;

[Token(Token = "0x2000029")]
internal class RuntimeTextSettings : TextSettings
{
	[Token(Token = "0x40000FE")]
	private static RuntimeTextSettings s_DefaultTextSettings; //Field offset: 0x0
	[Token(Token = "0x40000FF")]
	private static List<FontAsset> s_FallbackOSFontAssetIMGUIInternal; //Field offset: 0x8

	[Token(Token = "0x1700007D")]
	internal static RuntimeTextSettings defaultTextSettings
	{
		[Address(RVA = "0x1A91A2C", Offset = "0x1A91A2C", Length = "0xB4")]
		[Token(Token = "0x6000219")]
		internal get { } //Length: 180
	}

	[Address(RVA = "0x1A91B74", Offset = "0x1A91B74", Length = "0x8")]
	[Token(Token = "0x600021C")]
	public RuntimeTextSettings() { }

	[Address(RVA = "0x1A91A2C", Offset = "0x1A91A2C", Length = "0xB4")]
	[Token(Token = "0x6000219")]
	internal static RuntimeTextSettings get_defaultTextSettings() { }

	[Address(RVA = "0x1A91AE0", Offset = "0x1A91AE0", Length = "0x48")]
	[Token(Token = "0x600021A")]
	internal virtual List<FontAsset> GetStaticFallbackOSFontAsset() { }

	[Address(RVA = "0x1A91B28", Offset = "0x1A91B28", Length = "0x4C")]
	[Token(Token = "0x600021B")]
	internal virtual void SetStaticFallbackOSFontAsset(List<FontAsset> fontAssets) { }

}

