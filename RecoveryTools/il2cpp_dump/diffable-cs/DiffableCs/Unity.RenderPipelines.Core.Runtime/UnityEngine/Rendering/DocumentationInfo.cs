namespace UnityEngine.Rendering;

[Token(Token = "0x20000E7")]
public class DocumentationInfo
{
	[Token(Token = "0x40002E2")]
	private const string fallbackVersion = "13.1"; //Field offset: 0x0
	[Token(Token = "0x40002E3")]
	private const string packageDocumentationUrl = "https://docs.unity3d.com/Packages/{0}@{1}/manual/"; //Field offset: 0x0
	[Token(Token = "0x40002E4")]
	private const string url = "https://docs.unity3d.com/Packages/{0}@{1}/manual/{2}.html{3}"; //Field offset: 0x0

	[Token(Token = "0x170000DA")]
	public static string version
	{
		[Address(RVA = "0x18FF00C", Offset = "0x18FF00C", Length = "0x40")]
		[Token(Token = "0x60007A2")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x18FF570", Offset = "0x18FF570", Length = "0x8")]
	[Token(Token = "0x60007A9")]
	public DocumentationInfo() { }

	[Address(RVA = "0x18FF00C", Offset = "0x18FF00C", Length = "0x40")]
	[Token(Token = "0x60007A2")]
	public static string get_version() { }

	[Address(RVA = "0x18FF494", Offset = "0x18FF494", Length = "0x5C")]
	[Token(Token = "0x60007A7")]
	public static string GetDefaultPackageLink(string packageName, string packageVersion) { }

	[Address(RVA = "0x18FF4F0", Offset = "0x18FF4F0", Length = "0x80")]
	[Token(Token = "0x60007A8")]
	public static string GetDefaultPackageLink(string packageName) { }

	[Address(RVA = "0x18FF04C", Offset = "0x18FF04C", Length = "0x14C")]
	[Token(Token = "0x60007A3")]
	public static string GetPackageLink(string packageName, string packageVersion, string pageName) { }

	[Address(RVA = "0x18FF198", Offset = "0x18FF198", Length = "0x188")]
	[Token(Token = "0x60007A4")]
	public static string GetPackageLink(string packageName, string packageVersion, string pageName, string pageHash) { }

	[Address(RVA = "0x18FF320", Offset = "0x18FF320", Length = "0x174")]
	[Token(Token = "0x60007A5")]
	public static string GetPageLink(string packageName, string pageName) { }

	[Address(RVA = "0x18FEDD8", Offset = "0x18FEDD8", Length = "0x1B8")]
	[Token(Token = "0x60007A6")]
	public static string GetPageLink(string packageName, string pageName, string pageHash) { }

}

