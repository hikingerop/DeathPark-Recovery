namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x2000540")]
public class TextInfo : ICloneable, IDeserializationCallback
{
	[Token(Token = "0x4001612")]
	internal static TextInfo s_Invariant; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x400160D")]
	private bool m_isReadOnly; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[OptionalField(VersionAdded = 3)]
	[Token(Token = "0x400160E")]
	private string m_cultureName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400160F")]
	private CultureData m_cultureData; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001610")]
	private string m_textInfoName; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001611")]
	private Nullable<Boolean> m_IsAsciiCasingSameAsInvariant; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4001613")]
	private string customCultureName; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x4001614")]
	internal bool m_useUserOverride; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x4001615")]
	internal int m_win32LangID; //Field offset: 0x44

	[ComVisible(False)]
	[Token(Token = "0x170005B6")]
	public string CultureName
	{
		[Address(RVA = "0x1214ED0", Offset = "0x1214ED0", Length = "0x8")]
		[Token(Token = "0x6002706")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005B5")]
	internal static TextInfo Invariant
	{
		[Address(RVA = "0x1214C84", Offset = "0x1214C84", Length = "0x98")]
		[Token(Token = "0x6002700")]
		internal get { } //Length: 152
	}

	[Token(Token = "0x170005B7")]
	private bool IsAsciiCasingSameAsInvariant
	{
		[Address(RVA = "0x1214FD4", Offset = "0x1214FD4", Length = "0x148")]
		[Token(Token = "0x6002710")]
		private get { } //Length: 328
	}

	[Address(RVA = "0x1215FD4", Offset = "0x1215FD4", Length = "0x38")]
	[Token(Token = "0x600271B")]
	internal TextInfo() { }

	[Address(RVA = "0x1214D1C", Offset = "0x1214D1C", Length = "0x3C")]
	[Token(Token = "0x6002701")]
	internal TextInfo(CultureData cultureData) { }

	[Address(RVA = "0x1215E94", Offset = "0x1215E94", Length = "0x140")]
	[Token(Token = "0x600271A")]
	internal void ChangeCase(ReadOnlySpan<Char> source, Span<Char> destination, bool toUpper) { }

	[Address(RVA = "0x1214ED8", Offset = "0x1214ED8", Length = "0x88")]
	[ComVisible(False)]
	[Token(Token = "0x6002707")]
	public override object Clone() { }

	[Address(RVA = "0x1215CFC", Offset = "0x1215CFC", Length = "0x98")]
	[Token(Token = "0x6002711")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1214ED0", Offset = "0x1214ED0", Length = "0x8")]
	[Token(Token = "0x6002706")]
	public string get_CultureName() { }

	[Address(RVA = "0x1214C84", Offset = "0x1214C84", Length = "0x98")]
	[Token(Token = "0x6002700")]
	internal static TextInfo get_Invariant() { }

	[Address(RVA = "0x1214FD4", Offset = "0x1214FD4", Length = "0x148")]
	[Token(Token = "0x6002710")]
	private bool get_IsAsciiCasingSameAsInvariant() { }

	[Address(RVA = "0x1215D94", Offset = "0x1215D94", Length = "0x1C")]
	[Token(Token = "0x6002712")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1214FC4", Offset = "0x1214FC4", Length = "0x10")]
	[Token(Token = "0x600270F")]
	private static bool IsAscii(char c) { }

	[Address(RVA = "0x1214E4C", Offset = "0x1214E4C", Length = "0x4")]
	[OnDeserialized]
	[Token(Token = "0x6002704")]
	private void OnDeserialized(StreamingContext ctx) { }

	[Address(RVA = "0x1214D60", Offset = "0x1214D60", Length = "0xEC")]
	[Token(Token = "0x6002703")]
	private void OnDeserialized() { }

	[Address(RVA = "0x1214D58", Offset = "0x1214D58", Length = "0x8")]
	[OnDeserializing]
	[Token(Token = "0x6002702")]
	private void OnDeserializing(StreamingContext ctx) { }

	[Address(RVA = "0x1214E50", Offset = "0x1214E50", Length = "0x80")]
	[OnSerializing]
	[Token(Token = "0x6002705")]
	private void OnSerializing(StreamingContext ctx) { }

	[Address(RVA = "0x1214F60", Offset = "0x1214F60", Length = "0x8")]
	[Token(Token = "0x6002708")]
	internal void SetReadOnlyState(bool readOnly) { }

	[Address(RVA = "0x1215E08", Offset = "0x1215E08", Length = "0x4")]
	[Token(Token = "0x6002714")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[Address(RVA = "0x121559C", Offset = "0x121559C", Length = "0x54")]
	[Token(Token = "0x600270A")]
	public override string ToLower(string str) { }

	[Address(RVA = "0x1214F68", Offset = "0x1214F68", Length = "0x5C")]
	[Token(Token = "0x6002709")]
	public override char ToLower(char c) { }

	[Address(RVA = "0x121511C", Offset = "0x121511C", Length = "0x18")]
	[Token(Token = "0x600270B")]
	private static char ToLowerAsciiInvariant(char c) { }

	[Address(RVA = "0x12155F0", Offset = "0x12155F0", Length = "0xC4")]
	[Token(Token = "0x6002716")]
	private string ToLowerInternal(string str) { }

	[Address(RVA = "0x1215134", Offset = "0x1215134", Length = "0x468")]
	[Token(Token = "0x6002718")]
	private char ToLowerInternal(char c) { }

	[Address(RVA = "0x1215DB0", Offset = "0x1215DB0", Length = "0x58")]
	[Token(Token = "0x6002713")]
	public virtual string ToString() { }

	[Address(RVA = "0x12156B4", Offset = "0x12156B4", Length = "0x60")]
	[Token(Token = "0x600270C")]
	public override char ToUpper(char c) { }

	[Address(RVA = "0x1215BE4", Offset = "0x1215BE4", Length = "0x54")]
	[Token(Token = "0x600270D")]
	public override string ToUpper(string str) { }

	[Address(RVA = "0x1215714", Offset = "0x1215714", Length = "0x1C")]
	[Token(Token = "0x600270E")]
	internal static char ToUpperAsciiInvariant(char c) { }

	[Address(RVA = "0x1215E0C", Offset = "0x1215E0C", Length = "0x88")]
	[Token(Token = "0x6002719")]
	internal void ToUpperAsciiInvariant(ReadOnlySpan<Char> source, Span<Char> destination) { }

	[Address(RVA = "0x1215C38", Offset = "0x1215C38", Length = "0xC4")]
	[Token(Token = "0x6002715")]
	private string ToUpperInternal(string str) { }

	[Address(RVA = "0x1215730", Offset = "0x1215730", Length = "0x4B4")]
	[Token(Token = "0x6002717")]
	private char ToUpperInternal(char c) { }

}

