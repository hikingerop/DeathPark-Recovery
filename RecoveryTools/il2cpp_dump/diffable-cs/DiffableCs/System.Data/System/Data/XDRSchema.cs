namespace System.Data;

[Token(Token = "0x200008F")]
internal sealed class XDRSchema : XMLSchema
{
	[Token(Token = "0x2000090")]
	private sealed class NameType : IComparable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002D3")]
		public string name; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002D4")]
		public Type type; //Field offset: 0x18

		[Address(RVA = "0x14A76AC", Offset = "0x14A76AC", Length = "0x2C")]
		[Token(Token = "0x6000755")]
		public NameType(string n, Type t) { }

		[Address(RVA = "0x14A76D8", Offset = "0x14A76D8", Length = "0x3C")]
		[Token(Token = "0x6000756")]
		public override int CompareTo(object obj) { }

	}

	[Token(Token = "0x40002D0")]
	private static readonly Char[] s_colonArray; //Field offset: 0x0
	[Token(Token = "0x40002D1")]
	private static NameType[] s_mapNameTypeXdr; //Field offset: 0x8
	[Token(Token = "0x40002D2")]
	private static NameType s_enumerationNameType; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002CC")]
	internal string _schemaName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002CD")]
	internal string _schemaUri; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002CE")]
	internal XmlElement _schemaRoot; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002CF")]
	internal DataSet _ds; //Field offset: 0x28

	[Address(RVA = "0x14A6904", Offset = "0x14A6904", Length = "0xDA8")]
	[Token(Token = "0x6000754")]
	private static XDRSchema() { }

	[Address(RVA = "0x14A3EB0", Offset = "0x14A3EB0", Length = "0x40")]
	[Token(Token = "0x6000745")]
	internal XDRSchema(DataSet ds, bool fInline) { }

	[Address(RVA = "0x14A5220", Offset = "0x14A5220", Length = "0xD4")]
	[Token(Token = "0x600074B")]
	private static NameType FindNameType(string name) { }

	[Address(RVA = "0x14A432C", Offset = "0x14A432C", Length = "0x318")]
	[Token(Token = "0x6000747")]
	internal XmlElement FindTypeNode(XmlElement node) { }

	[Address(RVA = "0x14A5440", Offset = "0x14A5440", Length = "0x178")]
	[Token(Token = "0x600074D")]
	internal string GetInstanceName(XmlElement node) { }

	[Address(RVA = "0x14A4974", Offset = "0x14A4974", Length = "0x10")]
	[Token(Token = "0x600074F")]
	internal void GetMinMax(XmlElement elNode, ref int minOccurs, ref int maxOccurs) { }

	[Address(RVA = "0x14A5F30", Offset = "0x14A5F30", Length = "0x3D4")]
	[Token(Token = "0x6000750")]
	internal void GetMinMax(XmlElement elNode, bool isAttribute, ref int minOccurs, ref int maxOccurs) { }

	[Address(RVA = "0x14A55B8", Offset = "0x14A55B8", Length = "0x850")]
	[Token(Token = "0x600074E")]
	internal void HandleColumn(XmlElement node, DataTable table) { }

	[Address(RVA = "0x14A416C", Offset = "0x14A416C", Length = "0x1C0")]
	[Token(Token = "0x600074A")]
	internal DataTable HandleTable(XmlElement node) { }

	[Address(RVA = "0x14A671C", Offset = "0x14A671C", Length = "0x1E8")]
	[Token(Token = "0x6000751")]
	internal void HandleTypeNode(XmlElement typeNode, DataTable table, ArrayList tableChildren) { }

	[Address(RVA = "0x14A4984", Offset = "0x14A4984", Length = "0x230")]
	[Token(Token = "0x6000753")]
	internal DataTable InstantiateSimpleTable(DataSet dataSet, XmlElement node) { }

	[Address(RVA = "0x14A4BB4", Offset = "0x14A4BB4", Length = "0x66C")]
	[Token(Token = "0x6000752")]
	internal DataTable InstantiateTable(DataSet dataSet, XmlElement node, XmlElement typeNode) { }

	[Address(RVA = "0x14A4644", Offset = "0x14A4644", Length = "0x1D0")]
	[Token(Token = "0x6000748")]
	internal bool IsTextOnlyContent(XmlElement node) { }

	[Address(RVA = "0x14A4814", Offset = "0x14A4814", Length = "0x160")]
	[Token(Token = "0x6000749")]
	internal bool IsXDRField(XmlElement node, XmlElement typeNode) { }

	[Address(RVA = "0x14A3EF8", Offset = "0x14A3EF8", Length = "0x200")]
	[Token(Token = "0x6000746")]
	internal void LoadSchema(XmlElement schemaRoot, DataSet ds) { }

	[Address(RVA = "0x14A52F4", Offset = "0x14A52F4", Length = "0x14C")]
	[Token(Token = "0x600074C")]
	private Type ParseDataType(string dt, string dtValues) { }

}

