namespace Lean.Localization;

[AddComponentMenu("Lean/Localization/Lean Phrase")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[HelpURL("http://carloswilkes.github.io/Documentation/LeanLocalization#LeanPhrase")]
[Token(Token = "0x2000298")]
public class LeanPhrase : LeanSource
{
	[Token(Token = "0x2000299")]
	internal enum DataType
	{
		Text = 0,
		Object = 1,
		Sprite = 2,
	}

	[Token(Token = "0x200029A")]
	internal class Entry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AC5")]
		public string Language; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AC6")]
		public string Text; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AC7")]
		public object Object; //Field offset: 0x20

		[Address(RVA = "0xE98EAC", Offset = "0xE98EAC", Length = "0x8")]
		[Token(Token = "0x6000E53")]
		public Entry() { }

	}

	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000ABF")]
	private DataType data; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[FormerlySerializedAs("translations")]
	[SerializeField]
	[Token(Token = "0x4000AC0")]
	private List<Entry> entries; //Field offset: 0x30

	[Token(Token = "0x170002AF")]
	public DataType Data
	{
		[Address(RVA = "0xE98898", Offset = "0xE98898", Length = "0x8")]
		[Token(Token = "0x6000E49")]
		 get { } //Length: 8
		[Address(RVA = "0xE98890", Offset = "0xE98890", Length = "0x8")]
		[Token(Token = "0x6000E48")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002B0")]
	public List<Entry> Entries
	{
		[Address(RVA = "0xE988A0", Offset = "0xE988A0", Length = "0x78")]
		[Token(Token = "0x6000E4A")]
		 get { } //Length: 120
	}

	[Address(RVA = "0xE98EB4", Offset = "0xE98EB4", Length = "0x58")]
	[Token(Token = "0x6000E52")]
	public LeanPhrase() { }

	[Address(RVA = "0xE98D90", Offset = "0xE98D90", Length = "0x11C")]
	[Token(Token = "0x6000E51")]
	public Entry AddEntry(string languageName, string text = null, object obj = null) { }

	[Address(RVA = "0xE98918", Offset = "0xE98918", Length = "0x98")]
	[Token(Token = "0x6000E4B")]
	public void Clear() { }

	[Address(RVA = "0xE989B0", Offset = "0xE989B0", Length = "0x168")]
	[Token(Token = "0x6000E4C")]
	public virtual void Compile(string primaryLanguage, string secondaryLanguage) { }

	[Address(RVA = "0xE98B8C", Offset = "0xE98B8C", Length = "0x4C")]
	[Token(Token = "0x6000E4D")]
	private void Compile(LeanTranslation translation, Entry entry, bool primary) { }

	[Address(RVA = "0xE98BD8", Offset = "0xE98BD8", Length = "0x20")]
	[Token(Token = "0x6000E4E")]
	private void Compile(LeanTranslation translation, object data, bool primary) { }

	[Address(RVA = "0xE98898", Offset = "0xE98898", Length = "0x8")]
	[Token(Token = "0x6000E49")]
	public DataType get_Data() { }

	[Address(RVA = "0xE988A0", Offset = "0xE988A0", Length = "0x78")]
	[Token(Token = "0x6000E4A")]
	public List<Entry> get_Entries() { }

	[Address(RVA = "0xE98CC4", Offset = "0xE98CC4", Length = "0xCC")]
	[Token(Token = "0x6000E50")]
	public void RemoveTranslation(string languageName) { }

	[Address(RVA = "0xE98890", Offset = "0xE98890", Length = "0x8")]
	[Token(Token = "0x6000E48")]
	public void set_Data(DataType value) { }

	[Address(RVA = "0xE98BF8", Offset = "0xE98BF8", Length = "0xCC")]
	[Token(Token = "0x6000E4F")]
	public bool TryFindTranslation(string languageName, ref Entry entry) { }

}

