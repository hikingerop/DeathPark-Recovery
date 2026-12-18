namespace System;

[ClassInterface(ClassInterfaceType::None (0))]
[ComVisible(True)]
[Token(Token = "0x2000170")]
public sealed class AppDomain : MarshalByRefObject
{
	[ThreadStatic]
	[Token(Token = "0x40005C4")]
	private static Dictionary<String, Object> type_resolve_in_progress; //Field offset: 0x80000000
	[ThreadStatic]
	[Token(Token = "0x40005C5")]
	private static Dictionary<String, Object> assembly_resolve_in_progress; //Field offset: 0x80000008
	[ThreadStatic]
	[Token(Token = "0x40005C6")]
	private static Dictionary<String, Object> assembly_resolve_in_progress_refonly; //Field offset: 0x80000010
	[Token(Token = "0x40005C3")]
	private static string _process_guid; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005C2")]
	private IntPtr _mono_app_domain; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005C7")]
	private object _evidence; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005C8")]
	private object _granted; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005C9")]
	private int _principalPolicy; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005CA")]
	private AssemblyLoadEventHandler AssemblyLoad; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005CB")]
	private ResolveEventHandler AssemblyResolve; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40005CC")]
	private EventHandler DomainUnload; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40005CD")]
	private EventHandler ProcessExit; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40005CE")]
	private ResolveEventHandler ResourceResolve; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40005CF")]
	private ResolveEventHandler TypeResolve; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40005D0")]
	private UnhandledExceptionEventHandler UnhandledException; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40005D1")]
	private EventHandler<FirstChanceExceptionEventArgs> FirstChanceException; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40005D2")]
	private object _domain_manager; //Field offset: 0x78
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40005D3")]
	private ResolveEventHandler ReflectionOnlyAssemblyResolve; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40005D4")]
	private object _activation; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40005D5")]
	private object _applicationIdentity; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40005D6")]
	private List<String> compatibility_switch; //Field offset: 0x98

	[Token(Token = "0x14000003")]
	public override event EventHandler DomainUnload
	{
		[Address(RVA = "0x12DB68C", Offset = "0x12DB68C", Length = "0x98")]
		[CompilerGenerated]
		[Token(Token = "0x6000E96")]
		 add { } //Length: 152
		[Address(RVA = "0x12DB878", Offset = "0x12DB878", Length = "0x98")]
		[CompilerGenerated]
		[Token(Token = "0x6000E97")]
		 remove { } //Length: 152
	}

	[Token(Token = "0x14000004")]
	public override event UnhandledExceptionEventHandler UnhandledException
	{
		[Address(RVA = "0x12DBA60", Offset = "0x12DBA60", Length = "0x98")]
		[CompilerGenerated]
		[Token(Token = "0x6000E98")]
		 add { } //Length: 152
		[Address(RVA = "0x12DBAF8", Offset = "0x12DBAF8", Length = "0x98")]
		[CompilerGenerated]
		[Token(Token = "0x6000E99")]
		 remove { } //Length: 152
	}

	[Token(Token = "0x17000141")]
	public static AppDomain CurrentDomain
	{
		[Address(RVA = "0x12DAA14", Offset = "0x12DAA14", Length = "0x4")]
		[Token(Token = "0x6000E7A")]
		 get { } //Length: 4
	}

	[MonoTODO]
	[Token(Token = "0x17000143")]
	public bool IsFullyTrusted
	{
		[Address(RVA = "0x12DBB98", Offset = "0x12DBB98", Length = "0x8")]
		[Token(Token = "0x6000E9B")]
		 get { } //Length: 8
	}

