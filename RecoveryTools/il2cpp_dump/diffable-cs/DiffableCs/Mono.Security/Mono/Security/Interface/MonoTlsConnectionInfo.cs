namespace Mono.Security.Interface;

[Token(Token = "0x200002C")]
public class MonoTlsConnectionInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001DA")]
	private CipherSuiteCode <CipherSuiteCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40001DB")]
	private TlsProtocols <ProtocolVersion>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001DC")]
	private string <PeerDomainName>k__BackingField; //Field offset: 0x18

	[CLSCompliant(False)]
	[Token(Token = "0x1700005F")]
	public CipherSuiteCode CipherSuiteCode
	{
		[Address(RVA = "0x1108C34", Offset = "0x1108C34", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000123")]
		 get { } //Length: 8
		[Address(RVA = "0x1108C3C", Offset = "0x1108C3C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000124")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000061")]
	public string PeerDomainName
	{
		[Address(RVA = "0x1108C54", Offset = "0x1108C54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000127")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000060")]
	public TlsProtocols ProtocolVersion
	{
		[Address(RVA = "0x1108C44", Offset = "0x1108C44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000125")]
		 get { } //Length: 8
		[Address(RVA = "0x1108C4C", Offset = "0x1108C4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000126")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1108D18", Offset = "0x1108D18", Length = "0x8")]
	[Token(Token = "0x6000129")]
	public MonoTlsConnectionInfo() { }

	[Address(RVA = "0x1108C34", Offset = "0x1108C34", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000123")]
	public CipherSuiteCode get_CipherSuiteCode() { }

	[Address(RVA = "0x1108C44", Offset = "0x1108C44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000125")]
	public TlsProtocols get_ProtocolVersion() { }

	[Address(RVA = "0x1108C3C", Offset = "0x1108C3C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000124")]
	public void set_CipherSuiteCode(CipherSuiteCode value) { }

	[Address(RVA = "0x1108C54", Offset = "0x1108C54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000127")]
	public void set_PeerDomainName(string value) { }

	[Address(RVA = "0x1108C4C", Offset = "0x1108C4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000126")]
	public void set_ProtocolVersion(TlsProtocols value) { }

	[Address(RVA = "0x1108C5C", Offset = "0x1108C5C", Length = "0xBC")]
	[Token(Token = "0x6000128")]
	public virtual string ToString() { }

}

