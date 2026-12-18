namespace System.Data;

[Token(Token = "0x2000025")]
public class InternalDataCollectionBase : ICollection, IEnumerable
{
	[Token(Token = "0x40000E8")]
	internal static readonly CollectionChangeEventArgs s_refreshEventArgs; //Field offset: 0x0

	[Browsable(False)]
	[Token(Token = "0x17000071")]
	public override int Count
	{
		[Address(RVA = "0x146D9C4", Offset = "0x146D9C4", Length = "0x2C")]
		[Token(Token = "0x600030F")]
		 get { } //Length: 44
	}

	[Browsable(False)]
	[Token(Token = "0x17000072")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x146DA64", Offset = "0x146DA64", Length = "0x8")]
		[Token(Token = "0x6000312")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000074")]
	protected override ArrayList List
	{
		[Address(RVA = "0x146DB1C", Offset = "0x146DB1C", Length = "0x8")]
		[Token(Token = "0x6000315")]
		 get { } //Length: 8
	}

	[Browsable(False)]
	[Token(Token = "0x17000073")]
	public override object SyncRoot
	{
		[Address(RVA = "0x146DB18", Offset = "0x146DB18", Length = "0x4")]
		[Token(Token = "0x6000314")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x146DB2C", Offset = "0x146DB2C", Length = "0x78")]
	[Token(Token = "0x6000317")]
	private static InternalDataCollectionBase() { }

	[Address(RVA = "0x146DB24", Offset = "0x146DB24", Length = "0x8")]
	[Token(Token = "0x6000316")]
	public InternalDataCollectionBase() { }

	[Address(RVA = "0x146D9F0", Offset = "0x146D9F0", Length = "0x48")]
	[Token(Token = "0x6000310")]
	public override void CopyTo(Array ar, int index) { }

	[Address(RVA = "0x146D9C4", Offset = "0x146D9C4", Length = "0x2C")]
	[Token(Token = "0x600030F")]
	public override int get_Count() { }

	[Address(RVA = "0x146DA64", Offset = "0x146DA64", Length = "0x8")]
	[Token(Token = "0x6000312")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x146DB1C", Offset = "0x146DB1C", Length = "0x8")]
	[Token(Token = "0x6000315")]
	protected override ArrayList get_List() { }

	[Address(RVA = "0x146DB18", Offset = "0x146DB18", Length = "0x4")]
	[Token(Token = "0x6000314")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x146DA38", Offset = "0x146DA38", Length = "0x2C")]
	[Token(Token = "0x6000311")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x146DA6C", Offset = "0x146DA6C", Length = "0xAC")]
	[Token(Token = "0x6000313")]
	internal int NamesEqual(string s1, string s2, bool fCaseSensitive, CultureInfo locale) { }

}

