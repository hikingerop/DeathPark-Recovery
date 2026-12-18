namespace System.Net;

[Token(Token = "0x200021E")]
public sealed class Cookie
{
	[Token(Token = "0x4000866")]
	internal static readonly Char[] PortSplitDelimiters; //Field offset: 0x0
	[Token(Token = "0x4000867")]
	internal static readonly Char[] Reserved2Name; //Field offset: 0x8
	[Token(Token = "0x4000868")]
	internal static readonly Char[] Reserved2Value; //Field offset: 0x10
	[Token(Token = "0x4000869")]
	private static Comparer staticComparer; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400086A")]
	private string m_comment; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400086B")]
	private Uri m_commentUri; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400086C")]
	private CookieVariant m_cookieVariant; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400086D")]
	private bool m_discard; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400086E")]
	private string m_domain; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400086F")]
	private bool m_domain_implicit; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000870")]
	private DateTime m_expires; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000871")]
	private string m_name; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000872")]
	private string m_path; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000873")]
	private bool m_path_implicit; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000874")]
	private string m_port; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000875")]
	private bool m_port_implicit; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000876")]
	private Int32[] m_port_list; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000877")]
	private bool m_secure; //Field offset: 0x70
	[FieldOffset(Offset = "0x71")]
	[OptionalField]
	[Token(Token = "0x4000878")]
	private bool m_httpOnly; //Field offset: 0x71
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000879")]
	private DateTime m_timeStamp; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400087A")]
	private string m_value; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400087B")]
	private int m_version; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400087C")]
	private string m_domainKey; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400087D")]
	internal bool IsQuotedVersion; //Field offset: 0x98
	[FieldOffset(Offset = "0x99")]
	[Token(Token = "0x400087E")]
	internal bool IsQuotedDomain; //Field offset: 0x99

	[Token(Token = "0x170002F5")]
	private string _Domain
	{
		[Address(RVA = "0x1769664", Offset = "0x1769664", Length = "0xC8")]
		[Token(Token = "0x6000DE6")]
		private get { } //Length: 200
	}

	[Token(Token = "0x170002FA")]
	private string _Path
	{
		[Address(RVA = "0x1769930", Offset = "0x1769930", Length = "0x90")]
		[Token(Token = "0x6000DED")]
		private get { } //Length: 144
	}

	[Token(Token = "0x170002FE")]
	private string _Port
	{
		[Address(RVA = "0x176A7F8", Offset = "0x176A7F8", Length = "0xC4")]
		[Token(Token = "0x6000DF4")]
		private get { } //Length: 196
	}

	[Token(Token = "0x17000304")]
	private string _Version
	{
		[Address(RVA = "0x176A99C", Offset = "0x176A99C", Length = "0x100")]
		[Token(Token = "0x6000DFD")]
		private get { } //Length: 256
	}

