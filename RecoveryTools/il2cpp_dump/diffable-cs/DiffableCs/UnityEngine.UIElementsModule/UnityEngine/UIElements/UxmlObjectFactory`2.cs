namespace UnityEngine.UIElements;

[Obsolete("UxmlObjectFactory<TCreatedType, TTraits> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x20004B7")]
internal class UxmlObjectFactory : BaseUxmlFactory<TCreatedType, TTraits>, IUxmlObjectFactory<TCreatedType>, IBaseUxmlObjectFactory, IBaseUxmlFactory
{

	[Address(RVA = "0x108282C", Offset = "0x108282C", Length = "0x10")]
	[Token(Token = "0x60022BA")]
	public UxmlObjectFactory`2() { }

	[Address(RVA = "0x10826F0", Offset = "0x10826F0", Length = "0x13C")]
	[Token(Token = "0x60022B9")]
	public override TCreatedType CreateObject(IUxmlAttributes bag, CreationContext cc) { }

}

