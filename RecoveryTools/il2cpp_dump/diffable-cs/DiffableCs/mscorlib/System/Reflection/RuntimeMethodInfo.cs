namespace System.Reflection;

[Token(Token = "0x20004EE")]
internal class RuntimeMethodInfo : MethodInfo, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013D4")]
	internal IntPtr mhandle; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013D5")]
	private string name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013D6")]
	private Type reftype; //Field offset: 0x20

	[Token(Token = "0x170004D2")]
	public virtual MethodAttributes Attributes
	{
		[Address(RVA = "0x11F2430", Offset = "0x11F2430", Length = "0x8")]
		[Token(Token = "0x60023D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004CB")]
	internal BindingFlags BindingFlags
	{
		[Address(RVA = "0x11F162C", Offset = "0x11F162C", Length = "0x8")]
		[Token(Token = "0x60023B4")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004D3")]
	public virtual CallingConventions CallingConvention
	{
		[Address(RVA = "0x11F2438", Offset = "0x11F2438", Length = "0x2C")]
		[Token(Token = "0x60023D4")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170004D9")]
	public virtual bool ContainsGenericParameters
	{
		[Address(RVA = "0x11F3340", Offset = "0x11F3340", Length = "0xD4")]
		[Token(Token = "0x60023E6")]
		 get { } //Length: 212
	}

	[Token(Token = "0x170004D5")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11F246C", Offset = "0x11F246C", Length = "0x2C")]
		[Token(Token = "0x60023D6")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170004D8")]
	public virtual bool IsGenericMethod
	{
		[Address(RVA = "0x11F333C", Offset = "0x11F333C", Length = "0x4")]
		[Token(Token = "0x60023E5")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004D7")]
	public virtual bool IsGenericMethodDefinition
	{
		[Address(RVA = "0x11F3338", Offset = "0x11F3338", Length = "0x4")]
		[Token(Token = "0x60023E4")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004DA")]
	public virtual bool IsSecurityCritical
	{
		[Address(RVA = "0x11F3420", Offset = "0x11F3420", Length = "0x8")]
		[Token(Token = "0x60023E9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004D0")]
	public virtual int MetadataToken
	{
		[Address(RVA = "0x11F1D88", Offset = "0x11F1D88", Length = "0x4")]
		[Token(Token = "0x60023CA")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004D1")]
	public virtual RuntimeMethodHandle MethodHandle
	{
		[Address(RVA = "0x11F2428", Offset = "0x11F2428", Length = "0x8")]
		[Token(Token = "0x60023D2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004CC")]
	public virtual Module Module
	{
		[Address(RVA = "0x11F1634", Offset = "0x11F1634", Length = "0x4")]
		[Token(Token = "0x60023B5")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004D6")]
	public virtual string Name
	{
		[Address(RVA = "0x11F2498", Offset = "0x11F2498", Length = "0x14")]
		[Token(Token = "0x60023D7")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170004D4")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11F2464", Offset = "0x11F2464", Length = "0x8")]
		[Token(Token = "0x60023D5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004CD")]
	private RuntimeType ReflectedTypeInternal
	{
		[Address(RVA = "0x11F16C4", Offset = "0x11F16C4", Length = "0x84")]
		[Token(Token = "0x60023B6")]
		private get { } //Length: 132
	}

	[Token(Token = "0x170004CE")]
	public virtual ParameterInfo ReturnParameter
	{
		[Address(RVA = "0x11F1D58", Offset = "0x11F1D58", Length = "0x4")]
		[Token(Token = "0x60023C8")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004CF")]
	public virtual Type ReturnType
	{
		[Address(RVA = "0x11F1D5C", Offset = "0x11F1D5C", Length = "0x2C")]
		[Token(Token = "0x60023C9")]
		 get { } //Length: 44
	}

	[Address(RVA = "0x11F1D34", Offset = "0x11F1D34", Length = "0x8")]
	[Token(Token = "0x60023C2")]
	internal RuntimeMethodInfo() { }

	[Address(RVA = "0x11F216C", Offset = "0x11F216C", Length = "0x2BC")]
	[Token(Token = "0x60023D1")]
	internal static void ConvertValues(Binder binder, Object[] args, ParameterInfo[] pinfo, CultureInfo culture, BindingFlags invokeAttr) { }

	[Address(RVA = "0x11F1A9C", Offset = "0x11F1A9C", Length = "0x14")]
	[Token(Token = "0x60023B8")]
	public virtual Delegate CreateDelegate(Type delegateType) { }

	[Address(RVA = "0x11F1AB0", Offset = "0x11F1AB0", Length = "0x18")]
	[Token(Token = "0x60023B9")]
	public virtual Delegate CreateDelegate(Type delegateType, object target) { }

	[Address(RVA = "0x11F1748", Offset = "0x11F1748", Length = "0x160")]
	[Token(Token = "0x60023B7")]
	internal virtual string FormatNameAndSig(bool serialization) { }

	[Address(RVA = "0x11F2430", Offset = "0x11F2430", Length = "0x8")]
	[Token(Token = "0x60023D3")]
	public virtual MethodAttributes get_Attributes() { }

	[Address(RVA = "0x11F1D40", Offset = "0x11F1D40", Length = "0x4")]
	[Token(Token = "0x60023C4")]
	internal static RuntimeMethodInfo get_base_method(RuntimeMethodInfo method, bool definition) { }

	[Address(RVA = "0x11F162C", Offset = "0x11F162C", Length = "0x8")]
	[Token(Token = "0x60023B4")]
	internal BindingFlags get_BindingFlags() { }

	[Address(RVA = "0x11F2438", Offset = "0x11F2438", Length = "0x2C")]
	[Token(Token = "0x60023D4")]
	public virtual CallingConventions get_CallingConvention() { }

	[Address(RVA = "0x11F3340", Offset = "0x11F3340", Length = "0xD4")]
	[Token(Token = "0x60023E6")]
	public virtual bool get_ContainsGenericParameters() { }

	[Address(RVA = "0x11F3418", Offset = "0x11F3418", Length = "0x8")]
	[Token(Token = "0x60023E8")]
	private static int get_core_clr_security_level() { }

	[Address(RVA = "0x11F246C", Offset = "0x11F246C", Length = "0x2C")]
	[Token(Token = "0x60023D6")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11F333C", Offset = "0x11F333C", Length = "0x4")]
	[Token(Token = "0x60023E5")]
	public virtual bool get_IsGenericMethod() { }

	[Address(RVA = "0x11F3338", Offset = "0x11F3338", Length = "0x4")]
	[Token(Token = "0x60023E4")]
	public virtual bool get_IsGenericMethodDefinition() { }

	[Address(RVA = "0x11F3420", Offset = "0x11F3420", Length = "0x8")]
	[Token(Token = "0x60023E9")]
	public virtual bool get_IsSecurityCritical() { }

	[Address(RVA = "0x11F1D44", Offset = "0x11F1D44", Length = "0x4")]
	[Token(Token = "0x60023C5")]
	internal static int get_metadata_token(RuntimeMethodInfo method) { }

	[Address(RVA = "0x11F1D88", Offset = "0x11F1D88", Length = "0x4")]
	[Token(Token = "0x60023CA")]
	public virtual int get_MetadataToken() { }

	[Address(RVA = "0x11F2428", Offset = "0x11F2428", Length = "0x8")]
	[Token(Token = "0x60023D2")]
	public virtual RuntimeMethodHandle get_MethodHandle() { }

	[Address(RVA = "0x11F1634", Offset = "0x11F1634", Length = "0x4")]
	[Token(Token = "0x60023B5")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x11F1D3C", Offset = "0x11F1D3C", Length = "0x4")]
	[Token(Token = "0x60023C3")]
	internal static string get_name(MethodBase method) { }

	[Address(RVA = "0x11F2498", Offset = "0x11F2498", Length = "0x14")]
	[Token(Token = "0x60023D7")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F2464", Offset = "0x11F2464", Length = "0x8")]
	[Token(Token = "0x60023D5")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11F16C4", Offset = "0x11F16C4", Length = "0x84")]
	[Token(Token = "0x60023B6")]
	private RuntimeType get_ReflectedTypeInternal() { }

	[Address(RVA = "0x11F1D58", Offset = "0x11F1D58", Length = "0x4")]
	[Token(Token = "0x60023C8")]
	public virtual ParameterInfo get_ReturnParameter() { }

	[Address(RVA = "0x11F1D5C", Offset = "0x11F1D5C", Length = "0x2C")]
	[Token(Token = "0x60023C9")]
	public virtual Type get_ReturnType() { }

	[Address(RVA = "0x11F1D48", Offset = "0x11F1D48", Length = "0x8")]
	[Token(Token = "0x60023C6")]
	public virtual MethodInfo GetBaseDefinition() { }

	[Address(RVA = "0x11F1D50", Offset = "0x11F1D50", Length = "0x8")]
	[Token(Token = "0x60023C7")]
	internal MethodInfo GetBaseMethod() { }

	[Address(RVA = "0x11F2584", Offset = "0x11F2584", Length = "0x70")]
	[Token(Token = "0x60023DA")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F251C", Offset = "0x11F251C", Length = "0x68")]
	[Token(Token = "0x60023D9")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F3414", Offset = "0x11F3414", Length = "0x4")]
	[Token(Token = "0x60023E7")]
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	[Address(RVA = "0x11F2924", Offset = "0x11F2924", Length = "0x680")]
	[Token(Token = "0x60023DE")]
	private CustomAttributeData GetDllImportAttributeData() { }

	[Address(RVA = "0x11F32D4", Offset = "0x11F32D4", Length = "0x4")]
	[Token(Token = "0x60023E1")]
	public virtual Type[] GetGenericArguments() { }

	[Address(RVA = "0x11F32DC", Offset = "0x11F32DC", Length = "0x5C")]
	[Token(Token = "0x60023E3")]
	public virtual MethodInfo GetGenericMethodDefinition() { }

	[Address(RVA = "0x11F32D8", Offset = "0x11F32D8", Length = "0x4")]
	[Token(Token = "0x60023E2")]
	private MethodInfo GetGenericMethodDefinition_impl() { }

	[Address(RVA = "0x11F1D2C", Offset = "0x11F1D2C", Length = "0x8")]
	[Token(Token = "0x60023C0")]
	internal static MethodBase GetMethodFromHandleInternalType(IntPtr method_handle, IntPtr type_handle) { }

	[Address(RVA = "0x11F1D20", Offset = "0x11F1D20", Length = "0x4")]
	[Token(Token = "0x60023C1")]
	private static MethodBase GetMethodFromHandleInternalType_native(IntPtr method_handle, IntPtr type_handle, bool genericCheck) { }

	[Address(RVA = "0x11F1D24", Offset = "0x11F1D24", Length = "0x8")]
	[Token(Token = "0x60023BF")]
	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle, RuntimeTypeHandle reflectedType) { }

	[Address(RVA = "0x11F1D14", Offset = "0x11F1D14", Length = "0xC")]
	[Token(Token = "0x60023BE")]
	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle) { }

	[Address(RVA = "0x11F1D8C", Offset = "0x11F1D8C", Length = "0x2C")]
	[Token(Token = "0x60023CB")]
	public virtual MethodImplAttributes GetMethodImplementationFlags() { }

	[Address(RVA = "0x11F1B58", Offset = "0x11F1B58", Length = "0x120")]
	[Token(Token = "0x60023BC")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11F1DB8", Offset = "0x11F1DB8", Length = "0x90")]
	[Token(Token = "0x60023CC")]
	public virtual ParameterInfo[] GetParameters() { }

	[Address(RVA = "0x11F1E54", Offset = "0x11F1E54", Length = "0x24")]
	[Token(Token = "0x60023CE")]
	internal virtual int GetParametersCount() { }

	[Address(RVA = "0x11F1E48", Offset = "0x11F1E48", Length = "0xC")]
	[Token(Token = "0x60023CD")]
	internal virtual ParameterInfo[] GetParametersInternal() { }

	[Address(RVA = "0x11F25F4", Offset = "0x11F25F4", Length = "0x4")]
	[Token(Token = "0x60023DB")]
	internal void GetPInvoke(out PInvokeAttributes flags, out string entryPoint, out string dllName) { }

	[Address(RVA = "0x11F25F8", Offset = "0x11F25F8", Length = "0x16C")]
	[Token(Token = "0x60023DC")]
	internal Object[] GetPseudoCustomAttributes() { }

	[Address(RVA = "0x11F2764", Offset = "0x11F2764", Length = "0x1C0")]
	[Token(Token = "0x60023DD")]
	internal CustomAttributeData[] GetPseudoCustomAttributesData() { }

	[Address(RVA = "0x11F1638", Offset = "0x11F1638", Length = "0x8C")]
	[Token(Token = "0x60023BB")]
	internal RuntimeModule GetRuntimeModule() { }

	[Address(RVA = "0x11F1E78", Offset = "0x11F1E78", Length = "0x4")]
	[Token(Token = "0x60023CF")]
	internal object InternalInvoke(object obj, Object[] parameters, out Exception exc) { }

	[Address(RVA = "0x11F1E7C", Offset = "0x11F1E7C", Length = "0x2F0")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x60023D0")]
	public virtual object Invoke(object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture) { }

	[Address(RVA = "0x11F24AC", Offset = "0x11F24AC", Length = "0x70")]
	[Token(Token = "0x60023D8")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F2FA4", Offset = "0x11F2FA4", Length = "0x32C")]
	[Token(Token = "0x60023DF")]
	public virtual MethodInfo MakeGenericMethod(Type[] methodInstantiation) { }

	[Address(RVA = "0x11F32D0", Offset = "0x11F32D0", Length = "0x4")]
	[Token(Token = "0x60023E0")]
	private MethodInfo MakeGenericMethod_impl(Type[] types) { }

	[Address(RVA = "0x11F1C78", Offset = "0x11F1C78", Length = "0x9C")]
	[Token(Token = "0x60023BD")]
	internal string SerializationToString() { }

	[Address(RVA = "0x11F1AC8", Offset = "0x11F1AC8", Length = "0x90")]
	[Token(Token = "0x60023BA")]
	public virtual string ToString() { }

}

