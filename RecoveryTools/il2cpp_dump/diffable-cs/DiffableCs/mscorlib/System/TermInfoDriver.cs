namespace System;

[Token(Token = "0x200019B")]
internal class TermInfoDriver : IConsoleDriver
{
	[Token(Token = "0x400067A")]
	private static Int32* native_terminal_size; //Field offset: 0x0
	[Token(Token = "0x400067B")]
	private static int terminal_size; //Field offset: 0x8
	[Token(Token = "0x400067C")]
	private static readonly String[] locations; //Field offset: 0x10
	[Token(Token = "0x40006A3")]
	private static readonly Int32[] _consoleColorToAnsiCode; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400067D")]
	private TermInfoReader reader; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400067E")]
	private int cursorLeft; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400067F")]
	private int cursorTop; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000680")]
	private string title; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000681")]
	private string titleFormat; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000682")]
	private bool cursorVisible; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000683")]
	private string csrVisible; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000684")]
	private string csrInvisible; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000685")]
	private string clear; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000686")]
	private string bell; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000687")]
	private string term; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000688")]
	private StreamReader stdin; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000689")]
	private CStreamWriter stdout; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400068A")]
	private int windowWidth; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x400068B")]
	private int windowHeight; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400068C")]
	private int bufferHeight; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x400068D")]
	private int bufferWidth; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400068E")]
	private Char[] buffer; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400068F")]
	private int readpos; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000690")]
	private int writepos; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000691")]
	private string keypadXmit; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000692")]
	private string keypadLocal; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000693")]
	private bool inited; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000694")]
	private object initLock; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000695")]
	private bool initKeys; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000696")]
	private string origPair; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000697")]
	private string origColors; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000698")]
	private string cursorAddress; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000699")]
	private ConsoleColor fgcolor; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x400069A")]
	private string setfgcolor; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x400069B")]
	private string setbgcolor; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x400069C")]
	private int maxColors; //Field offset: 0xE8
	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x400069D")]
	private bool noGetPosition; //Field offset: 0xEC
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x400069E")]
	private Hashtable keymap; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x400069F")]
	private ByteMatcher rootmap; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40006A0")]
	private int rl_startx; //Field offset: 0x100
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x40006A1")]
	private int rl_starty; //Field offset: 0x104
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40006A2")]
	private Byte[] control_characters; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40006A4")]
	private Char[] echobuf; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x40006A5")]
	private int echon; //Field offset: 0x118

