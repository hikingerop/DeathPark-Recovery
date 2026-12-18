namespace System.Net;

[ComVisible(True)]
[DefaultMember("Item")]
[Token(Token = "0x2000204")]
public class WebHeaderCollection : NameValueCollection, ISerializable
{
	[Token(Token = "0x2000205")]
	private enum RfcChar
	{
		High = 0,
		Reg = 1,
		Ctl = 2,
		CR = 3,
		LF = 4,
		WS = 5,
		Colon = 6,
		Delim = 7,
	}

	[Token(Token = "0x400080B")]
	private static readonly HeaderInfoTable HInfo; //Field offset: 0x0
	[Token(Token = "0x400080E")]
	private static readonly String[] s_CommonHeaderNames; //Field offset: 0x8
	[Token(Token = "0x400080F")]
	private static readonly SByte[] s_CommonHeaderHints; //Field offset: 0x10
	[Token(Token = "0x4000812")]
	private static readonly Char[] HttpTrimCharacters; //Field offset: 0x18
	[Token(Token = "0x4000813")]
	private static RfcChar[] RfcCharMap; //Field offset: 0x20
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400080C")]
	private String[] m_CommonHeaders; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400080D")]
	private int m_NumCommonHeaders; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000810")]
	private NameValueCollection m_InnerCollection; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000811")]
	private WebHeaderCollectionType m_Type; //Field offset: 0x78

