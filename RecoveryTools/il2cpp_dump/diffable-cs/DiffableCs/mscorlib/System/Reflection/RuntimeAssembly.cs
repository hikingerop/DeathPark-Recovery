namespace System.Reflection;

[ClassInterface(ClassInterfaceType::None (0))]
[ComDefaultInterface(typeof(_Assembly))]
[ComVisible(True)]
[Token(Token = "0x20004E8")]
internal class RuntimeAssembly : Assembly
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013B6")]
	internal IntPtr _mono_assembly; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013B7")]
	private object _evidence; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013B8")]
	internal ResolveEventHolder resolve_event_holder; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013B9")]
	private object _minimum; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40013BA")]
	private object _optional; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40013BB")]
	private object _refuse; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40013BC")]
	private object _granted; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40013BD")]
	private object _denied; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40013BE")]
	internal bool fromByteArray; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40013BF")]
	internal string assemblyName; //Field offset: 0x58

	[Token(Token = "0x170004B6")]
	public virtual string CodeBase
	{
		[Address(RVA = "0x11EFEB0", Offset = "0x11EFEB0", Length = "0x8")]
		[Token(Token = "0x6002360")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004B7")]
	public virtual string FullName
	{
		[Address(RVA = "0x11EFEB8", Offset = "0x11EFEB8", Length = "0x4")]
		[Token(Token = "0x6002361")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004B9")]
	public virtual string Location
	{
		[Address(RVA = "0x11EFEC4", Offset = "0x11EFEC4", Length = "0x24")]
		[Token(Token = "0x6002363")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170004B8")]
	internal virtual IntPtr MonoAssembly
	{
		[Address(RVA = "0x11EFEBC", Offset = "0x11EFEBC", Length = "0x8")]
		[Token(Token = "0x6002362")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x11EF970", Offset = "0x11EF970", Length = "0x64")]
	[Token(Token = "0x6002352")]
	protected RuntimeAssembly() { }

	[Address(RVA = "0x11F0040", Offset = "0x11F0040", Length = "0x9C")]
	[Token(Token = "0x600236A")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x11EFEA0", Offset = "0x11EFEA0", Length = "0x4")]
	[Token(Token = "0x600235B")]
	private static string get_code_base(Assembly a, bool escaped) { }

	[Address(RVA = "0x11EFEB0", Offset = "0x11EFEB0", Length = "0x8")]
	[Token(Token = "0x6002360")]
	public virtual string get_CodeBase() { }

	[Address(RVA = "0x11EFEA8", Offset = "0x11EFEA8", Length = "0x4")]
	[Token(Token = "0x600235D")]
	internal static string get_fullname(Assembly a) { }

	[Address(RVA = "0x11EFEB8", Offset = "0x11EFEB8", Length = "0x4")]
	[Token(Token = "0x6002361")]
	public virtual string get_FullName() { }

	[Address(RVA = "0x11EFEA4", Offset = "0x11EFEA4", Length = "0x4")]
	[Token(Token = "0x600235C")]
	private string get_location() { }

	[Address(RVA = "0x11EFEC4", Offset = "0x11EFEC4", Length = "0x24")]
	[Token(Token = "0x6002363")]
	public virtual string get_Location() { }

	[Address(RVA = "0x11EFEBC", Offset = "0x11EFEBC", Length = "0x8")]
	[Token(Token = "0x6002362")]
	internal virtual IntPtr get_MonoAssembly() { }

	[Address(RVA = "0x11EFE44", Offset = "0x11EFE44", Length = "0x58")]
	[Token(Token = "0x600235A")]
	internal static Byte[] GetAotId() { }

	[Address(RVA = "0x11EFE9C", Offset = "0x11EFE9C", Length = "0x4")]
	[Token(Token = "0x600235E")]
	internal static bool GetAotIdInternal(Byte[] aotid) { }

	[Address(RVA = "0x11EFEAC", Offset = "0x11EFEAC", Length = "0x4")]
	[Token(Token = "0x600235F")]
	internal static string GetCodeBase(Assembly a, bool escaped) { }

	[Address(RVA = "0x11EFF5C", Offset = "0x11EFF5C", Length = "0x68")]
	[Token(Token = "0x6002366")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11EFFC4", Offset = "0x11EFFC4", Length = "0x70")]
	[Token(Token = "0x6002367")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F0038", Offset = "0x11F0038", Length = "0x8")]
	[Token(Token = "0x6002369")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11EFEE8", Offset = "0x11EFEE8", Length = "0x4")]
	[Token(Token = "0x6002364")]
	internal IntPtr GetManifestResourceInternal(string name, out int size, out Module module) { }

	[Address(RVA = "0x11EFBCC", Offset = "0x11EFBCC", Length = "0x128")]
	[Token(Token = "0x6002358")]
	public virtual Module GetModule(string name) { }

	[Address(RVA = "0x11EFCF4", Offset = "0x11EFCF4", Length = "0x150")]
	[Token(Token = "0x6002359")]
	public virtual Module[] GetModules(bool getResourceModules) { }

	[Address(RVA = "0x11F0034", Offset = "0x11F0034", Length = "0x4")]
	[Token(Token = "0x6002368")]
	internal virtual Module[] GetModulesInternal() { }

	[Address(RVA = "0x11EFB0C", Offset = "0x11EFB0C", Length = "0x8")]
	[Token(Token = "0x6002356")]
	public virtual AssemblyName GetName(bool copiedName) { }

	[Address(RVA = "0x11EF9D4", Offset = "0x11EF9D4", Length = "0x88")]
	[Token(Token = "0x6002353")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11EFB14", Offset = "0x11EFB14", Length = "0xB8")]
	[Token(Token = "0x6002357")]
	public virtual Type GetType(string name, bool throwOnError, bool ignoreCase) { }

	[Address(RVA = "0x11EFEEC", Offset = "0x11EFEEC", Length = "0x70")]
	[Token(Token = "0x6002365")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11EFAE4", Offset = "0x11EFAE4", Length = "0x28")]
	[Token(Token = "0x6002355")]
	internal static RuntimeAssembly LoadWithPartialNameInternal(AssemblyName an, Evidence securityEvidence, ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x11EFA5C", Offset = "0x11EFA5C", Length = "0x88")]
	[Token(Token = "0x6002354")]
	internal static RuntimeAssembly LoadWithPartialNameInternal(string partialName, Evidence securityEvidence, ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x11F00DC", Offset = "0x11F00DC", Length = "0x2C")]
	[Token(Token = "0x600236B")]
	public virtual string ToString() { }

}