	[MonoTODO]
	[Token(Token = "0x17000142")]
	public bool IsHomogenous
	{
		[Address(RVA = "0x12DBB90", Offset = "0x12DBB90", Length = "0x8")]
		[Token(Token = "0x6000E9A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12DAA04", Offset = "0x12DAA04", Length = "0x4")]
	[Token(Token = "0x6000E77")]
	private AppDomain() { }

	[Address(RVA = "0x12DB68C", Offset = "0x12DB68C", Length = "0x98")]
	[CompilerGenerated]
	[Token(Token = "0x6000E96")]
	public override void add_DomainUnload(EventHandler value) { }

	[Address(RVA = "0x12DBA60", Offset = "0x12DBA60", Length = "0x98")]
	[CompilerGenerated]
	[Token(Token = "0x6000E98")]
	public override void add_UnhandledException(UnhandledExceptionEventHandler value) { }

	[Address(RVA = "0x12DADB8", Offset = "0x12DADB8", Length = "0x90")]
	[Token(Token = "0x6000E90")]
	private void DoAssemblyLoad(Assembly assembly) { }

	[Address(RVA = "0x12DAE48", Offset = "0x12DAE48", Length = "0x340")]
	[Token(Token = "0x6000E91")]
	private Assembly DoAssemblyResolve(string name, Assembly requestingAssembly, bool refonly) { }

	[Address(RVA = "0x12DB474", Offset = "0x12DB474", Length = "0x24")]
	[Token(Token = "0x6000E93")]
	private void DoDomainUnload() { }

	[Address(RVA = "0x12DB188", Offset = "0x12DB188", Length = "0x2EC")]
	[Token(Token = "0x6000E92")]
	internal Assembly DoTypeResolve(string name) { }

	[Address(RVA = "0x12DAA14", Offset = "0x12DAA14", Length = "0x4")]
	[Token(Token = "0x6000E7A")]
	public static AppDomain get_CurrentDomain() { }

	[Address(RVA = "0x12DBB98", Offset = "0x12DBB98", Length = "0x8")]
	[Token(Token = "0x6000E9B")]
	public bool get_IsFullyTrusted() { }

	[Address(RVA = "0x12DBB90", Offset = "0x12DBB90", Length = "0x8")]
	[Token(Token = "0x6000E9A")]
	public bool get_IsHomogenous() { }

	[Address(RVA = "0x12DAA1C", Offset = "0x12DAA1C", Length = "0x8")]
	[Token(Token = "0x6000E7C")]
	public override Assembly[] GetAssemblies() { }

	[Address(RVA = "0x12DAA18", Offset = "0x12DAA18", Length = "0x4")]
	[Token(Token = "0x6000E7B")]
	private Assembly[] GetAssemblies(bool refOnly) { }

	[Address(RVA = "0x12DAA10", Offset = "0x12DAA10", Length = "0x4")]
	[Token(Token = "0x6000E79")]
	private static AppDomain getCurDomain() { }

	[Address(RVA = "0x12DAA24", Offset = "0x12DAA24", Length = "0x4")]
	[Token(Token = "0x6000E7D")]
	public override object GetData(string name) { }

	[Address(RVA = "0x12DADAC", Offset = "0x12DADAC", Length = "0x8")]
	[Token(Token = "0x6000E8E")]
	private int getDomainID() { }

	[Address(RVA = "0x12DAA0C", Offset = "0x12DAA0C", Length = "0x4")]
	[Token(Token = "0x6000E78")]
	private string getFriendlyName() { }

	[Address(RVA = "0x12DB498", Offset = "0x12DB498", Length = "0xCC")]
	[Token(Token = "0x6000E94")]
	internal Byte[] GetMarshalledDomainObjRef() { }

	[Address(RVA = "0x12DAD0C", Offset = "0x12DAD0C", Length = "0x88")]
	[Token(Token = "0x6000E8B")]
	internal static string GetProcessGuid() { }

	[Address(RVA = "0x12DAA28", Offset = "0x12DAA28", Length = "0x8")]
	[Token(Token = "0x6000E7E")]
	public virtual object InitializeLifetimeService() { }

	[Address(RVA = "0x12DAB6C", Offset = "0x12DAB6C", Length = "0x4")]
	[Token(Token = "0x6000E87")]
	internal static Context InternalGetContext() { }

	[Address(RVA = "0x12DAB70", Offset = "0x12DAB70", Length = "0x4")]
	[Token(Token = "0x6000E88")]
	internal static Context InternalGetDefaultContext() { }

	[Address(RVA = "0x12DAB74", Offset = "0x12DAB74", Length = "0x4")]
	[Token(Token = "0x6000E89")]
	internal static string InternalGetProcessGuid(string newguid) { }

	[Address(RVA = "0x12DAD94", Offset = "0x12DAD94", Length = "0x4")]
	[Token(Token = "0x6000E8C")]
	private static bool InternalIsFinalizingForUnload(int domain_id) { }

	[Address(RVA = "0x12DAB64", Offset = "0x12DAB64", Length = "0x4")]
	[Token(Token = "0x6000E85")]
	internal static void InternalPopDomainRef() { }

	[Address(RVA = "0x12DAB60", Offset = "0x12DAB60", Length = "0x4")]
	[Token(Token = "0x6000E84")]
	internal static void InternalPushDomainRefByID(int domain_id) { }

	[Address(RVA = "0x12DAB68", Offset = "0x12DAB68", Length = "0x4")]
	[Token(Token = "0x6000E86")]
	internal static Context InternalSetContext(Context context) { }

	[Address(RVA = "0x12DAB5C", Offset = "0x12DAB5C", Length = "0x4")]
	[Token(Token = "0x6000E83")]
	private static AppDomain InternalSetDomain(AppDomain context) { }

	[Address(RVA = "0x12DAB58", Offset = "0x12DAB58", Length = "0x4")]
	[Token(Token = "0x6000E82")]
	private static AppDomain InternalSetDomainByID(int domain_id) { }

	[Address(RVA = "0x12DAB78", Offset = "0x12DAB78", Length = "0x194")]
	[Token(Token = "0x6000E8A")]
	internal static object InvokeInDomainByID(int domain_id, MethodInfo method, object obj, Object[] args) { }

	[Address(RVA = "0x12DA9FC", Offset = "0x12DA9FC", Length = "0x8")]
	[Intrinsic]
	[Token(Token = "0x6000E76")]
	internal static bool IsAppXModel() { }

	[Address(RVA = "0x12DAD98", Offset = "0x12DAD98", Length = "0x14")]
	[Token(Token = "0x6000E8D")]
	public bool IsFinalizingForUnload() { }

	[Address(RVA = "0x12DAA58", Offset = "0x12DAA58", Length = "0x100")]
	[Token(Token = "0x6000E81")]
	internal Assembly Load(string assemblyString, Evidence assemblySecurity, bool refonly, ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x12DAA34", Offset = "0x12DAA34", Length = "0x24")]
	[Token(Token = "0x6000E80")]
	public override Assembly Load(string assemblyString) { }

	[Address(RVA = "0x12DAA30", Offset = "0x12DAA30", Length = "0x4")]
	[Token(Token = "0x6000E7F")]
	internal Assembly LoadAssembly(string assemblyRef, Evidence securityEvidence, bool refOnly, ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x12DB564", Offset = "0x12DB564", Length = "0x128")]
	[Token(Token = "0x6000E95")]
	internal void ProcessMessageInDomain(Byte[] arrRequest, CADMethodCallMessage cadMsg, out Byte[] arrResponse, out CADMethodReturnMessage cadMrm) { }

	[Address(RVA = "0x12DB878", Offset = "0x12DB878", Length = "0x98")]
	[CompilerGenerated]
	[Token(Token = "0x6000E97")]
	public override void remove_DomainUnload(EventHandler value) { }

	[Address(RVA = "0x12DBAF8", Offset = "0x12DBAF8", Length = "0x98")]
	[CompilerGenerated]
	[Token(Token = "0x6000E99")]
	public override void remove_UnhandledException(UnhandledExceptionEventHandler value) { }

	[Address(RVA = "0x12DADB4", Offset = "0x12DADB4", Length = "0x4")]
	[Token(Token = "0x6000E8F")]
	public virtual string ToString() { }

}

