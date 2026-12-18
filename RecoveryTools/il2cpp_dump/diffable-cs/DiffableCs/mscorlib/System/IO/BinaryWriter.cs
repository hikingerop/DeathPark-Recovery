namespace System.IO;

[ComVisible(True)]
[Token(Token = "0x200063B")]
public class BinaryWriter : IDisposable
{
	[Token(Token = "0x40018E9")]
	public static readonly BinaryWriter Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40018EA")]
	protected Stream OutStream; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40018EB")]
	private Byte[] _buffer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40018EC")]
	private Encoding _encoding; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40018ED")]
	private Encoder _encoder; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[OptionalField]
	[Token(Token = "0x40018EE")]
	private bool _leaveOpen; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40018EF")]
	private Byte[] _largeByteBuffer; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40018F0")]
	private int _maxChars; //Field offset: 0x40

	[Address(RVA = "0x1268F10", Offset = "0x1268F10", Length = "0x58")]
	[Token(Token = "0x6002EFC")]
	private static BinaryWriter() { }

	[Address(RVA = "0x12682D8", Offset = "0x12682D8", Length = "0x168")]
	[Token(Token = "0x6002EE8")]
	public BinaryWriter(Stream output, Encoding encoding, bool leaveOpen) { }

	[Address(RVA = "0x12681E0", Offset = "0x12681E0", Length = "0xF0")]
	[Token(Token = "0x6002EE6")]
	protected BinaryWriter() { }

	[Address(RVA = "0x12682D0", Offset = "0x12682D0", Length = "0x8")]
	[Token(Token = "0x6002EE7")]
	public BinaryWriter(Stream output, Encoding encoding) { }

	[Address(RVA = "0x1268440", Offset = "0x1268440", Length = "0x54")]
	[Token(Token = "0x6002EE9")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1268494", Offset = "0x1268494", Length = "0x10")]
	[Token(Token = "0x6002EEA")]
	public override void Dispose() { }

	[Address(RVA = "0x12684A4", Offset = "0x12684A4", Length = "0x20")]
	[Token(Token = "0x6002EEB")]
	public override void Flush() { }

	[Address(RVA = "0x1268C14", Offset = "0x1268C14", Length = "0x2A0")]
	[Token(Token = "0x6002EFA")]
	public override void Write(string value) { }

	[Address(RVA = "0x1268BD8", Offset = "0x1268BD8", Length = "0x3C")]
	[Token(Token = "0x6002EF9")]
	public override void Write(float value) { }

	[Address(RVA = "0x1268AC8", Offset = "0x1268AC8", Length = "0x110")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002EF8")]
	public override void Write(ulong value) { }

	[Address(RVA = "0x12689B8", Offset = "0x12689B8", Length = "0x110")]
	[Token(Token = "0x6002EF7")]
	public override void Write(long value) { }

	[Address(RVA = "0x1268918", Offset = "0x1268918", Length = "0xA0")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002EF6")]
	public override void Write(uint value) { }

	[Address(RVA = "0x1268878", Offset = "0x1268878", Length = "0xA0")]
	[Token(Token = "0x6002EF5")]
	public override void Write(int value) { }

	[Address(RVA = "0x1268810", Offset = "0x1268810", Length = "0x68")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002EF4")]
	public override void Write(ushort value) { }

	[Address(RVA = "0x126876C", Offset = "0x126876C", Length = "0x3C")]
	[Token(Token = "0x6002EF2")]
	public override void Write(double value) { }

	[Address(RVA = "0x12685CC", Offset = "0x12685CC", Length = "0xFC")]
	[Token(Token = "0x6002EF0")]
	public override void Write(char ch) { }

	[Address(RVA = "0x12685AC", Offset = "0x12685AC", Length = "0x20")]
	[Token(Token = "0x6002EEF")]
	public override void Write(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1268534", Offset = "0x1268534", Length = "0x78")]
	[Token(Token = "0x6002EEE")]
	public override void Write(Byte[] buffer) { }

	[Address(RVA = "0x1268514", Offset = "0x1268514", Length = "0x20")]
	[Token(Token = "0x6002EED")]
	public override void Write(byte value) { }

	[Address(RVA = "0x12684C4", Offset = "0x12684C4", Length = "0x50")]
	[Token(Token = "0x6002EEC")]
	public override void Write(bool value) { }

	[Address(RVA = "0x12687A8", Offset = "0x12687A8", Length = "0x68")]
	[Token(Token = "0x6002EF3")]
	public override void Write(short value) { }

	[Address(RVA = "0x12686C8", Offset = "0x12686C8", Length = "0xA4")]
	[Token(Token = "0x6002EF1")]
	public override void Write(Char[] chars) { }

	[Address(RVA = "0x1268EB4", Offset = "0x1268EB4", Length = "0x5C")]
	[Token(Token = "0x6002EFB")]
	protected void Write7BitEncodedInt(int value) { }

}

