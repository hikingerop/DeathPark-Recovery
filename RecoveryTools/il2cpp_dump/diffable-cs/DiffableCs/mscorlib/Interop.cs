//Type is in global namespace

[Token(Token = "0x2000002")]
internal static class Interop
{
	[Token(Token = "0x2000003")]
	public enum Error
	{
		SUCCESS = 0,
		E2BIG = 65537,
		EACCES = 65538,
		EADDRINUSE = 65539,
		EADDRNOTAVAIL = 65540,
		EAFNOSUPPORT = 65541,
		EAGAIN = 65542,
		EALREADY = 65543,
		EBADF = 65544,
		EBADMSG = 65545,
		EBUSY = 65546,
		ECANCELED = 65547,
		ECHILD = 65548,
		ECONNABORTED = 65549,
		ECONNREFUSED = 65550,
		ECONNRESET = 65551,
		EDEADLK = 65552,
		EDESTADDRREQ = 65553,
		EDOM = 65554,
		EDQUOT = 65555,
		EEXIST = 65556,
		EFAULT = 65557,
		EFBIG = 65558,
		EHOSTUNREACH = 65559,
		EIDRM = 65560,
		EILSEQ = 65561,
		EINPROGRESS = 65562,
		EINTR = 65563,
		EINVAL = 65564,
		EIO = 65565,
		EISCONN = 65566,
		EISDIR = 65567,
		ELOOP = 65568,
		EMFILE = 65569,
		EMLINK = 65570,
		EMSGSIZE = 65571,
		EMULTIHOP = 65572,
		ENAMETOOLONG = 65573,
		ENETDOWN = 65574,
		ENETRESET = 65575,
		ENETUNREACH = 65576,
		ENFILE = 65577,
		ENOBUFS = 65578,
		ENODEV = 65580,
		ENOENT = 65581,
		ENOEXEC = 65582,
		ENOLCK = 65583,
		ENOLINK = 65584,
		ENOMEM = 65585,
		ENOMSG = 65586,
		ENOPROTOOPT = 65587,
		ENOSPC = 65588,
		ENOSYS = 65591,
		ENOTCONN = 65592,
		ENOTDIR = 65593,
		ENOTEMPTY = 65594,
		ENOTSOCK = 65596,
		ENOTSUP = 65597,
		ENOTTY = 65598,
		ENXIO = 65599,
		EOVERFLOW = 65600,
		EPERM = 65602,
		EPIPE = 65603,
		EPROTO = 65604,
		EPROTONOSUPPORT = 65605,
		EPROTOTYPE = 65606,
		ERANGE = 65607,
		EROFS = 65608,
		ESPIPE = 65609,
		ESRCH = 65610,
		ESTALE = 65611,
		ETIMEDOUT = 65613,
		ETXTBSY = 65614,
		EXDEV = 65615,
		ESOCKTNOSUPPORT = 65630,
		EPFNOSUPPORT = 65632,
		ESHUTDOWN = 65644,
		EHOSTDOWN = 65648,
		ENODATA = 65649,
		EOPNOTSUPP = 65597,
		EWOULDBLOCK = 65542,
	}

	[Token(Token = "0x2000004")]
	public struct ErrorInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000053")]
		private Error _error; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000054")]
		private int _rawErrno; //Field offset: 0x4

		[Token(Token = "0x17000001")]
		internal Error Error
		{
			[Address(RVA = "0x1126780", Offset = "0x1126780", Length = "0x8")]
			[Token(Token = "0x6000006")]
			internal get { } //Length: 8
		}

		[Token(Token = "0x17000002")]
		internal int RawErrno
		{
			[Address(RVA = "0x11265D0", Offset = "0x11265D0", Length = "0x6C")]
			[Token(Token = "0x6000007")]
			internal get { } //Length: 108
		}

		[Address(RVA = "0x1126708", Offset = "0x1126708", Length = "0x68")]
		[Token(Token = "0x6000004")]
		internal ErrorInfo(int errno) { }

		[Address(RVA = "0x1126774", Offset = "0x1126774", Length = "0xC")]
		[Token(Token = "0x6000005")]
		internal ErrorInfo(Error error) { }

		[Address(RVA = "0x1126780", Offset = "0x1126780", Length = "0x8")]
		[Token(Token = "0x6000006")]
		internal Error get_Error() { }

		[Address(RVA = "0x11265D0", Offset = "0x11265D0", Length = "0x6C")]
		[Token(Token = "0x6000007")]
		internal int get_RawErrno() { }

		[Address(RVA = "0x112663C", Offset = "0x112663C", Length = "0x64")]
		[Token(Token = "0x6000008")]
		internal string GetErrorMessage() { }

