namespace System.Net;

[Token(Token = "0x20001D3")]
internal class CommandStream : NetworkStreamWrapper
{
	[Token(Token = "0x20001D6")]
	public class PipelineEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006E2")]
		internal string Command; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006E3")]
		internal PipelineEntryFlags Flags; //Field offset: 0x18

		[Address(RVA = "0x175272C", Offset = "0x175272C", Length = "0x28")]
		[Token(Token = "0x6000C3A")]
		internal PipelineEntry(string command) { }

		[Address(RVA = "0x1752754", Offset = "0x1752754", Length = "0x30")]
		[Token(Token = "0x6000C3B")]
		internal PipelineEntry(string command, PipelineEntryFlags flags) { }

		[Address(RVA = "0x17513BC", Offset = "0x17513BC", Length = "0x10")]
		[Token(Token = "0x6000C3C")]
		internal bool HasFlag(PipelineEntryFlags flags) { }

	}

	[Flags]
	[Token(Token = "0x20001D5")]
	public enum PipelineEntryFlags
	{
		UserCommand = 1,
		GiveDataStream = 2,
		CreateDataConnection = 4,
		DontLogParameter = 8,
	}

	[Token(Token = "0x20001D4")]
	public enum PipelineInstruction
	{
		Abort = 0,
		Advance = 1,
		Pause = 2,
		Reread = 3,
		GiveStream = 4,
	}

	[Token(Token = "0x40006C8")]
	private static readonly AsyncCallback s_writeCallbackDelegate; //Field offset: 0x0
	[Token(Token = "0x40006C9")]
	private static readonly AsyncCallback s_readCallbackDelegate; //Field offset: 0x8
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40006CA")]
	private bool _recoverableFailure; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40006CB")]
	protected WebRequest _request; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40006CC")]
	protected bool _isAsync; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x40006CD")]
	private bool _aborted; //Field offset: 0x49
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40006CE")]
	protected PipelineEntry[] _commands; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40006CF")]
	protected int _index; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40006D0")]
	private bool _doRead; //Field offset: 0x5C
	[FieldOffset(Offset = "0x5D")]
	[Token(Token = "0x40006D1")]
	private bool _doSend; //Field offset: 0x5D
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40006D2")]
	private ResponseDescription _currentResponseDescription; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40006D3")]
	protected string _abortReason; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40006D4")]
	private string _buffer; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40006D5")]
	private Encoding _encoding; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40006D6")]
	private Decoder _decoder; //Field offset: 0x80

	[Token(Token = "0x17000274")]
	protected Encoding Encoding
	{
		[Address(RVA = "0x175257C", Offset = "0x175257C", Length = "0x8")]
		[Token(Token = "0x6000C34")]
		 get { } //Length: 8
		[Address(RVA = "0x1752584", Offset = "0x1752584", Length = "0x38")]
		[Token(Token = "0x6000C35")]
		 set { } //Length: 56
	}

	[Token(Token = "0x17000273")]
	internal bool RecoverableFailure
	{
		[Address(RVA = "0x1750B6C", Offset = "0x1750B6C", Length = "0x8")]
		[Token(Token = "0x6000C25")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x175265C", Offset = "0x175265C", Length = "0xD0")]
	[Token(Token = "0x6000C39")]
	private static CommandStream() { }

	[Address(RVA = "0x175074C", Offset = "0x175074C", Length = "0x6C")]
	[Token(Token = "0x6000C21")]
	internal CommandStream(TcpClient client) { }

	[Address(RVA = "0x175083C", Offset = "0x175083C", Length = "0x1EC")]
	[Token(Token = "0x6000C22")]
	internal override void Abort(Exception e) { }

	[Address(RVA = "0x17511AC", Offset = "0x17511AC", Length = "0x8")]
	[Token(Token = "0x6000C29")]
	protected override PipelineEntry[] BuildCommandsList(WebRequest request) { }

	[Address(RVA = "0x1751300", Offset = "0x1751300", Length = "0xB4")]
	[Token(Token = "0x6000C2D")]
	internal void CheckContinuePipeline() { }

	[Address(RVA = "0x17525BC", Offset = "0x17525BC", Length = "0x8")]
	[Token(Token = "0x6000C36")]
	protected override bool CheckValid(ResponseDescription response, ref int validThrough, ref int completeLength) { }

	[Address(RVA = "0x1751174", Offset = "0x1751174", Length = "0x38")]
	[Token(Token = "0x6000C28")]
	protected override void ClearState() { }

	[Address(RVA = "0x1750C6C", Offset = "0x1750C6C", Length = "0x508")]
	[Token(Token = "0x6000C2E")]
	protected Stream ContinueCommandPipeline() { }

	[Address(RVA = "0x1750A58", Offset = "0x1750A58", Length = "0x94")]
	[Token(Token = "0x6000C23")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x17511B4", Offset = "0x17511B4", Length = "0x78")]
	[Token(Token = "0x6000C2A")]
	protected Exception GenerateException(string message, WebExceptionStatus status, Exception innerException) { }

	[Address(RVA = "0x1751240", Offset = "0x1751240", Length = "0xC0")]
	[Token(Token = "0x6000C2B")]
	protected Exception GenerateException(FtpStatusCode code, string statusDescription, Exception innerException) { }

	[Address(RVA = "0x175257C", Offset = "0x175257C", Length = "0x8")]
	[Token(Token = "0x6000C34")]
	protected Encoding get_Encoding() { }

	[Address(RVA = "0x1750B6C", Offset = "0x1750B6C", Length = "0x8")]
	[Token(Token = "0x6000C25")]
	internal bool get_RecoverableFailure() { }

	[Address(RVA = "0x1750C30", Offset = "0x1750C30", Length = "0x3C")]
	[Token(Token = "0x6000C2C")]
	protected void InitCommandPipeline(WebRequest request, PipelineEntry[] commands, bool isAsync) { }

	[Address(RVA = "0x1750AEC", Offset = "0x1750AEC", Length = "0x70")]
	[Token(Token = "0x6000C24")]
	protected void InvokeRequestCallback(object obj) { }

	[Address(RVA = "0x1750B74", Offset = "0x1750B74", Length = "0x18")]
	[Token(Token = "0x6000C26")]
	protected void MarkAsRecoverableFailure() { }

	[Address(RVA = "0x1751A44", Offset = "0x1751A44", Length = "0x8")]
	[Token(Token = "0x6000C31")]
	protected override PipelineInstruction PipelineCallback(PipelineEntry entry, ResponseDescription response, bool timeout, ref Stream stream) { }

	[Address(RVA = "0x1751820", Offset = "0x1751820", Length = "0x210")]
	[Token(Token = "0x6000C30")]
	private bool PostReadCommandProcessing(ref Stream stream) { }

	[Address(RVA = "0x17513CC", Offset = "0x17513CC", Length = "0x124")]
	[Token(Token = "0x6000C2F")]
	private bool PostSendCommandProcessing(ref Stream stream) { }

	[Address(RVA = "0x1751A4C", Offset = "0x1751A4C", Length = "0x2C4")]
	[Token(Token = "0x6000C32")]
	private static void ReadCallback(IAsyncResult asyncResult) { }

	[Address(RVA = "0x17514F0", Offset = "0x17514F0", Length = "0x330")]
	[Token(Token = "0x6000C37")]
	private ResponseDescription ReceiveCommandResponse() { }

	[Address(RVA = "0x1751D48", Offset = "0x1751D48", Length = "0x564")]
	[Token(Token = "0x6000C38")]
	private void ReceiveCommandResponseCallback(ReceiveState state, int bytesRead) { }

	[Address(RVA = "0x1752584", Offset = "0x1752584", Length = "0x38")]
	[Token(Token = "0x6000C35")]
	protected void set_Encoding(Encoding value) { }

	[Address(RVA = "0x1750B8C", Offset = "0x1750B8C", Length = "0xA4")]
	[Token(Token = "0x6000C27")]
	internal Stream SubmitRequest(WebRequest request, bool isAsync, bool readInitalResponseOnConnect) { }

	[Address(RVA = "0x17522AC", Offset = "0x17522AC", Length = "0x2D0")]
	[Token(Token = "0x6000C33")]
	private static void WriteCallback(IAsyncResult asyncResult) { }

}

