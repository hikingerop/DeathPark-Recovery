namespace Unity.Services.Core.Internal;

[Token(Token = "0x200002C")]
internal class PackageInitializationInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000034")]
	public Type PackageType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000035")]
	public double InitializationTimeInSeconds; //Field offset: 0x18

	[Address(RVA = "0x199CC44", Offset = "0x199CC44", Length = "0x8")]
	[Token(Token = "0x6000065")]
	public PackageInitializationInfo() { }

}

