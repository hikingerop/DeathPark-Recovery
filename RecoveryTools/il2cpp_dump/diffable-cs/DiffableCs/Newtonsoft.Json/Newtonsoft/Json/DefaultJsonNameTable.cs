namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200000C")]
public class DefaultJsonNameTable : JsonNameTable
{
	[Nullable(0)]
	[Token(Token = "0x200000D")]
	private class Entry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000017")]
		internal readonly string Value; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000018")]
		internal readonly int HashCode; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000019")]
		internal Entry Next; //Field offset: 0x20

		[Address(RVA = "0x131BC30", Offset = "0x131BC30", Length = "0x40")]
		[Token(Token = "0x600000F")]
		internal Entry(string value, int hashCode, Entry next) { }

	}

	[Token(Token = "0x4000013")]
	private static readonly int HashCodeRandomizer; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000014")]
	private int _count; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000015")]
	private Entry[] _entries; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000016")]
	private int _mask; //Field offset: 0x20

	[Address(RVA = "0x131B67C", Offset = "0x131B67C", Length = "0x50")]
	[Token(Token = "0x6000008")]
	private static DefaultJsonNameTable() { }

	[Address(RVA = "0x131B6CC", Offset = "0x131B6CC", Length = "0x68")]
	[Token(Token = "0x6000009")]
	public DefaultJsonNameTable() { }

	[Address(RVA = "0x131B980", Offset = "0x131B980", Length = "0x1A8")]
	[Token(Token = "0x600000B")]
	public string Add(string key) { }

	[Address(RVA = "0x131BB28", Offset = "0x131BB28", Length = "0x108")]
	[Token(Token = "0x600000C")]
	private string AddEntry(string str, int hashCode) { }

	[Address(RVA = "0x131B73C", Offset = "0x131B73C", Length = "0x188")]
	[Token(Token = "0x600000A")]
	public virtual string Get(Char[] key, int start, int length) { }

	[Address(RVA = "0x131BC70", Offset = "0x131BC70", Length = "0x12C")]
	[Token(Token = "0x600000D")]
	private void Grow() { }

	[Address(RVA = "0x131B8C4", Offset = "0x131B8C4", Length = "0xBC")]
	[Token(Token = "0x600000E")]
	private static bool TextEquals(string str1, Char[] str2, int str2Start, int str2Length) { }

}

