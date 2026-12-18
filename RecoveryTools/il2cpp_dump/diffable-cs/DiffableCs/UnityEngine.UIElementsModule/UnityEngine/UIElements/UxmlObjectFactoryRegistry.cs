namespace UnityEngine.UIElements;

[Obsolete("UxmlObjectFactoryRegistry is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x20004BD")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class UxmlObjectFactoryRegistry
{
	[Token(Token = "0x4000F70")]
	private static Dictionary<String, List`1<IBaseUxmlObjectFactory>> s_Factories; //Field offset: 0x0

	[Token(Token = "0x17000933")]
	internal static Dictionary<String, List`1<IBaseUxmlObjectFactory>> factories
	{
		[Address(RVA = "0x1BB0FBC", Offset = "0x1BB0FBC", Length = "0xA8")]
		[Token(Token = "0x60022D3")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 168
	}

	[Address(RVA = "0x1BB0FBC", Offset = "0x1BB0FBC", Length = "0xA8")]
	[Token(Token = "0x60022D3")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static Dictionary<String, List`1<IBaseUxmlObjectFactory>> get_factories() { }

	[Address(RVA = "0x1BB1064", Offset = "0x1BB1064", Length = "0x1D8")]
	[Token(Token = "0x60022D5")]
	private static void RegisterEngineFactories() { }

	[Address(RVA = "0x1BB1500", Offset = "0x1BB1500", Length = "0x484")]
	[Token(Token = "0x60022D4")]
	protected static void RegisterFactory(IBaseUxmlObjectFactory factory) { }

	[Address(RVA = "0x1BB123C", Offset = "0x1BB123C", Length = "0x2C4")]
	[Token(Token = "0x60022D6")]
	private static void RegisterUserFactories() { }

}

