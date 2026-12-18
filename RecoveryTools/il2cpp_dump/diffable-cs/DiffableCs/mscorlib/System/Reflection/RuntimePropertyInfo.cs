namespace System.Reflection;

[Token(Token = "0x20004F4")]
internal class RuntimePropertyInfo : PropertyInfo, ISerializable
{
	[Token(Token = "0x20004F6")]
	private sealed class Getter : MulticastDelegate
	{

		[Address(RVA = "0xFF3764", Offset = "0xFF3764", Length = "0x104")]
		[Token(Token = "0x6002448")]
		public Getter`2(object object, IntPtr method) { }

		[Address(RVA = "0xFF3868", Offset = "0xFF3868", Length = "0x14")]
		[Token(Token = "0x6002449")]
		public override R Invoke(T _this) { }

	}

	[Token(Token = "0x20004F5")]
	private sealed class GetterAdapter : MulticastDelegate
	{

		[Address(RVA = "0x11F5EA4", Offset = "0x11F5EA4", Length = "0x100")]
		[Token(Token = "0x6002446")]
		public GetterAdapter(object object, IntPtr method) { }

		[Address(RVA = "0x11F5FA4", Offset = "0x11F5FA4", Length = "0x14")]
		[Token(Token = "0x6002447")]
		public override object Invoke(object _this) { }

	}

	[Token(Token = "0x20004F7")]
	private sealed class StaticGetter : MulticastDelegate
	{

		[Address(RVA = "0x105D250", Offset = "0x105D250", Length = "0x8C")]
		[Token(Token = "0x600244A")]
		public StaticGetter`1(object object, IntPtr method) { }

		[Address(RVA = "0x105D2DC", Offset = "0x105D2DC", Length = "0x14")]
		[Token(Token = "0x600244B")]
		public override R Invoke() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013EF")]
	internal IntPtr klass; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013F0")]
	internal IntPtr prop; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013F1")]
	private MonoPropertyInfo info; //Field offset: 0x20
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40013F2")]
	private PInfo cached; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40013F3")]
	private GetterAdapter cached_getter; //Field offset: 0x58

