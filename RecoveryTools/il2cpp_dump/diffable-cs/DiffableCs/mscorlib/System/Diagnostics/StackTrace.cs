namespace System.Diagnostics;

[ComVisible(True)]
[MonoTODO("Serialized objects are not compatible with .NET")]
[Token(Token = "0x2000562")]
public class StackTrace
{
	[Token(Token = "0x2000563")]
	public enum TraceFormat
	{
		Normal = 0,
		TrailingNewLine = 1,
		NoResourceLookup = 2,
	}

	[Token(Token = "0x40016D1")]
	private static bool isAotidSet; //Field offset: 0x0
	[Token(Token = "0x40016D2")]
	private static string aotid; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40016CE")]
	private StackFrame[] frames; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40016CF")]
	private readonly StackTrace[] captured_traces; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40016D0")]
	private bool debug_info; //Field offset: 0x20

	[Token(Token = "0x170005FC")]
	public override int FrameCount
	{
		[Address(RVA = "0x12431CC", Offset = "0x12431CC", Length = "0x18")]
		[Token(Token = "0x6002829")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1242E90", Offset = "0x1242E90", Length = "0x24")]
	[Token(Token = "0x6002822")]
	public StackTrace() { }

	[Address(RVA = "0x1243074", Offset = "0x1243074", Length = "0x30")]
	[Token(Token = "0x6002823")]
	public StackTrace(bool fNeedFileInfo) { }

	[Address(RVA = "0x12430A4", Offset = "0x12430A4", Length = "0x34")]
	[Token(Token = "0x6002824")]
	public StackTrace(int skipFrames, bool fNeedFileInfo) { }

	[Address(RVA = "0x12430DC", Offset = "0x12430DC", Length = "0xC")]
	[Token(Token = "0x6002827")]
	public StackTrace(Exception e, bool fNeedFileInfo) { }

	[Address(RVA = "0x12430E8", Offset = "0x12430E8", Length = "0xE4")]
	[Token(Token = "0x6002828")]
	public StackTrace(Exception e, int skipFrames, bool fNeedFileInfo) { }

	[Address(RVA = "0x124330C", Offset = "0x124330C", Length = "0x480")]
	[Token(Token = "0x600282C")]
	private bool AddFrames(StringBuilder sb, bool separator, out bool isAsync) { }

	[Address(RVA = "0x1243DD0", Offset = "0x1243DD0", Length = "0x414")]
	[Token(Token = "0x600282E")]
	private static void ConvertAsyncStateMachineMethod(ref MethodBase method, ref Type declaringType) { }

	[Address(RVA = "0x12431CC", Offset = "0x12431CC", Length = "0x18")]
	[Token(Token = "0x6002829")]
	public override int get_FrameCount() { }

	[Address(RVA = "0x12430D8", Offset = "0x12430D8", Length = "0x4")]
	[Token(Token = "0x6002826")]
	private static StackFrame[] get_trace(Exception e, int skipFrames, bool fNeedFileInfo) { }

	[Address(RVA = "0x1243244", Offset = "0x1243244", Length = "0xC8")]
	[Token(Token = "0x600282B")]
	private static string GetAotId() { }

	[Address(RVA = "0x12431E4", Offset = "0x12431E4", Length = "0x60")]
	[Token(Token = "0x600282A")]
	public override StackFrame GetFrame(int index) { }

	[Address(RVA = "0x124378C", Offset = "0x124378C", Length = "0x644")]
	[Token(Token = "0x600282D")]
	private void GetFullNameForStackTrace(StringBuilder sb, MethodBase mi, bool needsNewLine, out bool skipped, out bool isAsync) { }

	[Address(RVA = "0x1242EB4", Offset = "0x1242EB4", Length = "0x1C0")]
	[Token(Token = "0x6002825")]
	private void init_frames(int skipFrames, bool fNeedFileInfo) { }

	[Address(RVA = "0x12441E4", Offset = "0x12441E4", Length = "0x160")]
	[Token(Token = "0x600282F")]
	public virtual string ToString() { }

	[Address(RVA = "0x1244344", Offset = "0x1244344", Length = "0xC")]
	[Token(Token = "0x6002830")]
	internal string ToString(TraceFormat traceFormat) { }

}

