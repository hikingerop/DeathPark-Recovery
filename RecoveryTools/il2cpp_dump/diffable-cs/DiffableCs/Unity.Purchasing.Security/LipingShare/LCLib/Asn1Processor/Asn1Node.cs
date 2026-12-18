namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000003")]
internal class Asn1Node
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000005")]
	private byte tag; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000006")]
	private long dataOffset; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000007")]
	private long dataLength; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000008")]
	private long lengthFieldBytes; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000009")]
	private Byte[] data; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400000A")]
	private ArrayList childNodeList; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400000B")]
	private byte unusedBits; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400000C")]
	private long deepness; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400000D")]
	private string path; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400000E")]
	private Asn1Node parentNode; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400000F")]
	private bool requireRecalculatePar; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4000010")]
	private bool isIndefiniteLength; //Field offset: 0x61
	[FieldOffset(Offset = "0x62")]
	[Token(Token = "0x4000011")]
	private bool parseEncapsulatedData; //Field offset: 0x62

	[Token(Token = "0x17000004")]
	public override long ChildNodeCount
	{
		[Address(RVA = "0x189DB7C", Offset = "0x189DB7C", Length = "0x2C")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000008")]
	public override Byte[] Data
	{
		[Address(RVA = "0x189F8E8", Offset = "0x189F8E8", Length = "0x188")]
		[Token(Token = "0x6000016")]
		 get { } //Length: 392
	}

	[Token(Token = "0x17000007")]
	public override long DataLength
	{
		[Address(RVA = "0x189F8E0", Offset = "0x189F8E0", Length = "0x8")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public override long Deepness
	{
		[Address(RVA = "0x189FA70", Offset = "0x189FA70", Length = "0x8")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000001")]
	public bool IsIndefiniteLength
	{
		[Address(RVA = "0x189D8C8", Offset = "0x189D8C8", Length = "0x8")]
		[Token(Token = "0x6000007")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	public override byte MaskedTag
	{
		[Address(RVA = "0x189D8D8", Offset = "0x189D8D8", Length = "0xC")]
		[Token(Token = "0x6000009")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000006")]
	public override Asn1Node ParentNode
	{
		[Address(RVA = "0x189E40C", Offset = "0x189E40C", Length = "0x8")]
		[Token(Token = "0x6000012")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000A")]
	protected bool RequireRecalculatePar
	{
		[Address(RVA = "0x189FA78", Offset = "0x189FA78", Length = "0x8")]
		[Token(Token = "0x6000018")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	public override byte Tag
	{
		[Address(RVA = "0x189D8D0", Offset = "0x189D8D0", Length = "0x8")]
		[Token(Token = "0x6000008")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	public override string TagName
	{
		[Address(RVA = "0x189DFAC", Offset = "0x189DFAC", Length = "0x58")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x189CE6C", Offset = "0x189CE6C", Length = "0x94")]
	[Token(Token = "0x6000001")]
	private Asn1Node(Asn1Node parentNode, long dataOffset) { }

	[Address(RVA = "0x189D85C", Offset = "0x189D85C", Length = "0x6C")]
	[Token(Token = "0x6000006")]
	public Asn1Node() { }

	[Address(RVA = "0x189DED0", Offset = "0x189DED0", Length = "0x30")]
	[Token(Token = "0x600000D")]
	public override void AddChild(Asn1Node xdata) { }

	[Address(RVA = "0x189FF14", Offset = "0x189FF14", Length = "0x30")]
	[Token(Token = "0x6000020")]
	private bool AreTagsOk() { }

	[Address(RVA = "0x18A06E0", Offset = "0x18A06E0", Length = "0x4C")]
	[Token(Token = "0x600002D")]
	private long CalculateListEncodeFieldBytesAndOffset(Stream xdata, long start) { }

	[Address(RVA = "0x189DD94", Offset = "0x189DD94", Length = "0xE8")]
	[Token(Token = "0x600000C")]
	public override void ClearAll() { }

	[Address(RVA = "0x18A095C", Offset = "0x18A095C", Length = "0xE0")]
	[Token(Token = "0x6000032")]
	private bool CreateAndAddChildNode(Stream secData, ref long offset) { }

	[Address(RVA = "0x18A07C4", Offset = "0x18A07C4", Length = "0x11C")]
	[Token(Token = "0x6000030")]
	private Stream CreateAndPrepareListDecodeMemoryStreamKnownLength(Stream xdata) { }

	[Address(RVA = "0x18A0B44", Offset = "0x18A0B44", Length = "0x74")]
	[Token(Token = "0x6000036")]
	private Asn1EndOfIndefiniteLengthNodeType DetectEndOfIndefiniteListContents(Stream xdata) { }

	[Address(RVA = "0x189D35C", Offset = "0x189D35C", Length = "0x210")]
	[Token(Token = "0x6000005")]
	private string FormatLineHexString(string lStr, int indent, int lineLen, string msg) { }

	[Address(RVA = "0x189D56C", Offset = "0x189D56C", Length = "0x258")]
	[Token(Token = "0x6000004")]
	private string FormatLineString(string lStr, int indent, int lineLen, string msg) { }

	[Address(RVA = "0x189FD30", Offset = "0x189FD30", Length = "0x138")]
	[Token(Token = "0x600001F")]
	protected bool GeneralDecode(Stream xdata) { }

	[Address(RVA = "0x189FF44", Offset = "0x189FF44", Length = "0x5C")]
	[Token(Token = "0x6000025")]
	private bool GeneralDecodeIndefiniteLength(Stream xdata, long nodeMaxLen) { }

	[Address(RVA = "0x18A0048", Offset = "0x18A0048", Length = "0x80")]
	[Token(Token = "0x6000023")]
	private bool GeneralDecodeKnownLength(Stream xdata) { }

	[Address(RVA = "0x189FFA0", Offset = "0x189FFA0", Length = "0x3C")]
	[Token(Token = "0x6000021")]
	private bool GeneralDecodeKnownLengthWithChecks(Stream xdata, long start, long nodeMaxLen) { }

	[Address(RVA = "0x189DB7C", Offset = "0x189DB7C", Length = "0x2C")]
	[Token(Token = "0x600000F")]
	public override long get_ChildNodeCount() { }

	[Address(RVA = "0x189F8E8", Offset = "0x189F8E8", Length = "0x188")]
	[Token(Token = "0x6000016")]
	public override Byte[] get_Data() { }

	[Address(RVA = "0x189F8E0", Offset = "0x189F8E0", Length = "0x8")]
	[Token(Token = "0x6000015")]
	public override long get_DataLength() { }

	[Address(RVA = "0x189FA70", Offset = "0x189FA70", Length = "0x8")]
	[Token(Token = "0x6000017")]
	public override long get_Deepness() { }

	[Address(RVA = "0x189D8C8", Offset = "0x189D8C8", Length = "0x8")]
	[Token(Token = "0x6000007")]
	public bool get_IsIndefiniteLength() { }

	[Address(RVA = "0x189D8D8", Offset = "0x189D8D8", Length = "0xC")]
	[Token(Token = "0x6000009")]
	public override byte get_MaskedTag() { }

	[Address(RVA = "0x189E40C", Offset = "0x189E40C", Length = "0x8")]
	[Token(Token = "0x6000012")]
	public override Asn1Node get_ParentNode() { }

	[Address(RVA = "0x189D8D0", Offset = "0x189D8D0", Length = "0x8")]
	[Token(Token = "0x6000008")]
	public override byte get_Tag() { }

	[Address(RVA = "0x189DFAC", Offset = "0x189DFAC", Length = "0x58")]
	[Token(Token = "0x6000011")]
	public override string get_TagName() { }

	[Address(RVA = "0x189DCD8", Offset = "0x189DCD8", Length = "0xBC")]
	[Token(Token = "0x6000010")]
	public override Asn1Node GetChildNode(int index) { }

	[Address(RVA = "0x189F56C", Offset = "0x189F56C", Length = "0x1E0")]
	[Token(Token = "0x6000014")]
	public override string GetDataStr(bool pureHexMode) { }

	[Address(RVA = "0x189CF8C", Offset = "0x189CF8C", Length = "0x1C4")]
	[Token(Token = "0x6000003")]
	private string GetHexPrintingStr(Asn1Node startNode, string baseLine, string lStr, int lineLen) { }

	[Address(RVA = "0x189D150", Offset = "0x189D150", Length = "0xA0")]
	[Token(Token = "0x600001E")]
	protected string GetIndentStr(Asn1Node startNode) { }

	[Address(RVA = "0x189DF00", Offset = "0x189DF00", Length = "0xAC")]
	[Token(Token = "0x600000E")]
	private Asn1Node GetLastChild() { }

	[Address(RVA = "0x189F454", Offset = "0x189F454", Length = "0x118")]
	[Token(Token = "0x600001D")]
	protected string GetListStr(Asn1Node startNode, int lineLen) { }

	[Address(RVA = "0x189E414", Offset = "0x189E414", Length = "0xE50")]
	[Token(Token = "0x6000013")]
	public override string GetText(Asn1Node startNode, int lineLen) { }

	[Address(RVA = "0x18A072C", Offset = "0x18A072C", Length = "0x6C")]
	[Token(Token = "0x600002E")]
	private bool HandleBitStringTag(Stream xdata, ref long offset) { }

	[Address(RVA = "0x189CF00", Offset = "0x189CF00", Length = "0x8C")]
	[Token(Token = "0x6000002")]
	private void Init() { }

	[Address(RVA = "0x189D980", Offset = "0x189D980", Length = "0xD0")]
	[Token(Token = "0x6000038")]
	protected bool InternalLoadData(Stream xdata) { }

	[Address(RVA = "0x189FFDC", Offset = "0x189FFDC", Length = "0x6C")]
	[Token(Token = "0x6000022")]
	private bool IsGeneralStreamLengthOk(Stream xdata, long start, long nodeMaxLen) { }

	[Address(RVA = "0x18A0614", Offset = "0x18A0614", Length = "0x14")]
	[Token(Token = "0x600002B")]
	private bool IsListStreamLengthOk(Stream xdata, long childNodeMaxLen) { }

	[Address(RVA = "0x18A0308", Offset = "0x18A0308", Length = "0x24C")]
	[Token(Token = "0x6000029")]
	protected bool ListDecode(Stream xdata) { }

	[Address(RVA = "0x18A08E0", Offset = "0x18A08E0", Length = "0x7C")]
	[Token(Token = "0x6000031")]
	private bool ListDecodeChildNodesWithKnownLength(Stream secData, long offset) { }

	[Address(RVA = "0x18A0554", Offset = "0x18A0554", Length = "0xA4")]
	[Token(Token = "0x6000033")]
	private bool ListDecodeIndefiniteLength(Stream xdata, long start, long childNodeMaxLen) { }

	[Address(RVA = "0x18A0A3C", Offset = "0x18A0A3C", Length = "0x7C")]
	[Token(Token = "0x6000034")]
	private bool ListDecodeIndefiniteLengthInternal(Stream xdata, long offset, long childNodeMaxLen) { }

	[Address(RVA = "0x18A0628", Offset = "0x18A0628", Length = "0xB8")]
	[Token(Token = "0x600002C")]
	private bool ListDecodeKnownLength(Stream xdata, long start) { }

	[Address(RVA = "0x18A0798", Offset = "0x18A0798", Length = "0x2C")]
	[Token(Token = "0x600002F")]
	private bool ListDecodeKnownLengthInternal(Stream xdata, long offset) { }

	[Address(RVA = "0x18A05F8", Offset = "0x18A05F8", Length = "0x1C")]
	[Token(Token = "0x600002A")]
	private bool ListDecodeKnownLengthWithChecks(Stream xdata, long start, long childNodeMaxLen) { }

	[Address(RVA = "0x189D8E4", Offset = "0x189D8E4", Length = "0x9C")]
	[Token(Token = "0x600000A")]
	public override bool LoadData(Stream xdata) { }

	[Address(RVA = "0x18A01C4", Offset = "0x18A01C4", Length = "0x94")]
	[Token(Token = "0x6000027")]
	private long MeasureContentLength(Stream xdata) { }

	[Address(RVA = "0x18A0258", Offset = "0x18A0258", Length = "0xB0")]
	[Token(Token = "0x6000028")]
	private void ReadMeasuredLengthDataFromStart(Stream xdata, long startPosition, long length) { }

	[Address(RVA = "0x18A0BB8", Offset = "0x18A0BB8", Length = "0xC0")]
	[Token(Token = "0x6000037")]
	private bool ReadNextChildNodeOfIndefiniteListClearIfInvalid(Stream xdata, ref long offset, long childNodeMaxLen) { }

	[Address(RVA = "0x18A0AB8", Offset = "0x18A0AB8", Length = "0x8C")]
	[Token(Token = "0x6000035")]
	private bool ReadNextChildNodeOrEndFooterOfIndefiniteListClearIfInvalid(Stream xdata, ref long offset, long childNodeMaxLen) { }

	[Address(RVA = "0x18A00C8", Offset = "0x18A00C8", Length = "0x84")]
	[Token(Token = "0x6000024")]
	private void ReadStreamDataDefiniteLength(Stream xdata, int length) { }

	[Address(RVA = "0x18A014C", Offset = "0x18A014C", Length = "0x78")]
	[Token(Token = "0x6000026")]
	private bool ReadStreamDataIndefiniteLength(Stream xdata, long nodeMaxLen) { }

	[Address(RVA = "0x189DE7C", Offset = "0x189DE7C", Length = "0x54")]
	[Token(Token = "0x6000019")]
	protected void RecalculateTreePar() { }

	[Address(RVA = "0x189FA80", Offset = "0x189FA80", Length = "0xCC")]
	[Token(Token = "0x600001A")]
	protected static long ResetBranchDataLength(Asn1Node node) { }

	[Address(RVA = "0x189FB4C", Offset = "0x189FB4C", Length = "0x128")]
	[Token(Token = "0x600001C")]
	protected void ResetChildNodePar(Asn1Node xNode, long subOffset) { }

	[Address(RVA = "0x189FC74", Offset = "0x189FC74", Length = "0xBC")]
	[Token(Token = "0x600001B")]
	protected static void ResetDataLengthFieldWidth(Asn1Node node) { }

	[Address(RVA = "0x189DA50", Offset = "0x189DA50", Length = "0x12C")]
	[Token(Token = "0x600000B")]
	public override bool SaveData(Stream xdata) { }

	[Address(RVA = "0x189FA78", Offset = "0x189FA78", Length = "0x8")]
	[Token(Token = "0x6000018")]
	protected void set_RequireRecalculatePar(bool value) { }

}

