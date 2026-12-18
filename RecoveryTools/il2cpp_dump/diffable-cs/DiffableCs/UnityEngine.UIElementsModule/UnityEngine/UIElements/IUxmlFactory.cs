namespace UnityEngine.UIElements;

[Obsolete("IUxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x20004B2")]
public interface IUxmlFactory : IBaseUxmlFactory
{

	[Token(Token = "0x60022AF")]
	public VisualElement Create(IUxmlAttributes bag, CreationContext cc) { }

}

