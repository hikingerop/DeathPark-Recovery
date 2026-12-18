namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000019")]
public class PackageManagerResolvePackageAnalytic : PackageManagerBaseAnalytic
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000048")]
	public String[] packages; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000049")]
	public String[] package_registries; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400004A")]
	public String[] package_signatures; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400004B")]
	public String[] package_sources; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400004C")]
	public String[] package_types; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400004D")]
	public String[] package_compliance_statuses; //Field offset: 0x88

	[Address(RVA = "0x1D104E8", Offset = "0x1D104E8", Length = "0x48")]
	[Token(Token = "0x600002A")]
	public PackageManagerResolvePackageAnalytic() { }

	[Address(RVA = "0x1D10530", Offset = "0x1D10530", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x600002B")]
	internal static PackageManagerResolvePackageAnalytic CreatePackageManagerResolvePackageAnalytic() { }

}

