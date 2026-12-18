namespace System.Security;

[Token(Token = "0x20002A1")]
public interface ISecurityEncodable
{

	[Token(Token = "0x60016E0")]
	public SecurityElement ToXml() { }

}

