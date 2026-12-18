namespace System.Net.Configuration;

[Token(Token = "0x20002DD")]
public sealed class SocketElement : ConfigurationElement
{

	[Token(Token = "0x17000412")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D669C", Offset = "0x16D669C", Length = "0x38")]
		[Token(Token = "0x6001272")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D6664", Offset = "0x16D6664", Length = "0x38")]
	[Token(Token = "0x6001271")]
	public SocketElement() { }

	[Address(RVA = "0x16D669C", Offset = "0x16D669C", Length = "0x38")]
	[Token(Token = "0x6001272")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

}

