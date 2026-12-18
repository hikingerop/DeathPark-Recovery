namespace System.Xml.Serialization;

[Token(Token = "0x200011A")]
public class XmlReflectionImporter
{
	[CompilerGenerated]
	[Token(Token = "0x200011B")]
	private sealed class <>c
	{
		[Token(Token = "0x400064B")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400064C")]
		public static Comparison<XmlReflectionMember> <>9__28_0; //Field offset: 0x8

		[Address(RVA = "0x16720BC", Offset = "0x16720BC", Length = "0x5C")]
		[Token(Token = "0x6000CAB")]
		private static <>c() { }

		[Address(RVA = "0x1672118", Offset = "0x1672118", Length = "0x8")]
		[Token(Token = "0x6000CAC")]
		public <>c() { }

		[Address(RVA = "0x1672120", Offset = "0x1672120", Length = "0x4C")]
		[Token(Token = "0x6000CAD")]
		internal int <ImportClassMapping>b__28_0(XmlReflectionMember m1, XmlReflectionMember m2) { }

	}

	[Token(Token = "0x4000649")]
	private static readonly string errSimple; //Field offset: 0x0
	[Token(Token = "0x400064A")]
	private static readonly string errSimple2; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000642")]
	private string initialDefaultNamespace; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000643")]
	private XmlAttributeOverrides attributeOverrides; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000644")]
	private ArrayList includedTypes; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000645")]
	private ReflectionHelper helper; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000646")]
	private int arrayChoiceCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000647")]
	private ArrayList relatedMaps; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000648")]
	private bool allowPrivateTypes; //Field offset: 0x40

	[Address(RVA = "0x1672030", Offset = "0x1672030", Length = "0x8C")]
	[Token(Token = "0x6000CAA")]
	private static XmlReflectionImporter() { }

	[Address(RVA = "0x166B558", Offset = "0x166B558", Length = "0xF8")]
	[Token(Token = "0x6000C91")]
	public XmlReflectionImporter(XmlAttributeOverrides attributeOverrides, string defaultNamespace) { }

	[Address(RVA = "0x166E80C", Offset = "0x166E80C", Length = "0x40")]
	[Token(Token = "0x6000CA7")]
	private bool CanBeNull(TypeData type) { }

	[Address(RVA = "0x166F6C4", Offset = "0x166F6C4", Length = "0x8E0")]
	[Token(Token = "0x6000CA3")]
	private XmlTypeMapMember CreateMapMember(Type declaringType, XmlReflectionMember rmember, string defaultNamespace) { }

	[Address(RVA = "0x166E3F0", Offset = "0x166E3F0", Length = "0x41C")]
	[Token(Token = "0x6000C96")]
	private XmlTypeMapping CreateTypeMapping(TypeData typeData, XmlRootAttribute root, string defaultXmlType, string defaultNamespace) { }

	[Address(RVA = "0x16716A8", Offset = "0x16716A8", Length = "0x1C0")]
	[Token(Token = "0x6000CA9")]
	private object GetDefaultValue(TypeData typeData, object defaultValue) { }

	[Address(RVA = "0x166EA20", Offset = "0x166EA20", Length = "0xC44")]
	[Token(Token = "0x6000CA2")]
	private List<XmlReflectionMember> GetReflectionMembers(Type type) { }

	[Address(RVA = "0x166E900", Offset = "0x166E900", Length = "0x120")]
	[Token(Token = "0x6000C9A")]
	private string GetTypeNamespace(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	[Address(RVA = "0x1670288", Offset = "0x1670288", Length = "0x5E0")]
	[Token(Token = "0x6000CA5")]
	private XmlTypeMapElementInfoList ImportAnyElementInfo(string defaultNamespace, XmlReflectionMember rmember, XmlTypeMapMemberElement member, XmlAttributes atts) { }

	[Address(RVA = "0x166E870", Offset = "0x166E870", Length = "0x90")]
	[Token(Token = "0x6000C97")]
	private XmlTypeMapping ImportClassMapping(Type type, XmlRootAttribute root, string defaultNamespace, bool isBaseType = false) { }

	[Address(RVA = "0x166BC5C", Offset = "0x166BC5C", Length = "0x120C")]
	[Token(Token = "0x6000C98")]
	private XmlTypeMapping ImportClassMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace, bool isBaseType = false) { }

