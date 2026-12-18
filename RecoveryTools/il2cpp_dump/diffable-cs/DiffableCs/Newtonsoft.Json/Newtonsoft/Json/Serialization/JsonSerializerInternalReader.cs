namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000C7")]
internal class JsonSerializerInternalReader : JsonSerializerInternalBase
{
	[CompilerGenerated]
	[Token(Token = "0x20000CA")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x400030E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x400030F")]
		public static Func<JsonProperty, String> <>9__38_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		[Token(Token = "0x4000310")]
		public static Func<JsonProperty, String> <>9__38_2; //Field offset: 0x10
		[Nullable(0)]
		[Token(Token = "0x4000311")]
		public static Func<JsonProperty, JsonProperty> <>9__42_0; //Field offset: 0x18
		[Nullable(0)]
		[Token(Token = "0x4000312")]
		public static Func<JsonProperty, PropertyPresence> <>9__42_1; //Field offset: 0x20

		[Address(RVA = "0x1366F30", Offset = "0x1366F30", Length = "0x5C")]
		[Token(Token = "0x6000566")]
		private static <>c() { }

		[Address(RVA = "0x1366F8C", Offset = "0x1366F8C", Length = "0x8")]
		[Token(Token = "0x6000567")]
		public <>c() { }

		[Address(RVA = "0x1366F94", Offset = "0x1366F94", Length = "0x14")]
		[NullableContext(0)]
		[Token(Token = "0x6000568")]
		internal string <CreateObjectUsingCreatorWithParameters>b__38_0(JsonProperty p) { }

		[Address(RVA = "0x1366FA8", Offset = "0x1366FA8", Length = "0x14")]
		[NullableContext(0)]
		[Token(Token = "0x6000569")]
		internal string <CreateObjectUsingCreatorWithParameters>b__38_2(JsonProperty p) { }

		[Address(RVA = "0x1366FBC", Offset = "0x1366FBC", Length = "0x8")]
		[NullableContext(0)]
		[Token(Token = "0x600056A")]
		internal JsonProperty <PopulateObject>b__42_0(JsonProperty m) { }

		[Address(RVA = "0x1366FC4", Offset = "0x1366FC4", Length = "0x8")]
		[NullableContext(0)]
		[Token(Token = "0x600056B")]
		internal PropertyPresence <PopulateObject>b__42_1(JsonProperty m) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000CB")]
	private sealed class <>c__DisplayClass38_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000313")]
		public JsonProperty property; //Field offset: 0x10

		[Address(RVA = "0x13663D0", Offset = "0x13663D0", Length = "0x8")]
		[Token(Token = "0x600056C")]
		public <>c__DisplayClass38_0() { }

		[Address(RVA = "0x1366FCC", Offset = "0x1366FCC", Length = "0x20")]
		[NullableContext(0)]
		[Token(Token = "0x600056D")]
		internal bool <CreateObjectUsingCreatorWithParameters>b__1(CreatorPropertyContext p) { }

	}

