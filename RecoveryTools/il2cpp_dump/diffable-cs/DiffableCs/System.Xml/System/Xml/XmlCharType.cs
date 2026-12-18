namespace System.Xml;

[Token(Token = "0x20000C3")]
internal struct XmlCharType
{
	[Token(Token = "0x400054D")]
	private static object s_Lock; //Field offset: 0x0
	[Token(Token = "0x400054E")]
	private static Byte[] s_CharProperties; //Field offset: 0x8
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400054F")]
	internal Byte[] charProperties; //Field offset: 0x0

	[Token(Token = "0x170002C7")]
	public static XmlCharType Instance
	{
		[Address(RVA = "0x164F0B8", Offset = "0x164F0B8", Length = "0x68")]
		[Token(Token = "0x6000A70")]
		 get { } //Length: 104
	}

	[Token(Token = "0x170002C6")]
	private static object StaticLock
	{
		[Address(RVA = "0x164F790", Offset = "0x164F790", Length = "0x94")]
		[Token(Token = "0x6000A6C")]
		private get { } //Length: 148
	}

	[Address(RVA = "0x164FB50", Offset = "0x164FB50", Length = "0x8")]
	[Token(Token = "0x6000A6F")]
	private XmlCharType(Byte[] charProperties) { }

	[Address(RVA = "0x164FD9C", Offset = "0x164FD9C", Length = "0x18")]
	[Token(Token = "0x6000A80")]
	internal static int CombineSurrogateChar(int lowChar, int highChar) { }

	[Address(RVA = "0x164F0B8", Offset = "0x164F0B8", Length = "0x68")]
	[Token(Token = "0x6000A70")]
	public static XmlCharType get_Instance() { }

	[Address(RVA = "0x164F790", Offset = "0x164F790", Length = "0x94")]
	[Token(Token = "0x6000A6C")]
	private static object get_StaticLock() { }

	[Address(RVA = "0x164F824", Offset = "0x164F824", Length = "0x268")]
	[Token(Token = "0x6000A6D")]
	private static void InitInstance() { }

	[Address(RVA = "0x164FD58", Offset = "0x164FD58", Length = "0x14")]
	[Token(Token = "0x6000A87")]
	private static bool InRange(int value, int start, int end) { }

	[Address(RVA = "0x164FBB0", Offset = "0x164FBB0", Length = "0x34")]
	[Token(Token = "0x6000A75")]
	public bool IsCharData(char ch) { }

	[Address(RVA = "0x164FD44", Offset = "0x164FD44", Length = "0x14")]
	[Token(Token = "0x6000A7C")]
	public static bool IsDigit(char ch) { }

	[Address(RVA = "0x164FD6C", Offset = "0x164FD6C", Length = "0x10")]
	[Token(Token = "0x6000A7D")]
	internal static bool IsHighSurrogate(int ch) { }

	[Address(RVA = "0x164FC94", Offset = "0x164FC94", Length = "0x34")]
	[Token(Token = "0x6000A78")]
	public bool IsLetter(char ch) { }

	[Address(RVA = "0x164FD7C", Offset = "0x164FD7C", Length = "0x10")]
	[Token(Token = "0x6000A7E")]
	internal static bool IsLowSurrogate(int ch) { }

	[Address(RVA = "0x164FD20", Offset = "0x164FD20", Length = "0x24")]
	[Token(Token = "0x6000A7B")]
	public bool IsNameCharXml4e(char ch) { }

	[Address(RVA = "0x164FB8C", Offset = "0x164FB8C", Length = "0x24")]
	[Token(Token = "0x6000A74")]
	public bool IsNameSingleChar(char ch) { }

	[Address(RVA = "0x164FCC8", Offset = "0x164FCC8", Length = "0x34")]
	[Token(Token = "0x6000A79")]
	public bool IsNCNameCharXml4e(char ch) { }

	[Address(RVA = "0x164F084", Offset = "0x164F084", Length = "0x34")]
	[Token(Token = "0x6000A72")]
	public bool IsNCNameSingleChar(char ch) { }

	[Address(RVA = "0x164FE8C", Offset = "0x164FE8C", Length = "0xD8")]
	[Token(Token = "0x6000A84")]
	internal int IsOnlyCharData(string str) { }

	[Address(RVA = "0x164FF64", Offset = "0x164FF64", Length = "0xA8")]
	[Token(Token = "0x6000A85")]
	internal static bool IsOnlyDigits(string str, int startPos, int len) { }

	[Address(RVA = "0x164FDEC", Offset = "0x164FDEC", Length = "0x18")]
	[Token(Token = "0x6000A82")]
	internal bool IsOnlyWhitespace(string str) { }

	[Address(RVA = "0x164FE04", Offset = "0x164FE04", Length = "0x88")]
	[Token(Token = "0x6000A83")]
	internal int IsOnlyWhitespaceWithPos(string str) { }

	[Address(RVA = "0x164FBE4", Offset = "0x164FBE4", Length = "0x7C")]
	[Token(Token = "0x6000A76")]
	public bool IsPubidChar(char ch) { }

	[Address(RVA = "0x165000C", Offset = "0x165000C", Length = "0x60")]
	[Token(Token = "0x6000A86")]
	internal int IsPublicId(string str) { }

	[Address(RVA = "0x164FCFC", Offset = "0x164FCFC", Length = "0x24")]
	[Token(Token = "0x6000A7A")]
	public bool IsStartNCNameCharXml4e(char ch) { }

	[Address(RVA = "0x164F120", Offset = "0x164F120", Length = "0x34")]
	[Token(Token = "0x6000A73")]
	public bool IsStartNCNameSingleChar(char ch) { }

	[Address(RVA = "0x164FD8C", Offset = "0x164FD8C", Length = "0x10")]
	[Token(Token = "0x6000A7F")]
	internal static bool IsSurrogate(int ch) { }

	[Address(RVA = "0x164FC60", Offset = "0x164FC60", Length = "0x34")]
	[Token(Token = "0x6000A77")]
	internal bool IsTextChar(char ch) { }

	[Address(RVA = "0x164FB58", Offset = "0x164FB58", Length = "0x34")]
	[Token(Token = "0x6000A71")]
	public bool IsWhiteSpace(char ch) { }

	[Address(RVA = "0x164FA8C", Offset = "0x164FA8C", Length = "0xC4")]
	[Token(Token = "0x6000A6E")]
	private static void SetProperties(Byte[] chProps, string ranges, byte value) { }

	[Address(RVA = "0x164FDB4", Offset = "0x164FDB4", Length = "0x38")]
	[Token(Token = "0x6000A81")]
	internal static void SplitSurrogateChar(int combinedChar, out char lowChar, out char highChar) { }

}

