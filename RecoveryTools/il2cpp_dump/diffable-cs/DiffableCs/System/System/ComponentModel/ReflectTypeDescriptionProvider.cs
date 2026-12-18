namespace System.ComponentModel;

[Token(Token = "0x200015A")]
internal sealed class ReflectTypeDescriptionProvider : TypeDescriptionProvider
{
	[Token(Token = "0x200015B")]
	private class ReflectedTypeData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000561")]
		private Type _type; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000562")]
		private AttributeCollection _attributes; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000563")]
		private EventDescriptorCollection _events; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000564")]
		private PropertyDescriptorCollection _properties; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000565")]
		private TypeConverter _converter; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000566")]
		private Object[] _editors; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000567")]
		private Type[] _editorTypes; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000568")]
		private int _editorCount; //Field offset: 0x48

		[Token(Token = "0x170001AE")]
		internal bool IsPopulated
		{
			[Address(RVA = "0x17339D4", Offset = "0x17339D4", Length = "0x1C")]
			[Token(Token = "0x600085E")]
			internal get { } //Length: 28
		}

		[Address(RVA = "0x1733870", Offset = "0x1733870", Length = "0x28")]
		[Token(Token = "0x600085D")]
		internal ReflectedTypeData(Type type) { }

		[Address(RVA = "0x17339D4", Offset = "0x17339D4", Length = "0x1C")]
		[Token(Token = "0x600085E")]
		internal bool get_IsPopulated() { }

		[Address(RVA = "0x172FDFC", Offset = "0x172FDFC", Length = "0x4F4")]
		[Token(Token = "0x600085F")]
		internal AttributeCollection GetAttributes() { }

		[Address(RVA = "0x173061C", Offset = "0x173061C", Length = "0x4A0")]
		[Token(Token = "0x6000860")]
		internal TypeConverter GetConverter(object instance) { }

		[Address(RVA = "0x1732FD4", Offset = "0x1732FD4", Length = "0x2DC")]
		[Token(Token = "0x6000861")]
		internal PropertyDescriptorCollection GetProperties() { }

		[Address(RVA = "0x173584C", Offset = "0x173584C", Length = "0x1A0")]
		[Token(Token = "0x6000862")]
		private Type GetTypeFromName(string typeName) { }

