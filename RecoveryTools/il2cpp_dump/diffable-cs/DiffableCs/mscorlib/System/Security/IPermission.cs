namespace System.Security;

[Token(Token = "0x20002A0")]
public interface IPermission : ISecurityEncodable
{

	[Token(Token = "0x60016DE")]
	public void Demand() { }

	[Token(Token = "0x60016DF")]
	public bool IsSubsetOf(IPermission target) { }

}

