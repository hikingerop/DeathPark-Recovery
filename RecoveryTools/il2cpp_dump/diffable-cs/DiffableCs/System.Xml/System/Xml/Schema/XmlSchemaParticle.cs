namespace System.Xml.Schema;

[Token(Token = "0x2000239")]
public abstract class XmlSchemaParticle : XmlSchemaAnnotated
{
	[Token(Token = "0x200023B")]
	private class EmptyParticle : XmlSchemaParticle
	{

		[Token(Token = "0x1700062F")]
		internal virtual bool IsEmpty
		{
			[Address(RVA = "0x15BD638", Offset = "0x15BD638", Length = "0x8")]
			[Token(Token = "0x6001635")]
			internal get { } //Length: 8
		}

		[Address(RVA = "0x15BD5E4", Offset = "0x15BD5E4", Length = "0x54")]
		[Token(Token = "0x6001636")]
		public EmptyParticle() { }

		[Address(RVA = "0x15BD638", Offset = "0x15BD638", Length = "0x8")]
		[Token(Token = "0x6001635")]
		internal virtual bool get_IsEmpty() { }

	}

	[Flags]
	[Token(Token = "0x200023A")]
	private enum Occurs
	{
		None = 0,
		Min = 1,
		Max = 2,
	}

	[Token(Token = "0x4000BB9")]
	internal static readonly XmlSchemaParticle Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BB6")]
	private decimal minOccurs; //Field offset: 0x50
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BB7")]
	private decimal maxOccurs; //Field offset: 0x60
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000BB8")]
	private Occurs flags; //Field offset: 0x70

	[Token(Token = "0x1700062D")]
	internal override bool IsEmpty
	{
		[Address(RVA = "0x15BD30C", Offset = "0x15BD30C", Length = "0x6C")]
		[Token(Token = "0x6001630")]
		internal get { } //Length: 108
	}

	[Token(Token = "0x1700062C")]
	[XmlIgnore]
	public decimal MaxOccurs
	{
		[Address(RVA = "0x15BD19C", Offset = "0x15BD19C", Length = "0xC")]
		[Token(Token = "0x600162E")]
		 get { } //Length: 12
		[Address(RVA = "0x15BD1A8", Offset = "0x15BD1A8", Length = "0x164")]
		[Token(Token = "0x600162F")]
		 set { } //Length: 356
	}

	[Token(Token = "0x1700062A")]
	[XmlAttribute("maxOccurs")]
	public string MaxOccursString
	{
		[Address(RVA = "0x15BCD14", Offset = "0x15BCD14", Length = "0x124")]
		[Token(Token = "0x600162A")]
		 get { } //Length: 292
		[Address(RVA = "0x15BCE38", Offset = "0x15BCE38", Length = "0x22C")]
		[Token(Token = "0x600162B")]
		 set { } //Length: 556
	}

	[Token(Token = "0x1700062B")]
	[XmlIgnore]
	public decimal MinOccurs
	{
		[Address(RVA = "0x15BD064", Offset = "0x15BD064", Length = "0xC")]
		[Token(Token = "0x600162C")]
		 get { } //Length: 12
		[Address(RVA = "0x15BD070", Offset = "0x15BD070", Length = "0x12C")]
		[Token(Token = "0x600162D")]
		 set { } //Length: 300
	}

	[Token(Token = "0x17000629")]
	[XmlAttribute("minOccurs")]
	public string MinOccursString
	{
		[Address(RVA = "0x15BCB48", Offset = "0x15BCB48", Length = "0x78")]
		[Token(Token = "0x6001628")]
		 get { } //Length: 120
		[Address(RVA = "0x15BCBC0", Offset = "0x15BCBC0", Length = "0x154")]
		[Token(Token = "0x6001629")]
		 set { } //Length: 340
	}

	[Token(Token = "0x1700062E")]
	internal override string NameString
	{
		[Address(RVA = "0x15BD378", Offset = "0x15BD378", Length = "0x18")]
		[Token(Token = "0x6001631")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x15BD578", Offset = "0x15BD578", Length = "0x6C")]
	[Token(Token = "0x6001634")]
	private static XmlSchemaParticle() { }

	[Address(RVA = "0x15BD504", Offset = "0x15BD504", Length = "0x74")]
	[Token(Token = "0x6001633")]
	protected XmlSchemaParticle() { }

	[Address(RVA = "0x15BD30C", Offset = "0x15BD30C", Length = "0x6C")]
	[Token(Token = "0x6001630")]
	internal override bool get_IsEmpty() { }

	[Address(RVA = "0x15BD19C", Offset = "0x15BD19C", Length = "0xC")]
	[Token(Token = "0x600162E")]
	public decimal get_MaxOccurs() { }

	[Address(RVA = "0x15BCD14", Offset = "0x15BCD14", Length = "0x124")]
	[Token(Token = "0x600162A")]
	public string get_MaxOccursString() { }

	[Address(RVA = "0x15BD064", Offset = "0x15BD064", Length = "0xC")]
	[Token(Token = "0x600162C")]
	public decimal get_MinOccurs() { }

	[Address(RVA = "0x15BCB48", Offset = "0x15BCB48", Length = "0x78")]
	[Token(Token = "0x6001628")]
	public string get_MinOccursString() { }

	[Address(RVA = "0x15BD378", Offset = "0x15BD378", Length = "0x18")]
	[Token(Token = "0x6001631")]
	internal override string get_NameString() { }

	[Address(RVA = "0x15BD390", Offset = "0x15BD390", Length = "0x174")]
	[Token(Token = "0x6001632")]
	internal XmlQualifiedName GetQualifiedName() { }

	[Address(RVA = "0x15BD1A8", Offset = "0x15BD1A8", Length = "0x164")]
	[Token(Token = "0x600162F")]
	public void set_MaxOccurs(decimal value) { }

	[Address(RVA = "0x15BCE38", Offset = "0x15BCE38", Length = "0x22C")]
	[Token(Token = "0x600162B")]
	public void set_MaxOccursString(string value) { }

	[Address(RVA = "0x15BD070", Offset = "0x15BD070", Length = "0x12C")]
	[Token(Token = "0x600162D")]
	public void set_MinOccurs(decimal value) { }

	[Address(RVA = "0x15BCBC0", Offset = "0x15BCBC0", Length = "0x154")]
	[Token(Token = "0x6001629")]
	public void set_MinOccursString(string value) { }

}

