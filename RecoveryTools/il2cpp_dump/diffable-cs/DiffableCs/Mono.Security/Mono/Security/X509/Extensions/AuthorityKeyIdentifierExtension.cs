namespace Mono.Security.X509.Extensions;

[Token(Token = "0x200001B")]
public class AuthorityKeyIdentifierExtension : X509Extension
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400007F")]
	private Byte[] aki; //Field offset: 0x28

	[Token(Token = "0x1700004A")]
	public Byte[] Identifier
	{
		[Address(RVA = "0x110470C", Offset = "0x110470C", Length = "0x74")]
		[Token(Token = "0x60000DD")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x11044E4", Offset = "0x11044E4", Length = "0x4")]
	[Token(Token = "0x60000DA")]
	public AuthorityKeyIdentifierExtension(X509Extension extension) { }

	[Address(RVA = "0x11044E8", Offset = "0x11044E8", Length = "0x114")]
	[Token(Token = "0x60000DB")]
	protected virtual void Decode() { }

	[Address(RVA = "0x11045FC", Offset = "0x11045FC", Length = "0x110")]
	[Token(Token = "0x60000DC")]
	protected virtual void Encode() { }

	[Address(RVA = "0x110470C", Offset = "0x110470C", Length = "0x74")]
	[Token(Token = "0x60000DD")]
	public Byte[] get_Identifier() { }

	[Address(RVA = "0x1104780", Offset = "0x1104780", Length = "0x180")]
	[Token(Token = "0x60000DE")]
	public virtual string ToString() { }

}

