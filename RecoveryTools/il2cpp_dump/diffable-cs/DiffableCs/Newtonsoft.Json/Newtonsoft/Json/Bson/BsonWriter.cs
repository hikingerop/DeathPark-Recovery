namespace Newtonsoft.Json.Bson;

[Obsolete("BSON reading and writing has been moved to its own package. See https://www.nuget.org/packages/Newtonsoft.Json.Bson for more details.")]
[Token(Token = "0x2000127")]
public class BsonWriter : JsonWriter
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40003DE")]
	private BsonToken _root; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40003DF")]
	private BsonToken _parent; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40003E0")]
	private string _propertyName; //Field offset: 0x70

	[Address(RVA = "0x139D7F4", Offset = "0x139D7F4", Length = "0x1C4")]
	[Token(Token = "0x600091C")]
	internal void AddToken(BsonToken token) { }

	[Address(RVA = "0x139D780", Offset = "0x139D780", Length = "0x74")]
	[Token(Token = "0x600091B")]
	private void AddValue(object value, BsonType type) { }

	[Address(RVA = "0x139D9B8", Offset = "0x139D9B8", Length = "0xCC")]
	[Token(Token = "0x600091D")]
	public void WriteObjectId(Byte[] value) { }

	[Address(RVA = "0x138F324", Offset = "0x138F324", Length = "0xB0")]
	[Token(Token = "0x600091E")]
	public void WriteRegex(string pattern, string options) { }

}