	[Address(RVA = "0x1670868", Offset = "0x1670868", Length = "0xE40")]
	[Token(Token = "0x6000CA4")]
	private XmlTypeMapElementInfoList ImportElementInfo(Type cls, string defaultName, string defaultNamespace, Type defaultType, XmlTypeMapMemberElement member, XmlAttributes atts) { }

	[Address(RVA = "0x166DD00", Offset = "0x166DD00", Length = "0x5DC")]
	[Token(Token = "0x6000C9F")]
	private XmlTypeMapping ImportEnumMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	[Address(RVA = "0x1670088", Offset = "0x1670088", Length = "0x124")]
	[Token(Token = "0x6000CA1")]
	private void ImportIncludedTypes(Type type, string defaultNamespace) { }

	[Address(RVA = "0x16701AC", Offset = "0x16701AC", Length = "0xA0")]
	[Token(Token = "0x6000C9B")]
	private XmlTypeMapping ImportListMapping(Type type, XmlRootAttribute root, string defaultNamespace, XmlAttributes atts, int nestingLevel) { }

	[Address(RVA = "0x166CE68", Offset = "0x166CE68", Length = "0xC54")]
	[Token(Token = "0x6000C9C")]
	private XmlTypeMapping ImportListMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace, XmlAttributes atts, int nestingLevel) { }

	[Address(RVA = "0x166DC4C", Offset = "0x166DC4C", Length = "0xB4")]
	[Token(Token = "0x6000C9E")]
	private XmlTypeMapping ImportPrimitiveMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	[Address(RVA = "0x1671868", Offset = "0x1671868", Length = "0x334")]
	[Token(Token = "0x6000CA6")]
	private void ImportTextElementInfo(XmlTypeMapElementInfoList list, Type defaultType, XmlTypeMapMemberElement member, XmlAttributes atts, string defaultNamespace) { }

	[Address(RVA = "0x166B810", Offset = "0x166B810", Length = "0xC")]
	[Token(Token = "0x6000C93")]
	public XmlTypeMapping ImportTypeMapping(Type type, string defaultNamespace) { }

	[Address(RVA = "0x166B650", Offset = "0x166B650", Length = "0xC")]
	[Token(Token = "0x6000C92")]
	public XmlTypeMapping ImportTypeMapping(Type type) { }

	[Address(RVA = "0x166B81C", Offset = "0x166B81C", Length = "0x440")]
	[Token(Token = "0x6000C95")]
	private XmlTypeMapping ImportTypeMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	[Address(RVA = "0x166B65C", Offset = "0x166B65C", Length = "0x1B4")]
	[Token(Token = "0x6000C94")]
	public XmlTypeMapping ImportTypeMapping(Type type, XmlRootAttribute root, string defaultNamespace) { }

	[Address(RVA = "0x166DABC", Offset = "0x166DABC", Length = "0x190")]
	[Token(Token = "0x6000C9D")]
	private XmlTypeMapping ImportXmlNodeMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	[Address(RVA = "0x166E2DC", Offset = "0x166E2DC", Length = "0x114")]
	[Token(Token = "0x6000CA0")]
	private XmlTypeMapping ImportXmlSerializableMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace) { }

	[Address(RVA = "0x1671B9C", Offset = "0x1671B9C", Length = "0x494")]
	[Token(Token = "0x6000CA8")]
	public void IncludeType(Type type) { }

	[Address(RVA = "0x166FFA4", Offset = "0x166FFA4", Length = "0xE4")]
	[Token(Token = "0x6000C99")]
	private void RegisterDerivedMap(XmlTypeMapping map, XmlTypeMapping derivedMap) { }

}

