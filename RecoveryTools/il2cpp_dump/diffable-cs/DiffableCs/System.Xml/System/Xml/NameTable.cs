namespace System.Xml;

[Token(Token = "0x20000B8")]
public class NameTable : XmlNameTable
{
	[Token(Token = "0x20000B9")]
	private class Entry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004BC")]
		internal string str; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004BD")]
		internal int hashCode; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40004BE")]
		internal Entry next; //Field offset: 0x20

		[Address(RVA = "0x16444CC", Offset = "0x16444CC", Length = "0x40")]
		[Token(Token = "0x60009F4")]
		internal Entry(string str, int hashCode, Entry next) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004B8")]
	private Entry[] entries; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004B9")]
	private int count; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40004BA")]
	private int mask; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004BB")]
	private int hashCodeRandomizer; //Field offset: 0x20

	[Address(RVA = "0x1643EA0", Offset = "0x1643EA0", Length = "0x70")]
	[Token(Token = "0x60009ED")]
	public NameTable() { }

	[Address(RVA = "0x1643F10", Offset = "0x1643F10", Length = "0x158")]
	[Token(Token = "0x60009EE")]
	public virtual string Add(string key) { }

	[Address(RVA = "0x164416C", Offset = "0x164416C", Length = "0x160")]
	[Token(Token = "0x60009EF")]
	public virtual string Add(Char[] key, int start, int len) { }

	[Address(RVA = "0x1644068", Offset = "0x1644068", Length = "0x104")]
	[Token(Token = "0x60009F1")]
	private string AddEntry(string str, int hashCode) { }

	[Address(RVA = "0x1644388", Offset = "0x1644388", Length = "0x144")]
	[Token(Token = "0x60009F0")]
	public virtual string Get(string value) { }

	[Address(RVA = "0x164450C", Offset = "0x164450C", Length = "0x128")]
	[Token(Token = "0x60009F2")]
	private void Grow() { }

	[Address(RVA = "0x16442CC", Offset = "0x16442CC", Length = "0xBC")]
	[Token(Token = "0x60009F3")]
	private static bool TextEquals(string str1, Char[] str2, int str2Start, int str2Length) { }

}

