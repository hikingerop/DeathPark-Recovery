namespace System.Reflection;

[ClassInterface(ClassInterfaceType::None (0))]
[ComDefaultInterface(typeof(_Assembly))]
[ComVisible(True)]
[Token(Token = "0x20004E1")]
public class Assembly : ICustomAttributeProvider, ISerializable, _Assembly
{
	[Token(Token = "0x20004E2")]
	public class ResolveEventHolder
	{

		[Address(RVA = "0x11ECB4C", Offset = "0x11ECB4C", Length = "0x8")]
		[Token(Token = "0x6002323")]
		public ResolveEventHolder() { }

	}


	[Token(Token = "0x170004A7")]
	public override string CodeBase
	{
		[Address(RVA = "0x11EC560", Offset = "0x11EC560", Length = "0x38")]
		[Token(Token = "0x6002300")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004A8")]
	public override string FullName
	{
		[Address(RVA = "0x11EC598", Offset = "0x11EC598", Length = "0x38")]
		[Token(Token = "0x6002301")]
		 get { } //Length: 56
	}

	[MonoTODO]
	[Token(Token = "0x170004AB")]
	public bool IsFullyTrusted
	{
		[Address(RVA = "0x11ECA30", Offset = "0x11ECA30", Length = "0x8")]
		[Token(Token = "0x600231C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004AA")]
	public override string Location
	{
		[Address(RVA = "0x11EC608", Offset = "0x11EC608", Length = "0x38")]
		[Token(Token = "0x6002303")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004A9")]
	internal override IntPtr MonoAssembly
	{
		[Address(RVA = "0x11EC5D0", Offset = "0x11EC5D0", Length = "0x38")]
		[Token(Token = "0x6002302")]
		internal get { } //Length: 56
	}

	[Address(RVA = "0x11ECB44", Offset = "0x11ECB44", Length = "0x8")]
	[Token(Token = "0x6002322")]
	public Assembly() { }

	[Address(RVA = "0x11EC9C4", Offset = "0x11EC9C4", Length = "0x6C")]
	[Token(Token = "0x600231B")]
	private static Exception CreateNIE() { }

	[Address(RVA = "0x11EC9BC", Offset = "0x11EC9BC", Length = "0x8")]
	[Token(Token = "0x600231A")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x11EC560", Offset = "0x11EC560", Length = "0x38")]
	[Token(Token = "0x6002300")]
	public override string get_CodeBase() { }

	[Address(RVA = "0x11EC598", Offset = "0x11EC598", Length = "0x38")]
	[Token(Token = "0x6002301")]
	public override string get_FullName() { }

	[Address(RVA = "0x11ECA30", Offset = "0x11ECA30", Length = "0x8")]
	[Token(Token = "0x600231C")]
	public bool get_IsFullyTrusted() { }

	[Address(RVA = "0x11EC608", Offset = "0x11EC608", Length = "0x38")]
	[Token(Token = "0x6002303")]
	public override string get_Location() { }

	[Address(RVA = "0x11EC5D0", Offset = "0x11EC5D0", Length = "0x38")]
	[Token(Token = "0x6002302")]
	internal override IntPtr get_MonoAssembly() { }

	[Address(RVA = "0x11EC7A8", Offset = "0x11EC7A8", Length = "0xA0")]
	[Token(Token = "0x600230F")]
	public static Assembly GetAssembly(Type type) { }

	[Address(RVA = "0x11EC9B0", Offset = "0x11EC9B0", Length = "0x4")]
	[Token(Token = "0x6002318")]
	public static Assembly GetCallingAssembly() { }

	[Address(RVA = "0x11EC6B0", Offset = "0x11EC6B0", Length = "0x38")]
	[Token(Token = "0x6002306")]
	public override Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11EC6E8", Offset = "0x11EC6E8", Length = "0x38")]
	[Token(Token = "0x6002307")]
	public override Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11EC970", Offset = "0x11EC970", Length = "0x40")]
	[Token(Token = "0x6002317")]
	public static Assembly GetExecutingAssembly() { }

	[Address(RVA = "0x11EC9B4", Offset = "0x11EC9B4", Length = "0x8")]
	[Token(Token = "0x6002319")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11ECA5C", Offset = "0x11ECA5C", Length = "0x24")]
	[Token(Token = "0x600231E")]
	public override Module GetModule(string name) { }

	[Address(RVA = "0x11ECA80", Offset = "0x11ECA80", Length = "0x24")]
	[Token(Token = "0x600231F")]
	public override Module[] GetModules(bool getResourceModules) { }

	[Address(RVA = "0x11EC938", Offset = "0x11EC938", Length = "0x38")]
	[Token(Token = "0x6002316")]
	internal override Module[] GetModulesInternal() { }

	[Address(RVA = "0x11EC754", Offset = "0x11EC754", Length = "0x38")]
	[Token(Token = "0x600230C")]
	public override AssemblyName GetName(bool copiedName) { }

	[Address(RVA = "0x11EC78C", Offset = "0x11EC78C", Length = "0x14")]
	[Token(Token = "0x600230D")]
	public override AssemblyName GetName() { }

	[Address(RVA = "0x11EC640", Offset = "0x11EC640", Length = "0x38")]
	[Token(Token = "0x6002304")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11EC738", Offset = "0x11EC738", Length = "0x18")]
	[Token(Token = "0x600230A")]
	public override Type GetType(string name) { }

	[Address(RVA = "0x11ECA38", Offset = "0x11ECA38", Length = "0x24")]
	[Token(Token = "0x600231D")]
	public override Type GetType(string name, bool throwOnError, bool ignoreCase) { }

	[Address(RVA = "0x11EC720", Offset = "0x11EC720", Length = "0x4")]
	[Token(Token = "0x6002308")]
	internal override Type[] GetTypes(bool exportedOnly) { }

	[Address(RVA = "0x11EC724", Offset = "0x11EC724", Length = "0x14")]
	[Token(Token = "0x6002309")]
	public override Type[] GetTypes() { }

	[Address(RVA = "0x11EC750", Offset = "0x11EC750", Length = "0x4")]
	[Token(Token = "0x600230B")]
	internal Type InternalGetType(Module module, string name, bool throwOnError, bool ignoreCase) { }

	[Address(RVA = "0x11EC678", Offset = "0x11EC678", Length = "0x38")]
	[Token(Token = "0x6002305")]
	public override bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11EC848", Offset = "0x11EC848", Length = "0x28")]
	[Token(Token = "0x6002310")]
	public static Assembly Load(string assemblyString) { }

	[Address(RVA = "0x11EC8CC", Offset = "0x11EC8CC", Length = "0x4")]
	[Token(Token = "0x6002313")]
	private static Assembly load_with_partial_name(string name, Evidence e) { }

	[Address(RVA = "0x11EC8C4", Offset = "0x11EC8C4", Length = "0x8")]
	[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	[Token(Token = "0x6002314")]
	public static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence) { }

	[Address(RVA = "0x11EC8B8", Offset = "0x11EC8B8", Length = "0xC")]
	[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	[Token(Token = "0x6002312")]
	public static Assembly LoadWithPartialName(string partialName) { }

	[Address(RVA = "0x11EC8D0", Offset = "0x11EC8D0", Length = "0x68")]
	[Token(Token = "0x6002315")]
	internal static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence, bool oldBehavior) { }

	[Address(RVA = "0x11ECAA4", Offset = "0x11ECAA4", Length = "0x48")]
	[Token(Token = "0x6002320")]
	public static bool op_Equality(Assembly left, Assembly right) { }

	[Address(RVA = "0x11ECAEC", Offset = "0x11ECAEC", Length = "0x58")]
	[Token(Token = "0x6002321")]
	public static bool op_Inequality(Assembly left, Assembly right) { }

	[Address(RVA = "0x11EC870", Offset = "0x11EC870", Length = "0x48")]
	[Token(Token = "0x6002311")]
	public static Assembly ReflectionOnlyLoad(string assemblyString) { }

	[Address(RVA = "0x11EC7A0", Offset = "0x11EC7A0", Length = "0x8")]
	[Token(Token = "0x600230E")]
	public virtual string ToString() { }

}

