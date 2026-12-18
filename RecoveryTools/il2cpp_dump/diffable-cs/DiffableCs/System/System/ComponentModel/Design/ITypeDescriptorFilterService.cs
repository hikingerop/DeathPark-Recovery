namespace System.ComponentModel.Design;

[Token(Token = "0x2000176")]
public interface ITypeDescriptorFilterService
{

	[Token(Token = "0x6000905")]
	public bool FilterAttributes(IComponent component, IDictionary attributes) { }

	[Token(Token = "0x6000906")]
	public bool FilterEvents(IComponent component, IDictionary events) { }

	[Token(Token = "0x6000907")]
	public bool FilterProperties(IComponent component, IDictionary properties) { }

}

