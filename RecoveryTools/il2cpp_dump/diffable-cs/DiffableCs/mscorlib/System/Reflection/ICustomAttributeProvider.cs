namespace System.Reflection;

[Token(Token = "0x20004B7")]
public interface ICustomAttributeProvider
{

	[Token(Token = "0x600217A")]
	public Object[] GetCustomAttributes(bool inherit) { }

	[Token(Token = "0x600217B")]
	public Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Token(Token = "0x600217C")]
	public bool IsDefined(Type attributeType, bool inherit) { }

}