	[Token(Token = "0x170002CD")]
	public virtual String[] AllKeys
	{
		[Address(RVA = "0x1762398", Offset = "0x1762398", Length = "0x30")]
		[Token(Token = "0x6000D5D")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170002CB")]
	private bool AllowHttpRequestHeader
	{
		[Address(RVA = "0x176046C", Offset = "0x176046C", Length = "0x44")]
		[Token(Token = "0x6000D42")]
		private get { } //Length: 68
	}

	[Token(Token = "0x170002CC")]
	public virtual int Count
	{
		[Address(RVA = "0x17622E8", Offset = "0x17622E8", Length = "0x30")]
		[Token(Token = "0x6000D5A")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170002CA")]
	private NameValueCollection InnerCollection
	{
		[Address(RVA = "0x1760324", Offset = "0x1760324", Length = "0x9C")]
		[Token(Token = "0x6000D40")]
		private get { } //Length: 156
	}

	[Address(RVA = "0x17623C8", Offset = "0x17623C8", Length = "0x458")]
	[Token(Token = "0x6000D5E")]
	private static WebHeaderCollection() { }

	[Address(RVA = "0x175D4D8", Offset = "0x175D4D8", Length = "0x64")]
	[Token(Token = "0x6000D52")]
	public WebHeaderCollection() { }

	[Address(RVA = "0x1761B14", Offset = "0x1761B14", Length = "0xE4")]
	[Token(Token = "0x6000D53")]
	internal WebHeaderCollection(WebHeaderCollectionType type) { }

	[Address(RVA = "0x1761BF8", Offset = "0x1761BF8", Length = "0x1C0")]
	[Token(Token = "0x6000D54")]
	protected WebHeaderCollection(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1760DC8", Offset = "0x1760DC8", Length = "0x2D0")]
	[Token(Token = "0x6000D4B")]
	public void Add(string header) { }

	[Address(RVA = "0x1760C18", Offset = "0x1760C18", Length = "0x1B0")]
	[Token(Token = "0x6000D4A")]
	public virtual void Add(string name, string value) { }

	[Address(RVA = "0x17605A8", Offset = "0x17605A8", Length = "0x54")]
	[Token(Token = "0x6000D44")]
	internal void AddInternal(string name, string value) { }

	[Address(RVA = "0x17603C0", Offset = "0x17603C0", Length = "0xAC")]
	[Token(Token = "0x6000D41")]
	internal static bool AllowMultiValues(string name) { }

	[Address(RVA = "0x17605FC", Offset = "0x17605FC", Length = "0x54")]
	[Token(Token = "0x6000D45")]
	internal void ChangeInternal(string name, string value) { }

	[Address(RVA = "0x17606AC", Offset = "0x17606AC", Length = "0x370")]
	[Token(Token = "0x6000D47")]
	internal static string CheckBadChars(string name, bool isHeaderValue) { }

	[Address(RVA = "0x1760A1C", Offset = "0x1760A1C", Length = "0x88")]
	[Token(Token = "0x6000D48")]
	internal static bool ContainsNonAsciiChars(string token) { }

	[Address(RVA = "0x1762318", Offset = "0x1762318", Length = "0x40")]
	[Token(Token = "0x6000D5B")]
	public virtual string Get(int index) { }

	[Address(RVA = "0x1761F48", Offset = "0x1761F48", Length = "0x32C")]
	[Token(Token = "0x6000D58")]
	public virtual string Get(string name) { }

	[Address(RVA = "0x1762398", Offset = "0x1762398", Length = "0x30")]
	[Token(Token = "0x6000D5D")]
	public virtual String[] get_AllKeys() { }

	[Address(RVA = "0x176046C", Offset = "0x176046C", Length = "0x44")]
	[Token(Token = "0x6000D42")]
	private bool get_AllowHttpRequestHeader() { }

	[Address(RVA = "0x17622E8", Offset = "0x17622E8", Length = "0x30")]
	[Token(Token = "0x6000D5A")]
	public virtual int get_Count() { }

	[Address(RVA = "0x1760324", Offset = "0x1760324", Length = "0x9C")]
	[Token(Token = "0x6000D40")]
	private NameValueCollection get_InnerCollection() { }

	[Address(RVA = "0x1761874", Offset = "0x1761874", Length = "0x2A0")]
	[Token(Token = "0x6000D51")]
	internal static string GetAsString(NameValueCollection cc, bool winInetCompat, bool forTrace) { }

	[Address(RVA = "0x1762274", Offset = "0x1762274", Length = "0x74")]
	[Token(Token = "0x6000D59")]
	public virtual IEnumerator GetEnumerator() { }

	[Address(RVA = "0x1762358", Offset = "0x1762358", Length = "0x40")]
	[Token(Token = "0x6000D5C")]
	public virtual string GetKey(int index) { }

	[Address(RVA = "0x1761DBC", Offset = "0x1761DBC", Length = "0x180")]
	[Token(Token = "0x6000D56")]
	public virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1761614", Offset = "0x1761614", Length = "0x204")]
	[Token(Token = "0x6000D4F")]
	public virtual String[] GetValues(string header) { }

	[Address(RVA = "0x1760224", Offset = "0x1760224", Length = "0x100")]
	[Token(Token = "0x6000D3F")]
	private void NormalizeCommonHeaders() { }

	[Address(RVA = "0x1761DB8", Offset = "0x1761DB8", Length = "0x4")]
	[Token(Token = "0x6000D55")]
	public virtual void OnDeserialization(object sender) { }

	[Address(RVA = "0x17604B0", Offset = "0x17604B0", Length = "0xF8")]
	[Token(Token = "0x6000D43")]
	public void Remove(HttpRequestHeader header) { }

	[Address(RVA = "0x17614DC", Offset = "0x17614DC", Length = "0x138")]
	[Token(Token = "0x6000D4E")]
	public virtual void Remove(string name) { }

	[Address(RVA = "0x1760650", Offset = "0x1760650", Length = "0x5C")]
	[Token(Token = "0x6000D46")]
	internal void RemoveInternal(string name) { }

	[Address(RVA = "0x1761098", Offset = "0x1761098", Length = "0x228")]
	[Token(Token = "0x6000D4C")]
	public virtual void Set(string name, string value) { }

	[Address(RVA = "0x17612C0", Offset = "0x17612C0", Length = "0x21C")]
	[Token(Token = "0x6000D4D")]
	internal void SetInternal(string name, string value) { }

	[Address(RVA = "0x1761F3C", Offset = "0x1761F3C", Length = "0xC")]
	[Token(Token = "0x6000D57")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1760AA4", Offset = "0x1760AA4", Length = "0x174")]
	[Token(Token = "0x6000D49")]
	internal void ThrowOnRestrictedHeader(string headerName) { }

	[Address(RVA = "0x1761818", Offset = "0x1761818", Length = "0x5C")]
	[Token(Token = "0x6000D50")]
	public virtual string ToString() { }

}

