namespace Unity.Services.Core.Internal;

[IsReadOnly]
[Token(Token = "0x2000019")]
public struct CoreRegistration
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000007")]
	private readonly IPackageRegistry m_Registry; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000008")]
	private readonly int m_PackageHash; //Field offset: 0x8

	[Address(RVA = "0x199BD48", Offset = "0x199BD48", Length = "0xC")]
	[Token(Token = "0x6000027")]
	internal CoreRegistration(IPackageRegistry registry, int packageHash) { }

	[Address(RVA = "0xF0AE94", Offset = "0xF0AE94", Length = "0xC0")]
	[Token(Token = "0x6000028")]
	public CoreRegistration DependsOn() { }

	[Address(RVA = "0xF0AF54", Offset = "0xF0AF54", Length = "0xC0")]
	[Token(Token = "0x6000029")]
	public CoreRegistration OptionallyDependsOn() { }

	[Address(RVA = "0xF0B014", Offset = "0xF0B014", Length = "0xC0")]
	[Token(Token = "0x600002A")]
	public CoreRegistration ProvidesComponent() { }

}

