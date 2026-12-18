namespace System.Xml.Serialization;

[Token(Token = "0x200012E")]
internal class XmlSerializationWriterInterpreter : XmlSerializationWriter
{
	[Token(Token = "0x200012F")]
	private class CallbackInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000696")]
		private XmlSerializationWriterInterpreter _swi; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000697")]
		private XmlTypeMapping _typeMap; //Field offset: 0x18

		[Address(RVA = "0x167F518", Offset = "0x167F518", Length = "0x2C")]
		[Token(Token = "0x6000D86")]
		public CallbackInfo(XmlSerializationWriterInterpreter swi, XmlTypeMapping typeMap) { }

		[Address(RVA = "0x16855C0", Offset = "0x16855C0", Length = "0x50")]
		[Token(Token = "0x6000D88")]
		internal void WriteEnum(object ob) { }

		[Address(RVA = "0x1685570", Offset = "0x1685570", Length = "0x50")]
		[Token(Token = "0x6000D87")]
		internal void WriteObject(object ob) { }

	}

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000694")]
	private XmlMapping _typeMap; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000695")]
	private SerializationFormat _format; //Field offset: 0x50

	[Address(RVA = "0x167F110", Offset = "0x167F110", Length = "0x38")]
	[Token(Token = "0x6000D6D")]
	public XmlSerializationWriterInterpreter(XmlMapping typeMap) { }

	[Address(RVA = "0x168514C", Offset = "0x168514C", Length = "0xA8")]
	[Token(Token = "0x6000D85")]
	private string GetEnumXmlValue(XmlTypeMapping typeMap, object ob) { }

	[Address(RVA = "0x16842C0", Offset = "0x16842C0", Length = "0x110")]
	[Token(Token = "0x6000D80")]
	private int GetListCount(TypeData listType, object ob) { }

	[Address(RVA = "0x16817E0", Offset = "0x16817E0", Length = "0xCC")]
	[Token(Token = "0x6000D78")]
	private object GetMemberValue(XmlTypeMapMember member, object ob, bool isValueList) { }

	[Address(RVA = "0x1681C8C", Offset = "0x1681C8C", Length = "0x23C")]
	[Token(Token = "0x6000D84")]
	private string GetStringValue(XmlTypeMapping typeMap, TypeData type, object value) { }

	[Address(RVA = "0x167FE00", Offset = "0x167FE00", Length = "0x2B8")]
	[Token(Token = "0x6000D7B")]
	internal static object ImplicitConvert(object obj, Type type) { }

	[Address(RVA = "0x167F148", Offset = "0x167F148", Length = "0x3D0")]
	[Token(Token = "0x6000D6E")]
	protected virtual void InitCallbacks() { }

	[Address(RVA = "0x16815C0", Offset = "0x16815C0", Length = "0x220")]
	[Token(Token = "0x6000D79")]
	private bool MemberHasValue(XmlTypeMapMember member, object ob, bool isValueList) { }

	[Address(RVA = "0x1682C64", Offset = "0x1682C64", Length = "0x5E0")]
	[Token(Token = "0x6000D81")]
	private void WriteAnyElementContent(XmlTypeMapMemberAnyElement member, object memberValue) { }

	[Address(RVA = "0x168074C", Offset = "0x168074C", Length = "0x6C8")]
	[Token(Token = "0x6000D76")]
	private void WriteAttributeMembers(ClassMap map, object ob, bool isValueList) { }

	[Address(RVA = "0x1680EB8", Offset = "0x1680EB8", Length = "0x708")]
	[Token(Token = "0x6000D77")]
	private void WriteElementMembers(ClassMap map, object ob, bool isValueList) { }

	[Address(RVA = "0x168511C", Offset = "0x168511C", Length = "0x30")]
	[Token(Token = "0x6000D83")]
	protected override void WriteEnumElement(XmlTypeMapping typeMap, object ob, string element, string namesp) { }

	[Address(RVA = "0x16824BC", Offset = "0x16824BC", Length = "0x7A8")]
	[Token(Token = "0x6000D7F")]
	private void WriteListContent(object container, TypeData listType, ListMap map, object ob, StringBuilder targetString) { }

	[Address(RVA = "0x16840E4", Offset = "0x16840E4", Length = "0x1DC")]
	[Token(Token = "0x6000D7E")]
	protected override void WriteListElement(XmlTypeMapping typeMap, object ob, string element, string namesp) { }

	[Address(RVA = "0x1681F2C", Offset = "0x1681F2C", Length = "0x590")]
	[Token(Token = "0x6000D7A")]
	private void WriteMemberElement(XmlTypeMapElementInfo elem, object memberValue) { }

	[Address(RVA = "0x1680430", Offset = "0x1680430", Length = "0x40")]
	[Token(Token = "0x6000D75")]
	private void WriteMembers(ClassMap map, object ob, bool isValueList) { }

	[Address(RVA = "0x1680240", Offset = "0x1680240", Length = "0x1F0")]
	[Token(Token = "0x6000D71")]
	protected override void WriteMessage(XmlMembersMapping membersMap, Object[] parameters) { }

	[Address(RVA = "0x167F750", Offset = "0x167F750", Length = "0x6B0")]
	[Token(Token = "0x6000D70")]
	protected override void WriteObject(XmlTypeMapping typeMap, object ob, string element, string namesp, bool isNullable, bool needType, bool writeWrappingElem) { }

	[Address(RVA = "0x1680470", Offset = "0x1680470", Length = "0x128")]
	[Token(Token = "0x6000D72")]
	protected override void WriteObjectElement(XmlTypeMapping typeMap, object ob, string element, string namesp) { }

	[Address(RVA = "0x16806A8", Offset = "0x16806A8", Length = "0xA4")]
	[Token(Token = "0x6000D73")]
	protected override void WriteObjectElementAttributes(XmlTypeMapping typeMap, object ob) { }

	[Address(RVA = "0x1680E14", Offset = "0x1680E14", Length = "0xA4")]
	[Token(Token = "0x6000D74")]
	protected override void WriteObjectElementElements(XmlTypeMapping typeMap, object ob) { }

	[Address(RVA = "0x16850E0", Offset = "0x16850E0", Length = "0x3C")]
	[Token(Token = "0x6000D82")]
	protected override void WritePrimitiveElement(XmlTypeMapping typeMap, object ob, string element, string namesp) { }

	[Address(RVA = "0x1683E2C", Offset = "0x1683E2C", Length = "0x2B8")]
	[Token(Token = "0x6000D7D")]
	private void WritePrimitiveValueEncoded(object memberValue, string name, string ns, XmlQualifiedName xsiType, XmlTypeMapping mappedType, TypeData typeData, bool wrapped, bool isNullable) { }

	[Address(RVA = "0x1683B0C", Offset = "0x1683B0C", Length = "0x28C")]
	[Token(Token = "0x6000D7C")]
	private void WritePrimitiveValueLiteral(object memberValue, string name, string ns, XmlTypeMapping mappedType, TypeData typeData, bool wrapped, bool isNullable) { }

	[Address(RVA = "0x167F544", Offset = "0x167F544", Length = "0x20C")]
	[Token(Token = "0x6000D6F")]
	public void WriteRoot(object ob) { }

}

