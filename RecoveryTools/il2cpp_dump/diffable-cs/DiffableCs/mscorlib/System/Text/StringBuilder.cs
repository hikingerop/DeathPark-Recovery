namespace System.Text;

[DefaultMember("Chars")]
[Token(Token = "0x2000287")]
public sealed class StringBuilder : ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B00")]
	internal Char[] m_ChunkChars; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B01")]
	internal StringBuilder m_ChunkPrevious; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B02")]
	internal int m_ChunkLength; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000B03")]
	internal int m_ChunkOffset; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B04")]
	internal int m_MaxCapacity; //Field offset: 0x28

	[Token(Token = "0x17000221")]
	public int Capacity
	{
		[Address(RVA = "0x114DC20", Offset = "0x114DC20", Length = "0x20")]
		[Token(Token = "0x6001572")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000224")]
	public char Chars
	{
		[Address(RVA = "0x114E4F4", Offset = "0x114E4F4", Length = "0x88")]
		[Token(Token = "0x6001579")]
		 get { } //Length: 136
		[Address(RVA = "0x114E57C", Offset = "0x114E57C", Length = "0xB8")]
		[Token(Token = "0x600157A")]
		 set { } //Length: 184
	}

	[Token(Token = "0x17000223")]
	public int Length
	{
		[Address(RVA = "0x114DD5C", Offset = "0x114DD5C", Length = "0xC")]
		[Token(Token = "0x6001577")]
		 get { } //Length: 12
		[Address(RVA = "0x114E16C", Offset = "0x114E16C", Length = "0x22C")]
		[Token(Token = "0x6001578")]
		 set { } //Length: 556
	}

	[Token(Token = "0x17000222")]
	public int MaxCapacity
	{
		[Address(RVA = "0x114DC40", Offset = "0x114DC40", Length = "0x8")]
		[Token(Token = "0x6001573")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000225")]
	private Span<Char> RemainingCurrentChunk
	{
		[Address(RVA = "0x1150DF8", Offset = "0x1150DF8", Length = "0x74")]
		[Token(Token = "0x60015A2")]
		private get { } //Length: 116
	}

	[Address(RVA = "0x114D27C", Offset = "0x114D27C", Length = "0x64")]
	[Token(Token = "0x600156A")]
	public StringBuilder() { }

	[Address(RVA = "0x114D2E0", Offset = "0x114D2E0", Length = "0x8")]
	[Token(Token = "0x600156B")]
	public StringBuilder(int capacity) { }

	[Address(RVA = "0x114D4B0", Offset = "0x114D4B0", Length = "0x1C")]
	[Token(Token = "0x600156C")]
	public StringBuilder(string value) { }

	[Address(RVA = "0x114D4CC", Offset = "0x114D4CC", Length = "0x1C")]
	[Token(Token = "0x600156D")]
	public StringBuilder(string value, int capacity) { }

	[Address(RVA = "0x114D4E8", Offset = "0x114D4E8", Length = "0x248")]
	[Token(Token = "0x600156E")]
	public StringBuilder(string value, int startIndex, int length, int capacity) { }

	[Address(RVA = "0x114D2E8", Offset = "0x114D2E8", Length = "0x1C8")]
	[Token(Token = "0x600156F")]
	public StringBuilder(int capacity, int maxCapacity) { }

	[Address(RVA = "0x114D7F8", Offset = "0x114D7F8", Length = "0x2E4")]
	[Token(Token = "0x6001570")]
	private StringBuilder(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1150E6C", Offset = "0x1150E6C", Length = "0x44")]
	[Token(Token = "0x60015A5")]
	private StringBuilder(StringBuilder from) { }

	[Address(RVA = "0x1150EB0", Offset = "0x1150EB0", Length = "0x8C")]
	[Token(Token = "0x60015A7")]
	private StringBuilder(int size, int maxCapacity, StringBuilder previousBlock) { }

	[Address(RVA = "0x114F304", Offset = "0x114F304", Length = "0x50")]
	[Token(Token = "0x6001586")]
	public StringBuilder Append(char value) { }

	[Address(RVA = "0x114F354", Offset = "0x114F354", Length = "0x60")]
	[Token(Token = "0x6001587")]
	public StringBuilder Append(byte value) { }

	[Address(RVA = "0x114F3B4", Offset = "0x114F3B4", Length = "0x60")]
	[Token(Token = "0x6001588")]
	public StringBuilder Append(int value) { }

	[Address(RVA = "0x114F534", Offset = "0x114F534", Length = "0x88")]
	[Token(Token = "0x600158E")]
	public StringBuilder Append(ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x114F4D4", Offset = "0x114F4D4", Length = "0x38")]
	[Token(Token = "0x600158C")]
	public StringBuilder Append(object value) { }

	[Address(RVA = "0x114F50C", Offset = "0x114F50C", Length = "0x28")]
	[Token(Token = "0x600158D")]
	public StringBuilder Append(Char[] value) { }

	[Address(RVA = "0x114ECC4", Offset = "0x114ECC4", Length = "0x24")]
	[Token(Token = "0x6001580")]
	public StringBuilder Append(StringBuilder value) { }

	[Address(RVA = "0x114E8FC", Offset = "0x114E8FC", Length = "0x150")]
	[CLSCompliant(False)]
	[Token(Token = "0x600159A")]
	public StringBuilder Append(Char* value, int valueCount) { }

	[Address(RVA = "0x114F474", Offset = "0x114F474", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x600158A")]
	public StringBuilder Append(uint value) { }

	[Address(RVA = "0x114EB88", Offset = "0x114EB88", Length = "0x13C")]
	[Token(Token = "0x600157F")]
	public StringBuilder Append(string value, int startIndex, int count) { }

	[Address(RVA = "0x114F414", Offset = "0x114F414", Length = "0x60")]
	[Token(Token = "0x6001589")]
	public StringBuilder Append(double value) { }

	[Address(RVA = "0x114E7C0", Offset = "0x114E7C0", Length = "0x13C")]
	[Token(Token = "0x600157C")]
	public StringBuilder Append(Char[] value, int startIndex, int charCount) { }

	[Address(RVA = "0x114E398", Offset = "0x114E398", Length = "0x134")]
	[Token(Token = "0x600157B")]
	public StringBuilder Append(char value, int repeatCount) { }

	[Address(RVA = "0x114EA4C", Offset = "0x114EA4C", Length = "0x104")]
	[Token(Token = "0x600157D")]
	public StringBuilder Append(string value) { }

	[Address(RVA = "0x114ECE8", Offset = "0x114ECE8", Length = "0x1F4")]
	[Token(Token = "0x6001581")]
	private StringBuilder AppendCore(StringBuilder value, int startIndex, int count) { }

	[Address(RVA = "0x11502AC", Offset = "0x11502AC", Length = "0xB4")]
	[Token(Token = "0x6001593")]
	public StringBuilder AppendFormat(string format, Object[] args) { }

	[Address(RVA = "0x11503BC", Offset = "0x11503BC", Length = "0x64")]
	[Token(Token = "0x6001595")]
	public StringBuilder AppendFormat(IFormatProvider provider, string format, object arg0, object arg1, object arg2) { }

	[Address(RVA = "0x1150360", Offset = "0x1150360", Length = "0x5C")]
	[Token(Token = "0x6001594")]
	public StringBuilder AppendFormat(IFormatProvider provider, string format, object arg0) { }

	[Address(RVA = "0x1150250", Offset = "0x1150250", Length = "0x5C")]
	[Token(Token = "0x6001592")]
	public StringBuilder AppendFormat(string format, object arg0, object arg1) { }

	[Address(RVA = "0x114F768", Offset = "0x114F768", Length = "0x58")]
	[Token(Token = "0x6001591")]
	public StringBuilder AppendFormat(string format, object arg0) { }

	[Address(RVA = "0x114F7C0", Offset = "0x114F7C0", Length = "0xA90")]
	[Token(Token = "0x6001597")]
	internal StringBuilder AppendFormatHelper(IFormatProvider provider, string format, ParamsArray args) { }

	[Address(RVA = "0x114EB50", Offset = "0x114EB50", Length = "0x38")]
	[Token(Token = "0x600157E")]
	private void AppendHelper(string value) { }

	[Address(RVA = "0x114EEDC", Offset = "0x114EEDC", Length = "0x20")]
	[Token(Token = "0x6001582")]
	public StringBuilder AppendLine() { }

	[Address(RVA = "0x114EEFC", Offset = "0x114EEFC", Length = "0x24")]
	[Token(Token = "0x6001583")]
	public StringBuilder AppendLine(string value) { }

	[Address(RVA = "0xF534C4", Offset = "0xF534C4", Length = "0x140")]
	[Token(Token = "0x600158B")]
	private StringBuilder AppendSpanFormattable(T value) { }

	[Address(RVA = "0x114E150", Offset = "0x114E150", Length = "0x1C")]
	[Token(Token = "0x6001576")]
	public StringBuilder Clear() { }

	[Address(RVA = "0x114DF88", Offset = "0x114DF88", Length = "0x1C8")]
	[Token(Token = "0x6001584")]
	public void CopyTo(int sourceIndex, Span<Char> destination, int count) { }

	[Address(RVA = "0x114E634", Offset = "0x114E634", Length = "0x18C")]
	[Token(Token = "0x60015A4")]
	private void ExpandByABlock(int minBlockCharCount) { }

	[Address(RVA = "0x114E4CC", Offset = "0x114E4CC", Length = "0x28")]
	[Token(Token = "0x60015A1")]
	private StringBuilder FindChunkForIndex(int index) { }

	[Address(RVA = "0x1150420", Offset = "0x1150420", Length = "0x4C")]
	[Token(Token = "0x6001596")]
	private static void FormatError() { }

	[Address(RVA = "0x114DC20", Offset = "0x114DC20", Length = "0x20")]
	[Token(Token = "0x6001572")]
	public int get_Capacity() { }

	[Address(RVA = "0x114E4F4", Offset = "0x114E4F4", Length = "0x88")]
	[Token(Token = "0x6001579")]
	public char get_Chars(int index) { }

	[Address(RVA = "0x114DD5C", Offset = "0x114DD5C", Length = "0xC")]
	[Token(Token = "0x6001577")]
	public int get_Length() { }

	[Address(RVA = "0x114DC40", Offset = "0x114DC40", Length = "0x8")]
	[Token(Token = "0x6001573")]
	public int get_MaxCapacity() { }

	[Address(RVA = "0x1150DF8", Offset = "0x1150DF8", Length = "0x74")]
	[Token(Token = "0x60015A2")]
	private Span<Char> get_RemainingCurrentChunk() { }

	[Address(RVA = "0x114F66C", Offset = "0x114F66C", Length = "0xD0")]
	[Token(Token = "0x600159B")]
	private void Insert(int index, Char* value, int valueCount) { }

	[Address(RVA = "0x114F73C", Offset = "0x114F73C", Length = "0x2C")]
	[Token(Token = "0x6001590")]
	public StringBuilder Insert(int index, char value) { }

	[Address(RVA = "0x114F5BC", Offset = "0x114F5BC", Length = "0xB0")]
	[Token(Token = "0x600158F")]
	public StringBuilder Insert(int index, string value) { }

	[Address(RVA = "0x1150A04", Offset = "0x1150A04", Length = "0x2AC")]
	[Token(Token = "0x60015A6")]
	private void MakeRoom(int index, int count, out StringBuilder chunk, out int indexInChunk, bool doNotMoveFollowingChars) { }

	[Address(RVA = "0x1150DB8", Offset = "0x1150DB8", Length = "0x40")]
	[Token(Token = "0x60015A3")]
	private StringBuilder Next(StringBuilder chunk) { }

	[Address(RVA = "0x114F1B4", Offset = "0x114F1B4", Length = "0x150")]
	[Token(Token = "0x60015A8")]
	private void Remove(int startIndex, int count, out StringBuilder chunk, out int indexInChunk) { }

	[Address(RVA = "0x114F084", Offset = "0x114F084", Length = "0x130")]
	[Token(Token = "0x6001585")]
	public StringBuilder Remove(int startIndex, int length) { }

	[Address(RVA = "0x115047C", Offset = "0x115047C", Length = "0x2FC")]
	[Token(Token = "0x6001599")]
	public StringBuilder Replace(string oldValue, string newValue, int startIndex, int count) { }

	[Address(RVA = "0x115046C", Offset = "0x115046C", Length = "0x10")]
	[Token(Token = "0x6001598")]
	public StringBuilder Replace(string oldValue, string newValue) { }

	[Address(RVA = "0x1150858", Offset = "0x1150858", Length = "0x1AC")]
	[Token(Token = "0x600159C")]
	private void ReplaceAllInChunk(Int32[] replacements, int replacementsCount, StringBuilder sourceChunk, int removeCount, string value) { }

	[Address(RVA = "0x1150CB0", Offset = "0x1150CB0", Length = "0x108")]
	[Token(Token = "0x600159E")]
	private void ReplaceInPlaceAtChunk(ref StringBuilder chunk, ref int indexInChunk, Char* value, int count) { }

	[Address(RVA = "0x114E57C", Offset = "0x114E57C", Length = "0xB8")]
	[Token(Token = "0x600157A")]
	public void set_Chars(int index, char value) { }

	[Address(RVA = "0x114E16C", Offset = "0x114E16C", Length = "0x22C")]
	[Token(Token = "0x6001578")]
	public void set_Length(int value) { }

	[Address(RVA = "0x1150778", Offset = "0x1150778", Length = "0xE0")]
	[Token(Token = "0x600159D")]
	private bool StartsWith(StringBuilder chunk, int indexInChunk, int count, string value) { }

	[Address(RVA = "0x114DADC", Offset = "0x114DADC", Length = "0x144")]
	[Token(Token = "0x6001571")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x114D730", Offset = "0x114D730", Length = "0xC8")]
	[Token(Token = "0x600159F")]
	private static void ThreadSafeCopy(Char* sourcePtr, Char[] destination, int destinationIndex, int count) { }

	[Address(RVA = "0x114EF20", Offset = "0x114EF20", Length = "0x164")]
	[Token(Token = "0x60015A0")]
	private static void ThreadSafeCopy(Char[] source, int sourceIndex, Span<Char> destination, int destinationIndex, int count) { }

	[Address(RVA = "0x114DC48", Offset = "0x114DC48", Length = "0x114")]
	[Token(Token = "0x6001574")]
	public virtual string ToString() { }

	[Address(RVA = "0x114DD68", Offset = "0x114DD68", Length = "0x220")]
	[Token(Token = "0x6001575")]
	public string ToString(int startIndex, int length) { }

}

