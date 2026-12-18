namespace System;

[ComVisible(True)]
[Token(Token = "0x2000160")]
public class Exception : ISerializable
{
	[Token(Token = "0x2000161")]
	public enum ExceptionMessageKind
	{
		ThreadAbort = 1,
		ThreadInterrupted = 2,
		OutOfMemory = 3,
	}

	[OptionalField]
	[Token(Token = "0x4000501")]
	private static object s_EDILock; //Field offset: 0x0
	[Token(Token = "0x4000512")]
	private const int _COMPlusExceptionCode = -532462766; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000502")]
	private string _className; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000503")]
	internal string _message; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000504")]
	private IDictionary _data; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000505")]
	private Exception _innerException; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000506")]
	private string _helpURL; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000507")]
	private object _stackTrace; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000508")]
	private string _stackTraceString; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000509")]
	private string _remoteStackTraceString; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400050A")]
	private int _remoteStackIndex; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400050B")]
	private object _dynamicMethods; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400050C")]
	internal int _HResult; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400050D")]
	private string _source; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[OptionalField(VersionAdded = 4)]
	[Token(Token = "0x400050E")]
	private SafeSerializationManager _safeSerializationManager; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400050F")]
	internal StackTrace[] captured_traces; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000510")]
	private IntPtr[] native_trace_ips; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000511")]
	private int caught_in_unmanaged; //Field offset: 0x88

