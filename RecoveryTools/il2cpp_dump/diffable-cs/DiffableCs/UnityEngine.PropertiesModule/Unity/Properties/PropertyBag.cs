namespace Unity.Properties;

[Token(Token = "0x2000040")]
public static class PropertyBag
{

	[Address(RVA = "0xF49454", Offset = "0xF49454", Length = "0x3D0")]
	[Token(Token = "0x60000EF")]
	public static void AcceptWithSpecializedVisitor(IPropertyBag<TContainer> properties, IPropertyBagVisitor visitor, ref TContainer container) { }

	[Address(RVA = "0x1AB0674", Offset = "0x1AB0674", Length = "0x54")]
	[Token(Token = "0x60000F3")]
	public static IPropertyBag GetPropertyBag(Type type) { }

	[Address(RVA = "0xF49824", Offset = "0xF49824", Length = "0x54")]
	[Token(Token = "0x60000F4")]
	public static IPropertyBag<TContainer> GetPropertyBag() { }

	[Address(RVA = "0xF49878", Offset = "0xF49878", Length = "0x64")]
	[Token(Token = "0x60000F0")]
	public static void Register(PropertyBag<TContainer> propertyBag) { }

	[Address(RVA = "0xF498DC", Offset = "0xF498DC", Length = "0xBC")]
	[Token(Token = "0x60000F1")]
	public static void RegisterList() { }

	[Address(RVA = "0xF49998", Offset = "0xF49998", Length = "0x24")]
	[Token(Token = "0x60000F2")]
	public static void RegisterList() { }

	[Address(RVA = "0xF499BC", Offset = "0xF499BC", Length = "0x6C")]
	[Token(Token = "0x60000F5")]
	public static bool TryGetPropertyBagForValue(ref TValue value, out IPropertyBag propertyBag) { }

}

