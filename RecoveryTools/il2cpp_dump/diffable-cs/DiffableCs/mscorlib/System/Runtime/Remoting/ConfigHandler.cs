namespace System.Runtime.Remoting;

[Token(Token = "0x2000328")]
internal class ConfigHandler : IContentHandler
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D4E")]
	private ArrayList typeEntries; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D4F")]
	private ArrayList channelInstances; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D50")]
	private ChannelData currentChannel; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D51")]
	private Stack currentProviderData; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D52")]
	private string currentClientUrl; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000D53")]
	private string appName; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000D54")]
	private string currentXmlPath; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000D55")]
	private bool onlyDelayedChannels; //Field offset: 0x48

	[Address(RVA = "0x118EA64", Offset = "0x118EA64", Length = "0xAC")]
	[Token(Token = "0x6001A12")]
	public ConfigHandler(bool onlyDelayedChannels) { }

	[Address(RVA = "0x1192B34", Offset = "0x1192B34", Length = "0xE0")]
	[Token(Token = "0x6001A14")]
	private bool CheckPath(string path) { }

	[Address(RVA = "0x1195C9C", Offset = "0x1195C9C", Length = "0xC0")]
	[Token(Token = "0x6001A27")]
	private string ExtractAssembly(ref string type) { }

	[Address(RVA = "0x1195B6C", Offset = "0x1195B6C", Length = "0x130")]
	[Token(Token = "0x6001A26")]
	private string GetNotNull(IAttrList attrs, string name) { }

	[Address(RVA = "0x1196820", Offset = "0x1196820", Length = "0x4")]
	[Token(Token = "0x6001A28")]
	public override void OnChars(string ch) { }

	[Address(RVA = "0x1195490", Offset = "0x1195490", Length = "0x80")]
	[Token(Token = "0x6001A1A")]
	public override void OnEndElement(string name) { }

	[Address(RVA = "0x1196824", Offset = "0x1196824", Length = "0xF4")]
	[Token(Token = "0x6001A29")]
	public override void OnEndParsing(SmallXmlParser parser) { }

	[Address(RVA = "0x1192C1C", Offset = "0x1192C1C", Length = "0x4")]
	[Token(Token = "0x6001A17")]
	public override void OnIgnorableWhitespace(string s) { }

	[Address(RVA = "0x1192C18", Offset = "0x1192C18", Length = "0x4")]
	[Token(Token = "0x6001A16")]
	public override void OnProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x1192C20", Offset = "0x1192C20", Length = "0x1B0")]
	[Token(Token = "0x6001A18")]
	public override void OnStartElement(string name, IAttrList attrs) { }

	[Address(RVA = "0x1192C14", Offset = "0x1192C14", Length = "0x4")]
	[Token(Token = "0x6001A15")]
	public override void OnStartParsing(SmallXmlParser parser) { }

	[Address(RVA = "0x1192DD0", Offset = "0x1192DD0", Length = "0xD94")]
	[Token(Token = "0x6001A19")]
	public void ParseElement(string name, IAttrList attrs) { }

	[Address(RVA = "0x11955B0", Offset = "0x11955B0", Length = "0x3D4")]
	[Token(Token = "0x6001A1D")]
	private TimeSpan ParseTime(string s) { }

	[Address(RVA = "0x1194418", Offset = "0x1194418", Length = "0x3B4")]
	[Token(Token = "0x6001A1E")]
	private void ReadChannel(IAttrList attrs, bool isTemplate) { }

	[Address(RVA = "0x1194E78", Offset = "0x1194E78", Length = "0x140")]
	[Token(Token = "0x6001A20")]
	private void ReadClientActivated(IAttrList attrs) { }

	[Address(RVA = "0x1194BA8", Offset = "0x1194BA8", Length = "0xF0")]
	[Token(Token = "0x6001A22")]
	private void ReadClientWellKnown(IAttrList attrs) { }

	[Address(RVA = "0x1193B6C", Offset = "0x1193B6C", Length = "0x35C")]
	[Token(Token = "0x6001A1B")]
	private void ReadCustomProviderData(string name, IAttrList attrs) { }

	[Address(RVA = "0x1195080", Offset = "0x1195080", Length = "0x1A4")]
	[Token(Token = "0x6001A24")]
	private void ReadInteropXml(IAttrList attrs, bool isElement) { }

	[Address(RVA = "0x1193EC8", Offset = "0x1193EC8", Length = "0x550")]
	[Token(Token = "0x6001A1C")]
	private void ReadLifetine(IAttrList attrs) { }

	[Address(RVA = "0x1195224", Offset = "0x1195224", Length = "0x26C")]
	[Token(Token = "0x6001A25")]
	private void ReadPreload(IAttrList attrs) { }

	[Address(RVA = "0x11947CC", Offset = "0x11947CC", Length = "0x3DC")]
	[Token(Token = "0x6001A1F")]
	private ProviderData ReadProvider(string name, IAttrList attrs, bool isTemplate) { }

	[Address(RVA = "0x1194FB8", Offset = "0x1194FB8", Length = "0xC8")]
	[Token(Token = "0x6001A21")]
	private void ReadServiceActivated(IAttrList attrs) { }

	[Address(RVA = "0x1194C98", Offset = "0x1194C98", Length = "0x1E0")]
	[Token(Token = "0x6001A23")]
	private void ReadServiceWellKnown(IAttrList attrs) { }

	[Address(RVA = "0x1192A58", Offset = "0x1192A58", Length = "0xDC")]
	[Token(Token = "0x6001A13")]
	private void ValidatePath(string element, String[] paths) { }

}

