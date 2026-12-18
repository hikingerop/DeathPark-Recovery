namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x2000026")]
internal struct TypeConverterRegistry : IEqualityComparer<TypeConverterRegistry>
{
	[IsReadOnly]
	[Token(Token = "0x2000028")]
	private struct ConverterKey
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000056")]
		public readonly Type SourceType; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000057")]
		public readonly Type DestinationType; //Field offset: 0x8

		[Address(RVA = "0x1B247C8", Offset = "0x1B247C8", Length = "0x8")]
		[Token(Token = "0x60000C6")]
		public ConverterKey(Type source, Type destination) { }

	}

	[Token(Token = "0x2000027")]
	private class ConverterKeyComparer : IEqualityComparer<ConverterKey>
	{

		[Address(RVA = "0x1B24D0C", Offset = "0x1B24D0C", Length = "0x8")]
		[Token(Token = "0x60000C5")]
		public ConverterKeyComparer() { }

		[Address(RVA = "0x1B24D14", Offset = "0x1B24D14", Length = "0x88")]
		[Token(Token = "0x60000C3")]
		public override bool Equals(ConverterKey x, ConverterKey y) { }

		[Address(RVA = "0x1B24D9C", Offset = "0x1B24D9C", Length = "0xB4")]
		[Token(Token = "0x60000C4")]
		public override int GetHashCode(ConverterKey obj) { }

	}

	[Token(Token = "0x4000054")]
	private static readonly ConverterKeyComparer k_Comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000055")]
	private readonly Dictionary<ConverterKey, Delegate> m_Converters; //Field offset: 0x0

	[Address(RVA = "0x1B24C9C", Offset = "0x1B24C9C", Length = "0x70")]
	[Token(Token = "0x60000C2")]
	private static TypeConverterRegistry() { }

	[Address(RVA = "0x1B246F8", Offset = "0x1B246F8", Length = "0x8")]
	[Token(Token = "0x60000BA")]
	private TypeConverterRegistry(Dictionary<ConverterKey, Delegate> storage) { }

	[Address(RVA = "0x1B247D0", Offset = "0x1B247D0", Length = "0x390")]
	[Token(Token = "0x60000BD")]
	internal void Apply(TypeConverterRegistry registry) { }

	[Address(RVA = "0x1B2465C", Offset = "0x1B2465C", Length = "0x9C")]
	[Token(Token = "0x60000BB")]
	public static TypeConverterRegistry Create() { }

	[Address(RVA = "0x1B24C70", Offset = "0x1B24C70", Length = "0xC")]
	[Token(Token = "0x60000C0")]
	public override bool Equals(TypeConverterRegistry x, TypeConverterRegistry y) { }

	[Address(RVA = "0x1B24B60", Offset = "0x1B24B60", Length = "0x84")]
	[Token(Token = "0x60000BE")]
	public Delegate GetConverter(Type source, Type destination) { }

	[Address(RVA = "0x1B24C7C", Offset = "0x1B24C7C", Length = "0x20")]
	[Token(Token = "0x60000C1")]
	public override int GetHashCode(TypeConverterRegistry obj) { }

	[Address(RVA = "0x1B24700", Offset = "0x1B24700", Length = "0xC8")]
	[Token(Token = "0x60000BC")]
	public void Register(Type source, Type destination, Delegate converter) { }

	[Address(RVA = "0x1B24BE4", Offset = "0x1B24BE4", Length = "0x8C")]
	[Token(Token = "0x60000BF")]
	public bool TryGetConverter(Type source, Type destination, out Delegate converter) { }

}