	[Token(Token = "0x170002F0")]
	public string Comment
	{
		[Address(RVA = "0x17695DC", Offset = "0x17695DC", Length = "0x8")]
		[Token(Token = "0x6000DDF")]
		 get { } //Length: 8
		[Address(RVA = "0x17695E4", Offset = "0x17695E4", Length = "0x20")]
		[Token(Token = "0x6000DE0")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170002F1")]
	public Uri CommentUri
	{
		[Address(RVA = "0x1769604", Offset = "0x1769604", Length = "0x8")]
		[Token(Token = "0x6000DE1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002F3")]
	public bool Discard
	{
		[Address(RVA = "0x1769614", Offset = "0x1769614", Length = "0x8")]
		[Token(Token = "0x6000DE3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002F4")]
	public string Domain
	{
		[Address(RVA = "0x176961C", Offset = "0x176961C", Length = "0x8")]
		[Token(Token = "0x6000DE4")]
		 get { } //Length: 8
		[Address(RVA = "0x1769624", Offset = "0x1769624", Length = "0x40")]
		[Token(Token = "0x6000DE5")]
		 set { } //Length: 64
	}

	[Token(Token = "0x17000302")]
	internal string DomainKey
	{
		[Address(RVA = "0x176A908", Offset = "0x176A908", Length = "0x1C")]
		[Token(Token = "0x6000DFA")]
		internal get { } //Length: 28
	}

	[Token(Token = "0x170002F6")]
	public bool Expired
	{
		[Address(RVA = "0x176973C", Offset = "0x176973C", Length = "0xB4")]
		[Token(Token = "0x6000DE7")]
		 get { } //Length: 180
	}

	[Token(Token = "0x170002F7")]
	public DateTime Expires
	{
		[Address(RVA = "0x17697F0", Offset = "0x17697F0", Length = "0x8")]
		[Token(Token = "0x6000DE8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002F2")]
	public bool HttpOnly
	{
		[Address(RVA = "0x176960C", Offset = "0x176960C", Length = "0x8")]
		[Token(Token = "0x6000DE2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002F8")]
	public string Name
	{
		[Address(RVA = "0x17697F8", Offset = "0x17697F8", Length = "0x8")]
		[Token(Token = "0x6000DE9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002F9")]
	public string Path
	{
		[Address(RVA = "0x17698F8", Offset = "0x17698F8", Length = "0x8")]
		[Token(Token = "0x6000DEB")]
		 get { } //Length: 8
		[Address(RVA = "0x1769900", Offset = "0x1769900", Length = "0x30")]
		[Token(Token = "0x6000DEC")]
		 set { } //Length: 48
	}

	[Token(Token = "0x170002FB")]
	internal bool Plain
	{
		[Address(RVA = "0x176972C", Offset = "0x176972C", Length = "0x10")]
		[Token(Token = "0x6000DEE")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x170002FC")]
	public string Port
	{
		[Address(RVA = "0x176A50C", Offset = "0x176A50C", Length = "0x2E4")]
		[Token(Token = "0x6000DF2")]
		 set { } //Length: 740
	}

	[Token(Token = "0x170002FD")]
	internal Int32[] PortList
	{
		[Address(RVA = "0x176A7F0", Offset = "0x176A7F0", Length = "0x8")]
		[Token(Token = "0x6000DF3")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170002FF")]
	public bool Secure
	{
		[Address(RVA = "0x176A8BC", Offset = "0x176A8BC", Length = "0x8")]
		[Token(Token = "0x6000DF5")]
		 get { } //Length: 8
		[Address(RVA = "0x176A8C4", Offset = "0x176A8C4", Length = "0x8")]
		[Token(Token = "0x6000DF6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000300")]
	public string Value
	{
		[Address(RVA = "0x176A8CC", Offset = "0x176A8CC", Length = "0x8")]
		[Token(Token = "0x6000DF7")]
		 get { } //Length: 8
		[Address(RVA = "0x176A8D4", Offset = "0x176A8D4", Length = "0x2C")]
		[Token(Token = "0x6000DF8")]
		 set { } //Length: 44
	}

	[Token(Token = "0x17000301")]
	internal CookieVariant Variant
	{
		[Address(RVA = "0x176A900", Offset = "0x176A900", Length = "0x8")]
		[Token(Token = "0x6000DF9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000303")]
	public int Version
	{
		[Address(RVA = "0x176A924", Offset = "0x176A924", Length = "0x8")]
		[Token(Token = "0x6000DFB")]
		 get { } //Length: 8
		[Address(RVA = "0x176A92C", Offset = "0x176A92C", Length = "0x70")]
		[Token(Token = "0x6000DFC")]
		 set { } //Length: 112
	}

	[Address(RVA = "0x176AF68", Offset = "0x176AF68", Length = "0x14C")]
	[Token(Token = "0x6000E02")]
	private static Cookie() { }

	[Address(RVA = "0x1769504", Offset = "0x1769504", Length = "0xD8")]
	[Token(Token = "0x6000DDE")]
	public Cookie() { }

	[Address(RVA = "0x176A3D8", Offset = "0x176A3D8", Length = "0x9C")]
	[Token(Token = "0x6000DF1")]
	private static bool DomainCharsTest(string name) { }

	[Address(RVA = "0x176AAF4", Offset = "0x176AAF4", Length = "0xD0")]
	[Token(Token = "0x6000DFF")]
	public virtual bool Equals(object comparand) { }

	[Address(RVA = "0x1769664", Offset = "0x1769664", Length = "0xC8")]
	[Token(Token = "0x6000DE6")]
	private string get__Domain() { }

	[Address(RVA = "0x1769930", Offset = "0x1769930", Length = "0x90")]
	[Token(Token = "0x6000DED")]
	private string get__Path() { }

	[Address(RVA = "0x176A7F8", Offset = "0x176A7F8", Length = "0xC4")]
	[Token(Token = "0x6000DF4")]
	private string get__Port() { }

	[Address(RVA = "0x176A99C", Offset = "0x176A99C", Length = "0x100")]
	[Token(Token = "0x6000DFD")]
	private string get__Version() { }

	[Address(RVA = "0x17695DC", Offset = "0x17695DC", Length = "0x8")]
	[Token(Token = "0x6000DDF")]
	public string get_Comment() { }

	[Address(RVA = "0x176961C", Offset = "0x176961C", Length = "0x8")]
	[Token(Token = "0x6000DE4")]
	public string get_Domain() { }

	[Address(RVA = "0x176A908", Offset = "0x176A908", Length = "0x1C")]
	[Token(Token = "0x6000DFA")]
	internal string get_DomainKey() { }

	[Address(RVA = "0x176973C", Offset = "0x176973C", Length = "0xB4")]
	[Token(Token = "0x6000DE7")]
	public bool get_Expired() { }

	[Address(RVA = "0x17697F8", Offset = "0x17697F8", Length = "0x8")]
	[Token(Token = "0x6000DE9")]
	public string get_Name() { }

	[Address(RVA = "0x17698F8", Offset = "0x17698F8", Length = "0x8")]
	[Token(Token = "0x6000DEB")]
	public string get_Path() { }

	[Address(RVA = "0x176972C", Offset = "0x176972C", Length = "0x10")]
	[Token(Token = "0x6000DEE")]
	internal bool get_Plain() { }

	[Address(RVA = "0x176A7F0", Offset = "0x176A7F0", Length = "0x8")]
	[Token(Token = "0x6000DF3")]
	internal Int32[] get_PortList() { }

	[Address(RVA = "0x176A8BC", Offset = "0x176A8BC", Length = "0x8")]
	[Token(Token = "0x6000DF5")]
	public bool get_Secure() { }

	[Address(RVA = "0x176A8CC", Offset = "0x176A8CC", Length = "0x8")]
	[Token(Token = "0x6000DF7")]
	public string get_Value() { }

	[Address(RVA = "0x176A900", Offset = "0x176A900", Length = "0x8")]
	[Token(Token = "0x6000DF9")]
	internal CookieVariant get_Variant() { }

	[Address(RVA = "0x176A924", Offset = "0x176A924", Length = "0x8")]
	[Token(Token = "0x6000DFB")]
	public int get_Version() { }

	[Address(RVA = "0x176AA9C", Offset = "0x176AA9C", Length = "0x58")]
	[Token(Token = "0x6000DFE")]
	internal static IComparer GetComparer() { }

	[Address(RVA = "0x176ABC4", Offset = "0x176ABC4", Length = "0x164")]
	[Token(Token = "0x6000E00")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1769800", Offset = "0x1769800", Length = "0xF8")]
	[Token(Token = "0x6000DEA")]
	internal bool InternalSetName(string value) { }

	[Address(RVA = "0x17699C0", Offset = "0x17699C0", Length = "0x58")]
	[Token(Token = "0x6000DEF")]
	private static bool IsDomainEqualToHost(string domain, string host) { }

	[Address(RVA = "0x17695E4", Offset = "0x17695E4", Length = "0x20")]
	[Token(Token = "0x6000DE0")]
	public void set_Comment(string value) { }

	[Address(RVA = "0x1769604", Offset = "0x1769604", Length = "0x8")]
	[Token(Token = "0x6000DE1")]
	public void set_CommentUri(Uri value) { }

	[Address(RVA = "0x1769614", Offset = "0x1769614", Length = "0x8")]
	[Token(Token = "0x6000DE3")]
	public void set_Discard(bool value) { }

	[Address(RVA = "0x1769624", Offset = "0x1769624", Length = "0x40")]
	[Token(Token = "0x6000DE5")]
	public void set_Domain(string value) { }

	[Address(RVA = "0x17697F0", Offset = "0x17697F0", Length = "0x8")]
	[Token(Token = "0x6000DE8")]
	public void set_Expires(DateTime value) { }

	[Address(RVA = "0x176960C", Offset = "0x176960C", Length = "0x8")]
	[Token(Token = "0x6000DE2")]
	public void set_HttpOnly(bool value) { }

	[Address(RVA = "0x1769900", Offset = "0x1769900", Length = "0x30")]
	[Token(Token = "0x6000DEC")]
	public void set_Path(string value) { }

	[Address(RVA = "0x176A50C", Offset = "0x176A50C", Length = "0x2E4")]
	[Token(Token = "0x6000DF2")]
	public void set_Port(string value) { }

	[Address(RVA = "0x176A8C4", Offset = "0x176A8C4", Length = "0x8")]
	[Token(Token = "0x6000DF6")]
	public void set_Secure(bool value) { }

	[Address(RVA = "0x176A8D4", Offset = "0x176A8D4", Length = "0x2C")]
	[Token(Token = "0x6000DF8")]
	public void set_Value(string value) { }

	[Address(RVA = "0x176A92C", Offset = "0x176A92C", Length = "0x70")]
	[Token(Token = "0x6000DFC")]
	public void set_Version(int value) { }

	[Address(RVA = "0x176AD28", Offset = "0x176AD28", Length = "0x240")]
	[Token(Token = "0x6000E01")]
	public virtual string ToString() { }

	[Address(RVA = "0x1769A18", Offset = "0x1769A18", Length = "0x9B8")]
	[Token(Token = "0x6000DF0")]
	internal bool VerifySetDefaults(CookieVariant variant, Uri uri, bool isLocalDomain, string localDomain, bool set_default, bool isThrow) { }

}