		[Address(RVA = "0x1126888", Offset = "0x1126888", Length = "0xC0")]
		[Token(Token = "0x6000009")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x2000005")]
	public static class Sys
	{
		[Token(Token = "0x2000007")]
		public struct DirectoryEntry
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000060")]
			internal Byte* Name; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000061")]
			internal int NameLength; //Field offset: 0x8
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000062")]
			internal NodeType InodeType; //Field offset: 0xC

			[Address(RVA = "0x1127130", Offset = "0x1127130", Length = "0x278")]
			[Token(Token = "0x6000022")]
			internal ReadOnlySpan<Char> GetName(Span<Char> buffer) { }

		}

		[Token(Token = "0x2000008")]
		public struct FileStatus
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000063")]
			internal FileStatusFlags Flags; //Field offset: 0x0
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000064")]
			internal int Mode; //Field offset: 0x4
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000065")]
			internal uint Uid; //Field offset: 0x8
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000066")]
			internal uint Gid; //Field offset: 0xC
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000067")]
			internal long Size; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000068")]
			internal long ATime; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000069")]
			internal long ATimeNsec; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x400006A")]
			internal long MTime; //Field offset: 0x28
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x400006B")]
			internal long MTimeNsec; //Field offset: 0x30
			[FieldOffset(Offset = "0x38")]
			[Token(Token = "0x400006C")]
			internal long CTime; //Field offset: 0x38
			[FieldOffset(Offset = "0x40")]
			[Token(Token = "0x400006D")]
			internal long CTimeNsec; //Field offset: 0x40
			[FieldOffset(Offset = "0x48")]
			[Token(Token = "0x400006E")]
			internal long BirthTime; //Field offset: 0x48
			[FieldOffset(Offset = "0x50")]
			[Token(Token = "0x400006F")]
			internal long BirthTimeNsec; //Field offset: 0x50
			[FieldOffset(Offset = "0x58")]
			[Token(Token = "0x4000070")]
			internal long Dev; //Field offset: 0x58
			[FieldOffset(Offset = "0x60")]
			[Token(Token = "0x4000071")]
			internal long Ino; //Field offset: 0x60
			[FieldOffset(Offset = "0x68")]
			[Token(Token = "0x4000072")]
			internal uint UserFlags; //Field offset: 0x68

		}

		[Flags]
		[Token(Token = "0x2000009")]
		public enum FileStatusFlags
		{
			None = 0,
			HasBirthTime = 1,
		}

		[Token(Token = "0x2000006")]
		public enum NodeType
		{
			DT_UNKNOWN = 0,
			DT_FIFO = 1,
			DT_CHR = 2,
			DT_DIR = 4,
			DT_BLK = 6,
			DT_REG = 8,
			DT_LNK = 10,
			DT_SOCK = 12,
			DT_WHT = 14,
		}

		[Flags]
		[Token(Token = "0x200000A")]
		public enum Permissions
		{
			Mask = 511,
			S_IRWXU = 448,
			S_IRUSR = 256,
			S_IWUSR = 128,
			S_IXUSR = 64,
			S_IRWXG = 56,
			S_IRGRP = 32,
			S_IWGRP = 16,
			S_IXGRP = 8,
			S_IRWXO = 7,
			S_IROTH = 4,
			S_IWOTH = 2,
			S_IXOTH = 1,
		}

		[Token(Token = "0x4000055")]
		internal static readonly bool CanSetHiddenFlag; //Field offset: 0x0

		[Address(RVA = "0x11270DC", Offset = "0x11270DC", Length = "0x54")]
		[Token(Token = "0x6000021")]
		private static Sys() { }

		[Address(RVA = "0x11269F0", Offset = "0x11269F0", Length = "0x1C")]
		[Token(Token = "0x6000013")]
		internal static int CloseDir(IntPtr dir) { }

		[Address(RVA = "0x1126788", Offset = "0x1126788", Length = "0x4")]
		[Token(Token = "0x600000D")]
		internal static int ConvertErrorPalToPlatform(Error error) { }

		[Address(RVA = "0x1126770", Offset = "0x1126770", Length = "0x4")]
		[Token(Token = "0x600000C")]
		internal static Error ConvertErrorPlatformToPal(int platformErrno) { }

		[Address(RVA = "0x11270D8", Offset = "0x11270D8", Length = "0x4")]
		[Token(Token = "0x6000020")]
		internal static int DoubleToString(double value, Byte* format, Byte* buffer, int bufferLength) { }

