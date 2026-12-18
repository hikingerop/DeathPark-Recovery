namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x2000406")]
internal sealed class __BinaryParser
{
	[Token(Token = "0x400107D")]
	private static Encoding encoding; //Field offset: 0x0
	[Token(Token = "0x4001089")]
	internal static MessageEnd messageEnd; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001071")]
	internal ObjectReader objectReader; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001072")]
	internal Stream input; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001073")]
	internal long topId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001074")]
	internal long headerId; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001075")]
	internal SizedArray objectMapIdTable; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001076")]
	internal SizedArray assemIdToAssemblyTable; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001077")]
	internal SerStack stack; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001078")]
	internal BinaryTypeEnum expectedType; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001079")]
	internal object expectedTypeInformation; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400107A")]
	internal ParseRecord PRS; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400107B")]
	private BinaryAssemblyInfo systemAssemblyInfo; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400107C")]
	private BinaryReader dataReader; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400107E")]
	private SerStack opPool; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400107F")]
	private BinaryObject binaryObject; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4001080")]
	private BinaryObjectWithMap bowm; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4001081")]
	private BinaryObjectWithMapTyped bowmt; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4001082")]
	internal BinaryObjectString objectString; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4001083")]
	internal BinaryCrossAppDomainString crossAppDomainString; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4001084")]
	internal MemberPrimitiveTyped memberPrimitiveTyped; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4001085")]
	private Byte[] byteBuffer; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4001086")]
	internal MemberPrimitiveUnTyped memberPrimitiveUnTyped; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4001087")]
	internal MemberReference memberReference; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4001088")]
	internal ObjectNull objectNull; //Field offset: 0xC0

	[Token(Token = "0x170003E4")]
	internal SizedArray AssemIdToAssemblyTable
	{
		[Address(RVA = "0x11D24E8", Offset = "0x11D24E8", Length = "0x68")]
		[Token(Token = "0x6001F06")]
		internal get { } //Length: 104
	}

	[Token(Token = "0x170003E3")]
	internal SizedArray ObjectMapIdTable
	{
		[Address(RVA = "0x11D2484", Offset = "0x11D2484", Length = "0x64")]
		[Token(Token = "0x6001F05")]
		internal get { } //Length: 100
	}

	[Token(Token = "0x170003E5")]
	internal ParseRecord prs
	{
		[Address(RVA = "0x11D2550", Offset = "0x11D2550", Length = "0x64")]
		[Token(Token = "0x6001F07")]
		internal get { } //Length: 100
	}

	[Token(Token = "0x170003E2")]
	internal BinaryAssemblyInfo SystemAssemblyInfo
	{
		[Address(RVA = "0x11D23D8", Offset = "0x11D23D8", Length = "0xAC")]
		[Token(Token = "0x6001F04")]
		internal get { } //Length: 172
	}

	[Address(RVA = "0x11D51F4", Offset = "0x11D51F4", Length = "0x78")]
	[Token(Token = "0x6001F31")]
	private static __BinaryParser() { }

	[Address(RVA = "0x11C88DC", Offset = "0x11C88DC", Length = "0x104")]
	[Token(Token = "0x6001F03")]
	internal __BinaryParser(Stream stream, ObjectReader objectReader) { }

	[Address(RVA = "0x11D24E8", Offset = "0x11D24E8", Length = "0x68")]
	[Token(Token = "0x6001F06")]
	internal SizedArray get_AssemIdToAssemblyTable() { }

	[Address(RVA = "0x11D2484", Offset = "0x11D2484", Length = "0x64")]
	[Token(Token = "0x6001F05")]
	internal SizedArray get_ObjectMapIdTable() { }

	[Address(RVA = "0x11D2550", Offset = "0x11D2550", Length = "0x64")]
	[Token(Token = "0x6001F07")]
	internal ParseRecord get_prs() { }

	[Address(RVA = "0x11D23D8", Offset = "0x11D23D8", Length = "0xAC")]
	[Token(Token = "0x6001F04")]
	internal BinaryAssemblyInfo get_SystemAssemblyInfo() { }

