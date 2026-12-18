namespace System.Xml.XmlConfiguration;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Token(Token = "0x2000147")]
public sealed class XmlReaderSection
{

	[Token(Token = "0x170003AF")]
	internal static bool CollapseWhiteSpaceIntoEmptyString
	{
		[Address(RVA = "0x168B094", Offset = "0x168B094", Length = "0x8")]
		[Token(Token = "0x6000E40")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003AE")]
	internal static bool ProhibitDefaultUrlResolver
	{
		[Address(RVA = "0x168B038", Offset = "0x168B038", Length = "0x8")]
		[Token(Token = "0x6000E3E")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x168B040", Offset = "0x168B040", Length = "0x54")]
	[Token(Token = "0x6000E3F")]
	internal static XmlResolver CreateDefaultResolver() { }

	[Address(RVA = "0x168B094", Offset = "0x168B094", Length = "0x8")]
	[Token(Token = "0x6000E40")]
	internal static bool get_CollapseWhiteSpaceIntoEmptyString() { }

	[Address(RVA = "0x168B038", Offset = "0x168B038", Length = "0x8")]
	[Token(Token = "0x6000E3E")]
	internal static bool get_ProhibitDefaultUrlResolver() { }

}

