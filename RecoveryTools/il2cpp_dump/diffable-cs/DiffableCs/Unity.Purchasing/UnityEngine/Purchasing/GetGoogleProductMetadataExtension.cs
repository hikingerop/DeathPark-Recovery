namespace UnityEngine.Purchasing;

[Extension]
[Token(Token = "0x20000D6")]
public static class GetGoogleProductMetadataExtension
{

	[Address(RVA = "0x1896778", Offset = "0x1896778", Length = "0x78")]
	[Extension]
	[Token(Token = "0x60002C6")]
	public static GoogleProductMetadata GetGoogleProductMetadata(ProductMetadata productMetadata) { }

}

