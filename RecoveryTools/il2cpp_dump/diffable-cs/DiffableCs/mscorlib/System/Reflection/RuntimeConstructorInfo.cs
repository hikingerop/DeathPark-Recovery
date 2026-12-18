namespace System.Reflection;

[Token(Token = "0x20004EF")]
internal class RuntimeConstructorInfo : ConstructorInfo, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013D7")]
	internal IntPtr mhandle; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013D8")]
	private string name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013D9")]
	private Type reftype; //Field offset: 0x20

	[Token(Token = "0x170004DF")]
	public virtual MethodAttributes Attributes
	{
		[Address(RVA = "0x11F3C14", Offset = "0x11F3C14", Length = "0x8")]
		[Token(Token = "0x60023FB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004DC")]
	internal BindingFlags BindingFlags
	{
		[Address(RVA = "0x11F34B4", Offset = "0x11F34B4", Length = "0x8")]
		[Token(Token = "0x60023EC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004E0")]
	public virtual CallingConventions CallingConvention
	{
		[Address(RVA = "0x11F3C1C", Offset = "0x11F3C1C", Length = "0x2C")]
		[Token(Token = "0x60023FC")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170004E1")]
	public virtual bool ContainsGenericParameters
	{
		[Address(RVA = "0x11F3C48", Offset = "0x11F3C48", Length = "0x2C")]
		[Token(Token = "0x60023FD")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170004E3")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11F3C7C", Offset = "0x11F3C7C", Length = "0x2C")]
		[Token(Token = "0x60023FF")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170004E5")]
	public virtual bool IsSecurityCritical
	{
		[Address(RVA = "0x11F3E78", Offset = "0x11F3E78", Length = "0x8")]
		[Token(Token = "0x6002407")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004E6")]
	public virtual int MetadataToken
	{
		[Address(RVA = "0x11F3E80", Offset = "0x11F3E80", Length = "0x4")]
		[Token(Token = "0x6002408")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004DE")]
	public virtual RuntimeMethodHandle MethodHandle
	{
		[Address(RVA = "0x11F3C0C", Offset = "0x11F3C0C", Length = "0x8")]
		[Token(Token = "0x60023FA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004DB")]
	public virtual Module Module
	{
		[Address(RVA = "0x11F3428", Offset = "0x11F3428", Length = "0x4")]
		[Token(Token = "0x60023EA")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004E4")]
	public virtual string Name
	{
		[Address(RVA = "0x11F3CA8", Offset = "0x11F3CA8", Length = "0x14")]
		[Token(Token = "0x6002400")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170004E2")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11F3C74", Offset = "0x11F3C74", Length = "0x8")]
		[Token(Token = "0x60023FE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004DD")]
	private RuntimeType ReflectedTypeInternal
	{
		[Address(RVA = "0x11F34BC", Offset = "0x11F34BC", Length = "0x84")]
		[Token(Token = "0x60023ED")]
		private get { } //Length: 132
	}

	[Address(RVA = "0x11F3E88", Offset = "0x11F3E88", Length = "0x58")]
	[Token(Token = "0x600240A")]
	public RuntimeConstructorInfo() { }

	[Address(RVA = "0x11F38A8", Offset = "0x11F38A8", Length = "0x1B8")]
	[Token(Token = "0x60023F7")]
	private object DoInvoke(object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture) { }

	[Address(RVA = "0x11F3C14", Offset = "0x11F3C14", Length = "0x8")]
	[Token(Token = "0x60023FB")]
	public virtual MethodAttributes get_Attributes() { }

	[Address(RVA = "0x11F34B4", Offset = "0x11F34B4", Length = "0x8")]
	[Token(Token = "0x60023EC")]
	internal BindingFlags get_BindingFlags() { }

	[Address(RVA = "0x11F3C1C", Offset = "0x11F3C1C", Length = "0x2C")]
	[Token(Token = "0x60023FC")]
	public virtual CallingConventions get_CallingConvention() { }

	[Address(RVA = "0x11F3C48", Offset = "0x11F3C48", Length = "0x2C")]
	[Token(Token = "0x60023FD")]
	public virtual bool get_ContainsGenericParameters() { }

	[Address(RVA = "0x11F3E70", Offset = "0x11F3E70", Length = "0x8")]
	[Token(Token = "0x6002406")]
	private static int get_core_clr_security_level() { }

	[Address(RVA = "0x11F3C7C", Offset = "0x11F3C7C", Length = "0x2C")]
	[Token(Token = "0x60023FF")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11F3E78", Offset = "0x11F3E78", Length = "0x8")]
	[Token(Token = "0x6002407")]
	public virtual bool get_IsSecurityCritical() { }

	[Address(RVA = "0x11F3E84", Offset = "0x11F3E84", Length = "0x4")]
	[Token(Token = "0x6002409")]
	internal static int get_metadata_token(RuntimeConstructorInfo method) { }

	[Address(RVA = "0x11F3E80", Offset = "0x11F3E80", Length = "0x4")]
	[Token(Token = "0x6002408")]
	public virtual int get_MetadataToken() { }

	[Address(RVA = "0x11F3C0C", Offset = "0x11F3C0C", Length = "0x8")]
	[Token(Token = "0x60023FA")]
	public virtual RuntimeMethodHandle get_MethodHandle() { }

	[Address(RVA = "0x11F3428", Offset = "0x11F3428", Length = "0x4")]
	[Token(Token = "0x60023EA")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x11F3CA8", Offset = "0x11F3CA8", Length = "0x14")]
	[Token(Token = "0x6002400")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F3C74", Offset = "0x11F3C74", Length = "0x8")]
	[Token(Token = "0x60023FE")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11F34BC", Offset = "0x11F34BC", Length = "0x84")]
	[Token(Token = "0x60023ED")]
	private RuntimeType get_ReflectedTypeInternal() { }

	[Address(RVA = "0x11F3D2C", Offset = "0x11F3D2C", Length = "0x68")]
	[Token(Token = "0x6002402")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F3D94", Offset = "0x11F3D94", Length = "0x70")]
	[Token(Token = "0x6002403")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F3E6C", Offset = "0x11F3E6C", Length = "0x4")]
	[Token(Token = "0x6002405")]
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	[Address(RVA = "0x11F3744", Offset = "0x11F3744", Length = "0x2C")]
	[Token(Token = "0x60023F1")]
	public virtual MethodImplAttributes GetMethodImplementationFlags() { }

	[Address(RVA = "0x11F3540", Offset = "0x11F3540", Length = "0xD8")]
	[Token(Token = "0x60023EE")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11F3770", Offset = "0x11F3770", Length = "0xC")]
	[Token(Token = "0x60023F2")]
	public virtual ParameterInfo[] GetParameters() { }

	[Address(RVA = "0x11F3788", Offset = "0x11F3788", Length = "0x20")]
	[Token(Token = "0x60023F4")]
	internal virtual int GetParametersCount() { }

	[Address(RVA = "0x11F377C", Offset = "0x11F377C", Length = "0xC")]
	[Token(Token = "0x60023F3")]
	internal virtual ParameterInfo[] GetParametersInternal() { }

	[Address(RVA = "0x11F342C", Offset = "0x11F342C", Length = "0x88")]
	[Token(Token = "0x60023EB")]
	internal RuntimeModule GetRuntimeModule() { }

	[Address(RVA = "0x11F3A60", Offset = "0x11F3A60", Length = "0x194")]
	[Token(Token = "0x60023F8")]
	public object InternalInvoke(object obj, Object[] parameters, bool wrapExceptions) { }

	[Address(RVA = "0x11F37A8", Offset = "0x11F37A8", Length = "0x4")]
	[Token(Token = "0x60023F5")]
	internal object InternalInvoke(object obj, Object[] parameters, out Exception exc) { }

	[Address(RVA = "0x11F37AC", Offset = "0x11F37AC", Length = "0xFC")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x60023F6")]
	public virtual object Invoke(object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture) { }

	[Address(RVA = "0x11F3BF4", Offset = "0x11F3BF4", Length = "0x18")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x60023F9")]
	public virtual object Invoke(BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture) { }

	[Address(RVA = "0x11F3CBC", Offset = "0x11F3CBC", Length = "0x70")]
	[Token(Token = "0x6002401")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F362C", Offset = "0x11F362C", Length = "0x118")]
	[Token(Token = "0x60023F0")]
	internal void SerializationInvoke(object target, SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11F3618", Offset = "0x11F3618", Length = "0x14")]
	[Token(Token = "0x60023EF")]
	internal string SerializationToString() { }

	[Address(RVA = "0x11F3E04", Offset = "0x11F3E04", Length = "0x68")]
	[Token(Token = "0x6002404")]
	public virtual string ToString() { }

}