	[Nullable(0)]
	[NullableContext(2)]
	[Token(Token = "0x20000C9")]
	public class CreatorPropertyContext
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(1)]
		[Token(Token = "0x4000308")]
		public readonly string Name; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000309")]
		public JsonProperty Property; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400030A")]
		public JsonProperty ConstructorProperty; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400030B")]
		public Nullable<PropertyPresence> Presence; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400030C")]
		public object Value; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400030D")]
		public bool Used; //Field offset: 0x38

		[Address(RVA = "0x13663D8", Offset = "0x13663D8", Length = "0x28")]
		[NullableContext(1)]
		[Token(Token = "0x6000565")]
		public CreatorPropertyContext(string name) { }

	}

	[NullableContext(0)]
	[Token(Token = "0x20000C8")]
	public enum PropertyPresence
	{
		None = 0,
		Null = 1,
		Value = 2,
	}


	[Address(RVA = "0x135A8AC", Offset = "0x135A8AC", Length = "0x4")]
	[Token(Token = "0x6000535")]
	public JsonSerializerInternalReader(JsonSerializer serializer) { }

	[Address(RVA = "0x13635C8", Offset = "0x13635C8", Length = "0x3C4")]
	[Token(Token = "0x600054B")]
	private void AddReference(JsonReader reader, string id, object value) { }

	[Address(RVA = "0x1362F4C", Offset = "0x1362F4C", Length = "0x554")]
	[NullableContext(2)]
	[Token(Token = "0x600054A")]
	private bool CalculatePropertyDetails(JsonProperty property, ref JsonConverter propertyConverter, JsonContainerContract containerContract, JsonProperty containerProperty, JsonReader reader, object target, out bool useExistingValue, out object currentValue, out JsonContract propertyContract, out bool gottenCurrentValue, out bool ignoredValue) { }

	[Address(RVA = "0x135DF74", Offset = "0x135DF74", Length = "0x11C")]
	[Token(Token = "0x600055F")]
	private bool CheckPropertyName(JsonReader reader, string memberName) { }

	[Address(RVA = "0x135F720", Offset = "0x135F720", Length = "0xE8")]
	[NullableContext(2)]
	[Token(Token = "0x600053E")]
	private static bool CoerceEmptyStringToNull(Type objectType, JsonContract contract, string s) { }

	[Address(RVA = "0x1360AA8", Offset = "0x1360AA8", Length = "0x658")]
	[Token(Token = "0x6000558")]
	private object CreateDynamic(JsonReader reader, JsonDynamicContract contract, JsonProperty member, string id) { }

	[Address(RVA = "0x1361100", Offset = "0x1361100", Length = "0x688")]
	[Token(Token = "0x6000556")]
	private object CreateISerializable(JsonReader reader, JsonISerializableContract contract, JsonProperty member, string id) { }

	[Address(RVA = "0x1358728", Offset = "0x1358728", Length = "0x124")]
	[Token(Token = "0x6000557")]
	internal object CreateISerializableItem(JToken token, Type type, JsonISerializableContract contract, JsonProperty member) { }

	[Address(RVA = "0x135DC54", Offset = "0x135DC54", Length = "0x320")]
	[Token(Token = "0x600053C")]
	private JToken CreateJObject(JsonReader reader) { }

	[Address(RVA = "0x135D880", Offset = "0x135D880", Length = "0x3D4")]
	[NullableContext(2)]
	[Token(Token = "0x600053B")]
	private JToken CreateJToken(JsonReader reader, JsonContract contract) { }

	[Address(RVA = "0x135EB0C", Offset = "0x135EB0C", Length = "0x670")]
	[NullableContext(2)]
	[Token(Token = "0x6000546")]
	private object CreateList(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, object existingValue, string id) { }

	[Address(RVA = "0x1360864", Offset = "0x1360864", Length = "0x244")]
	[Token(Token = "0x600054F")]
	private IDictionary CreateNewDictionary(JsonReader reader, JsonDictionaryContract contract, out bool createdFromNonDefaultCreator) { }

	[Address(RVA = "0x13620FC", Offset = "0x13620FC", Length = "0x2B0")]
	[Token(Token = "0x600054E")]
	private IList CreateNewList(JsonReader reader, JsonArrayContract contract, out bool createdFromNonDefaultCreator) { }

	[Address(RVA = "0x1360624", Offset = "0x1360624", Length = "0x240")]
	[Token(Token = "0x600055C")]
	public object CreateNewObject(JsonReader reader, JsonObjectContract objectContract, JsonProperty containerMember, JsonProperty containerProperty, string id, out bool createdFromNonDefaultCreator) { }

	[Address(RVA = "0x135E090", Offset = "0x135E090", Length = "0xA7C")]
	[NullableContext(2)]
	[Token(Token = "0x6000541")]
	private object CreateObject(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue) { }

	[Address(RVA = "0x1363F18", Offset = "0x1363F18", Length = "0x1DE4")]
	[Token(Token = "0x6000559")]
	private object CreateObjectUsingCreatorWithParameters(JsonReader reader, JsonObjectContract contract, JsonProperty containerProperty, ObjectConstructor<Object> creator, string id) { }

	[Address(RVA = "0x135D2FC", Offset = "0x135D2FC", Length = "0x4B4")]
	[NullableContext(2)]
	[Token(Token = "0x600053D")]
	private object CreateValueInternal(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue) { }

	[Address(RVA = "0x135CB48", Offset = "0x135CB48", Length = "0x330")]
	[NullableContext(2)]
	[Token(Token = "0x6000539")]
	public object Deserialize(JsonReader reader, Type objectType, bool checkAdditionalContent) { }

	[Address(RVA = "0x135CEE4", Offset = "0x135CEE4", Length = "0x418")]
	[Token(Token = "0x600055A")]
	private object DeserializeConvertable(JsonConverter converter, JsonReader reader, Type objectType, object existingValue) { }

	[Address(RVA = "0x1366400", Offset = "0x1366400", Length = "0x5A8")]
	[Token(Token = "0x6000562")]
	private void EndProcessProperty(object newObject, JsonReader reader, JsonObjectContract contract, int initialDepth, JsonProperty property, PropertyPresence presence, bool setDefaultValue) { }

	[Address(RVA = "0x1361F7C", Offset = "0x1361F7C", Length = "0x180")]
	[Token(Token = "0x6000545")]
	private JsonArrayContract EnsureArrayContract(JsonReader reader, Type objectType, JsonContract contract) { }

	[Address(RVA = "0x135F17C", Offset = "0x135F17C", Length = "0x5A4")]
	[NullableContext(2)]
	[Token(Token = "0x6000548")]
	private object EnsureType(JsonReader reader, object value, CultureInfo culture, JsonContract contract, Type targetType) { }

	[Address(RVA = "0x135CA98", Offset = "0x135CA98", Length = "0xB0")]
	[Token(Token = "0x6000538")]
	private JsonContract GetContract(Type type) { }

	[Address(RVA = "0x135CA34", Offset = "0x135CA34", Length = "0x64")]
	[NullableContext(2)]
	[Token(Token = "0x6000537")]
	private JsonContract GetContractSafe(Type type) { }

	[Address(RVA = "0x135CE78", Offset = "0x135CE78", Length = "0x6C")]
	[NullableContext(2)]
	[Token(Token = "0x6000540")]
	private JsonConverter GetConverter(JsonContract contract, JsonConverter memberConverter, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x135F808", Offset = "0x135F808", Length = "0xB8")]
	[Token(Token = "0x600053F")]
	internal string GetExpectedDescription(JsonContract contract) { }

	[Address(RVA = "0x135D818", Offset = "0x135D818", Length = "0x68")]
	[Token(Token = "0x600053A")]
	private JsonSerializerProxy GetInternalSerializer() { }

	[Address(RVA = "0x135D7B0", Offset = "0x135D7B0", Length = "0x68")]
	[Token(Token = "0x6000564")]
	private void HandleError(JsonReader reader, bool readPastError, int initialDepth) { }

	[Address(RVA = "0x13635BC", Offset = "0x13635BC", Length = "0xC")]
	[Token(Token = "0x600054C")]
	private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag) { }

	[Address(RVA = "0x1360548", Offset = "0x1360548", Length = "0xDC")]
	[NullableContext(2)]
	[Token(Token = "0x6000547")]
	private bool HasNoDefinedType(JsonContract contract) { }

	[Address(RVA = "0x1363BB8", Offset = "0x1363BB8", Length = "0x22C")]
	[Token(Token = "0x6000551")]
	private void OnDeserialized(JsonReader reader, JsonContract contract, object value) { }

	[Address(RVA = "0x136398C", Offset = "0x136398C", Length = "0x22C")]
	[Token(Token = "0x6000550")]
	private void OnDeserializing(JsonReader reader, JsonContract contract, object value) { }

	[Address(RVA = "0x135A8B0", Offset = "0x135A8B0", Length = "0x520")]
	[Token(Token = "0x6000536")]
	public void Populate(JsonReader reader, object target) { }

	[Address(RVA = "0x135B364", Offset = "0x135B364", Length = "0xA24")]
	[Token(Token = "0x6000552")]
	private object PopulateDictionary(IDictionary dictionary, JsonReader reader, JsonDictionaryContract contract, JsonProperty containerProperty, string id) { }

	[Address(RVA = "0x135ADD0", Offset = "0x135ADD0", Length = "0x594")]
	[Token(Token = "0x6000555")]
	private object PopulateList(IList list, JsonReader reader, JsonArrayContract contract, JsonProperty containerProperty, string id) { }

	[Address(RVA = "0x13623AC", Offset = "0x13623AC", Length = "0x724")]
	[Token(Token = "0x6000553")]
	private object PopulateMultidimensionalArray(IList list, JsonReader reader, JsonArrayContract contract, JsonProperty containerProperty, string id) { }

	[Address(RVA = "0x135BD88", Offset = "0x135BD88", Length = "0xCAC")]
	[Token(Token = "0x600055D")]
	private object PopulateObject(object newObject, JsonReader reader, JsonObjectContract contract, JsonProperty member, string id) { }

	[Address(RVA = "0x13669A8", Offset = "0x13669A8", Length = "0xBC")]
	[Token(Token = "0x6000561")]
	private object ReadExtensionDataValue(JsonObjectContract contract, JsonProperty member, JsonReader reader) { }

	[Address(RVA = "0x135FFE0", Offset = "0x135FFE0", Length = "0x568")]
	[NullableContext(2)]
	[Token(Token = "0x6000543")]
	private bool ReadMetadataProperties(JsonReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue, out object newValue, out string id) { }

	[Address(RVA = "0x135F8C0", Offset = "0x135F8C0", Length = "0x720")]
	[NullableContext(2)]
	[Token(Token = "0x6000542")]
	private bool ReadMetadataPropertiesToken(JTokenReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue, out object newValue, out string id) { }

	[Address(RVA = "0x1365CFC", Offset = "0x1365CFC", Length = "0x6D4")]
	[Token(Token = "0x600055B")]
	private List<CreatorPropertyContext> ResolvePropertyAndCreatorValues(JsonObjectContract contract, JsonProperty containerProperty, JsonReader reader, Type objectType) { }

	[Address(RVA = "0x1361788", Offset = "0x1361788", Length = "0x7F4")]
	[NullableContext(2)]
	[Token(Token = "0x6000544")]
	private void ResolveTypeName(JsonReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, string qualifiedTypeName) { }

	[Address(RVA = "0x1366A64", Offset = "0x1366A64", Length = "0x174")]
	[Token(Token = "0x6000560")]
	private void SetExtensionData(JsonObjectContract contract, JsonProperty member, JsonReader reader, string memberName, object o) { }

	[Address(RVA = "0x1366E30", Offset = "0x1366E30", Length = "0x100")]
	[Token(Token = "0x6000563")]
	private void SetPropertyPresence(JsonReader reader, JsonProperty property, Dictionary<JsonProperty, PropertyPresence> requiredProperties) { }

	[Address(RVA = "0x1362AD0", Offset = "0x1362AD0", Length = "0x47C")]
	[Token(Token = "0x6000549")]
	private bool SetPropertyValue(JsonProperty property, JsonConverter propertyConverter, JsonContainerContract containerContract, JsonProperty containerProperty, JsonReader reader, object target) { }

	[Address(RVA = "0x1366BD8", Offset = "0x1366BD8", Length = "0x258")]
	[Token(Token = "0x600055E")]
	private bool ShouldDeserialize(JsonReader reader, JsonProperty property, object target) { }

	[Address(RVA = "0x13634A0", Offset = "0x13634A0", Length = "0x11C")]
	[NullableContext(2)]
	[Token(Token = "0x600054D")]
	private bool ShouldSetPropertyValue(JsonProperty property, JsonObjectContract contract, object value) { }

	[Address(RVA = "0x1363DE4", Offset = "0x1363DE4", Length = "0x134")]
	[Token(Token = "0x6000554")]
	private void ThrowUnexpectedEndException(JsonReader reader, JsonContract contract, object currentObject, string message) { }

}

