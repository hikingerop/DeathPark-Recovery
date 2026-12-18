namespace System.Xml.Schema;

[Token(Token = "0x200015A")]
internal class TypedObject
{
	[Token(Token = "0x200015B")]
	private class DecimalStruct
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000749")]
		private bool isDecimal; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400074A")]
		private Decimal[] dvalue; //Field offset: 0x18

		[Token(Token = "0x170003DD")]
		public Decimal[] Dvalue
		{
			[Address(RVA = "0x169124C", Offset = "0x169124C", Length = "0x8")]
			[Token(Token = "0x6000ED7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170003DC")]
		public bool IsDecimal
		{
			[Address(RVA = "0x169123C", Offset = "0x169123C", Length = "0x8")]
			[Token(Token = "0x6000ED5")]
			 get { } //Length: 8
			[Address(RVA = "0x1691244", Offset = "0x1691244", Length = "0x8")]
			[Token(Token = "0x6000ED6")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1690E68", Offset = "0x1690E68", Length = "0x5C")]
		[Token(Token = "0x6000ED8")]
		public DecimalStruct() { }

		[Address(RVA = "0x1690E00", Offset = "0x1690E00", Length = "0x68")]
		[Token(Token = "0x6000ED9")]
		public DecimalStruct(int dim) { }

		[Address(RVA = "0x169124C", Offset = "0x169124C", Length = "0x8")]
		[Token(Token = "0x6000ED7")]
		public Decimal[] get_Dvalue() { }

		[Address(RVA = "0x169123C", Offset = "0x169123C", Length = "0x8")]
		[Token(Token = "0x6000ED5")]
		public bool get_IsDecimal() { }

		[Address(RVA = "0x1691244", Offset = "0x1691244", Length = "0x8")]
		[Token(Token = "0x6000ED6")]
		public void set_IsDecimal(bool value) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000743")]
	private DecimalStruct dstruct; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000744")]
	private object ovalue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000745")]
	private string svalue; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000746")]
	private XmlSchemaDatatype xsdtype; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000747")]
	private int dim; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000748")]
	private bool isList; //Field offset: 0x34

	[Token(Token = "0x170003D6")]
	public int Dim
	{
		[Address(RVA = "0x16909F4", Offset = "0x16909F4", Length = "0x8")]
		[Token(Token = "0x6000ECA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003D9")]
	public Decimal[] Dvalue
	{
		[Address(RVA = "0x1690A1C", Offset = "0x1690A1C", Length = "0x18")]
		[Token(Token = "0x6000ECD")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170003D8")]
	public bool IsDecimal
	{
		[Address(RVA = "0x1690A04", Offset = "0x1690A04", Length = "0x18")]
		[Token(Token = "0x6000ECC")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170003D7")]
	public bool IsList
	{
		[Address(RVA = "0x16909FC", Offset = "0x16909FC", Length = "0x8")]
		[Token(Token = "0x6000ECB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003DB")]
	public XmlSchemaDatatype Type
	{
		[Address(RVA = "0x1690A3C", Offset = "0x1690A3C", Length = "0x8")]
		[Token(Token = "0x6000ECF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003DA")]
	public object Value
	{
		[Address(RVA = "0x1690A34", Offset = "0x1690A34", Length = "0x8")]
		[Token(Token = "0x6000ECE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1690A44", Offset = "0x1690A44", Length = "0x150")]
	[Token(Token = "0x6000ED0")]
	public TypedObject(object obj, string svalue, XmlSchemaDatatype xsdtype) { }

	[Address(RVA = "0x1690FD8", Offset = "0x1690FD8", Length = "0x264")]
	[Token(Token = "0x6000ED4")]
	public bool Equals(TypedObject other) { }

	[Address(RVA = "0x16909F4", Offset = "0x16909F4", Length = "0x8")]
	[Token(Token = "0x6000ECA")]
	public int get_Dim() { }

	[Address(RVA = "0x1690A1C", Offset = "0x1690A1C", Length = "0x18")]
	[Token(Token = "0x6000ECD")]
	public Decimal[] get_Dvalue() { }

	[Address(RVA = "0x1690A04", Offset = "0x1690A04", Length = "0x18")]
	[Token(Token = "0x6000ECC")]
	public bool get_IsDecimal() { }

	[Address(RVA = "0x16909FC", Offset = "0x16909FC", Length = "0x8")]
	[Token(Token = "0x6000ECB")]
	public bool get_IsList() { }

	[Address(RVA = "0x1690A3C", Offset = "0x1690A3C", Length = "0x8")]
	[Token(Token = "0x6000ECF")]
	public XmlSchemaDatatype get_Type() { }

	[Address(RVA = "0x1690A34", Offset = "0x1690A34", Length = "0x8")]
	[Token(Token = "0x6000ECE")]
	public object get_Value() { }

	[Address(RVA = "0x1690EC4", Offset = "0x1690EC4", Length = "0x114")]
	[Token(Token = "0x6000ED3")]
	private bool ListDValueEquals(TypedObject other) { }

	[Address(RVA = "0x1690B9C", Offset = "0x1690B9C", Length = "0x264")]
	[Token(Token = "0x6000ED2")]
	public void SetDecimal() { }

	[Address(RVA = "0x1690B94", Offset = "0x1690B94", Length = "0x8")]
	[Token(Token = "0x6000ED1")]
	public virtual string ToString() { }

}

