namespace Unity.Properties;

[Token(Token = "0x2000026")]
public abstract class ContainerPropertyBag : PropertyBag<TContainer>, INamedProperties<TContainer>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000043")]
	private readonly List<IProperty`1<TContainer>> m_PropertiesList; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000044")]
	private readonly Dictionary<String, IProperty`1<TContainer>> m_PropertiesHash; //Field offset: 0x0

	[Address(RVA = "0xFB6CC8", Offset = "0xFB6CC8", Length = "0xDC")]
	[Token(Token = "0x600008F")]
	private static ContainerPropertyBag`1() { }

	[Address(RVA = "0xFB6F28", Offset = "0xFB6F28", Length = "0xD0")]
	[Token(Token = "0x6000094")]
	protected ContainerPropertyBag`1() { }

	[Address(RVA = "0xEEC740", Offset = "0xEEC740", Length = "0x70")]
	[Token(Token = "0x6000090")]
	protected void AddProperty(Property<TContainer, TValue> property) { }

	[Address(RVA = "0xFB6DA4", Offset = "0xFB6DA4", Length = "0xAC")]
	[Token(Token = "0x6000091")]
	public virtual PropertyCollection<TContainer> GetProperties() { }

	[Address(RVA = "0xFB6E50", Offset = "0xFB6E50", Length = "0xAC")]
	[Token(Token = "0x6000092")]
	public virtual PropertyCollection<TContainer> GetProperties(ref TContainer container) { }

	[Address(RVA = "0xFB6EFC", Offset = "0xFB6EFC", Length = "0x2C")]
	[Token(Token = "0x6000093")]
	public override bool TryGetProperty(ref TContainer container, string name, out IProperty<TContainer>& property) { }

}

