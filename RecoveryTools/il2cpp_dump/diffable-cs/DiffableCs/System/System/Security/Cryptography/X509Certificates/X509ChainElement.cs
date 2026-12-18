namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000E8")]
public class X509ChainElement
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400045A")]
	private X509Certificate2 certificate; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400045B")]
	private X509ChainStatus[] status; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400045C")]
	private string info; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400045D")]
	private X509ChainStatusFlags compressed_status_flags; //Field offset: 0x28

	[Token(Token = "0x17000107")]
	public X509Certificate2 Certificate
	{
		[Address(RVA = "0x170B1BC", Offset = "0x170B1BC", Length = "0x8")]
		[Token(Token = "0x6000573")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000108")]
	public X509ChainStatus[] ChainElementStatus
	{
		[Address(RVA = "0x170B1C4", Offset = "0x170B1C4", Length = "0x8")]
		[Token(Token = "0x6000574")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000109")]
	internal X509ChainStatusFlags StatusFlags
	{
		[Address(RVA = "0x170B1CC", Offset = "0x170B1CC", Length = "0x8")]
		[Token(Token = "0x6000575")]
		internal get { } //Length: 8
		[Address(RVA = "0x170B1D4", Offset = "0x170B1D4", Length = "0x8")]
		[Token(Token = "0x6000576")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x170B17C", Offset = "0x170B17C", Length = "0x40")]
	[Token(Token = "0x6000572")]
	internal X509ChainElement(X509Certificate2 certificate) { }

	[Address(RVA = "0x170B1DC", Offset = "0x170B1DC", Length = "0x24")]
	[Token(Token = "0x6000577")]
	private int Count(X509ChainStatusFlags flags) { }

	[Address(RVA = "0x170B1BC", Offset = "0x170B1BC", Length = "0x8")]
	[Token(Token = "0x6000573")]
	public X509Certificate2 get_Certificate() { }

	[Address(RVA = "0x170B1C4", Offset = "0x170B1C4", Length = "0x8")]
	[Token(Token = "0x6000574")]
	public X509ChainStatus[] get_ChainElementStatus() { }

	[Address(RVA = "0x170B1CC", Offset = "0x170B1CC", Length = "0x8")]
	[Token(Token = "0x6000575")]
	internal X509ChainStatusFlags get_StatusFlags() { }

	[Address(RVA = "0x170B200", Offset = "0x170B200", Length = "0x80")]
	[Token(Token = "0x6000578")]
	private void Set(X509ChainStatus[] status, ref int position, X509ChainStatusFlags flags, X509ChainStatusFlags mask) { }

	[Address(RVA = "0x170B1D4", Offset = "0x170B1D4", Length = "0x8")]
	[Token(Token = "0x6000576")]
	internal void set_StatusFlags(X509ChainStatusFlags value) { }

	[Address(RVA = "0x170B404", Offset = "0x170B404", Length = "0x248")]
	[Token(Token = "0x6000579")]
	internal void UncompressFlags() { }

}