		[Address(RVA = "0x17349D4", Offset = "0x17349D4", Length = "0x18")]
		[Token(Token = "0x6000863")]
		internal void Refresh() { }

	}

	[Token(Token = "0x4000554")]
	private static Type[] _typeConstructor; //Field offset: 0x0
	[Token(Token = "0x4000555")]
	private static Hashtable _intrinsicTypeConverters; //Field offset: 0x8
	[Token(Token = "0x4000556")]
	private static object _intrinsicReferenceKey; //Field offset: 0x10
	[Token(Token = "0x4000557")]
	private static object _intrinsicNullableKey; //Field offset: 0x18
	[Token(Token = "0x4000558")]
	private static object _dictionaryKey; //Field offset: 0x20
	[Token(Token = "0x4000559")]
	private static Hashtable _propertyCache; //Field offset: 0x28
	[Token(Token = "0x400055A")]
	private static Hashtable _attributeCache; //Field offset: 0x30
	[Token(Token = "0x400055B")]
	private static Hashtable _extendedPropertyCache; //Field offset: 0x38
	[Token(Token = "0x400055C")]
	private static readonly Guid _extenderProviderKey; //Field offset: 0x40
	[Token(Token = "0x400055D")]
	private static readonly Guid _extenderPropertiesKey; //Field offset: 0x50
	[Token(Token = "0x400055E")]
	private static readonly Guid _extenderProviderPropertiesKey; //Field offset: 0x60
	[Token(Token = "0x400055F")]
	private static readonly Type[] _skipInterfaceAttributeList; //Field offset: 0x70
	[Token(Token = "0x4000560")]
	private static object _internalSyncObject; //Field offset: 0x78
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000553")]
	private Hashtable _typeData; //Field offset: 0x20

	[Token(Token = "0x170001AD")]
	private static Hashtable IntrinsicTypeConverters
	{
		[Address(RVA = "0x172EF1C", Offset = "0x172EF1C", Length = "0x9C4")]
		[Token(Token = "0x6000842")]
		private get { } //Length: 2500
	}

	[Address(RVA = "0x17352D8", Offset = "0x17352D8", Length = "0x2B4")]
	[Token(Token = "0x600085C")]
	private static ReflectTypeDescriptionProvider() { }

	[Address(RVA = "0x172EF14", Offset = "0x172EF14", Length = "0x8")]
	[Token(Token = "0x6000841")]
	internal ReflectTypeDescriptionProvider() { }

	[Address(RVA = "0x172F8E0", Offset = "0x172F8E0", Length = "0x198")]
	[Token(Token = "0x6000843")]
	public virtual object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, Object[] args) { }

	[Address(RVA = "0x172FA78", Offset = "0x172FA78", Length = "0xFC")]
	[Token(Token = "0x6000844")]
	private static object CreateInstance(Type objectType, Type callingType) { }

	[Address(RVA = "0x172EF1C", Offset = "0x172EF1C", Length = "0x9C4")]
	[Token(Token = "0x6000842")]
	private static Hashtable get_IntrinsicTypeConverters() { }

	[Address(RVA = "0x172FB74", Offset = "0x172FB74", Length = "0x1C")]
	[Token(Token = "0x6000845")]
	internal AttributeCollection GetAttributes(Type type) { }

	[Address(RVA = "0x17302F0", Offset = "0x17302F0", Length = "0x308")]
	[Token(Token = "0x6000846")]
	public virtual IDictionary GetCache(object instance) { }

	[Address(RVA = "0x17305F8", Offset = "0x17305F8", Length = "0x24")]
	[Token(Token = "0x6000847")]
	internal TypeConverter GetConverter(Type type, object instance) { }

	[Address(RVA = "0x1730ABC", Offset = "0x1730ABC", Length = "0x58")]
	[Token(Token = "0x6000848")]
	internal AttributeCollection GetExtendedAttributes(object instance) { }

	[Address(RVA = "0x1730B14", Offset = "0x1730B14", Length = "0x3C")]
	[Token(Token = "0x6000849")]
	internal TypeConverter GetExtendedConverter(object instance) { }

	[Address(RVA = "0x1730B50", Offset = "0x1730B50", Length = "0x540")]
	[Token(Token = "0x600084A")]
	internal PropertyDescriptorCollection GetExtendedProperties(object instance) { }

	[Address(RVA = "0x1732F20", Offset = "0x1732F20", Length = "0x2C")]
	[Token(Token = "0x600084D")]
	internal object GetExtendedPropertyOwner(object instance, PropertyDescriptor pd) { }

	[Address(RVA = "0x1732FB0", Offset = "0x1732FB0", Length = "0x8")]
	[Token(Token = "0x600084E")]
	public virtual ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

	[Address(RVA = "0x1731FEC", Offset = "0x1731FEC", Length = "0x47C")]
	[Token(Token = "0x600084B")]
	protected private virtual IExtenderProvider[] GetExtenderProviders(object instance) { }

	[Address(RVA = "0x1732468", Offset = "0x1732468", Length = "0xAB8")]
	[Token(Token = "0x600084C")]
	private static IExtenderProvider[] GetExtenders(ICollection components, object instance, IDictionary cache) { }

	[Address(RVA = "0x1732FB8", Offset = "0x1732FB8", Length = "0x1C")]
	[Token(Token = "0x600084F")]
	internal PropertyDescriptorCollection GetProperties(Type type) { }

	[Address(RVA = "0x1732F4C", Offset = "0x1732F4C", Length = "0x64")]
	[Token(Token = "0x6000850")]
	internal object GetPropertyOwner(Type type, object instance, PropertyDescriptor pd) { }

	[Address(RVA = "0x1733868", Offset = "0x1733868", Length = "0x8")]
	[Token(Token = "0x6000851")]
	public virtual Type GetReflectionType(Type objectType, object instance) { }

	[Address(RVA = "0x172FB90", Offset = "0x172FB90", Length = "0x26C")]
	[Token(Token = "0x6000852")]
	private ReflectedTypeData GetTypeData(Type type, bool createIfNeeded) { }

	[Address(RVA = "0x1733898", Offset = "0x1733898", Length = "0x8")]
	[Token(Token = "0x6000853")]
	public virtual ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

	[Address(RVA = "0x17338A0", Offset = "0x17338A0", Length = "0x104")]
	[Token(Token = "0x6000854")]
	private static Type GetTypeFromName(string typeName) { }

	[Address(RVA = "0x17339A4", Offset = "0x17339A4", Length = "0x30")]
	[Token(Token = "0x6000855")]
	internal bool IsPopulated(Type type) { }

	[Address(RVA = "0x17339F0", Offset = "0x17339F0", Length = "0x43C")]
	[Token(Token = "0x6000856")]
	private static Attribute[] ReflectGetAttributes(Type type) { }

	[Address(RVA = "0x1733E2C", Offset = "0x1733E2C", Length = "0x43C")]
	[Token(Token = "0x6000857")]
	internal static Attribute[] ReflectGetAttributes(MemberInfo member) { }

	[Address(RVA = "0x17310FC", Offset = "0x17310FC", Length = "0xEF0")]
	[Token(Token = "0x6000858")]
	private static PropertyDescriptor[] ReflectGetExtendedProperties(IExtenderProvider provider) { }

	[Address(RVA = "0x17343B4", Offset = "0x17343B4", Length = "0x5F4")]
	[Token(Token = "0x6000859")]
	private static PropertyDescriptor[] ReflectGetProperties(Type type) { }

	[Address(RVA = "0x17349A8", Offset = "0x17349A8", Length = "0x2C")]
	[Token(Token = "0x600085A")]
	internal void Refresh(Type type) { }

	[Address(RVA = "0x17349EC", Offset = "0x17349EC", Length = "0x8EC")]
	[Token(Token = "0x600085B")]
	private static object SearchIntrinsicTable(Hashtable table, Type callingType) { }

}