	[Token(Token = "0x170004EB")]
	internal BindingFlags BindingFlags
	{
		[Address(RVA = "0x11F5060", Offset = "0x11F5060", Length = "0x8")]
		[Token(Token = "0x6002425")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004EE")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x11F541C", Offset = "0x11F541C", Length = "0x40")]
		[Token(Token = "0x600242F")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170004EF")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x11F545C", Offset = "0x11F545C", Length = "0x40")]
		[Token(Token = "0x6002430")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170004F2")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11F5584", Offset = "0x11F5584", Length = "0x38")]
		[Token(Token = "0x6002433")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004F4")]
	public virtual int MetadataToken
	{
		[Address(RVA = "0x11F5DFC", Offset = "0x11F5DFC", Length = "0x4")]
		[Token(Token = "0x6002441")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004EC")]
	public virtual Module Module
	{
		[Address(RVA = "0x11F5068", Offset = "0x11F5068", Length = "0x4")]
		[Token(Token = "0x6002426")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170004F3")]
	public virtual string Name
	{
		[Address(RVA = "0x11F55BC", Offset = "0x11F55BC", Length = "0x38")]
		[Token(Token = "0x6002434")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004F0")]
	public virtual Type PropertyType
	{
		[Address(RVA = "0x11F549C", Offset = "0x11F549C", Length = "0xB0")]
		[Token(Token = "0x6002431")]
		 get { } //Length: 176
	}

	[Token(Token = "0x170004F1")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11F554C", Offset = "0x11F554C", Length = "0x38")]
		[Token(Token = "0x6002432")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004ED")]
	private RuntimeType ReflectedTypeInternal
	{
		[Address(RVA = "0x11F510C", Offset = "0x11F510C", Length = "0x84")]
		[Token(Token = "0x6002428")]
		private get { } //Length: 132
	}

	[Address(RVA = "0x11F5E9C", Offset = "0x11F5E9C", Length = "0x8")]
	[Token(Token = "0x6002445")]
	public RuntimePropertyInfo() { }

	[Address(RVA = "0x11F53DC", Offset = "0x11F53DC", Length = "0x40")]
	[Token(Token = "0x600242E")]
	private void CachePropertyInfo(PInfo flags) { }

	[Address(RVA = "0x11F5198", Offset = "0x11F5198", Length = "0x170")]
	[Token(Token = "0x600242B")]
	private string FormatNameAndSig(bool serialization) { }

	[Address(RVA = "0x11F5060", Offset = "0x11F5060", Length = "0x8")]
	[Token(Token = "0x6002425")]
	internal BindingFlags get_BindingFlags() { }

	[Address(RVA = "0x11F541C", Offset = "0x11F541C", Length = "0x40")]
	[Token(Token = "0x600242F")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x11F545C", Offset = "0x11F545C", Length = "0x40")]
	[Token(Token = "0x6002430")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x11F5584", Offset = "0x11F5584", Length = "0x38")]
	[Token(Token = "0x6002433")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11F5E00", Offset = "0x11F5E00", Length = "0x4")]
	[Token(Token = "0x6002442")]
	internal static int get_metadata_token(RuntimePropertyInfo monoProperty) { }

	[Address(RVA = "0x11F5DFC", Offset = "0x11F5DFC", Length = "0x4")]
	[Token(Token = "0x6002441")]
	public virtual int get_MetadataToken() { }

	[Address(RVA = "0x11F5068", Offset = "0x11F5068", Length = "0x4")]
	[Token(Token = "0x6002426")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x11F55BC", Offset = "0x11F55BC", Length = "0x38")]
	[Token(Token = "0x6002434")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F505C", Offset = "0x11F505C", Length = "0x4")]
	[Token(Token = "0x6002424")]
	internal static void get_property_info(RuntimePropertyInfo prop, ref MonoPropertyInfo info, PInfo req_info) { }

	[Address(RVA = "0x11F549C", Offset = "0x11F549C", Length = "0xB0")]
	[Token(Token = "0x6002431")]
	public virtual Type get_PropertyType() { }

	[Address(RVA = "0x11F554C", Offset = "0x11F554C", Length = "0x38")]
	[Token(Token = "0x6002432")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11F510C", Offset = "0x11F510C", Length = "0x84")]
	[Token(Token = "0x6002428")]
	private RuntimeType get_ReflectedTypeInternal() { }

	[Address(RVA = "0x11F5924", Offset = "0x11F5924", Length = "0x5C")]
	[Token(Token = "0x6002439")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F5980", Offset = "0x11F5980", Length = "0x6C")]
	[Token(Token = "0x600243A")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F5DF8", Offset = "0x11F5DF8", Length = "0x4")]
	[Token(Token = "0x6002440")]
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	[Address(RVA = "0x11F5088", Offset = "0x11F5088", Length = "0x84")]
	[Token(Token = "0x6002427")]
	internal RuntimeType GetDeclaringTypeInternal() { }

	[Address(RVA = "0x11F55F4", Offset = "0x11F55F4", Length = "0x84")]
	[Token(Token = "0x6002435")]
	public virtual MethodInfo GetGetMethod(bool nonPublic) { }

	[Address(RVA = "0x11F5678", Offset = "0x11F5678", Length = "0x1BC")]
	[Token(Token = "0x6002436")]
	public virtual ParameterInfo[] GetIndexParameters() { }

	[Address(RVA = "0x11F5308", Offset = "0x11F5308", Length = "0xCC")]
	[Token(Token = "0x600242C")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11F5E08", Offset = "0x11F5E08", Length = "0x94")]
	[Token(Token = "0x6002444")]
	internal static PropertyInfo GetPropertyFromHandle(RuntimePropertyHandle handle, RuntimeTypeHandle reflectedType) { }

	[Address(RVA = "0x11F506C", Offset = "0x11F506C", Length = "0x1C")]
	[Token(Token = "0x6002429")]
	internal RuntimeModule GetRuntimeModule() { }

	[Address(RVA = "0x11F5834", Offset = "0x11F5834", Length = "0x84")]
	[Token(Token = "0x6002437")]
	public virtual MethodInfo GetSetMethod(bool nonPublic) { }

	[Address(RVA = "0xF4F650", Offset = "0xF4F650", Length = "0x120")]
	[Token(Token = "0x600243B")]
	private static object GetterAdapterFrame(Getter<T, R> getter, object obj) { }

	[Address(RVA = "0x11F5A0C", Offset = "0x11F5A0C", Length = "0x1F4")]
	[Token(Token = "0x600243E")]
	public virtual object GetValue(object obj, BindingFlags invokeAttr, Binder binder, Object[] index, CultureInfo culture) { }

	[Address(RVA = "0x11F59EC", Offset = "0x11F59EC", Length = "0x20")]
	[Token(Token = "0x600243D")]
	public virtual object GetValue(object obj, Object[] index) { }

	[Address(RVA = "0x11F5E04", Offset = "0x11F5E04", Length = "0x4")]
	[Token(Token = "0x6002443")]
	private static PropertyInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle) { }

	[Address(RVA = "0x11F58B8", Offset = "0x11F58B8", Length = "0x6C")]
	[Token(Token = "0x6002438")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F53D4", Offset = "0x11F53D4", Length = "0x8")]
	[Token(Token = "0x600242D")]
	internal string SerializationToString() { }

	[Address(RVA = "0x11F5C00", Offset = "0x11F5C00", Length = "0x1F8")]
	[Token(Token = "0x600243F")]
	public virtual void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, Object[] index, CultureInfo culture) { }

	[Address(RVA = "0xF4F770", Offset = "0xF4F770", Length = "0xBC")]
	[Token(Token = "0x600243C")]
	private static object StaticGetterAdapterFrame(StaticGetter<R> getter, object obj) { }

	[Address(RVA = "0x11F5190", Offset = "0x11F5190", Length = "0x8")]
	[Token(Token = "0x600242A")]
	public virtual string ToString() { }

}

