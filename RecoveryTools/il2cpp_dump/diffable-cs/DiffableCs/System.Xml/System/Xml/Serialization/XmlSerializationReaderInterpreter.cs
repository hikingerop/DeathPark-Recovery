namespace System.Xml.Serialization;

[Token(Token = "0x2000128")]
internal class XmlSerializationReaderInterpreter : XmlSerializationReader
{
	[Token(Token = "0x2000129")]
	private class FixupCallbackInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000683")]
		private XmlSerializationReaderInterpreter _sri; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000684")]
		private ClassMap _map; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000685")]
		private bool _isValueList; //Field offset: 0x20

		[Address(RVA = "0x167ADEC", Offset = "0x167ADEC", Length = "0x3C")]
		[Token(Token = "0x6000D34")]
		public FixupCallbackInfo(XmlSerializationReaderInterpreter sri, ClassMap map, bool isValueList) { }

		[Address(RVA = "0x167BEA8", Offset = "0x167BEA8", Length = "0x24")]
		[Token(Token = "0x6000D35")]
		public void FixupMembers(object fixup) { }

	}

	[Token(Token = "0x200012A")]
	private class ReaderCallbackInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000686")]
		private XmlSerializationReaderInterpreter _sri; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000687")]
		private XmlTypeMapping _typeMap; //Field offset: 0x18

		[Address(RVA = "0x1676DDC", Offset = "0x1676DDC", Length = "0x2C")]
		[Token(Token = "0x6000D36")]
		public ReaderCallbackInfo(XmlSerializationReaderInterpreter sri, XmlTypeMapping typeMap) { }

		[Address(RVA = "0x167BECC", Offset = "0x167BECC", Length = "0x2C")]
		[Token(Token = "0x6000D37")]
		internal object ReadObject() { }

	}

	[Token(Token = "0x4000681")]
	private static readonly XmlQualifiedName AnyType; //Field offset: 0x0
	[Token(Token = "0x4000682")]
	private static readonly Object[] empty_array; //Field offset: 0x8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400067F")]
	private XmlMapping _typeMap; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000680")]
	private SerializationFormat _format; //Field offset: 0xD8

	[Address(RVA = "0x167BDCC", Offset = "0x167BDCC", Length = "0xDC")]
	[Token(Token = "0x6000D33")]
	private static XmlSerializationReaderInterpreter() { }

	[Address(RVA = "0x1676A18", Offset = "0x1676A18", Length = "0x38")]
	[Token(Token = "0x6000D0D")]
	public XmlSerializationReaderInterpreter(XmlMapping typeMap) { }

	[Address(RVA = "0x167A8E4", Offset = "0x167A8E4", Length = "0x2D4")]
	[Token(Token = "0x6000D26")]
	private void AddListValue(TypeData listType, ref object list, int index, object value, bool canCreateInstance) { }

	[Address(RVA = "0x167B9C8", Offset = "0x167B9C8", Length = "0x404")]
	[Token(Token = "0x6000D2C")]
	private void CopyEnumerableList(object source, object dest) { }

	[Address(RVA = "0x167757C", Offset = "0x167757C", Length = "0x64")]
	[Token(Token = "0x6000D28")]
	private object CreateInstance(Type type) { }

	[Address(RVA = "0x167A4B0", Offset = "0x167A4B0", Length = "0x8")]
	[Token(Token = "0x6000D27")]
	private static object CreateInstance(Type type, bool nonPublic) { }

	[Address(RVA = "0x167AE28", Offset = "0x167AE28", Length = "0x9C")]
	[Token(Token = "0x6000D29")]
	private object CreateList(Type listType) { }

	[Address(RVA = "0x167B9B8", Offset = "0x167B9B8", Length = "0x10")]
	[Token(Token = "0x6000D2B")]
	private void FillList(object list, object items) { }

	[Address(RVA = "0x167B120", Offset = "0x167B120", Length = "0x3C8")]
	[Token(Token = "0x6000D1A")]
	internal void FixupMembers(ClassMap map, object obfixup, bool isValueList) { }

	[Address(RVA = "0x167B880", Offset = "0x167B880", Length = "0x138")]
	[Token(Token = "0x6000D31")]
	private object GetEnumValue(XmlTypeMapping typeMap, string val) { }

	[Address(RVA = "0x167A814", Offset = "0x167A814", Length = "0xD0")]
	[Token(Token = "0x6000D20")]
	private object GetMemberValue(XmlTypeMapMember member, object ob, bool isValueList) { }

	[Address(RVA = "0x167A560", Offset = "0x167A560", Length = "0x128")]
	[Token(Token = "0x6000D23")]
	private object GetValueFromXmlString(string value, TypeData typeData, XmlTypeMapping typeMap) { }

	[Address(RVA = "0x1676A50", Offset = "0x1676A50", Length = "0x38C")]
	[Token(Token = "0x6000D0E")]
	protected virtual void InitCallbacks() { }

	[Address(RVA = "0x167AD60", Offset = "0x167AD60", Length = "0x8C")]
	[Token(Token = "0x6000D2A")]
	private object InitializeList(TypeData listType) { }

	[Address(RVA = "0x1676E08", Offset = "0x1676E08", Length = "0x4")]
	[Token(Token = "0x6000D0F")]
	protected virtual void InitIDs() { }

	[Address(RVA = "0x167ACFC", Offset = "0x167ACFC", Length = "0x64")]
	[Token(Token = "0x6000D1D")]
	private bool IsReadOnly(XmlTypeMapMember member, TypeData memType, object ob, bool isValueList) { }

	[Address(RVA = "0x167B4E8", Offset = "0x167B4E8", Length = "0x34")]
	[Token(Token = "0x6000D1B")]
	protected override void ProcessUnknownAttribute(object target) { }

	[Address(RVA = "0x167B51C", Offset = "0x167B51C", Length = "0x34")]
	[Token(Token = "0x6000D1C")]
	protected override void ProcessUnknownElement(object target) { }

	[Address(RVA = "0x1677680", Offset = "0x1677680", Length = "0x3F0")]
	[Token(Token = "0x6000D17")]
	private void ReadAttributeMembers(ClassMap map, object ob, bool isValueList) { }

	[Address(RVA = "0x167A1FC", Offset = "0x167A1FC", Length = "0x2B4")]
	[Token(Token = "0x6000D15")]
	protected override object ReadClassInstance(XmlTypeMapping typeMap, bool isNullable, bool checkType) { }

	[Address(RVA = "0x167A4B8", Offset = "0x167A4B8", Length = "0xA8")]
	[Token(Token = "0x6000D16")]
	protected override void ReadClassInstanceMembers(XmlTypeMapping typeMap, object ob) { }

	[Address(RVA = "0x1676FEC", Offset = "0x1676FEC", Length = "0x104")]
	[Token(Token = "0x6000D11")]
	private object ReadEncodedObject(XmlTypeMapping typeMap) { }

	[Address(RVA = "0x1679FFC", Offset = "0x1679FFC", Length = "0x6C")]
	[Token(Token = "0x6000D30")]
	private object ReadEnumElement(XmlTypeMapping typeMap, bool isNullable) { }

	[Address(RVA = "0x1679BA4", Offset = "0x1679BA4", Length = "0x3A0")]
	[Token(Token = "0x6000D24")]
	private object ReadListElement(XmlTypeMapping typeMap, bool isNullable, object list, bool canCreateInstance) { }

	[Address(RVA = "0x167B65C", Offset = "0x167B65C", Length = "0x224")]
	[Token(Token = "0x6000D25")]
	private object ReadListString(XmlTypeMapping typeMap, string values) { }

	[Address(RVA = "0x1677A70", Offset = "0x1677A70", Length = "0x2024")]
	[Token(Token = "0x6000D18")]
	private void ReadMembers(ClassMap map, object ob, bool isValueList, bool readBySoapOrder) { }

	[Address(RVA = "0x16770F0", Offset = "0x16770F0", Length = "0x48C")]
	[Token(Token = "0x6000D12")]
	protected override object ReadMessage(XmlMembersMapping typeMap) { }

	[Address(RVA = "0x1679AAC", Offset = "0x1679AAC", Length = "0xF8")]
	[Token(Token = "0x6000D14")]
	protected override object ReadObject(XmlTypeMapping typeMap, bool isNullable, bool checkType) { }

	[Address(RVA = "0x167AEC4", Offset = "0x167AEC4", Length = "0x1A8")]
	[Token(Token = "0x6000D21")]
	private object ReadObjectElement(XmlTypeMapElementInfo elem) { }

	[Address(RVA = "0x1679F44", Offset = "0x1679F44", Length = "0xB8")]
	[Token(Token = "0x6000D2F")]
	private object ReadPrimitiveElement(XmlTypeMapping typeMap, bool isNullable) { }

	[Address(RVA = "0x167B550", Offset = "0x167B550", Length = "0x10C")]
	[Token(Token = "0x6000D22")]
	private object ReadPrimitiveValue(XmlTypeMapElementInfo elem) { }

	[Address(RVA = "0x1676E0C", Offset = "0x1676E0C", Length = "0x108")]
	[Token(Token = "0x6000D10")]
	public object ReadRoot() { }

	[Address(RVA = "0x1676F14", Offset = "0x1676F14", Length = "0xD8")]
	[Token(Token = "0x6000D13")]
	private object ReadRoot(XmlTypeMapping rootMap) { }

	[Address(RVA = "0x167B06C", Offset = "0x167B06C", Length = "0xB4")]
	[Token(Token = "0x6000D2E")]
	private object ReadXmlNode(TypeData type, bool wrapped) { }

	[Address(RVA = "0x1679A94", Offset = "0x1679A94", Length = "0x18")]
	[Token(Token = "0x6000D2D")]
	private object ReadXmlNodeElement(XmlTypeMapping typeMap, bool isNullable) { }

	[Address(RVA = "0x167A068", Offset = "0x167A068", Length = "0x194")]
	[Token(Token = "0x6000D32")]
	private object ReadXmlSerializableElement(XmlTypeMapping typeMap, bool isNullable) { }

	[Address(RVA = "0x167ABB8", Offset = "0x167ABB8", Length = "0x144")]
	[Token(Token = "0x6000D19")]
	private void SetListMembersDefaults(ClassMap map, object ob, bool isValueList) { }

	[Address(RVA = "0x167A688", Offset = "0x167A688", Length = "0x18C")]
	[Token(Token = "0x6000D1E")]
	private void SetMemberValue(XmlTypeMapMember member, object ob, object value, bool isValueList) { }

	[Address(RVA = "0x16775E0", Offset = "0x16775E0", Length = "0xA0")]
	[Token(Token = "0x6000D1F")]
	private void SetMemberValueFromAttr(XmlTypeMapMember member, object ob, object value, bool isValueList) { }

}

