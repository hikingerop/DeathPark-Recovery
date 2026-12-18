namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000A8")]
internal class DefaultReferenceResolver : IReferenceResolver
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000279")]
	private int _referenceCount; //Field offset: 0x10

	[Address(RVA = "0x13536FC", Offset = "0x13536FC", Length = "0x8")]
	[Token(Token = "0x6000450")]
	public DefaultReferenceResolver() { }

	[Address(RVA = "0x135361C", Offset = "0x135361C", Length = "0x6C")]
	[Token(Token = "0x600044E")]
	public override void AddReference(object context, string reference, object value) { }

	[Address(RVA = "0x13532A4", Offset = "0x13532A4", Length = "0x10C")]
	[Token(Token = "0x600044B")]
	private BidirectionalDictionary<String, Object> GetMappings(object context) { }

	[Address(RVA = "0x1353528", Offset = "0x1353528", Length = "0xF4")]
	[Token(Token = "0x600044D")]
	public override string GetReference(object context, object value) { }

	[Address(RVA = "0x1353688", Offset = "0x1353688", Length = "0x74")]
	[Token(Token = "0x600044F")]
	public override bool IsReferenced(object context, object value) { }

	[Address(RVA = "0x13534B4", Offset = "0x13534B4", Length = "0x74")]
	[Token(Token = "0x600044C")]
	public override object ResolveReference(object context, string reference) { }

}

