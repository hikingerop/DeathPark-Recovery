namespace System.Resources;

[Token(Token = "0x2000492")]
internal class ManifestBasedResourceGroveler : IResourceGroveler
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001217")]
	private ResourceManagerMediator _mediator; //Field offset: 0x10

	[Address(RVA = "0x11DEFD0", Offset = "0x11DEFD0", Length = "0x28")]
	[Token(Token = "0x60020E7")]
	public ManifestBasedResourceGroveler(ResourceManagerMediator mediator) { }

	[Address(RVA = "0x11DEFF8", Offset = "0x11DEFF8", Length = "0x308")]
	[Token(Token = "0x60020E8")]
	internal static CultureInfo GetNeutralResourcesLanguage(Assembly a, ref UltimateResourceFallbackLocation fallbackLocation) { }

	[Address(RVA = "0x11DF300", Offset = "0x11DF300", Length = "0x78")]
	[Token(Token = "0x60020E9")]
	private static bool GetNeutralResourcesLanguageAttribute(Assembly assembly, ref string cultureName, ref short fallbackLocation) { }

}

