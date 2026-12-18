namespace Unity.Properties;

[Token(Token = "0x200002C")]
public interface IPropertyBag
{

	[Token(Token = "0x600009E")]
	public void Accept(ITypeVisitor visitor) { }

	[Token(Token = "0x600009F")]
	public void Accept(IPropertyBagVisitor visitor, ref object container) { }

}

