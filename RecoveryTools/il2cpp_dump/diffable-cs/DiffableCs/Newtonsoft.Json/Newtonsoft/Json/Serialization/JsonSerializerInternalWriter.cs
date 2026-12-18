namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000CC")]
internal class JsonSerializerInternalWriter : JsonSerializerInternalBase
{
	[FieldOffset(Offset = "0x38")]
	[Nullable(2)]
	[Token(Token = "0x4000314")]
	private Type _rootType; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000315")]
	private int _rootLevel; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000316")]
	private readonly List<Object> _serializeStack; //Field offset: 0x48

	[Address(RVA = "0x1366FEC", Offset = "0x1366FEC", Length = "0x80")]
	[Token(Token = "0x600056E")]
	public JsonSerializerInternalWriter(JsonSerializer serializer) { }

	[Address(RVA = "0x136C2AC", Offset = "0x136C2AC", Length = "0x474")]
	[Token(Token = "0x6000580")]
	private bool CalculatePropertyValues(JsonWriter writer, object value, JsonContainerContract contract, JsonProperty member, JsonProperty property, out JsonContract memberContract, out object memberValue) { }

	[Address(RVA = "0x136B51C", Offset = "0x136B51C", Length = "0x4B8")]
	[NullableContext(2)]
	[Token(Token = "0x6000578")]
	private bool CheckForCircularReference(JsonWriter writer, object value, JsonProperty property, JsonContract contract, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x1367F30", Offset = "0x1367F30", Length = "0xC4")]
	[Token(Token = "0x6000572")]
	private JsonContract GetContract(object value) { }

	[Address(RVA = "0x13672CC", Offset = "0x13672CC", Length = "0x10")]
	[NullableContext(2)]
	[Token(Token = "0x6000571")]
	private JsonContract GetContractSafe(object value) { }

	[Address(RVA = "0x1367EC8", Offset = "0x1367EC8", Length = "0x68")]
	[Token(Token = "0x6000570")]
	private JsonSerializerProxy GetInternalSerializer() { }

	[Address(RVA = "0x136C720", Offset = "0x136C720", Length = "0x500")]
	[Token(Token = "0x6000592")]
	private string GetPropertyName(JsonWriter writer, object name, JsonContract contract, out bool escape) { }

	[Address(RVA = "0x136B9D4", Offset = "0x136B9D4", Length = "0x1EC")]
	[Token(Token = "0x600057A")]
	private string GetReference(JsonWriter writer, object value) { }

	[Address(RVA = "0x1367E54", Offset = "0x1367E54", Length = "0x74")]
	[Token(Token = "0x6000593")]
	private void HandleError(JsonWriter writer, int initialDepth) { }

	[Address(RVA = "0x136D0C8", Offset = "0x136D0C8", Length = "0xB4")]
	[Token(Token = "0x6000582")]
	private bool HasCreatorParameter(JsonContainerContract contract, JsonProperty property) { }

	[Address(RVA = "0x136D3C8", Offset = "0x136D3C8", Length = "0xC")]
	[Token(Token = "0x6000587")]
	private bool HasFlag(TypeNameHandling value, TypeNameHandling flag) { }

	[Address(RVA = "0x136B424", Offset = "0x136B424", Length = "0xC")]
	[Token(Token = "0x6000586")]
	private bool HasFlag(PreserveReferencesHandling value, PreserveReferencesHandling flag) { }

	[Address(RVA = "0x136B510", Offset = "0x136B510", Length = "0xC")]
	[Token(Token = "0x6000585")]
	private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag) { }

	[Address(RVA = "0x136CE74", Offset = "0x136CE74", Length = "0x254")]
	[Token(Token = "0x6000595")]
	private bool IsSpecified(JsonWriter writer, JsonProperty property, object target) { }

	[Address(RVA = "0x136BEC0", Offset = "0x136BEC0", Length = "0x204")]
	[Token(Token = "0x600057E")]
	private void OnSerialized(JsonWriter writer, JsonContract contract, object value) { }

	[Address(RVA = "0x136BCBC", Offset = "0x136BCBC", Length = "0x204")]
	[Token(Token = "0x600057D")]
	private void OnSerializing(JsonWriter writer, JsonContract contract, object value) { }