	[Token(Token = "0x17000161")]
	public override bool Initialized
	{
		[Address(RVA = "0x12E7308", Offset = "0x12E7308", Length = "0x8")]
		[Token(Token = "0x6000F9D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000162")]
	public override int WindowHeight
	{
		[Address(RVA = "0x12E7EB4", Offset = "0x12E7EB4", Length = "0x2C")]
		[Token(Token = "0x6000FA6")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000163")]
	public override int WindowWidth
	{
		[Address(RVA = "0x12E7E88", Offset = "0x12E7E88", Length = "0x2C")]
		[Token(Token = "0x6000FA7")]
		 get { } //Length: 44
	}

	[Address(RVA = "0x12EB9F8", Offset = "0x12EB9F8", Length = "0x158")]
	[Token(Token = "0x6000FBA")]
	private static TermInfoDriver() { }

	[Address(RVA = "0x12DED2C", Offset = "0x12DED2C", Length = "0x33C")]
	[Token(Token = "0x6000F9C")]
	public TermInfoDriver(string term) { }

	[Address(RVA = "0x12EB824", Offset = "0x12EB824", Length = "0x4C")]
	[Token(Token = "0x6000FB9")]
	private void AddStringMapping(TermInfoStrings s) { }

	[Address(RVA = "0x12E8400", Offset = "0x12E8400", Length = "0xEC")]
	[Token(Token = "0x6000FA8")]
	private void AddToBuffer(int b) { }

	[Address(RVA = "0x12E860C", Offset = "0x12E860C", Length = "0x14")]
	[Token(Token = "0x6000FA9")]
	private void AdjustBuffer() { }

	[Address(RVA = "0x12E84EC", Offset = "0x12E84EC", Length = "0x120")]
	[Token(Token = "0x6000FA5")]
	private void CheckWindowDimensions() { }

	[Address(RVA = "0x12E81C0", Offset = "0x12E81C0", Length = "0x188")]
	[Token(Token = "0x6000FAA")]
	private ConsoleKeyInfo CreateKeyInfoFromInt(int n, bool alt) { }

	[Address(RVA = "0x12E991C", Offset = "0x12E991C", Length = "0x1E98")]
	[Token(Token = "0x6000FB7")]
	private void CreateKeyMap() { }

	[Address(RVA = "0x12E91A4", Offset = "0x12E91A4", Length = "0x54")]
	[Token(Token = "0x6000FAF")]
	private void Echo(ConsoleKeyInfo key) { }

	[Address(RVA = "0x12E91F8", Offset = "0x12E91F8", Length = "0x34")]
	[Token(Token = "0x6000FB0")]
	private void EchoFlush() { }

	[Address(RVA = "0x12E7308", Offset = "0x12E7308", Length = "0x8")]
	[Token(Token = "0x6000F9D")]
	public override bool get_Initialized() { }

	[Address(RVA = "0x12E7EB4", Offset = "0x12E7EB4", Length = "0x2C")]
	[Token(Token = "0x6000FA6")]
	public override int get_WindowHeight() { }

	[Address(RVA = "0x12E7E88", Offset = "0x12E7E88", Length = "0x2C")]
	[Token(Token = "0x6000FA7")]
	public override int get_WindowWidth() { }

	[Address(RVA = "0x12E7B8C", Offset = "0x12E7B8C", Length = "0x290")]
	[Token(Token = "0x6000FA4")]
	private void GetCursorPosition() { }

	[Address(RVA = "0x12E8620", Offset = "0x12E8620", Length = "0x2C4")]
	[Token(Token = "0x6000FAB")]
	private object GetKeyFromBuffer(bool cooked) { }

	[Address(RVA = "0x12E7E1C", Offset = "0x12E7E1C", Length = "0x6C")]
	[Token(Token = "0x6000F9F")]
	private void IncrementX() { }

	[Address(RVA = "0x12E7310", Offset = "0x12E7310", Length = "0x7A8")]
	[Token(Token = "0x6000F9E")]
	public override void Init() { }

	[Address(RVA = "0x12E8F48", Offset = "0x12E8F48", Length = "0x168")]
	[Token(Token = "0x6000FB8")]
	private void InitKeys() { }

	[Address(RVA = "0x12E90B0", Offset = "0x12E90B0", Length = "0x2C")]
	[Token(Token = "0x6000FAD")]
	private bool InputPending() { }

	[Address(RVA = "0x12E83D4", Offset = "0x12E83D4", Length = "0x2C")]
	[Token(Token = "0x6000FA3")]
	public bool IsSpecialKey(char c) { }

	[Address(RVA = "0x12E8348", Offset = "0x12E8348", Length = "0x8C")]
	[Token(Token = "0x6000FA2")]
	public bool IsSpecialKey(ConsoleKeyInfo key) { }

	[Address(RVA = "0x12E90DC", Offset = "0x12E90DC", Length = "0xC8")]
	[Token(Token = "0x6000FAE")]
	private void QueueEcho(char c) { }

	[Address(RVA = "0x12E922C", Offset = "0x12E922C", Length = "0x32C")]
	[Token(Token = "0x6000FB1")]
	public int Read(out Char[] dest, int index, int count) { }

	[Address(RVA = "0x12E9558", Offset = "0x12E9558", Length = "0x64")]
	[Token(Token = "0x6000FB2")]
	public override ConsoleKeyInfo ReadKey(bool intercept) { }

	[Address(RVA = "0x12E8D88", Offset = "0x12E8D88", Length = "0x1C0")]
	[Token(Token = "0x6000FAC")]
	private ConsoleKeyInfo ReadKeyInternal(out bool fresh) { }

	[Address(RVA = "0x12E95BC", Offset = "0x12E95BC", Length = "0x8")]
	[Token(Token = "0x6000FB3")]
	public override string ReadLine() { }

	[Address(RVA = "0x12E97AC", Offset = "0x12E97AC", Length = "0x8")]
	[Token(Token = "0x6000FB4")]
	public string ReadToEnd() { }

	[Address(RVA = "0x12E95C4", Offset = "0x12E95C4", Length = "0x1E8")]
	[Token(Token = "0x6000FB5")]
	private string ReadUntilConditionInternal(bool haltOnNewLine) { }

	[Address(RVA = "0x12E6E8C", Offset = "0x12E6E8C", Length = "0x168")]
	[Token(Token = "0x6000F9A")]
	private static string SearchTerminfo(string term) { }

	[Address(RVA = "0x12E7FF0", Offset = "0x12E7FF0", Length = "0x1A4")]
	[Token(Token = "0x6000FB6")]
	public override void SetCursorPosition(int left, int top) { }

	[Address(RVA = "0x12E6D74", Offset = "0x12E6D74", Length = "0x118")]
	[Token(Token = "0x6000F99")]
	private static string TryTermInfoDir(string dir, string term) { }

	[Address(RVA = "0x12E6FF4", Offset = "0x12E6FF4", Length = "0x20")]
	[Token(Token = "0x6000F9B")]
	private void WriteConsole(string str) { }

	[Address(RVA = "0x12E8194", Offset = "0x12E8194", Length = "0x2C")]
	[Token(Token = "0x6000FA1")]
	public void WriteSpecialKey(char c) { }

	[Address(RVA = "0x12E7EE0", Offset = "0x12E7EE0", Length = "0x110")]
	[Token(Token = "0x6000FA0")]
	public void WriteSpecialKey(ConsoleKeyInfo key) { }

}

