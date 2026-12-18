namespace System.Collections.Specialized;

[DefaultMember("Item")]
[Token(Token = "0x2000184")]
public class NameValueCollection : NameObjectCollectionBase
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40005B0")]
	private String[] _all; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40005B1")]
	private String[] _allKeys; //Field offset: 0x58

	[Token(Token = "0x170001CF")]
	public override String[] AllKeys
	{
		[Address(RVA = "0x17440B0", Offset = "0x17440B0", Length = "0x24")]
		[Token(Token = "0x600096E")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170001CE")]
	public string Item
	{
		[Address(RVA = "0x1743ED0", Offset = "0x1743ED0", Length = "0x10")]
		[Token(Token = "0x600096A")]
		 get { } //Length: 16
		[Address(RVA = "0x1743EE0", Offset = "0x1743EE0", Length = "0x10")]
		[Token(Token = "0x600096B")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x174330C", Offset = "0x174330C", Length = "0x54")]
	[Token(Token = "0x600095F")]
	public NameValueCollection() { }

	[Address(RVA = "0x1743460", Offset = "0x1743460", Length = "0x6C")]
	[Token(Token = "0x6000961")]
	protected NameValueCollection(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1744198", Offset = "0x1744198", Length = "0x58")]
	[Token(Token = "0x600096F")]
	internal NameValueCollection(DBNull dummy) { }

	[Address(RVA = "0x17433C0", Offset = "0x17433C0", Length = "0x74")]
	[Token(Token = "0x6000960")]
	public NameValueCollection(int capacity, IEqualityComparer equalityComparer) { }

	[Address(RVA = "0x1743738", Offset = "0x1743738", Length = "0x168")]
	[Token(Token = "0x6000965")]
	public override void Add(string name, string value) { }

	[Address(RVA = "0x1743A10", Offset = "0x1743A10", Length = "0x8C")]
	[Token(Token = "0x6000966")]
	public override string Get(string name) { }

	[Address(RVA = "0x1743EF0", Offset = "0x1743EF0", Length = "0x84")]
	[Token(Token = "0x600096C")]
	public override string Get(int index) { }

	[Address(RVA = "0x17440B0", Offset = "0x17440B0", Length = "0x24")]
	[Token(Token = "0x600096E")]
	public override String[] get_AllKeys() { }

	[Address(RVA = "0x1743ED0", Offset = "0x1743ED0", Length = "0x10")]
	[Token(Token = "0x600096A")]
	public string get_Item(string name) { }

	[Address(RVA = "0x17434FC", Offset = "0x17434FC", Length = "0x19C")]
	[Token(Token = "0x6000963")]
	private static string GetAsOneString(ArrayList list) { }

	[Address(RVA = "0x1743698", Offset = "0x1743698", Length = "0xA0")]
	[Token(Token = "0x6000964")]
	private static String[] GetAsStringArray(ArrayList list) { }

	[Address(RVA = "0x1744010", Offset = "0x1744010", Length = "0x4")]
	[Token(Token = "0x600096D")]
	public override string GetKey(int index) { }

	[Address(RVA = "0x1743A9C", Offset = "0x1743A9C", Length = "0x8C")]
	[Token(Token = "0x6000967")]
	public override String[] GetValues(string name) { }

	[Address(RVA = "0x17434F4", Offset = "0x17434F4", Length = "0x8")]
	[Token(Token = "0x6000962")]
	protected void InvalidateCachedArrays() { }

	[Address(RVA = "0x1743CB8", Offset = "0x1743CB8", Length = "0x8")]
	[Token(Token = "0x6000969")]
	public override void Remove(string name) { }

	[Address(RVA = "0x1743B28", Offset = "0x1743B28", Length = "0xE8")]
	[Token(Token = "0x6000968")]
	public override void Set(string name, string value) { }

	[Address(RVA = "0x1743EE0", Offset = "0x1743EE0", Length = "0x10")]
	[Token(Token = "0x600096B")]
	public void set_Item(string name, string value) { }

}