	[Address(RVA = "0x136B2EC", Offset = "0x136B2EC", Length = "0x138")]
	[NullableContext(2)]
	[Token(Token = "0x6000575")]
	private Nullable<Boolean> ResolveIsReference(JsonContract contract, JsonProperty property, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x136706C", Offset = "0x136706C", Length = "0x260")]
	[NullableContext(2)]
	[Token(Token = "0x600056F")]
	public void Serialize(JsonWriter jsonWriter, object value, Type objectType) { }

	[Address(RVA = "0x13687A4", Offset = "0x13687A4", Length = "0x4D4")]
	[Token(Token = "0x6000588")]
	private void SerializeConvertable(JsonWriter writer, JsonConverter converter, object value, JsonContract contract, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x1369F34", Offset = "0x1369F34", Length = "0x82C")]
	[Token(Token = "0x6000591")]
	private void SerializeDictionary(JsonWriter writer, IDictionary values, JsonDictionaryContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x136A760", Offset = "0x136A760", Length = "0x764")]
	[Token(Token = "0x600058E")]
	private void SerializeDynamic(JsonWriter writer, IDynamicMetaObjectProvider value, JsonDynamicContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x136AEC4", Offset = "0x136AEC4", Length = "0x428")]
	[Token(Token = "0x600058D")]
	private void SerializeISerializable(JsonWriter writer, ISerializable value, JsonISerializableContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x1369678", Offset = "0x1369678", Length = "0x684")]
	[Token(Token = "0x6000589")]
	private void SerializeList(JsonWriter writer, IEnumerable values, JsonArrayContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x136D738", Offset = "0x136D738", Length = "0x384")]
	[Token(Token = "0x600058B")]
	private void SerializeMultidimensionalArray(JsonWriter writer, Array values, JsonArrayContract contract, JsonProperty member, int initialDepth, Int32[] indices) { }

	[Address(RVA = "0x1369CFC", Offset = "0x1369CFC", Length = "0x1B8")]
	[Token(Token = "0x600058A")]
	private void SerializeMultidimensionalArray(JsonWriter writer, Array values, JsonArrayContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x1368C78", Offset = "0x1368C78", Length = "0xA00")]
	[Token(Token = "0x600057F")]
	private void SerializeObject(JsonWriter writer, object value, JsonObjectContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x1367FF4", Offset = "0x1367FF4", Length = "0x168")]
	[Token(Token = "0x6000573")]
	private void SerializePrimitive(JsonWriter writer, object value, JsonPrimitiveContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x1369EB4", Offset = "0x1369EB4", Length = "0x80")]
	[Token(Token = "0x600057C")]
	private void SerializeString(JsonWriter writer, object value, JsonStringContract contract) { }

	[Address(RVA = "0x13677CC", Offset = "0x13677CC", Length = "0x688")]
	[NullableContext(2)]
	[Token(Token = "0x6000574")]
	private void SerializeValue(JsonWriter writer, object value, JsonContract valueContract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x136CC20", Offset = "0x136CC20", Length = "0x254")]
	[Token(Token = "0x6000594")]
	private bool ShouldSerialize(JsonWriter writer, JsonProperty property, object target) { }

	[Address(RVA = "0x136DABC", Offset = "0x136DABC", Length = "0xBC")]
	[NullableContext(2)]
	[Token(Token = "0x600058F")]
	private bool ShouldWriteDynamicProperty(object memberValue) { }

	[Address(RVA = "0x136B430", Offset = "0x136B430", Length = "0xE0")]
	[NullableContext(2)]
	[Token(Token = "0x6000577")]
	private bool ShouldWriteProperty(object memberValue, JsonObjectContract containerContract, JsonProperty property) { }

	[Address(RVA = "0x13672DC", Offset = "0x13672DC", Length = "0x274")]
	[NullableContext(2)]
	[Token(Token = "0x6000576")]
	private bool ShouldWriteReference(object value, JsonProperty property, JsonContract valueContract, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x136815C", Offset = "0x136815C", Length = "0x3C8")]
	[NullableContext(2)]
	[Token(Token = "0x6000590")]
	private bool ShouldWriteType(TypeNameHandling typeNameHandlingFlag, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x136BBC0", Offset = "0x136BBC0", Length = "0xFC")]
	[Token(Token = "0x600057B")]
	internal static bool TryConvertToString(object value, Type type, out string s) { }

	[Address(RVA = "0x136C0C4", Offset = "0x136C0C4", Length = "0x1E8")]
	[Token(Token = "0x6000581")]
	private void WriteObjectStart(JsonWriter writer, object value, JsonContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x1367550", Offset = "0x1367550", Length = "0x27C")]
	[Token(Token = "0x6000579")]
	private void WriteReference(JsonWriter writer, object value) { }

	[Address(RVA = "0x136D17C", Offset = "0x136D17C", Length = "0x24C")]
	[Token(Token = "0x6000583")]
	private void WriteReferenceIdProperty(JsonWriter writer, Type type, object value) { }

	[Address(RVA = "0x136D3D4", Offset = "0x136D3D4", Length = "0x364")]
	[Token(Token = "0x600058C")]
	private bool WriteStartArray(JsonWriter writer, object values, JsonArrayContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	[Address(RVA = "0x1368524", Offset = "0x1368524", Length = "0x280")]
	[Token(Token = "0x6000584")]
	private void WriteTypeProperty(JsonWriter writer, Type type) { }

}

