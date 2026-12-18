namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x20000F1")]
public class JTokenWriter : JsonWriter
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400037A")]
	private JContainer _token; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400037B")]
	private JContainer _parent; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400037C")]
	private JValue _value; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400037D")]
	private JToken _current; //Field offset: 0x78

	[Token(Token = "0x1700014D")]
	public JToken Token
	{
		[Address(RVA = "0x1383DE0", Offset = "0x1383DE0", Length = "0x1C")]
		[Token(Token = "0x600077D")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x1383DFC", Offset = "0x1383DFC", Length = "0x58")]
	[Token(Token = "0x600077E")]
	public JTokenWriter() { }

	[Address(RVA = "0x13841B8", Offset = "0x13841B8", Length = "0x84")]
	[Token(Token = "0x6000788")]
	internal void AddJValue(JValue value, JsonToken token) { }

	[Address(RVA = "0x1383ED8", Offset = "0x1383ED8", Length = "0x3C")]
	[NullableContext(1)]
	[Token(Token = "0x6000781")]
	private void AddParent(JContainer container) { }

	[Address(RVA = "0x1384148", Offset = "0x1384148", Length = "0x70")]
	[Token(Token = "0x6000787")]
	private void AddRawValue(object value, JTokenType type, JsonToken token) { }

	[Address(RVA = "0x1383E54", Offset = "0x1383E54", Length = "0x8")]
	[Token(Token = "0x600077F")]
	public virtual void Close() { }

	[Address(RVA = "0x1383DE0", Offset = "0x1383DE0", Length = "0x1C")]
	[Token(Token = "0x600077D")]
	public JToken get_Token() { }

	[Address(RVA = "0x1383F14", Offset = "0x1383F14", Length = "0x50")]
	[Token(Token = "0x6000782")]
	private void RemoveParent() { }

	[Address(RVA = "0x1384390", Offset = "0x1384390", Length = "0x34")]
	[Token(Token = "0x600078D")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x1384070", Offset = "0x1384070", Length = "0x4")]
	[Token(Token = "0x6000785")]
	protected virtual void WriteEnd(JsonToken token) { }

	[Address(RVA = "0x13842CC", Offset = "0x13842CC", Length = "0x24")]
	[Token(Token = "0x600078A")]
	public virtual void WriteNull() { }

	[Address(RVA = "0x1384074", Offset = "0x1384074", Length = "0xD4")]
	[NullableContext(1)]
	[Token(Token = "0x6000786")]
	public virtual void WritePropertyName(string name) { }

	[Address(RVA = "0x1384314", Offset = "0x1384314", Length = "0x7C")]
	[Token(Token = "0x600078C")]
	public virtual void WriteRaw(string json) { }

	[Address(RVA = "0x1383F64", Offset = "0x1383F64", Length = "0x7C")]
	[Token(Token = "0x6000783")]
	public virtual void WriteStartArray() { }

	[Address(RVA = "0x1383FE0", Offset = "0x1383FE0", Length = "0x90")]
	[NullableContext(1)]
	[Token(Token = "0x6000784")]
	public virtual void WriteStartConstructor(string name) { }

	[Address(RVA = "0x1383E5C", Offset = "0x1383E5C", Length = "0x7C")]
	[Token(Token = "0x6000780")]
	public virtual void WriteStartObject() { }

	[Address(RVA = "0x1385204", Offset = "0x1385204", Length = "0x268")]
	[NullableContext(1)]
	[Token(Token = "0x60007A2")]
	internal virtual void WriteToken(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments) { }

	[Address(RVA = "0x13842F0", Offset = "0x13842F0", Length = "0x24")]
	[Token(Token = "0x600078B")]
	public virtual void WriteUndefined() { }

	[Address(RVA = "0x138423C", Offset = "0x138423C", Length = "0x90")]
	[Token(Token = "0x6000789")]
	public virtual void WriteValue(object value) { }

	[Address(RVA = "0x138500C", Offset = "0x138500C", Length = "0x84")]
	[Token(Token = "0x60007A0")]
	public virtual void WriteValue(Guid value) { }

	[Address(RVA = "0x1384F28", Offset = "0x1384F28", Length = "0x78")]
	[Token(Token = "0x600079F")]
	public virtual void WriteValue(TimeSpan value) { }

	[Address(RVA = "0x1384EAC", Offset = "0x1384EAC", Length = "0x7C")]
	[Token(Token = "0x600079E")]
	public virtual void WriteValue(Byte[] value) { }

	[Address(RVA = "0x1384DB0", Offset = "0x1384DB0", Length = "0x84")]
	[Token(Token = "0x600079D")]
	public virtual void WriteValue(DateTimeOffset value) { }

	[Address(RVA = "0x1384C8C", Offset = "0x1384C8C", Length = "0xB8")]
	[Token(Token = "0x600079C")]
	public virtual void WriteValue(DateTime value) { }

	[Address(RVA = "0x1384B8C", Offset = "0x1384B8C", Length = "0x84")]
	[Token(Token = "0x600079B")]
	public virtual void WriteValue(decimal value) { }

	[Address(RVA = "0x1384B3C", Offset = "0x1384B3C", Length = "0x50")]
	[CLSCompliant(False)]
	[Token(Token = "0x600079A")]
	public virtual void WriteValue(sbyte value) { }

	[Address(RVA = "0x1384AEC", Offset = "0x1384AEC", Length = "0x50")]
	[Token(Token = "0x6000799")]
	public virtual void WriteValue(byte value) { }

	[Address(RVA = "0x1384A04", Offset = "0x1384A04", Length = "0xE8")]
	[Token(Token = "0x6000798")]
	public virtual void WriteValue(char value) { }

	[Address(RVA = "0x13849B4", Offset = "0x13849B4", Length = "0x50")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000797")]
	public virtual void WriteValue(ushort value) { }

	[Address(RVA = "0x1384878", Offset = "0x1384878", Length = "0x78")]
	[Token(Token = "0x6000795")]
	public virtual void WriteValue(bool value) { }

	[Address(RVA = "0x138478C", Offset = "0x138478C", Length = "0x78")]
	[Token(Token = "0x6000794")]
	public virtual void WriteValue(double value) { }

	[Address(RVA = "0x13846B0", Offset = "0x13846B0", Length = "0x9C")]
	[Token(Token = "0x6000793")]
	public virtual void WriteValue(float value) { }

	[Address(RVA = "0x13845D4", Offset = "0x13845D4", Length = "0x9C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000792")]
	public virtual void WriteValue(ulong value) { }

	[Address(RVA = "0x13844E8", Offset = "0x13844E8", Length = "0x78")]
	[Token(Token = "0x6000791")]
	public virtual void WriteValue(long value) { }

	[Address(RVA = "0x1384498", Offset = "0x1384498", Length = "0x50")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000790")]
	public virtual void WriteValue(uint value) { }

	[Address(RVA = "0x1385108", Offset = "0x1385108", Length = "0x78")]
	[Token(Token = "0x60007A1")]
	public virtual void WriteValue(Uri value) { }

	[Address(RVA = "0x13843C4", Offset = "0x13843C4", Length = "0x7C")]
	[Token(Token = "0x600078E")]
	public virtual void WriteValue(string value) { }

	[Address(RVA = "0x1384964", Offset = "0x1384964", Length = "0x50")]
	[Token(Token = "0x6000796")]
	public virtual void WriteValue(short value) { }

	[Address(RVA = "0x1384448", Offset = "0x1384448", Length = "0x50")]
	[Token(Token = "0x600078F")]
	public virtual void WriteValue(int value) { }

}

