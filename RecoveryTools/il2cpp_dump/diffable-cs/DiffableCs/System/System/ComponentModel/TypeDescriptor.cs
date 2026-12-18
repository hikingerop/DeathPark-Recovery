namespace System.ComponentModel;

[Token(Token = "0x200015F")]
public sealed class TypeDescriptor
{
	[Token(Token = "0x2000160")]
	private sealed class AttributeFilterCacheItem
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400057C")]
		private Attribute[] _filter; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400057D")]
		internal ICollection FilteredMembers; //Field offset: 0x18

		[Address(RVA = "0x173DD50", Offset = "0x173DD50", Length = "0x2C")]
		[Token(Token = "0x60008C4")]
		internal AttributeFilterCacheItem(Attribute[] filter, ICollection filteredMembers) { }

		[Address(RVA = "0x173DCDC", Offset = "0x173DCDC", Length = "0x74")]
		[Token(Token = "0x60008C5")]
		internal bool IsValid(Attribute[] filter) { }

	}

	[Token(Token = "0x2000161")]
	private sealed class FilterCacheItem
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400057E")]
		private ITypeDescriptorFilterService _filterService; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400057F")]
		internal ICollection FilteredMembers; //Field offset: 0x18

		[Address(RVA = "0x173DEB8", Offset = "0x173DEB8", Length = "0x2C")]
		[Token(Token = "0x60008C6")]
		internal FilterCacheItem(ITypeDescriptorFilterService filterService, ICollection filteredMembers) { }

		[Address(RVA = "0x173DD7C", Offset = "0x173DD7C", Length = "0x10")]
		[Token(Token = "0x60008C7")]
		internal bool IsValid(ITypeDescriptorFilterService filterService) { }

	}

	[Token(Token = "0x2000162")]
	private interface IUnimplemented
	{

	}

	[Token(Token = "0x2000163")]
	private sealed class MemberDescriptorComparer : IComparer
	{
		[Token(Token = "0x4000580")]
		public static readonly MemberDescriptorComparer Instance; //Field offset: 0x0

		[Address(RVA = "0x173E50C", Offset = "0x173E50C", Length = "0x5C")]
		[Token(Token = "0x60008CA")]
		private static MemberDescriptorComparer() { }

		[Address(RVA = "0x173E504", Offset = "0x173E504", Length = "0x8")]
		[Token(Token = "0x60008C9")]
		public MemberDescriptorComparer() { }

		[Address(RVA = "0x173E3E8", Offset = "0x173E3E8", Length = "0x11C")]
		[Token(Token = "0x60008C8")]
		public override int Compare(object left, object right) { }

	}

	[Token(Token = "0x2000164")]
	private sealed class MergedTypeDescriptor : ICustomTypeDescriptor
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000581")]
		private ICustomTypeDescriptor _primary; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000582")]
		private ICustomTypeDescriptor _secondary; //Field offset: 0x18

		[Address(RVA = "0x173C7F0", Offset = "0x173C7F0", Length = "0x2C")]
		[Token(Token = "0x60008CB")]
		internal MergedTypeDescriptor(ICustomTypeDescriptor primary, ICustomTypeDescriptor secondary) { }

		[Address(RVA = "0x173E568", Offset = "0x173E568", Length = "0x110")]
		[Token(Token = "0x60008CC")]
		private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

		[Address(RVA = "0x173E678", Offset = "0x173E678", Length = "0x118")]
		[Token(Token = "0x60008CD")]
		private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

		[Address(RVA = "0x173E790", Offset = "0x173E790", Length = "0x118")]
		[Token(Token = "0x60008CE")]
		private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

		[Address(RVA = "0x173E8A8", Offset = "0x173E8A8", Length = "0x130")]
		[Token(Token = "0x60008CF")]
		private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

		[Address(RVA = "0x173E9D8", Offset = "0x173E9D8", Length = "0x130")]
		[Token(Token = "0x60008D0")]
		private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

	}

	[Token(Token = "0x2000165")]
	private sealed class TypeDescriptionNode : TypeDescriptionProvider
	{
		[Token(Token = "0x2000166")]
		private struct DefaultExtendedTypeDescriptor : ICustomTypeDescriptor
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000585")]
			private TypeDescriptionNode _node; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000586")]
			private object _instance; //Field offset: 0x8

			[Address(RVA = "0x173ED70", Offset = "0x173ED70", Length = "0x8")]
			[Token(Token = "0x60008D8")]
			internal DefaultExtendedTypeDescriptor(TypeDescriptionNode node, object instance) { }

			[Address(RVA = "0x173EFE0", Offset = "0x173EFE0", Length = "0x2C4")]
			[Token(Token = "0x60008D9")]
			private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

			[Address(RVA = "0x173F2A4", Offset = "0x173F2A4", Length = "0x28C")]
			[Token(Token = "0x60008DA")]
			private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

			[Address(RVA = "0x173F530", Offset = "0x173F530", Length = "0x28C")]
			[Token(Token = "0x60008DB")]
			private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

			[Address(RVA = "0x173F7BC", Offset = "0x173F7BC", Length = "0x294")]
			[Token(Token = "0x60008DC")]
			private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

			[Address(RVA = "0x173FA50", Offset = "0x173FA50", Length = "0x210")]
			[Token(Token = "0x60008DD")]
			private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

		}

		[Token(Token = "0x2000167")]
		private struct DefaultTypeDescriptor : ICustomTypeDescriptor
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000587")]
			private TypeDescriptionNode _node; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000588")]
			private Type _objectType; //Field offset: 0x8
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000589")]
			private object _instance; //Field offset: 0x10

			[Address(RVA = "0x173EFD4", Offset = "0x173EFD4", Length = "0xC")]
			[Token(Token = "0x60008DE")]
			internal DefaultTypeDescriptor(TypeDescriptionNode node, Type objectType, object instance) { }

			[Address(RVA = "0x173FC60", Offset = "0x173FC60", Length = "0x28C")]
			[Token(Token = "0x60008DF")]
			private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

			[Address(RVA = "0x173FEEC", Offset = "0x173FEEC", Length = "0x28C")]
			[Token(Token = "0x60008E0")]
			private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

			[Address(RVA = "0x1740178", Offset = "0x1740178", Length = "0x290")]
			[Token(Token = "0x60008E1")]
			private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

			[Address(RVA = "0x1740408", Offset = "0x1740408", Length = "0x298")]
			[Token(Token = "0x60008E2")]
			private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

			[Address(RVA = "0x17406A0", Offset = "0x17406A0", Length = "0x20C")]
			[Token(Token = "0x60008E3")]
			private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

		}

		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000583")]
		internal TypeDescriptionNode Next; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000584")]
		internal TypeDescriptionProvider Provider; //Field offset: 0x28

		[Address(RVA = "0x1737CCC", Offset = "0x1737CCC", Length = "0x28")]
		[Token(Token = "0x60008D1")]
		internal TypeDescriptionNode(TypeDescriptionProvider provider) { }

		[Address(RVA = "0x173EB08", Offset = "0x173EB08", Length = "0x154")]
		[Token(Token = "0x60008D2")]
		public virtual object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, Object[] args) { }

		[Address(RVA = "0x173EC5C", Offset = "0x173EC5C", Length = "0x6C")]
		[Token(Token = "0x60008D3")]
		public virtual IDictionary GetCache(object instance) { }

		[Address(RVA = "0x173ECC8", Offset = "0x173ECC8", Length = "0xA8")]
		[Token(Token = "0x60008D4")]
		public virtual ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

		[Address(RVA = "0x173ED78", Offset = "0x173ED78", Length = "0x6C")]
		[Token(Token = "0x60008D5")]
		protected private virtual IExtenderProvider[] GetExtenderProviders(object instance) { }

		[Address(RVA = "0x173EDE4", Offset = "0x173EDE4", Length = "0xB4")]
		[Token(Token = "0x60008D6")]
		public virtual Type GetReflectionType(Type objectType, object instance) { }

		[Address(RVA = "0x173EE98", Offset = "0x173EE98", Length = "0x13C")]
		[Token(Token = "0x60008D7")]
		public virtual ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

	}

	[Token(Token = "0x2000168")]
	[TypeDescriptionProvider("System.Windows.Forms.ComponentModel.Com2Interop.ComNativeDescriptor, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	private sealed class TypeDescriptorComObject
	{

	}

	[Token(Token = "0x2000169")]
	private sealed class TypeDescriptorInterface
	{

	}

	[Token(Token = "0x400056F")]
	private static WeakHashtable _providerTable; //Field offset: 0x0
	[Token(Token = "0x4000570")]
	private static Hashtable _providerTypeTable; //Field offset: 0x8
	[Token(Token = "0x4000571")]
	private static Hashtable _defaultProviders; //Field offset: 0x10
	[Token(Token = "0x4000572")]
	private static WeakHashtable _associationTable; //Field offset: 0x18
	[Token(Token = "0x4000573")]
	private static int _metadataVersion; //Field offset: 0x20
	[Token(Token = "0x4000574")]
	private static int _collisionIndex; //Field offset: 0x24
	[Token(Token = "0x4000575")]
	private static BooleanSwitch TraceDescriptor; //Field offset: 0x28
	[Token(Token = "0x4000576")]
	private static readonly Guid[] _pipelineInitializeKeys; //Field offset: 0x30
	[Token(Token = "0x4000577")]
	private static readonly Guid[] _pipelineMergeKeys; //Field offset: 0x38
	[Token(Token = "0x4000578")]
	private static readonly Guid[] _pipelineFilterKeys; //Field offset: 0x40
	[Token(Token = "0x4000579")]
	private static readonly Guid[] _pipelineAttributeFilterKeys; //Field offset: 0x48
	[Token(Token = "0x400057A")]
	private static object _internalSyncObject; //Field offset: 0x50
	[CompilerGenerated]
	[Token(Token = "0x400057B")]
	private static RefreshEventHandler Refreshed; //Field offset: 0x58

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Token(Token = "0x170001B8")]
	public static Type ComObjectType
	{
		[Address(RVA = "0x173749C", Offset = "0x173749C", Length = "0x60")]
		[Token(Token = "0x600089E")]
		 get { } //Length: 96
	}

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Token(Token = "0x170001B9")]
	public static Type InterfaceType
	{
		[Address(RVA = "0x17374FC", Offset = "0x17374FC", Length = "0x60")]
		[Token(Token = "0x600089F")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170001BA")]
	internal static int MetadataVersion
	{
		[Address(RVA = "0x173755C", Offset = "0x173755C", Length = "0x58")]
		[Token(Token = "0x60008A0")]
		internal get { } //Length: 88
	}

	[Address(RVA = "0x173E064", Offset = "0x173E064", Length = "0x320")]
	[Token(Token = "0x60008C3")]
	private static TypeDescriptor() { }

	[Address(RVA = "0x17375B4", Offset = "0x17375B4", Length = "0x268")]
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Token(Token = "0x60008A1")]
	public static void AddProvider(TypeDescriptionProvider provider, Type type) { }

	[Address(RVA = "0x173827C", Offset = "0x173827C", Length = "0x610")]
	[Token(Token = "0x60008A2")]
	private static void CheckDefaultProvider(Type type) { }

	[Address(RVA = "0x173888C", Offset = "0x173888C", Length = "0x2B0")]
	[Token(Token = "0x60008A3")]
	public static object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, Object[] args) { }

	[Address(RVA = "0x1738B94", Offset = "0x1738B94", Length = "0x358")]
	[Token(Token = "0x60008A4")]
	private static ArrayList FilterMembers(IList members, Attribute[] attributes) { }

	[Address(RVA = "0x173749C", Offset = "0x173749C", Length = "0x60")]
	[Token(Token = "0x600089E")]
	public static Type get_ComObjectType() { }

	[Address(RVA = "0x17374FC", Offset = "0x17374FC", Length = "0x60")]
	[Token(Token = "0x600089F")]
	public static Type get_InterfaceType() { }

	[Address(RVA = "0x173755C", Offset = "0x173755C", Length = "0x58")]
	[Token(Token = "0x60008A0")]
	internal static int get_MetadataVersion() { }

	[Address(RVA = "0x17332B0", Offset = "0x17332B0", Length = "0x5B8")]
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Token(Token = "0x60008A5")]
	public static object GetAssociation(Type type, object primary) { }

	[Address(RVA = "0x1734268", Offset = "0x1734268", Length = "0x14C")]
	[Token(Token = "0x60008A6")]
	public static AttributeCollection GetAttributes(Type componentType) { }

	[Address(RVA = "0x17357F4", Offset = "0x17357F4", Length = "0x58")]
	[Token(Token = "0x60008A7")]
	public static AttributeCollection GetAttributes(object component) { }

	[Address(RVA = "0x1739048", Offset = "0x1739048", Length = "0x418")]
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Token(Token = "0x60008A8")]
	public static AttributeCollection GetAttributes(object component, bool noCustomTypeDesc) { }

	[Address(RVA = "0x1731090", Offset = "0x1731090", Length = "0x6C")]
	[Token(Token = "0x60008A9")]
	internal static IDictionary GetCache(object instance) { }

	[Address(RVA = "0x173C708", Offset = "0x173C708", Length = "0xE8")]
	[Token(Token = "0x60008AA")]
	public static TypeConverter GetConverter(Type type) { }

	[Address(RVA = "0x1738F78", Offset = "0x1738F78", Length = "0xD0")]
	[Token(Token = "0x60008AB")]
	internal static ICustomTypeDescriptor GetDescriptor(Type type, string typeName) { }

	[Address(RVA = "0x1739460", Offset = "0x1739460", Length = "0x208")]
	[Token(Token = "0x60008AC")]
	internal static ICustomTypeDescriptor GetDescriptor(object component, bool noCustomTypeDesc) { }

	[Address(RVA = "0x1739668", Offset = "0x1739668", Length = "0xB8")]
	[Token(Token = "0x60008AD")]
	internal static ICustomTypeDescriptor GetExtendedDescriptor(object component) { }

	[Address(RVA = "0x173C81C", Offset = "0x173C81C", Length = "0x304")]
	[Token(Token = "0x60008AE")]
	private static string GetExtenderCollisionSuffix(MemberDescriptor member) { }

	[Address(RVA = "0x173CB20", Offset = "0x173CB20", Length = "0xD8")]
	[Token(Token = "0x60008AF")]
	private static Type GetNodeForBaseType(Type searchType) { }

	[Address(RVA = "0x173D31C", Offset = "0x173D31C", Length = "0x68")]
	[Token(Token = "0x60008B2")]
	public static PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes) { }

	[Address(RVA = "0x173D384", Offset = "0x173D384", Length = "0x70")]
	[Token(Token = "0x60008B3")]
	public static PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes, bool noCustomTypeDesc) { }

	[Address(RVA = "0x173CBF8", Offset = "0x173CBF8", Length = "0x58")]
	[Token(Token = "0x60008B0")]
	public static PropertyDescriptorCollection GetProperties(object component) { }

	[Address(RVA = "0x173CC50", Offset = "0x173CC50", Length = "0x6C")]
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Token(Token = "0x60008B1")]
	public static PropertyDescriptorCollection GetProperties(object component, bool noCustomTypeDesc) { }

	[Address(RVA = "0x173CCBC", Offset = "0x173CCBC", Length = "0x660")]
	[Token(Token = "0x60008B4")]
	private static PropertyDescriptorCollection GetPropertiesImpl(object component, Attribute[] attributes, bool noCustomTypeDesc, bool noAttributes) { }

	[Address(RVA = "0x173DA44", Offset = "0x173DA44", Length = "0x58")]
	[Token(Token = "0x60008B5")]
	internal static TypeDescriptionProvider GetProviderRecursive(Type type) { }

	[Address(RVA = "0x173DA9C", Offset = "0x173DA9C", Length = "0xDC")]
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Token(Token = "0x60008B6")]
	public static Type GetReflectionType(Type type) { }

	[Address(RVA = "0x1738B3C", Offset = "0x1738B3C", Length = "0x58")]
	[Token(Token = "0x60008B7")]
	private static TypeDescriptionNode NodeFor(Type type) { }

	[Address(RVA = "0x173781C", Offset = "0x173781C", Length = "0x4B0")]
	[Token(Token = "0x60008B8")]
	private static TypeDescriptionNode NodeFor(Type type, bool createDelegator) { }

	[Address(RVA = "0x173C6B0", Offset = "0x173C6B0", Length = "0x58")]
	[Token(Token = "0x60008B9")]
	private static TypeDescriptionNode NodeFor(object instance) { }

	[Address(RVA = "0x173DB78", Offset = "0x173DB78", Length = "0x164")]
	[Token(Token = "0x60008BA")]
	private static TypeDescriptionNode NodeFor(object instance, bool createDelegator) { }

	[Address(RVA = "0x173D3F4", Offset = "0x173D3F4", Length = "0x650")]
	[Token(Token = "0x60008BB")]
	private static ICollection PipelineAttributeFilter(int pipelineType, ICollection members, Attribute[] filter, object instance, IDictionary cache) { }

	[Address(RVA = "0x173A78C", Offset = "0x173A78C", Length = "0x1810")]
	[Token(Token = "0x60008BC")]
	private static ICollection PipelineFilter(int pipelineType, ICollection members, object instance, IDictionary cache) { }

	[Address(RVA = "0x173BF9C", Offset = "0x173BF9C", Length = "0x714")]
	[Token(Token = "0x60008BD")]
	private static ICollection PipelineInitialize(int pipelineType, ICollection members, IDictionary cache) { }

	[Address(RVA = "0x1739720", Offset = "0x1739720", Length = "0x106C")]
	[Token(Token = "0x60008BE")]
	private static ICollection PipelineMerge(int pipelineType, ICollection primary, ICollection secondary, object instance, IDictionary cache) { }

	[Address(RVA = "0x173DEE4", Offset = "0x173DEE4", Length = "0xAC")]
	[Token(Token = "0x60008BF")]
	private static void RaiseRefresh(Type type) { }

	[Address(RVA = "0x1737CF4", Offset = "0x1737CF4", Length = "0x588")]
	[Token(Token = "0x60008C0")]
	public static void Refresh(Type type) { }

	[Address(RVA = "0x1738EEC", Offset = "0x1738EEC", Length = "0x8C")]
	[Token(Token = "0x60008C1")]
	private static bool ShouldHideMember(MemberDescriptor member, Attribute attribute) { }

	[Address(RVA = "0x173DF90", Offset = "0x173DF90", Length = "0xD4")]
	[Token(Token = "0x60008C2")]
	public static void SortDescriptorArray(IList infos) { }

}

