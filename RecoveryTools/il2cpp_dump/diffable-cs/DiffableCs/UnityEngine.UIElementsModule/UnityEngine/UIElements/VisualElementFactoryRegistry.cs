namespace UnityEngine.UIElements;

[Token(Token = "0x20004C4")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class VisualElementFactoryRegistry
{
	[Token(Token = "0x4000F83")]
	private static Dictionary<String, List`1<IUxmlFactory>> s_Factories; //Field offset: 0x0
	[Token(Token = "0x4000F84")]
	private static Dictionary<String, List`1<IUxmlFactory>> s_MovedTypesFactories; //Field offset: 0x8

	[Token(Token = "0x1700093D")]
	internal static Dictionary<String, List`1<IUxmlFactory>> factories
	{
		[Address(RVA = "0x1BB22B4", Offset = "0x1BB22B4", Length = "0xE0")]
		[Token(Token = "0x60022F0")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 224
	}

	[Address(RVA = "0x1BB22B4", Offset = "0x1BB22B4", Length = "0xE0")]
	[Token(Token = "0x60022F0")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static Dictionary<String, List`1<IUxmlFactory>> get_factories() { }

	[Address(RVA = "0x1BB21B4", Offset = "0x1BB21B4", Length = "0x100")]
	[Token(Token = "0x60022EF")]
	internal static string GetMovedUIControlTypeName(Type type, MovedFromAttribute attr) { }

	[Address(RVA = "0x1BB2394", Offset = "0x1BB2394", Length = "0x11B4")]
	[Token(Token = "0x60022F3")]
	private static void RegisterEngineFactories() { }

	[Address(RVA = "0x1BB380C", Offset = "0x1BB380C", Length = "0x5A4")]
	[Token(Token = "0x60022F1")]
	protected static void RegisterFactory(IUxmlFactory factory) { }

	[Address(RVA = "0x1BB3548", Offset = "0x1BB3548", Length = "0x2C4")]
	[Token(Token = "0x60022F4")]
	internal static void RegisterUserFactories() { }

	[Address(RVA = "0x1BB3DB0", Offset = "0x1BB3DB0", Length = "0xA4")]
	[Token(Token = "0x60022F2")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static bool TryGetValue(string fullTypeName, out List<IUxmlFactory>& factoryList) { }

}

