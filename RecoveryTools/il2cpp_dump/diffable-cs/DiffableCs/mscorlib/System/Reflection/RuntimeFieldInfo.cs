namespace System.Reflection;

[Token(Token = "0x20004EC")]
internal class RuntimeFieldInfo : RtFieldInfo, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013CA")]
	internal IntPtr klass; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013CB")]
	internal RuntimeFieldHandle fhandle; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013CC")]
	private string name; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013CD")]
	private Type type; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40013CE")]
	private FieldAttributes attrs; //Field offset: 0x30

	[Token(Token = "0x170004C4")]
	public virtual FieldAttributes Attributes
	{
		[Address(RVA = "0x11F0D64", Offset = "0x11F0D64", Length = "0x8")]
		[Token(Token = "0x6002391")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004C1")]
	internal BindingFlags BindingFlags
	{
		[Address(RVA = "0x11F084C", Offset = "0x11F084C", Length = "0x8")]
		[Token(Token = "0x6002387")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004C8")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11F0DE0", Offset = "0x11F0DE0", Length = "0x8")]
		[Token(Token = "0x6002397")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004C5")]
	public virtual RuntimeFieldHandle FieldHandle
	{
		[Address(RVA = "0x11F0D6C", Offset = "0x11F0D6C", Length = "0x8")]
		[Token(Token = "0x6002392")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004C6")]
	public virtual Type FieldType
	{
		[Address(RVA = "0x11F0D78", Offset = "0x11F0D78", Length = "0x5C")]
		[Token(Token = "0x6002394")]
		 get { } //Length: 92
	}

	[Token(Token = "0x170004CA")]
	public virtual int MetadataToken
	{
		[Address(RVA = "0x11F1458", Offset = "0x11F1458", Length = "0x4")]
		[Token(Token = "0x60023A5")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004C2")]
	public virtual Module Module
	{
		[Address(RVA = "0x11F0854", Offset = "0x11F0854", Length = "0x4")]
		[Token(Token = "0x6002388")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004C9")]
	public virtual string Name
	{
		[Address(RVA = "0x11F0DE8", Offset = "0x11F0DE8", Length = "0x8")]
		[Token(Token = "0x6002398")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004C7")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11F0DD8", Offset = "0x11F0DD8", Length = "0x8")]
		[Token(Token = "0x6002396")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004C3")]
	private RuntimeType ReflectedTypeInternal
	{
		[Address(RVA = "0x11F08F8", Offset = "0x11F08F8", Length = "0x84")]
		[Token(Token = "0x600238A")]
		private get { } //Length: 132
	}

	[Address(RVA = "0x11F1460", Offset = "0x11F1460", Length = "0x8")]
	[Token(Token = "0x60023A7")]
	public RuntimeFieldInfo() { }

	[Address(RVA = "0x11F0A34", Offset = "0x11F0A34", Length = "0x174")]
	[Token(Token = "0x600238E")]
	internal virtual void CheckConsistency(object target) { }

	[Address(RVA = "0x11F10C8", Offset = "0x11F10C8", Length = "0x7C")]
	[Token(Token = "0x60023A4")]
	private void CheckGeneric() { }

	[Address(RVA = "0x11F0D64", Offset = "0x11F0D64", Length = "0x8")]
	[Token(Token = "0x6002391")]
	public virtual FieldAttributes get_Attributes() { }

	[Address(RVA = "0x11F084C", Offset = "0x11F084C", Length = "0x8")]
	[Token(Token = "0x6002387")]
	internal BindingFlags get_BindingFlags() { }

	[Address(RVA = "0x11F0DE0", Offset = "0x11F0DE0", Length = "0x8")]
	[Token(Token = "0x6002397")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11F0D6C", Offset = "0x11F0D6C", Length = "0x8")]
	[Token(Token = "0x6002392")]
	public virtual RuntimeFieldHandle get_FieldHandle() { }

	[Address(RVA = "0x11F0D78", Offset = "0x11F0D78", Length = "0x5C")]
	[Token(Token = "0x6002394")]
	public virtual Type get_FieldType() { }

	[Address(RVA = "0x11F145C", Offset = "0x11F145C", Length = "0x4")]
	[Token(Token = "0x60023A6")]
	internal static int get_metadata_token(RuntimeFieldInfo monoField) { }

	[Address(RVA = "0x11F1458", Offset = "0x11F1458", Length = "0x4")]
	[Token(Token = "0x60023A5")]
	public virtual int get_MetadataToken() { }

	[Address(RVA = "0x11F0854", Offset = "0x11F0854", Length = "0x4")]
	[Token(Token = "0x6002388")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x11F0DE8", Offset = "0x11F0DE8", Length = "0x8")]
	[Token(Token = "0x6002398")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F0DD8", Offset = "0x11F0DD8", Length = "0x8")]
	[Token(Token = "0x6002396")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11F08F8", Offset = "0x11F08F8", Length = "0x84")]
	[Token(Token = "0x600238A")]
	private RuntimeType get_ReflectedTypeInternal() { }

	[Address(RVA = "0x11F0EC8", Offset = "0x11F0EC8", Length = "0x70")]
	[Token(Token = "0x600239B")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F0E60", Offset = "0x11F0E60", Length = "0x68")]
	[Token(Token = "0x600239A")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F1454", Offset = "0x11F1454", Length = "0x4")]
	[Token(Token = "0x60023A3")]
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	[Address(RVA = "0x11F0874", Offset = "0x11F0874", Length = "0x84")]
	[Token(Token = "0x6002389")]
	internal RuntimeType GetDeclaringTypeInternal() { }

	[Address(RVA = "0x11F0F38", Offset = "0x11F0F38", Length = "0x4")]
	[Token(Token = "0x600239C")]
	internal virtual int GetFieldOffset() { }

	[Address(RVA = "0x11F097C", Offset = "0x11F097C", Length = "0xB4")]
	[Token(Token = "0x600238C")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11F0DD4", Offset = "0x11F0DD4", Length = "0x4")]
	[Token(Token = "0x6002395")]
	private Type GetParentType(bool declaring) { }

	[Address(RVA = "0x11F1450", Offset = "0x11F1450", Length = "0x4")]
	[Token(Token = "0x60023A2")]
	public virtual object GetRawConstantValue() { }

	[Address(RVA = "0x11F0858", Offset = "0x11F0858", Length = "0x1C")]
	[Token(Token = "0x600238B")]
	internal RuntimeModule GetRuntimeModule() { }

	[Address(RVA = "0x11F0F40", Offset = "0x11F0F40", Length = "0x188")]
	[Token(Token = "0x600239E")]
	public virtual object GetValue(object obj) { }

	[Address(RVA = "0x11F0F3C", Offset = "0x11F0F3C", Length = "0x4")]
	[Token(Token = "0x600239D")]
	private object GetValueInternal(object obj) { }

	[Address(RVA = "0x11F0DF0", Offset = "0x11F0DF0", Length = "0x70")]
	[Token(Token = "0x6002399")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F0D74", Offset = "0x11F0D74", Length = "0x4")]
	[Token(Token = "0x6002393")]
	private Type ResolveType() { }

	[Address(RVA = "0x11F11B0", Offset = "0x11F11B0", Length = "0x2A0")]
	[Token(Token = "0x60023A1")]
	public virtual void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	[Address(RVA = "0x11F0C08", Offset = "0x11F0C08", Length = "0x15C")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x6002390")]
	public virtual void SetValueDirect(TypedReference obj, object value) { }

	[Address(RVA = "0x11F11AC", Offset = "0x11F11AC", Length = "0x4")]
	[Token(Token = "0x60023A0")]
	private static void SetValueInternal(FieldInfo fi, object obj, object value) { }

	[Address(RVA = "0x11F1144", Offset = "0x11F1144", Length = "0x68")]
	[Token(Token = "0x600239F")]
	public virtual string ToString() { }

	[Address(RVA = "0x11F0A30", Offset = "0x11F0A30", Length = "0x4")]
	[Token(Token = "0x600238D")]
	internal virtual object UnsafeGetValue(object obj) { }

	[Address(RVA = "0x11F0BA8", Offset = "0x11F0BA8", Length = "0x60")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x600238F")]
	internal virtual void UnsafeSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

}