	[Token(Token = "0x1700011F")]
	public override IDictionary Data
	{
		[Address(RVA = "0x12CE920", Offset = "0x12CE920", Length = "0x64")]
		[Token(Token = "0x6000DA2")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000123")]
	public int HResult
	{
		[Address(RVA = "0x12CF288", Offset = "0x12CF288", Length = "0x8")]
		[Token(Token = "0x6000DB0")]
		 get { } //Length: 8
		[Address(RVA = "0x12CF290", Offset = "0x12CF290", Length = "0x8")]
		[Token(Token = "0x6000DB1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000120")]
	public override Exception InnerException
	{
		[Address(RVA = "0x12CE9A0", Offset = "0x12CE9A0", Length = "0x8")]
		[Token(Token = "0x6000DA5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700011E")]
	public override string Message
	{
		[Address(RVA = "0x12CE80C", Offset = "0x12CE80C", Length = "0xD8")]
		[Token(Token = "0x6000DA1")]
		 get { } //Length: 216
	}

	[Token(Token = "0x17000122")]
	public override string Source
	{
		[Address(RVA = "0x12CEA0C", Offset = "0x12CEA0C", Length = "0x10C")]
		[Token(Token = "0x6000DA9")]
		 get { } //Length: 268
	}

	[Token(Token = "0x17000121")]
	public override string StackTrace
	{
		[Address(RVA = "0x12CE9A8", Offset = "0x12CE9A8", Length = "0x8")]
		[Token(Token = "0x6000DA6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12CF3F4", Offset = "0x12CF3F4", Length = "0x70")]
	[Token(Token = "0x6000DB6")]
	private static Exception() { }

	[Address(RVA = "0x12CE32C", Offset = "0x12CE32C", Length = "0x1C")]
	[Token(Token = "0x6000D9D")]
	public Exception() { }

	[Address(RVA = "0x12CE348", Offset = "0x12CE348", Length = "0x30")]
	[Token(Token = "0x6000D9E")]
	public Exception(string message) { }

	[Address(RVA = "0x12CE378", Offset = "0x12CE378", Length = "0x38")]
	[Token(Token = "0x6000D9F")]
	public Exception(string message, Exception innerException) { }

	[Address(RVA = "0x12CE3B0", Offset = "0x12CE3B0", Length = "0x45C")]
	[Token(Token = "0x6000DA0")]
	protected Exception(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12CF31C", Offset = "0x12CF31C", Length = "0xD4")]
	[Token(Token = "0x6000DB4")]
	internal Exception FixRemotingException() { }

	[Address(RVA = "0x12CE920", Offset = "0x12CE920", Length = "0x64")]
	[Token(Token = "0x6000DA2")]
	public override IDictionary get_Data() { }

	[Address(RVA = "0x12CF288", Offset = "0x12CF288", Length = "0x8")]
	[Token(Token = "0x6000DB0")]
	public int get_HResult() { }

	[Address(RVA = "0x12CE9A0", Offset = "0x12CE9A0", Length = "0x8")]
	[Token(Token = "0x6000DA5")]
	public override Exception get_InnerException() { }

	[Address(RVA = "0x12CE80C", Offset = "0x12CE80C", Length = "0xD8")]
	[Token(Token = "0x6000DA1")]
	public override string get_Message() { }

	[Address(RVA = "0x12CEA0C", Offset = "0x12CEA0C", Length = "0x10C")]
	[Token(Token = "0x6000DA9")]
	public override string get_Source() { }

	[Address(RVA = "0x12CE9A8", Offset = "0x12CE9A8", Length = "0x8")]
	[Token(Token = "0x6000DA6")]
	public override string get_StackTrace() { }

	[Address(RVA = "0x12CE98C", Offset = "0x12CE98C", Length = "0x14")]
	[Token(Token = "0x6000DA4")]
	public override Exception GetBaseException() { }

	[Address(RVA = "0x12CE8E4", Offset = "0x12CE8E4", Length = "0x3C")]
	[Token(Token = "0x6000DA3")]
	private string GetClassName() { }

	[Address(RVA = "0x12CF298", Offset = "0x12CF298", Length = "0x84")]
	[Token(Token = "0x6000DB3")]
	internal static string GetMessageFromNativeResources(ExceptionMessageKind kind) { }

	[Address(RVA = "0x12CED0C", Offset = "0x12CED0C", Length = "0x468")]
	[Token(Token = "0x6000DAC")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12CE9B0", Offset = "0x12CE9B0", Length = "0x4C")]
	[Token(Token = "0x6000DA7")]
	private string GetStackTrace(bool needFileInfo) { }

	[Address(RVA = "0x12CE984", Offset = "0x12CE984", Length = "0x8")]
	[Token(Token = "0x6000DB2")]
	public override Type GetType() { }

	[Address(RVA = "0x12CE2BC", Offset = "0x12CE2BC", Length = "0x70")]
	[Token(Token = "0x6000D9C")]
	private void Init() { }

	[Address(RVA = "0x12CF174", Offset = "0x12CF174", Length = "0x78")]
	[OnDeserialized]
	[Token(Token = "0x6000DAD")]
	private void OnDeserialized(StreamingContext context) { }

	[Address(RVA = "0x12CF3F0", Offset = "0x12CF3F0", Length = "0x4")]
	[Token(Token = "0x6000DB5")]
	internal static void ReportUnhandledException(Exception exception) { }

	[Address(RVA = "0x12CF1EC", Offset = "0x12CF1EC", Length = "0x9C")]
	[Token(Token = "0x6000DAF")]
	internal void RestoreExceptionDispatchInfo(ExceptionDispatchInfo exceptionDispatchInfo) { }

	[Address(RVA = "0x12CF290", Offset = "0x12CF290", Length = "0x8")]
	[Token(Token = "0x6000DB1")]
	protected void set_HResult(int value) { }

	[Address(RVA = "0x12CEA04", Offset = "0x12CEA04", Length = "0x8")]
	[Token(Token = "0x6000DA8")]
	internal void SetErrorCode(int hr) { }

	[Address(RVA = "0x12CE9FC", Offset = "0x12CE9FC", Length = "0x8")]
	[Token(Token = "0x6000DAE")]
	private string StripFileInfo(string stackTrace, bool isRemoteStackTrace) { }

	[Address(RVA = "0x12CEB18", Offset = "0x12CEB18", Length = "0xC")]
	[Token(Token = "0x6000DAA")]
	public virtual string ToString() { }

	[Address(RVA = "0x12CEB24", Offset = "0x12CEB24", Length = "0x1E8")]
	[Token(Token = "0x6000DAB")]
	private string ToString(bool needFileLineInfo, bool needMessage) { }

}

