namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000CF")]
internal static class JsonTypeReflector
{
	[CompilerGenerated]
	[Token(Token = "0x20000D0")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x400031E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x400031F")]
		public static Func<Object, Type> <>9__22_1; //Field offset: 0x8

		[Address(RVA = "0x136F378", Offset = "0x136F378", Length = "0x5C")]
		[Token(Token = "0x60005CB")]
		private static <>c() { }

		[Address(RVA = "0x136F3D4", Offset = "0x136F3D4", Length = "0x8")]
		[Token(Token = "0x60005CC")]
		public <>c() { }

		[Address(RVA = "0x136F3DC", Offset = "0x136F3DC", Length = "0x5C")]
		[NullableContext(0)]
		[Token(Token = "0x60005CD")]
		internal Type <GetCreator>b__22_1(object param) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000D1")]
	private sealed class <>c__DisplayClass22_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000320")]
		public Type type; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x4000321")]
		public Func<Object> defaultConstructor; //Field offset: 0x18

		[Address(RVA = "0x136EC54", Offset = "0x136EC54", Length = "0x8")]
		[Token(Token = "0x60005CE")]
		public <>c__DisplayClass22_0() { }

		[Address(RVA = "0x136F438", Offset = "0x136F438", Length = "0x450")]
		[Token(Token = "0x60005CF")]
		internal object <GetCreator>b__0(Object[] parameters) { }

	}

	[Token(Token = "0x400031A")]
	private static Nullable<Boolean> _fullyTrusted; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 2, 1, 1})]
	[Token(Token = "0x400031B")]
	private static readonly ThreadSafeStore<Type, Func`2<Object[], Object>> CreatorCache; //Field offset: 0x8
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	[Token(Token = "0x400031C")]
	private static readonly ThreadSafeStore<Type, Type> AssociatedMetadataTypesCache; //Field offset: 0x10
	[Nullable(2)]
	[Token(Token = "0x400031D")]
	private static ReflectionObject _metadataTypeAttributeReflectionObject; //Field offset: 0x18

	[Token(Token = "0x17000105")]
	public static bool FullyTrusted
	{
		[Address(RVA = "0x136F028", Offset = "0x136F028", Length = "0x1D4")]
		[Token(Token = "0x60005C8")]
		 get { } //Length: 468
	}

	[Token(Token = "0x17000106")]
	public static ReflectionDelegateFactory ReflectionDelegateFactory
	{
		[Address(RVA = "0x136EC5C", Offset = "0x136EC5C", Length = "0x88")]
		[Token(Token = "0x60005C9")]
		 get { } //Length: 136
	}

	[Address(RVA = "0x136F1FC", Offset = "0x136F1FC", Length = "0x17C")]
	[Token(Token = "0x60005CA")]
	private static JsonTypeReflector() { }

	[Address(RVA = "0x136E0A4", Offset = "0x136E0A4", Length = "0x1CC")]
	[Token(Token = "0x60005B8")]
	public static bool CanTypeDescriptorConvertString(Type type, out TypeConverter typeConverter) { }

	[Address(RVA = "0x136E844", Offset = "0x136E844", Length = "0x100")]
	[Token(Token = "0x60005BD")]
	public static JsonConverter CreateJsonConverterInstance(Type converterType, Object[] args) { }

	[Address(RVA = "0x136E944", Offset = "0x136E944", Length = "0x100")]
	[Token(Token = "0x60005BE")]
	public static NamingStrategy CreateNamingStrategyInstance(Type namingStrategyType, Object[] args) { }

	[Address(RVA = "0x136F028", Offset = "0x136F028", Length = "0x1D4")]
	[Token(Token = "0x60005C8")]
	public static bool get_FullyTrusted() { }

	[Address(RVA = "0x136EC5C", Offset = "0x136EC5C", Length = "0x88")]
	[Token(Token = "0x60005C9")]
	public static ReflectionDelegateFactory get_ReflectionDelegateFactory() { }

	[Address(RVA = "0x136ECE4", Offset = "0x136ECE4", Length = "0x94")]
	[Token(Token = "0x60005C1")]
	private static Type GetAssociatedMetadataType(Type type) { }

	[Address(RVA = "0x136ED78", Offset = "0x136ED78", Length = "0x234")]
	[Token(Token = "0x60005C2")]
	private static Type GetAssociateMetadataTypeFromAttribute(Type type) { }

	[Address(RVA = "0xF2C274", Offset = "0xF2C274", Length = "0x148")]
	[Token(Token = "0x60005C7")]
	public static T GetAttribute(object provider) { }

	[Address(RVA = "0xF2C00C", Offset = "0xF2C00C", Length = "0x268")]
	[Token(Token = "0x60005C4")]
	private static T GetAttribute(MemberInfo memberInfo) { }

	[Address(RVA = "0xF2C3BC", Offset = "0xF2C3BC", Length = "0x194")]
	[Token(Token = "0x60005C3")]
	private static T GetAttribute(Type type) { }

	[Address(RVA = "0xF2C550", Offset = "0xF2C550", Length = "0x5C")]
	[Token(Token = "0x60005B7")]
	public static T GetCachedAttribute(object attributeProvider) { }

	[Address(RVA = "0x136EA44", Offset = "0x136EA44", Length = "0xAC")]
	[Token(Token = "0x60005BF")]
	public static NamingStrategy GetContainerNamingStrategy(JsonContainerAttribute containerAttribute) { }

	[Address(RVA = "0x136EAF0", Offset = "0x136EAF0", Length = "0x164")]
	[Token(Token = "0x60005C0")]
	private static Func<Object[], Object> GetCreator(Type type) { }

	[Address(RVA = "0x136E270", Offset = "0x136E270", Length = "0xC0")]
	[Token(Token = "0x60005B9")]
	public static DataContractAttribute GetDataContractAttribute(Type type) { }

	[Address(RVA = "0x136E330", Offset = "0x136E330", Length = "0x288")]
	[Token(Token = "0x60005BA")]
	public static DataMemberAttribute GetDataMemberAttribute(MemberInfo memberInfo) { }

	[Address(RVA = "0x136E70C", Offset = "0x136E70C", Length = "0x138")]
	[Token(Token = "0x60005BC")]
	public static JsonConverter GetJsonConverter(object attributeProvider) { }

	[Address(RVA = "0x136E5B8", Offset = "0x136E5B8", Length = "0xD8")]
	[Token(Token = "0x60005BB")]
	public static MemberSerialization GetObjectMemberSerialization(Type objectType, bool ignoreSerializableAttribute) { }

	[Address(RVA = "0x136EFAC", Offset = "0x136EFAC", Length = "0x7C")]
	[Token(Token = "0x60005C5")]
	public static bool IsNonSerializable(object provider) { }

	[Address(RVA = "0x136E690", Offset = "0x136E690", Length = "0x7C")]
	[Token(Token = "0x60005C6")]
	public static bool IsSerializable(object provider) { }

}

