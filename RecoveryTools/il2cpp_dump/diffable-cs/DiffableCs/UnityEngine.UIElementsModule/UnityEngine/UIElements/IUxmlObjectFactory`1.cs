namespace UnityEngine.UIElements;

[Obsolete("IUxmlObjectFactory<out T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x20004B4")]
internal interface IUxmlObjectFactory : IBaseUxmlObjectFactory, IBaseUxmlFactory
{

	[Token(Token = "0x60022B0")]
	public T CreateObject(IUxmlAttributes bag, CreationContext cc) { }

}

