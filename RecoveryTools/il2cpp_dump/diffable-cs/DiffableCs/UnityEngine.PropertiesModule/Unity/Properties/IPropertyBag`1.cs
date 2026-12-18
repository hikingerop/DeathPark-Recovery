namespace Unity.Properties;

[Token(Token = "0x200002D")]
public interface IPropertyBag : IPropertyBag
{

	[Token(Token = "0x60000A2")]
	public void Accept(IPropertyBagVisitor visitor, ref TContainer container) { }

	[Token(Token = "0x60000A1")]
	public PropertyCollection<TContainer> GetProperties(ref TContainer container) { }

	[Token(Token = "0x60000A0")]
	public PropertyCollection<TContainer> GetProperties() { }

}

