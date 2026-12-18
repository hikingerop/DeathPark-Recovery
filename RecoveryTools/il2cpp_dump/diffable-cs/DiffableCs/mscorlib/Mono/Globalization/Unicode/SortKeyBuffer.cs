namespace Mono.Globalization.Unicode;

[Token(Token = "0x200003F")]
internal class SortKeyBuffer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000125")]
	private Byte[] l1b; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000126")]
	private Byte[] l2b; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000127")]
	private Byte[] l3b; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000128")]
	private Byte[] l4sb; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000129")]
	private Byte[] l4tb; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400012A")]
	private Byte[] l4kb; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400012B")]
	private Byte[] l4wb; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400012C")]
	private Byte[] l5b; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400012D")]
	private string source; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400012E")]
	private int l1; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400012F")]
	private int l2; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000130")]
	private int l3; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000131")]
	private int l4s; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000132")]
	private int l4t; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000133")]
	private int l4k; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000134")]
	private int l4w; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000135")]
	private int l5; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000136")]
	private int lcid; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000137")]
	private CompareOptions options; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000138")]
	private bool processLevel2; //Field offset: 0x80
	[FieldOffset(Offset = "0x81")]
	[Token(Token = "0x4000139")]
	private bool frenchSort; //Field offset: 0x81
	[FieldOffset(Offset = "0x82")]
	[Token(Token = "0x400013A")]
	private bool frenchSorted; //Field offset: 0x82

	[Address(RVA = "0x112E050", Offset = "0x112E050", Length = "0x8")]
	[Token(Token = "0x60000F1")]
	public SortKeyBuffer(int lcid) { }

	[Address(RVA = "0x1132678", Offset = "0x1132678", Length = "0xC8")]
	[Token(Token = "0x60000F8")]
	private void AppendBufferPrimitive(byte value, ref Byte[] buf, ref int bidx) { }

	[Address(RVA = "0x112EC80", Offset = "0x112EC80", Length = "0x84")]
	[Token(Token = "0x60000F4")]
	internal void AppendCJKExtension(byte lv1msb, byte lv1lsb) { }

	[Address(RVA = "0x112EDB8", Offset = "0x112EDB8", Length = "0x94")]
	[Token(Token = "0x60000F5")]
	internal void AppendKana(byte category, byte lv1, byte lv2, byte lv3, bool isSmallKana, byte markType, bool isKatakana, bool isHalfWidth) { }

	[Address(RVA = "0x1132740", Offset = "0x1132740", Length = "0x90")]
	[Token(Token = "0x60000F7")]
	private void AppendLevel5(byte category, byte lv1) { }

	[Address(RVA = "0x112EB50", Offset = "0x112EB50", Length = "0x130")]
	[Token(Token = "0x60000F6")]
	internal void AppendNormal(byte category, byte lv1, byte lv2, byte lv3) { }

	[Address(RVA = "0x1132CAC", Offset = "0x1132CAC", Length = "0x64")]
	[Token(Token = "0x60000FA")]
	private int GetOptimizedLength(Byte[] data, int len, byte defaultValue) { }

	[Address(RVA = "0x11327D0", Offset = "0x11327D0", Length = "0x4DC")]
	[Token(Token = "0x60000FB")]
	public SortKey GetResult() { }

	[Address(RVA = "0x112E540", Offset = "0x112E540", Length = "0x24")]
	[Token(Token = "0x60000F9")]
	public SortKey GetResultAndReset() { }

	[Address(RVA = "0x112E058", Offset = "0x112E058", Length = "0x178")]
	[Token(Token = "0x60000F3")]
	internal void Initialize(CompareOptions options, int lcid, string s, bool frenchSort) { }

	[Address(RVA = "0x1132664", Offset = "0x1132664", Length = "0x14")]
	[Token(Token = "0x60000F2")]
	public void Reset() { }

}