		[Address(RVA = "0x1126CBC", Offset = "0x1126CBC", Length = "0x4")]
		[Token(Token = "0x6000017")]
		internal static uint GetEGid() { }

		[Address(RVA = "0x1126CC0", Offset = "0x1126CC0", Length = "0x4")]
		[Token(Token = "0x6000018")]
		internal static uint GetEUid() { }

		[Address(RVA = "0x1126948", Offset = "0x1126948", Length = "0x68")]
		[Token(Token = "0x600000A")]
		internal static ErrorInfo GetLastErrorInfo() { }

		[Address(RVA = "0x1126704", Offset = "0x1126704", Length = "0x4")]
		[Token(Token = "0x600000F")]
		internal static void GetNonCryptographicallySecureRandomBytes(Byte* buffer, int length) { }

		[Address(RVA = "0x11269E8", Offset = "0x11269E8", Length = "0x4")]
		[Token(Token = "0x6000011")]
		internal static int GetReadDirRBufferSize() { }

		[Address(RVA = "0x1126CC4", Offset = "0x1126CC4", Length = "0x4")]
		[Token(Token = "0x6000019")]
		private static int LChflagsCanSetHiddenFlag() { }

		[Address(RVA = "0x1126ED4", Offset = "0x1126ED4", Length = "0x1C")]
		[Token(Token = "0x600001D")]
		internal static int LStat(ref byte path, out FileStatus output) { }

		[Address(RVA = "0x1126EF0", Offset = "0x1126EF0", Length = "0x1B4")]
		[Token(Token = "0x600001E")]
		internal static int LStat(ReadOnlySpan<Char> path, out FileStatus output) { }

		[Address(RVA = "0x1126CC8", Offset = "0x1126CC8", Length = "0x3C")]
		[Token(Token = "0x600001A")]
		internal static int MkDir(string path, int mode) { }

		[Address(RVA = "0x11269B4", Offset = "0x11269B4", Length = "0x34")]
		[Token(Token = "0x6000010")]
		internal static IntPtr OpenDir(string path) { }

		[Address(RVA = "0x11269EC", Offset = "0x11269EC", Length = "0x4")]
		[Token(Token = "0x6000012")]
		internal static int ReadDirR(IntPtr dir, Byte* buffer, int bufferSize, out DirectoryEntry outputEntry) { }

		[Address(RVA = "0x1126A0C", Offset = "0x1126A0C", Length = "0x4C")]
		[Token(Token = "0x6000014")]
		private static int ReadLink(string path, Byte[] buffer, int bufferSize) { }

		[Address(RVA = "0x1126A58", Offset = "0x1126A58", Length = "0x228")]
		[Token(Token = "0x6000015")]
		public static string ReadLink(string path) { }

		[Address(RVA = "0x1126C80", Offset = "0x1126C80", Length = "0x3C")]
		[Token(Token = "0x6000016")]
		internal static int Stat(string path, out FileStatus output) { }

		[Address(RVA = "0x1126D04", Offset = "0x1126D04", Length = "0x1C")]
		[Token(Token = "0x600001B")]
		internal static int Stat(ref byte path, out FileStatus output) { }

		[Address(RVA = "0x1126D20", Offset = "0x1126D20", Length = "0x1B4")]
		[Token(Token = "0x600001C")]
		internal static int Stat(ReadOnlySpan<Char> path, out FileStatus output) { }

		[Address(RVA = "0x112678C", Offset = "0x112678C", Length = "0xFC")]
		[Token(Token = "0x600000B")]
		internal static string StrError(int platformErrno) { }

		[Address(RVA = "0x11269B0", Offset = "0x11269B0", Length = "0x4")]
		[Token(Token = "0x600000E")]
		private static Byte* StrErrorR(int platformErrno, Byte* buffer, int bufferSize) { }

		[Address(RVA = "0x11270A4", Offset = "0x11270A4", Length = "0x34")]
		[Token(Token = "0x600001F")]
		internal static int Unlink(string pathname) { }

	}


	[Address(RVA = "0x1125FF0", Offset = "0x1125FF0", Length = "0x4EC")]
	[Token(Token = "0x6000001")]
	internal static Exception GetExceptionForIoErrno(ErrorInfo errorInfo, string path = null, bool isDirectory = false) { }

	[Address(RVA = "0x112654C", Offset = "0x112654C", Length = "0x84")]
	[Token(Token = "0x6000002")]
	internal static Exception GetIOException(ErrorInfo errorInfo) { }

	[Address(RVA = "0x11266A0", Offset = "0x11266A0", Length = "0x64")]
	[Token(Token = "0x6000003")]
	internal static void GetRandomBytes(Byte* buffer, int length) { }

}