	[Address(RVA = "0x11D46C8", Offset = "0x11D46C8", Length = "0xA8")]
	[Token(Token = "0x6001F2F")]
	private ObjectProgress GetOp() { }

	[Address(RVA = "0x11D4318", Offset = "0x11D4318", Length = "0x90")]
	[Token(Token = "0x6001F30")]
	private void PutOp(ObjectProgress op) { }

	[Address(RVA = "0x11D33A4", Offset = "0x11D33A4", Length = "0x564")]
	[Token(Token = "0x6001F28")]
	private void ReadArray(BinaryHeaderEnum binaryHeaderEnum) { }

	[Address(RVA = "0x11D4FA8", Offset = "0x11D4FA8", Length = "0x24C")]
	[Token(Token = "0x6001F29")]
	private void ReadArrayAsBytes(ParseRecord pr) { }

	[Address(RVA = "0x11D2674", Offset = "0x11D2674", Length = "0x238")]
	[Token(Token = "0x6001F1F")]
	internal void ReadAssembly(BinaryHeaderEnum binaryHeaderEnum) { }

	[Address(RVA = "0x11D25B4", Offset = "0x11D25B4", Length = "0x4")]
	[Token(Token = "0x6001F09")]
	internal void ReadBegin() { }

	[Address(RVA = "0x11D43A8", Offset = "0x11D43A8", Length = "0x1C")]
	[Token(Token = "0x6001F0B")]
	internal bool ReadBoolean() { }

	[Address(RVA = "0x11C2C90", Offset = "0x11C2C90", Length = "0x1C")]
	[Token(Token = "0x6001F0C")]
	internal byte ReadByte() { }

	[Address(RVA = "0x11D43C4", Offset = "0x11D43C4", Length = "0x7C")]
	[Token(Token = "0x6001F0E")]
	internal void ReadBytes(Byte[] byteA, int offset, int size) { }

	[Address(RVA = "0x11C4180", Offset = "0x11C4180", Length = "0x20")]
	[Token(Token = "0x6001F0D")]
	internal Byte[] ReadBytes(int length) { }

	[Address(RVA = "0x11D4440", Offset = "0x11D4440", Length = "0x1C")]
	[Token(Token = "0x6001F0F")]
	internal char ReadChar() { }

	[Address(RVA = "0x11D445C", Offset = "0x11D445C", Length = "0x20")]
	[Token(Token = "0x6001F10")]
	internal Char[] ReadChars(int length) { }

	[Address(RVA = "0x11D2BF4", Offset = "0x11D2BF4", Length = "0x19C")]
	[Token(Token = "0x6001F21")]
	internal void ReadCrossAppDomainMap() { }

	[Address(RVA = "0x11D45EC", Offset = "0x11D45EC", Length = "0x7C")]
	[Token(Token = "0x6001F1A")]
	internal DateTime ReadDateTime() { }

	[Address(RVA = "0x11D447C", Offset = "0x11D447C", Length = "0xB4")]
	[Token(Token = "0x6001F11")]
	internal decimal ReadDecimal() { }

	[Address(RVA = "0x11D4550", Offset = "0x11D4550", Length = "0x20")]
	[Token(Token = "0x6001F13")]
	internal double ReadDouble() { }

	[Address(RVA = "0x11D40BC", Offset = "0x11D40BC", Length = "0x4")]
	[Token(Token = "0x6001F0A")]
	internal void ReadEnd() { }

	[Address(RVA = "0x11D4570", Offset = "0x11D4570", Length = "0x20")]
	[Token(Token = "0x6001F14")]
	internal short ReadInt16() { }

	[Address(RVA = "0x11C2CCC", Offset = "0x11C2CCC", Length = "0x20")]
	[Token(Token = "0x6001F15")]
	internal int ReadInt32() { }

	[Address(RVA = "0x11D4590", Offset = "0x11D4590", Length = "0x20")]
	[Token(Token = "0x6001F16")]
	internal long ReadInt64() { }

	[Address(RVA = "0x11D3908", Offset = "0x11D3908", Length = "0x328")]
	[Token(Token = "0x6001F27")]
	private void ReadMemberPrimitiveTyped() { }

