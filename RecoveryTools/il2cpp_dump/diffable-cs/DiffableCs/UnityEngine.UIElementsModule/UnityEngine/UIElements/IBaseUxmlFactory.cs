namespace UnityEngine.UIElements;

[Obsolete("IUxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x20004B1")]
public interface IBaseUxmlFactory
{

	[Token(Token = "0x17000927")]
	public string uxmlQualifiedName
	{
		[Token(Token = "0x60022AC")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000928")]
	public Type uxmlType
	{
		[Token(Token = "0x60022AD")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60022AE")]
	public bool AcceptsAttributeBag(IUxmlAttributes bag, CreationContext cc) { }

	[Token(Token = "0x60022AC")]
	public string get_uxmlQualifiedName() { }

	[Token(Token = "0x60022AD")]
	public Type get_uxmlType() { }

}

