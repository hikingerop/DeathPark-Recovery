namespace System.IO.Enumeration;

[Token(Token = "0x2000658")]
public abstract class FileSystemEnumerator : CriticalFinalizerObject, IEnumerator<TResult>, IDisposable, IEnumerator
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001968")]
	private readonly string _originalRootDirectory; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001969")]
	private readonly string _rootDirectory; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400196A")]
	private readonly EnumerationOptions _options; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400196B")]
	private readonly object _lock; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400196C")]
	private string _currentPath; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400196D")]
	private IntPtr _directoryHandle; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400196E")]
	private bool _lastEntryFound; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400196F")]
	private Queue<String> _pending; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001970")]
	private DirectoryEntry _entry; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001971")]
	private TResult _current; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001972")]
	private Char[] _pathBuffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001973")]
	private Byte[] _entryBuffer; //Field offset: 0x0

	[Token(Token = "0x17000795")]
	public override TResult Current
	{
		[Address(RVA = "0xFEC5A8", Offset = "0xFEC5A8", Length = "0x44")]
		[Token(Token = "0x6002FDD")]
		 get { } //Length: 68
	}

	[Token(Token = "0x17000796")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0xFEC5EC", Offset = "0xFEC5EC", Length = "0xB8")]
		[Token(Token = "0x6002FDE")]
		private get { } //Length: 184
	}

	[Address(RVA = "0xFEAA60", Offset = "0xFEAA60", Length = "0x610")]
	[Token(Token = "0x6002FCD")]
	public FileSystemEnumerator`1(string directory, EnumerationOptions options = null) { }

	[Address(RVA = "0xFEB270", Offset = "0xFEB270", Length = "0x98")]
	[Token(Token = "0x6002FD2")]
	private void CloseDirectoryHandle() { }

	[Address(RVA = "0xFEC5A0", Offset = "0xFEC5A0", Length = "0x8")]
	[Token(Token = "0x6002FDC")]
	protected override bool ContinueOnError(int error) { }

	[Address(RVA = "0xFEB194", Offset = "0xFEB194", Length = "0xDC")]
	[Token(Token = "0x6002FD1")]
	private IntPtr CreateDirectoryHandle(string path, bool ignoreNotFound = false) { }

	[Address(RVA = "0xFEBF58", Offset = "0xFEBF58", Length = "0x208")]
	[Token(Token = "0x6002FD6")]
	private bool DequeueNextDirectory() { }

	[Address(RVA = "0xFEC6A4", Offset = "0xFEC6A4", Length = "0x12C")]
	[Token(Token = "0x6002FDF")]
	private void DirectoryFinished() { }

	[Address(RVA = "0xFEC804", Offset = "0xFEC804", Length = "0x7C")]
	[Token(Token = "0x6002FE1")]
	public override void Dispose() { }

	[Address(RVA = "0xFEC880", Offset = "0xFEC880", Length = "0x4")]
	[Token(Token = "0x6002FE2")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0xFEC884", Offset = "0xFEC884", Length = "0x9C")]
	[Token(Token = "0x6002FE3")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xFEBD04", Offset = "0xFEBD04", Length = "0xC4")]
	[Token(Token = "0x6002FD4")]
	private void FindNextEntry() { }

	[Address(RVA = "0xFEBDC8", Offset = "0xFEBDC8", Length = "0x190")]
	[Token(Token = "0x6002FD5")]
	private void FindNextEntry(Byte* entryBufferPtr, int bufferLength) { }

	[Address(RVA = "0xFEC5A8", Offset = "0xFEC5A8", Length = "0x44")]
	[Token(Token = "0x6002FDD")]
	public override TResult get_Current() { }

	[Address(RVA = "0xFEB070", Offset = "0xFEB070", Length = "0xCC")]
	[Token(Token = "0x6002FCE")]
	private bool InternalContinueOnError(ErrorInfo info, bool ignoreNotFound = false) { }

	[Address(RVA = "0xFEC160", Offset = "0xFEC160", Length = "0x42C")]
	[Token(Token = "0x6002FD7")]
	private void InternalDispose(bool disposing) { }

	[Address(RVA = "0xFEB158", Offset = "0xFEB158", Length = "0x3C")]
	[Token(Token = "0x6002FD0")]
	private static bool IsAccessError(ErrorInfo info) { }

	[Address(RVA = "0xFEB13C", Offset = "0xFEB13C", Length = "0x1C")]
	[Token(Token = "0x6002FCF")]
	private static bool IsDirectoryNotFound(ErrorInfo info) { }

	[Address(RVA = "0xFEB308", Offset = "0xFEB308", Length = "0x9FC")]
	[Token(Token = "0x6002FD3")]
	public override bool MoveNext() { }

	[Address(RVA = "0xFEC59C", Offset = "0xFEC59C", Length = "0x4")]
	[Token(Token = "0x6002FDB")]
	protected override void OnDirectoryFinished(ReadOnlySpan<Char> directory) { }

	[Address(RVA = "0xFEC7D0", Offset = "0xFEC7D0", Length = "0x34")]
	[Token(Token = "0x6002FE0")]
	public override void Reset() { }

	[Address(RVA = "0xFEC58C", Offset = "0xFEC58C", Length = "0x8")]
	[Token(Token = "0x6002FD8")]
	protected override bool ShouldIncludeEntry(ref FileSystemEntry entry) { }

	[Address(RVA = "0xFEC594", Offset = "0xFEC594", Length = "0x8")]
	[Token(Token = "0x6002FD9")]
	protected override bool ShouldRecurseIntoEntry(ref FileSystemEntry entry) { }

	[Address(RVA = "0xFEC5EC", Offset = "0xFEC5EC", Length = "0xB8")]
	[Token(Token = "0x6002FDE")]
	private override object System.Collections.IEnumerator.get_Current() { }

	[Token(Token = "0x6002FDA")]
	protected abstract TResult TransformEntry(ref FileSystemEntry entry) { }

}

