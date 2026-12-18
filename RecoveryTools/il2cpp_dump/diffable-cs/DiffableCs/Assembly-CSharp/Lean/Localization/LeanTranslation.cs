namespace Lean.Localization;

[Token(Token = "0x200029F")]
public class LeanTranslation
{
	[Token(Token = "0x20002A0")]
	internal struct Entry
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000ADA")]
		public string Language; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ADB")]
		public object Owner; //Field offset: 0x8

	}

	[Token(Token = "0x4000AD6")]
	private static bool buffering; //Field offset: 0x0
	[Token(Token = "0x4000AD7")]
	private static StringBuilder current; //Field offset: 0x8
	[Token(Token = "0x4000AD8")]
	private static StringBuilder buffer; //Field offset: 0x10
	[Token(Token = "0x4000AD9")]
	private static List<LeanToken> tokens; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000AD2")]
	private string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AD3")]
	public object Data; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AD4")]
	public bool Primary; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AD5")]
	private List<Entry> entries; //Field offset: 0x28

	[Token(Token = "0x170002B4")]
	public List<Entry> Entries
	{
		[Address(RVA = "0xE99B7C", Offset = "0xE99B7C", Length = "0x8")]
		[Token(Token = "0x6000E6E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B3")]
	public string Name
	{
		[Address(RVA = "0xE99B74", Offset = "0xE99B74", Length = "0x8")]
		[Token(Token = "0x6000E6D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE9A2BC", Offset = "0xE9A2BC", Length = "0xE0")]
	[Token(Token = "0x6000E75")]
	private static LeanTranslation() { }

	[Address(RVA = "0xE96744", Offset = "0xE96744", Length = "0x88")]
	[Token(Token = "0x6000E6F")]
	public LeanTranslation(string newName) { }

	[Address(RVA = "0xE976C4", Offset = "0xE976C4", Length = "0xA0")]
	[Token(Token = "0x6000E71")]
	public void Clear() { }

	[Address(RVA = "0xE99C48", Offset = "0xE99C48", Length = "0x5B4")]
	[Token(Token = "0x6000E73")]
	public static string FormatText(string rawText, string currentText, LeanLocalizedBehaviour behaviour) { }

	[Address(RVA = "0xE99B7C", Offset = "0xE99B7C", Length = "0x8")]
	[Token(Token = "0x6000E6E")]
	public List<Entry> get_Entries() { }

	[Address(RVA = "0xE99B74", Offset = "0xE99B74", Length = "0x8")]
	[Token(Token = "0x6000E6D")]
	public string get_Name() { }

	[Address(RVA = "0xE99B84", Offset = "0xE99B84", Length = "0xC4")]
	[Token(Token = "0x6000E72")]
	public int LanguageCount(string language) { }

	[Address(RVA = "0xE9A1FC", Offset = "0xE9A1FC", Length = "0xC0")]
	[Token(Token = "0x6000E74")]
	private static bool Match(string a, StringBuilder b) { }

	[Address(RVA = "0xE98B18", Offset = "0xE98B18", Length = "0x74")]
	[Token(Token = "0x6000E70")]
	public void Register(string language, object owner) { }

}

