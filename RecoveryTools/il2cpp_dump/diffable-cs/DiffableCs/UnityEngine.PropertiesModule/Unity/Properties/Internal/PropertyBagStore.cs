namespace Unity.Properties.Internal;

[Token(Token = "0x200009E")]
internal static class PropertyBagStore
{
	[Token(Token = "0x200009F")]
	public struct TypedStore
	{
		[Token(Token = "0x4000160")]
		public static IPropertyBag<TContainer> PropertyBag; //Field offset: 0x0

	}

	[Token(Token = "0x400015D")]
	private static readonly ConcurrentDictionary<Type, IPropertyBag> s_PropertyBags; //Field offset: 0x0
	[Token(Token = "0x400015E")]
	private static readonly List<Type> s_RegisteredTypes; //Field offset: 0x8
	[Token(Token = "0x400015F")]
	private static ReflectedPropertyBagProvider s_PropertyBagProvider; //Field offset: 0x10

	[Token(Token = "0x17000095")]
	private static ReflectedPropertyBagProvider ReflectedPropertyBagProvider
	{
		[Address(RVA = "0x1AC2548", Offset = "0x1AC2548", Length = "0xA0")]
		[Token(Token = "0x6000321")]
		private get { } //Length: 160
	}

	[Address(RVA = "0x1AC2AB8", Offset = "0x1AC2AB8", Length = "0xDC")]
	[Token(Token = "0x6000327")]
	private static PropertyBagStore() { }

	[Address(RVA = "0xF49A28", Offset = "0xF49A28", Length = "0x54C")]
	[Token(Token = "0x6000323")]
	internal static void AddPropertyBag(IPropertyBag<TContainer> propertyBag) { }

	[Address(RVA = "0x1AC00BC", Offset = "0x1AC00BC", Length = "0x7C")]
	[Token(Token = "0x6000322")]
	internal static void CreatePropertyBagProvider() { }

	[Address(RVA = "0x1AC2548", Offset = "0x1AC2548", Length = "0xA0")]
	[Token(Token = "0x6000321")]
	private static ReflectedPropertyBagProvider get_ReflectedPropertyBagProvider() { }

	[Address(RVA = "0xF49F74", Offset = "0xF49F74", Length = "0x148")]
	[Token(Token = "0x6000324")]
	internal static IPropertyBag<TContainer> GetPropertyBag() { }

	[Address(RVA = "0x1AB06C8", Offset = "0x1AB06C8", Length = "0x1F4")]
	[Token(Token = "0x6000325")]
	internal static IPropertyBag GetPropertyBag(Type type) { }

	[Address(RVA = "0xF4A0BC", Offset = "0xF4A0BC", Length = "0x3E4")]
	[Token(Token = "0x6000326")]
	internal static bool TryGetPropertyBagForValue(ref TValue value, out IPropertyBag propertyBag) { }

}

