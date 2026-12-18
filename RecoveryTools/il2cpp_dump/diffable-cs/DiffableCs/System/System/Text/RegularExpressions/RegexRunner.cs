namespace System.Text.RegularExpressions;

[Token(Token = "0x20000B8")]
public abstract class RegexRunner
{
	[Token(Token = "0x4000364")]
	private const int TimeoutCheckFrequency = 1000; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000353")]
	protected private int runtextbeg; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000354")]
	protected private int runtextend; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000355")]
	protected private int runtextstart; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000356")]
	protected private string runtext; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000357")]
	protected private int runtextpos; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000358")]
	protected private Int32[] runtrack; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000359")]
	protected private int runtrackpos; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400035A")]
	protected private Int32[] runstack; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400035B")]
	protected private int runstackpos; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400035C")]
	protected private Int32[] runcrawl; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400035D")]
	protected private int runcrawlpos; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400035E")]
	protected private int runtrackcount; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400035F")]
	protected private Match runmatch; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000360")]
	protected private Regex runregex; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000361")]
	private int _timeout; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000362")]
	private bool _ignoreTimeout; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000363")]
	private int _timeoutOccursAt; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000365")]
	private int _timeoutChecksToSkip; //Field offset: 0x7C

	[Address(RVA = "0x16FC5B8", Offset = "0x16FC5B8", Length = "0x8")]
	[Token(Token = "0x600044E")]
	protected private RegexRunner() { }

	[Address(RVA = "0x16FD10C", Offset = "0x16FD10C", Length = "0x58")]
	[Token(Token = "0x6000461")]
	protected void Capture(int capnum, int start, int end) { }

	[Address(RVA = "0x16FC928", Offset = "0x16FC928", Length = "0x10")]
	[Token(Token = "0x6000451")]
	protected void CheckTimeout() { }

	[Address(RVA = "0x16FD054", Offset = "0x16FD054", Length = "0x5C")]
	[Token(Token = "0x600045E")]
	protected void Crawl(int i) { }

	[Address(RVA = "0x16FD0EC", Offset = "0x16FD0EC", Length = "0x20")]
	[Token(Token = "0x6000460")]
	protected int Crawlpos() { }

	[Address(RVA = "0x16FCB5C", Offset = "0x16FCB5C", Length = "0xD0")]
	[Token(Token = "0x6000452")]
	private void DoCheckTimeout() { }

	[Address(RVA = "0x16FCFB4", Offset = "0x16FCFB4", Length = "0xA0")]
	[Token(Token = "0x600045D")]
	protected void DoubleCrawl() { }

	[Address(RVA = "0x16FCC74", Offset = "0x16FCC74", Length = "0xA0")]
	[Token(Token = "0x600045C")]
	protected void DoubleStack() { }

	[Address(RVA = "0x16FCD14", Offset = "0x16FCD14", Length = "0xA0")]
	[Token(Token = "0x600045B")]
	protected void DoubleTrack() { }

	[Address(RVA = "0x16FCC2C", Offset = "0x16FCC2C", Length = "0x48")]
	[Token(Token = "0x6000458")]
	protected void EnsureStorage() { }

	[Token(Token = "0x6000454")]
	protected abstract bool FindFirstChar() { }

	[Token(Token = "0x6000453")]
	protected abstract void Go() { }

	[Address(RVA = "0x16FC938", Offset = "0x16FC938", Length = "0x1E0")]
	[Token(Token = "0x6000456")]
	private void InitMatch() { }

	[Token(Token = "0x6000455")]
	protected abstract void InitTrackCount() { }

	[Address(RVA = "0x16FCDB4", Offset = "0x16FCDB4", Length = "0x100")]
	[Token(Token = "0x6000459")]
	protected bool IsBoundary(int index, int startpos, int endpos) { }

	[Address(RVA = "0x16FCEB4", Offset = "0x16FCEB4", Length = "0x100")]
	[Token(Token = "0x600045A")]
	protected bool IsECMABoundary(int index, int startpos, int endpos) { }

	[Address(RVA = "0x16FD2E0", Offset = "0x16FD2E0", Length = "0x1C")]
	[Token(Token = "0x6000464")]
	protected bool IsMatched(int cap) { }

	[Address(RVA = "0x16FD278", Offset = "0x16FD278", Length = "0x1C")]
	[Token(Token = "0x6000465")]
	protected int MatchIndex(int cap) { }

	[Address(RVA = "0x16FD294", Offset = "0x16FD294", Length = "0x1C")]
	[Token(Token = "0x6000466")]
	protected int MatchLength(int cap) { }

	[Address(RVA = "0x16FD0B0", Offset = "0x16FD0B0", Length = "0x3C")]
	[Token(Token = "0x600045F")]
	protected int Popcrawl() { }

	[Address(RVA = "0x16FC5C0", Offset = "0x16FC5C0", Length = "0x330")]
	[Token(Token = "0x600044F")]
	protected private Match Scan(Regex regex, string text, int textbeg, int textend, int textstart, int prevlen, bool quick, TimeSpan timeout) { }

	[Address(RVA = "0x16FC8F0", Offset = "0x16FC8F0", Length = "0x38")]
	[Token(Token = "0x6000450")]
	private void StartTimeoutWatch() { }

	[Address(RVA = "0x16FCB18", Offset = "0x16FCB18", Length = "0x44")]
	[Token(Token = "0x6000457")]
	private Match TidyMatch(bool quick) { }

	[Address(RVA = "0x16FD164", Offset = "0x16FD164", Length = "0x114")]
	[Token(Token = "0x6000462")]
	protected void TransferCapture(int capnum, int uncapnum, int start, int end) { }

	[Address(RVA = "0x16FD2B0", Offset = "0x16FD2B0", Length = "0x30")]
	[Token(Token = "0x6000463")]
	protected void Uncapture() { }

}

