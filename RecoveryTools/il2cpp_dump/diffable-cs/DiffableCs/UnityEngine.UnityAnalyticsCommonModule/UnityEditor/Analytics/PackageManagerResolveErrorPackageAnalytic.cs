namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x200001C")]
public class PackageManagerResolveErrorPackageAnalytic : PackageManagerBaseAnalytic
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400004E")]
	public string reason; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400004F")]
	public string action; //Field offset: 0x68

	[Address(RVA = "0x1D106B0", Offset = "0x1D106B0", Length = "0x48")]
	[Token(Token = "0x6000030")]
	public PackageManagerResolveErrorPackageAnalytic() { }

	[Address(RVA = "0x1D106F8", Offset = "0x1D106F8", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000031")]
	internal static PackageManagerResolveErrorPackageAnalytic CreatePackageManagerResolveErrorPackageAnalytic() { }

}

