namespace System;

[ComVisible(True)]
[Token(Token = "0x2000172")]
public static class Environment
{
	[ComVisible(True)]
	[Token(Token = "0x2000173")]
	internal enum SpecialFolder
	{
		MyDocuments = 5,
		Desktop = 0,
		MyComputer = 17,
		Programs = 2,
		Personal = 5,
		Favorites = 6,
		Startup = 7,
		Recent = 8,
		SendTo = 9,
		StartMenu = 11,
		MyMusic = 13,
		DesktopDirectory = 16,
		Templates = 21,
		ApplicationData = 26,
		LocalApplicationData = 28,
		InternetCache = 32,
		Cookies = 33,
		History = 34,
		CommonApplicationData = 35,
		System = 37,
		ProgramFiles = 38,
		MyPictures = 39,
		CommonProgramFiles = 43,
		MyVideos = 14,
		NetworkShortcuts = 19,
		Fonts = 20,
		CommonStartMenu = 22,
		CommonPrograms = 23,
		CommonStartup = 24,
		CommonDesktopDirectory = 25,
		PrinterShortcuts = 27,
		Windows = 36,
		UserProfile = 40,
		SystemX86 = 41,
		ProgramFilesX86 = 42,
		CommonProgramFilesX86 = 44,
		CommonTemplates = 45,
		CommonDocuments = 46,
		CommonAdminTools = 47,
		AdminTools = 48,
		CommonMusic = 53,
		CommonPictures = 54,
		CommonVideos = 55,
		Resources = 56,
		LocalizedResources = 57,
		CommonOemLinks = 58,
		CDBurning = 59,
	}

	[Token(Token = "0x2000174")]
	internal enum SpecialFolderOption
	{
		None = 0,
		DoNotVerify = 16384,
		Create = 32768,
	}

	[Token(Token = "0x40005D8")]
	private const string mono_corlib_version = "1A5E0066-58DC-428A-B21C-0AD6CDAE2789"; //Field offset: 0x0
	[Token(Token = "0x40005D9")]
	private static string nl; //Field offset: 0x0
	[Token(Token = "0x40005DA")]
	private static OperatingSystem os; //Field offset: 0x8

