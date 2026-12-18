namespace Unity.Properties;

[IsReadOnly]
[Token(Token = "0x2000059")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct ConversionRegistry : IEqualityComparer<ConversionRegistry>
{
	[IsReadOnly]
	[Token(Token = "0x200005B")]
	private struct ConverterKey
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000082")]
		public readonly Type SourceType; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000083")]
		public readonly Type DestinationType; //Field offset: 0x8

		[Address(RVA = "0x1AB0AB8", Offset = "0x1AB0AB8", Length = "0x8")]
		[Token(Token = "0x6000156")]
		public ConverterKey(Type source, Type destination) { }

	}

	[Token(Token = "0x200005A")]
	private class ConverterKeyComparer : IEqualityComparer<ConverterKey>
	{

		[Address(RVA = "0x1AB0C6C", Offset = "0x1AB0C6C", Length = "0x8")]
		[Token(Token = "0x6000155")]
		public ConverterKeyComparer() { }

		[Address(RVA = "0x1AB0C74", Offset = "0x1AB0C74", Length = "0x88")]
		[Token(Token = "0x6000153")]
		public override bool Equals(ConverterKey x, ConverterKey y) { }

		[Address(RVA = "0x1AB0CFC", Offset = "0x1AB0CFC", Length = "0xB4")]
		[Token(Token = "0x6000154")]
		public override int GetHashCode(ConverterKey obj) { }

	}

	[Token(Token = "0x4000080")]
	private static readonly ConverterKeyComparer Comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000081")]
	private readonly Dictionary<ConverterKey, Delegate> m_Converters; //Field offset: 0x0

	[Address(RVA = "0x1AB0BFC", Offset = "0x1AB0BFC", Length = "0x70")]
	[Token(Token = "0x6000152")]
	private static ConversionRegistry() { }

	[Address(RVA = "0x1AB094C", Offset = "0x1AB094C", Length = "0x8")]
	[Token(Token = "0x600014B")]
	private ConversionRegistry(Dictionary<ConverterKey, Delegate> storage) { }

	[Address(RVA = "0x1AB0954", Offset = "0x1AB0954", Length = "0x9C")]
	[Token(Token = "0x600014C")]
	public static ConversionRegistry Create() { }

	[Address(RVA = "0x1AB0BD0", Offset = "0x1AB0BD0", Length = "0xC")]
	[Token(Token = "0x6000150")]
	public override bool Equals(ConversionRegistry x, ConversionRegistry y) { }

	[Address(RVA = "0x1AB0AC0", Offset = "0x1AB0AC0", Length = "0x84")]
	[Token(Token = "0x600014E")]
	public Delegate GetConverter(Type source, Type destination) { }

	[Address(RVA = "0x1AB0BDC", Offset = "0x1AB0BDC", Length = "0x20")]
	[Token(Token = "0x6000151")]
	public override int GetHashCode(ConversionRegistry obj) { }

	[Address(RVA = "0x1AB09F0", Offset = "0x1AB09F0", Length = "0xC8")]
	[Token(Token = "0x600014D")]
	public void Register(Type source, Type destination, Delegate converter) { }

	[Address(RVA = "0x1AB0B44", Offset = "0x1AB0B44", Length = "0x8C")]
	[Token(Token = "0x600014F")]
	public bool TryGetConverter(Type source, Type destination, out Delegate converter) { }

}