	[Address(RVA = "0x11D40C0", Offset = "0x11D40C0", Length = "0x258")]
	[Token(Token = "0x6001F2A")]
	private void ReadMemberPrimitiveUnTyped() { }

	[Address(RVA = "0x11D3C30", Offset = "0x11D3C30", Length = "0x198")]
	[Token(Token = "0x6001F2B")]
	private void ReadMemberReference() { }

	[Address(RVA = "0x11D3F6C", Offset = "0x11D3F6C", Length = "0x150")]
	[Token(Token = "0x6001F2D")]
	private void ReadMessageEnd() { }

	[Address(RVA = "0x11D28AC", Offset = "0x11D28AC", Length = "0x348")]
	[Token(Token = "0x6001F20")]
	private void ReadObject() { }

	[Address(RVA = "0x11D3DC8", Offset = "0x11D3DC8", Length = "0x1A4")]
	[Token(Token = "0x6001F2C")]
	private void ReadObjectNull(BinaryHeaderEnum binaryHeaderEnum) { }

	[Address(RVA = "0x11D2EA0", Offset = "0x11D2EA0", Length = "0x504")]
	[Token(Token = "0x6001F26")]
	private void ReadObjectString(BinaryHeaderEnum binaryHeaderEnum) { }

	[Address(RVA = "0x11D2D90", Offset = "0x11D2D90", Length = "0x8C")]
	[Token(Token = "0x6001F22")]
	internal void ReadObjectWithMap(BinaryHeaderEnum binaryHeaderEnum) { }

	[Address(RVA = "0x11D4770", Offset = "0x11D4770", Length = "0x408")]
	[Token(Token = "0x6001F23")]
	private void ReadObjectWithMap(BinaryObjectWithMap record) { }

	[Address(RVA = "0x11D4B78", Offset = "0x11D4B78", Length = "0x430")]
	[Token(Token = "0x6001F25")]
	private void ReadObjectWithMapTyped(BinaryObjectWithMapTyped record) { }

	[Address(RVA = "0x11D2E1C", Offset = "0x11D2E1C", Length = "0x84")]
	[Token(Token = "0x6001F24")]
	internal void ReadObjectWithMapTyped(BinaryHeaderEnum binaryHeaderEnum) { }

	[Address(RVA = "0x11D45B0", Offset = "0x11D45B0", Length = "0x1C")]
	[Token(Token = "0x6001F17")]
	internal sbyte ReadSByte() { }

	[Address(RVA = "0x11D25B8", Offset = "0x11D25B8", Length = "0xBC")]
	[Token(Token = "0x6001F1E")]
	internal void ReadSerializationHeaderRecord() { }

	[Address(RVA = "0x11D4530", Offset = "0x11D4530", Length = "0x20")]
	[Token(Token = "0x6001F12")]
	internal float ReadSingle() { }

	[Address(RVA = "0x11C2CAC", Offset = "0x11C2CAC", Length = "0x20")]
	[Token(Token = "0x6001F18")]
	internal string ReadString() { }

	[Address(RVA = "0x11D45CC", Offset = "0x11D45CC", Length = "0x20")]
	[Token(Token = "0x6001F19")]
	internal TimeSpan ReadTimeSpan() { }

	[Address(RVA = "0x11D4668", Offset = "0x11D4668", Length = "0x20")]
	[Token(Token = "0x6001F1B")]
	internal ushort ReadUInt16() { }

	[Address(RVA = "0x11D4688", Offset = "0x11D4688", Length = "0x20")]
	[Token(Token = "0x6001F1C")]
	internal uint ReadUInt32() { }

	[Address(RVA = "0x11D46A8", Offset = "0x11D46A8", Length = "0x20")]
	[Token(Token = "0x6001F1D")]
	internal ulong ReadUInt64() { }

	[Address(RVA = "0x11C4954", Offset = "0x11C4954", Length = "0x3D4")]
	[Token(Token = "0x6001F2E")]
	internal object ReadValue(InternalPrimitiveTypeE code) { }

	[Address(RVA = "0x11CD434", Offset = "0x11CD434", Length = "0x564")]
	[Token(Token = "0x6001F08")]
	internal void Run() { }

}