	[Token(Token = "0x17000144")]
	public static string CurrentDirectory
	{
		[Address(RVA = "0x12DBD18", Offset = "0x12DBD18", Length = "0x8")]
		[Token(Token = "0x6000E9F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000145")]
	public static int CurrentManagedThreadId
	{
		[Address(RVA = "0x12DBD20", Offset = "0x12DBD20", Length = "0x20")]
		[Token(Token = "0x6000EA0")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000146")]
	public static bool HasShutdownStarted
	{
		[Address(RVA = "0x12DBD40", Offset = "0x12DBD40", Length = "0x4")]
		[Token(Token = "0x6000EA1")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000150")]
	internal static bool IsRunningOnWindows
	{
		[Address(RVA = "0x12DC1F0", Offset = "0x12DC1F0", Length = "0x18")]
		[Token(Token = "0x6000EBA")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000151")]
	internal static bool IsUnix
	{
		[Address(RVA = "0x12DCB44", Offset = "0x12DCB44", Length = "0x28")]
		[Token(Token = "0x6000EBE")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x17000147")]
	public static string MachineName
	{
		[Address(RVA = "0x12DBD44", Offset = "0x12DBD44", Length = "0x4")]
		[Token(Token = "0x6000EA2")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000148")]
	public static string NewLine
	{
		[Address(RVA = "0x12DBD4C", Offset = "0x12DBD4C", Length = "0x68")]
		[Token(Token = "0x6000EA4")]
		 get { } //Length: 104
	}

	[Token(Token = "0x1700014A")]
	public static OperatingSystem OSVersion
	{
		[Address(RVA = "0x12DBDBC", Offset = "0x12DBDBC", Length = "0xB4")]
		[Token(Token = "0x6000EA7")]
		 get { } //Length: 180
	}

	[Token(Token = "0x17000149")]
	internal static PlatformID Platform
	{
		[Address(RVA = "0x12DBDB4", Offset = "0x12DBDB4", Length = "0x4")]
		[CompilerGenerated]
		[Token(Token = "0x6000EA5")]
		internal get { } //Length: 4
	}

	[Token(Token = "0x1700014F")]
	public static int ProcessorCount
	{
		[Address(RVA = "0x12DCB38", Offset = "0x12DCB38", Length = "0x4")]
		[Token(Token = "0x6000EB9")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700014B")]
	public static string StackTrace
	{
		[Address(RVA = "0x12DC06C", Offset = "0x12DC06C", Length = "0x6C")]
		[Token(Token = "0x6000EA9")]
		 get { } //Length: 108
	}

	[Token(Token = "0x1700014C")]
	public static int TickCount
	{
		[Address(RVA = "0x12DC0D8", Offset = "0x12DC0D8", Length = "0x4")]
		[Token(Token = "0x6000EAA")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700014D")]
	public static string UserDomainName
	{
		[Address(RVA = "0x12DC0DC", Offset = "0x12DC0DC", Length = "0x4")]
		[Token(Token = "0x6000EAB")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700014E")]
	public static string UserName
	{
		[Address(RVA = "0x12DC0E0", Offset = "0x12DC0E0", Length = "0x4")]
		[Token(Token = "0x6000EAC")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x12DBE70", Offset = "0x12DBE70", Length = "0x1FC")]
	[Token(Token = "0x6000EA8")]
	internal static Version CreateVersionFromString(string info) { }

	[Address(RVA = "0x12DC0E4", Offset = "0x12DC0E4", Length = "0x4")]
	[Token(Token = "0x6000EAD")]
	public static void Exit(int exitCode) { }

	[Address(RVA = "0x12DCB2C", Offset = "0x12DCB2C", Length = "0x8")]
	[Token(Token = "0x6000EB7")]
	public static void FailFast(string message, Exception exception) { }

	[Address(RVA = "0x12DCB34", Offset = "0x12DCB34", Length = "0x4")]
	[Token(Token = "0x6000EB8")]
	internal static void FailFast(string message, Exception exception, string errorSource) { }

	[Address(RVA = "0x12DBD18", Offset = "0x12DBD18", Length = "0x8")]
	[Token(Token = "0x6000E9F")]
	public static string get_CurrentDirectory() { }

	[Address(RVA = "0x12DBD20", Offset = "0x12DBD20", Length = "0x20")]
	[Token(Token = "0x6000EA0")]
	public static int get_CurrentManagedThreadId() { }

	[Address(RVA = "0x12DBD40", Offset = "0x12DBD40", Length = "0x4")]
	[Token(Token = "0x6000EA1")]
	public static bool get_HasShutdownStarted() { }

	[Address(RVA = "0x12DC1F0", Offset = "0x12DC1F0", Length = "0x18")]
	[Token(Token = "0x6000EBA")]
	internal static bool get_IsRunningOnWindows() { }

	[Address(RVA = "0x12DCB44", Offset = "0x12DCB44", Length = "0x28")]
	[Token(Token = "0x6000EBE")]
	internal static bool get_IsUnix() { }

	[Address(RVA = "0x12DBD44", Offset = "0x12DBD44", Length = "0x4")]
	[Token(Token = "0x6000EA2")]
	public static string get_MachineName() { }

	[Address(RVA = "0x12DBD4C", Offset = "0x12DBD4C", Length = "0x68")]
	[Token(Token = "0x6000EA4")]
	public static string get_NewLine() { }

	[Address(RVA = "0x12DBDBC", Offset = "0x12DBDBC", Length = "0xB4")]
	[Token(Token = "0x6000EA7")]
	public static OperatingSystem get_OSVersion() { }

	[Address(RVA = "0x12DBDB4", Offset = "0x12DBDB4", Length = "0x4")]
	[CompilerGenerated]
	[Token(Token = "0x6000EA5")]
	internal static PlatformID get_Platform() { }

	[Address(RVA = "0x12DCB38", Offset = "0x12DCB38", Length = "0x4")]
	[Token(Token = "0x6000EB9")]
	public static int get_ProcessorCount() { }

	[Address(RVA = "0x12DC06C", Offset = "0x12DC06C", Length = "0x6C")]
	[Token(Token = "0x6000EA9")]
	public static string get_StackTrace() { }

	[Address(RVA = "0x12DC0D8", Offset = "0x12DC0D8", Length = "0x4")]
	[Token(Token = "0x6000EAA")]
	public static int get_TickCount() { }

	[Address(RVA = "0x12DC0DC", Offset = "0x12DC0DC", Length = "0x4")]
	[Token(Token = "0x6000EAB")]
	public static string get_UserDomainName() { }

	[Address(RVA = "0x12DC0E0", Offset = "0x12DC0E0", Length = "0x4")]
	[Token(Token = "0x6000EAC")]
	public static string get_UserName() { }

	[Address(RVA = "0x12DC0E8", Offset = "0x12DC0E8", Length = "0x4")]
	[Token(Token = "0x6000EAE")]
	public static String[] GetCommandLineArgs() { }

	[Address(RVA = "0x12DC1AC", Offset = "0x12DC1AC", Length = "0x4")]
	[Token(Token = "0x6000EB1")]
	public static string GetEnvironmentVariable(string variable) { }

	[Address(RVA = "0x12DC1B8", Offset = "0x12DC1B8", Length = "0x34")]
	[Token(Token = "0x6000EB4")]
	public static string GetFolderPath(SpecialFolder folder, SpecialFolderOption option) { }

	[Address(RVA = "0x12DC1B0", Offset = "0x12DC1B0", Length = "0x8")]
	[Token(Token = "0x6000EB2")]
	public static string GetFolderPath(SpecialFolder folder) { }

	[Address(RVA = "0x12DCB3C", Offset = "0x12DCB3C", Length = "0x4")]
	[Token(Token = "0x6000EBB")]
	internal static string GetMachineConfigPath() { }

	[Address(RVA = "0x12DBD48", Offset = "0x12DBD48", Length = "0x4")]
	[Token(Token = "0x6000EA3")]
	private static string GetNewLine() { }

	[Address(RVA = "0x12DBDB8", Offset = "0x12DBDB8", Length = "0x4")]
	[Token(Token = "0x6000EA6")]
	internal static string GetOSVersionString() { }

	[Address(RVA = "0x12DCB40", Offset = "0x12DCB40", Length = "0x4")]
	[Token(Token = "0x6000EBD")]
	internal static int GetPageSize() { }

	[Address(RVA = "0x12D8820", Offset = "0x12D8820", Length = "0x4")]
	[Token(Token = "0x6000E9C")]
	internal static string GetResourceString(string key) { }

	[Address(RVA = "0x12DA35C", Offset = "0x12DA35C", Length = "0x70")]
	[Token(Token = "0x6000E9D")]
	internal static string GetResourceString(string key, Object[] values) { }

	[Address(RVA = "0x12DBBA0", Offset = "0x12DBBA0", Length = "0x178")]
	[Token(Token = "0x6000E9E")]
	internal static string GetResourceStringEncodingName(int codePage) { }

	[Address(RVA = "0x12DCB6C", Offset = "0x12DCB6C", Length = "0x98")]
	[Token(Token = "0x6000EBF")]
	internal static string GetStackTrace(Exception e, bool needFileInfo) { }

	[Address(RVA = "0x12DC1EC", Offset = "0x12DC1EC", Length = "0x4")]
	[Token(Token = "0x6000EB3")]
	private static string GetWindowsFolderPath(int folder) { }

	[Address(RVA = "0x12DC0F0", Offset = "0x12DC0F0", Length = "0xBC")]
	[Token(Token = "0x6000EB0")]
	internal static string internalGetEnvironmentVariable(string variable) { }

	[Address(RVA = "0x12DC0EC", Offset = "0x12DC0EC", Length = "0x4")]
	[Token(Token = "0x6000EAF")]
	internal static string internalGetEnvironmentVariable_native(IntPtr variable) { }

	[Address(RVA = "0x12DCB28", Offset = "0x12DCB28", Length = "0x4")]
	[Token(Token = "0x6000EBC")]
	internal static string internalGetHome() { }

	[Address(RVA = "0x12DC6C0", Offset = "0x12DC6C0", Length = "0x468")]
	[Token(Token = "0x6000EB5")]
	private static string ReadXdgUserDir(string config_dir, string home_dir, string key, string fallback) { }

	[Address(RVA = "0x12DC208", Offset = "0x12DC208", Length = "0x4B8")]
	[Token(Token = "0x6000EB6")]
	internal static string UnixGetFolderPath(SpecialFolder folder, SpecialFolderOption option) { }

}

