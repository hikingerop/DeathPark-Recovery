namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Language CSV")]
[ExecuteInEditMode]
[HelpURL("http://carloswilkes.github.io/Documentation/LeanLocalization#LeanLanguageCSV")]
[Token(Token = "0x2000292")]
public class LeanLanguageCSV : LeanSource
{
	[Token(Token = "0x2000293")]
	internal class Entry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AA7")]
		public string Name; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AA8")]
		public string Text; //Field offset: 0x18

		[Address(RVA = "0xE95D7C", Offset = "0xE95D7C", Length = "0x8")]
		[Token(Token = "0x6000E1C")]
		public Entry() { }

	}

	[Token(Token = "0x4000AA5")]
	private static readonly Char[] newlineCharacters; //Field offset: 0x0
	[Token(Token = "0x4000AA6")]
	private static Stack<Entry> entryPool; //Field offset: 0x8
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A9F")]
	public TextAsset Source; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[LeanLanguageName]
	[Token(Token = "0x4000AA0")]
	public string Language; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AA1")]
	public string Separator; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AA2")]
	public string NewLine; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000AA3")]
	public string Comment; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000AA4")]
	private List<Entry> entries; //Field offset: 0x50

	[Token(Token = "0x170002A9")]
	public List<Entry> Entries
	{
		[Address(RVA = "0xE95404", Offset = "0xE95404", Length = "0x78")]
		[Token(Token = "0x6000E16")]
		 get { } //Length: 120
	}

	[Address(RVA = "0xE95C9C", Offset = "0xE95C9C", Length = "0xE0")]
	[Token(Token = "0x6000E1B")]
	private static LeanLanguageCSV() { }

	[Address(RVA = "0xE95BE4", Offset = "0xE95BE4", Length = "0xB8")]
	[Token(Token = "0x6000E1A")]
	public LeanLanguageCSV() { }

	[Address(RVA = "0xE95AC0", Offset = "0xE95AC0", Length = "0x124")]
	[ContextMenu("Clear")]
	[Token(Token = "0x6000E18")]
	public void Clear() { }

	[Address(RVA = "0xE9547C", Offset = "0xE9547C", Length = "0x19C")]
	[Token(Token = "0x6000E17")]
	public virtual void Compile(string primaryLanguage, string secondaryLanguage) { }

	[Address(RVA = "0xE95404", Offset = "0xE95404", Length = "0x78")]
	[Token(Token = "0x6000E16")]
	public List<Entry> get_Entries() { }

	[Address(RVA = "0xE95618", Offset = "0xE95618", Length = "0x4A8")]
	[ContextMenu("Load From Source")]
	[Token(Token = "0x6000E19")]
	public void LoadFromSource() { }

}

