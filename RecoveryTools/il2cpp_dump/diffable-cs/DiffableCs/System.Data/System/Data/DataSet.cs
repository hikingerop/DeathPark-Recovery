namespace System.Data;

[DefaultProperty("DataSetName")]
[Token(Token = "0x2000018")]
[ToolboxItem("Microsoft.VSDesigner.Data.VS.DataSetToolboxItem, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[XmlRoot("DataSet")]
[XmlSchemaProvider("GetDataSetSchema")]
public class DataSet : MarshalByValueComponent, IXmlSerializable, ISerializable
{
	[Token(Token = "0x4000047")]
	private static int s_objectTypeCount; //Field offset: 0x0
	[Token(Token = "0x4000049")]
	private static XmlSchemaComplexType s_schemaTypeForWSDL; //Field offset: 0x8
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000033")]
	private DataViewManager _defaultViewManager; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000034")]
	private readonly DataTableCollection _tableCollection; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000035")]
	private readonly DataRelationCollection _relationCollection; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000036")]
	internal PropertyCollection _extendedProperties; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000037")]
	private string _dataSetName; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000038")]
	private string _datasetPrefix; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000039")]
	internal string _namespaceURI; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400003A")]
	private bool _enforceConstraints; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x400003B")]
	private bool _caseSensitive; //Field offset: 0x59
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400003C")]
	private CultureInfo _culture; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400003D")]
	private bool _cultureUserSet; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x400003E")]
	internal bool _fInReadXml; //Field offset: 0x69
	[FieldOffset(Offset = "0x6A")]
	[Token(Token = "0x400003F")]
	internal bool _fInLoadDiffgram; //Field offset: 0x6A
	[FieldOffset(Offset = "0x6B")]
	[Token(Token = "0x4000040")]
	internal bool _fTopLevelTable; //Field offset: 0x6B
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000041")]
	internal bool _fInitInProgress; //Field offset: 0x6C
	[FieldOffset(Offset = "0x6D")]
	[Token(Token = "0x4000042")]
	internal bool _fEnableCascading; //Field offset: 0x6D
	[FieldOffset(Offset = "0x6E")]
	[Token(Token = "0x4000043")]
	internal bool _fIsSchemaLoading; //Field offset: 0x6E
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000044")]
	internal string _mainTableName; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000045")]
	private SerializationFormat _remotingFormat; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000046")]
	private object _defaultViewManagerLock; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000048")]
	private readonly int _objectID; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x400004A")]
	internal bool _useDataSetSchemaOnly; //Field offset: 0x8C
	[FieldOffset(Offset = "0x8D")]
	[Token(Token = "0x400004B")]
	internal bool _udtIsWrapped; //Field offset: 0x8D
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400004C")]
	private PropertyChangedEventHandler PropertyChanging; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400004D")]
	private MergeFailedEventHandler MergeFailed; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400004E")]
	private DataRowCreatedEventHandler DataRowCreated; //Field offset: 0xA0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400004F")]
	private DataSetClearEventhandler ClearFunctionCalled; //Field offset: 0xA8

	[DefaultValue(False)]
	[Token(Token = "0x1700003A")]
	public bool CaseSensitive
	{
		[Address(RVA = "0x145FD5C", Offset = "0x145FD5C", Length = "0x8")]
		[Token(Token = "0x60001D3")]
		 get { } //Length: 8
		[Address(RVA = "0x145FD64", Offset = "0x145FD64", Length = "0x2F0")]
		[Token(Token = "0x60001D4")]
		 set { } //Length: 752
	}

	[DefaultValue(null)]
	[Token(Token = "0x1700003C")]
	public string DataSetName
	{
		[Address(RVA = "0x1460B1C", Offset = "0x1460B1C", Length = "0x8")]
		[Token(Token = "0x60001D9")]
		 get { } //Length: 8
		[Address(RVA = "0x145CB38", Offset = "0x145CB38", Length = "0x148")]
		[Token(Token = "0x60001DA")]
		 set { } //Length: 328
	}

	[DefaultValue(True)]
	[Token(Token = "0x1700003B")]
	public bool EnforceConstraints
	{
		[Address(RVA = "0x1460438", Offset = "0x1460438", Length = "0x8")]
		[Token(Token = "0x60001D5")]
		 get { } //Length: 8
		[Address(RVA = "0x145FBEC", Offset = "0x145FBEC", Length = "0x170")]
		[Token(Token = "0x60001D6")]
		 set { } //Length: 368
	}

	[Browsable(False)]
	[Token(Token = "0x1700003F")]
	public PropertyCollection ExtendedProperties
	{
		[Address(RVA = "0x145FB5C", Offset = "0x145FB5C", Length = "0x64")]
		[Token(Token = "0x60001DF")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000040")]
	public CultureInfo Locale
	{
		[Address(RVA = "0x1461138", Offset = "0x1461138", Length = "0x8")]
		[Token(Token = "0x60001E0")]
		 get { } //Length: 8
		[Address(RVA = "0x1461140", Offset = "0x1461140", Length = "0x188")]
		[Token(Token = "0x60001E1")]
		 set { } //Length: 392
	}

	[Token(Token = "0x17000044")]
	internal string MainTableName
	{
		[Address(RVA = "0x14683C8", Offset = "0x14683C8", Length = "0x8")]
		[Token(Token = "0x6000212")]
		internal get { } //Length: 8
		[Address(RVA = "0x14683D0", Offset = "0x14683D0", Length = "0x8")]
		[Token(Token = "0x6000213")]
		internal set { } //Length: 8
	}

	[DefaultValue(null)]
	[Token(Token = "0x1700003D")]
	public string Namespace
	{
		[Address(RVA = "0x1460B9C", Offset = "0x1460B9C", Length = "0x8")]
		[Token(Token = "0x60001DB")]
		 get { } //Length: 8
		[Address(RVA = "0x1460BA4", Offset = "0x1460BA4", Length = "0x47C")]
		[Token(Token = "0x60001DC")]
		 set { } //Length: 1148
	}

	[Token(Token = "0x17000045")]
	internal int ObjectID
	{
		[Address(RVA = "0x14683D8", Offset = "0x14683D8", Length = "0x8")]
		[Token(Token = "0x6000214")]
		internal get { } //Length: 8
	}

	[DefaultValue(null)]
	[Token(Token = "0x1700003E")]
	public string Prefix
	{
		[Address(RVA = "0x1461020", Offset = "0x1461020", Length = "0x8")]
		[Token(Token = "0x60001DD")]
		 get { } //Length: 8
		[Address(RVA = "0x1461028", Offset = "0x1461028", Length = "0x110")]
		[Token(Token = "0x60001DE")]
		 set { } //Length: 272
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility::Content (2))]
	[Token(Token = "0x17000042")]
	public DataRelationCollection Relations
	{
		[Address(RVA = "0x1461E2C", Offset = "0x1461E2C", Length = "0x8")]
		[Token(Token = "0x60001E5")]
		 get { } //Length: 8
	}

	[DefaultValue(SerializationFormat::Xml (0))]
	[Token(Token = "0x17000038")]
	public SerializationFormat RemotingFormat
	{
		[Address(RVA = "0x145CC80", Offset = "0x145CC80", Length = "0x8")]
		[Token(Token = "0x60001C3")]
		 get { } //Length: 8
		[Address(RVA = "0x145CC88", Offset = "0x145CC88", Length = "0xA0")]
		[Token(Token = "0x60001C4")]
		 set { } //Length: 160
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x17000039")]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		[Address(RVA = "0x145CD28", Offset = "0x145CD28", Length = "0x8")]
		[Token(Token = "0x60001C5")]
		 get { } //Length: 8
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[Token(Token = "0x17000041")]
	public virtual ISite Site
	{
		[Address(RVA = "0x1461E24", Offset = "0x1461E24", Length = "0x8")]
		[Token(Token = "0x60001E4")]
		 get { } //Length: 8
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility::Content (2))]
	[Token(Token = "0x17000043")]
	public DataTableCollection Tables
	{
		[Address(RVA = "0x1461E34", Offset = "0x1461E34", Length = "0x8")]
		[Token(Token = "0x60001E6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x145C8D0", Offset = "0x145C8D0", Length = "0x240")]
	[Token(Token = "0x60001C1")]
	public DataSet() { }

	[Address(RVA = "0x145CB10", Offset = "0x145CB10", Length = "0x28")]
	[Token(Token = "0x60001C2")]
	public DataSet(string dataSetName) { }

	[Address(RVA = "0x145CD38", Offset = "0x145CD38", Length = "0x1F8")]
	[Token(Token = "0x60001C7")]
	protected DataSet(SerializationInfo info, StreamingContext context, bool ConstructSchema) { }

	[Address(RVA = "0x145CD30", Offset = "0x145CD30", Length = "0x8")]
	[Token(Token = "0x60001C6")]
	protected DataSet(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1461E3C", Offset = "0x1461E3C", Length = "0x1F4")]
	[Token(Token = "0x60001E7")]
	public void Clear() { }

	[Address(RVA = "0x1462058", Offset = "0x1462058", Length = "0xF40")]
	[Token(Token = "0x60001E8")]
	public override DataSet Clone() { }

	[Address(RVA = "0x145CF30", Offset = "0x145CF30", Length = "0x48")]
	[Token(Token = "0x60001CB")]
	internal void DeserializeDataSet(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat, SchemaSerializationMode schemaSerializationMode) { }

	[Address(RVA = "0x145E6B4", Offset = "0x145E6B4", Length = "0x1A0")]
	[Token(Token = "0x60001CD")]
	private void DeserializeDataSetData(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat) { }

	[Address(RVA = "0x145E854", Offset = "0x145E854", Length = "0x288")]
	[Token(Token = "0x60001CF")]
	private void DeserializeDataSetProperties(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x145E220", Offset = "0x145E220", Length = "0x494")]
	[Token(Token = "0x60001CC")]
	private void DeserializeDataSetSchema(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat, SchemaSerializationMode schemaSerializationMode) { }

	[Address(RVA = "0x145EADC", Offset = "0x145EADC", Length = "0x7D0")]
	[Token(Token = "0x60001D1")]
	private void DeserializeRelations(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1460440", Offset = "0x1460440", Length = "0x6D4")]
	[Token(Token = "0x60001D8")]
	internal void EnableConstraints() { }

	[Address(RVA = "0x145DF00", Offset = "0x145DF00", Length = "0x120")]
	[Token(Token = "0x60001E9")]
	internal int EstimatedXmlStringSize() { }

	[Address(RVA = "0x145FBC0", Offset = "0x145FBC0", Length = "0x2C")]
	[Token(Token = "0x60001D2")]
	internal void FailedEnableConstraints() { }

	[Address(RVA = "0x145FD5C", Offset = "0x145FD5C", Length = "0x8")]
	[Token(Token = "0x60001D3")]
	public bool get_CaseSensitive() { }

	[Address(RVA = "0x1460B1C", Offset = "0x1460B1C", Length = "0x8")]
	[Token(Token = "0x60001D9")]
	public string get_DataSetName() { }

	[Address(RVA = "0x1460438", Offset = "0x1460438", Length = "0x8")]
	[Token(Token = "0x60001D5")]
	public bool get_EnforceConstraints() { }

	[Address(RVA = "0x145FB5C", Offset = "0x145FB5C", Length = "0x64")]
	[Token(Token = "0x60001DF")]
	public PropertyCollection get_ExtendedProperties() { }

	[Address(RVA = "0x1461138", Offset = "0x1461138", Length = "0x8")]
	[Token(Token = "0x60001E0")]
	public CultureInfo get_Locale() { }

	[Address(RVA = "0x14683C8", Offset = "0x14683C8", Length = "0x8")]
	[Token(Token = "0x6000212")]
	internal string get_MainTableName() { }

	[Address(RVA = "0x1460B9C", Offset = "0x1460B9C", Length = "0x8")]
	[Token(Token = "0x60001DB")]
	public string get_Namespace() { }

	[Address(RVA = "0x14683D8", Offset = "0x14683D8", Length = "0x8")]
	[Token(Token = "0x6000214")]
	internal int get_ObjectID() { }

	[Address(RVA = "0x1461020", Offset = "0x1461020", Length = "0x8")]
	[Token(Token = "0x60001DD")]
	public string get_Prefix() { }

	[Address(RVA = "0x1461E2C", Offset = "0x1461E2C", Length = "0x8")]
	[Token(Token = "0x60001E5")]
	public DataRelationCollection get_Relations() { }

	[Address(RVA = "0x145CC80", Offset = "0x145CC80", Length = "0x8")]
	[Token(Token = "0x60001C3")]
	public SerializationFormat get_RemotingFormat() { }

	[Address(RVA = "0x145CD28", Offset = "0x145CD28", Length = "0x8")]
	[Token(Token = "0x60001C5")]
	public override SchemaSerializationMode get_SchemaSerializationMode() { }

	[Address(RVA = "0x1461E24", Offset = "0x1461E24", Length = "0x8")]
	[Token(Token = "0x60001E4")]
	public virtual ISite get_Site() { }

	[Address(RVA = "0x1461E34", Offset = "0x1461E34", Length = "0x8")]
	[Token(Token = "0x60001E6")]
	public DataTableCollection get_Tables() { }

	[Address(RVA = "0x1467D1C", Offset = "0x1467D1C", Length = "0x260")]
	[Token(Token = "0x600020E")]
	public static XmlSchemaComplexType GetDataSetSchema(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x145CF78", Offset = "0x145CF78", Length = "0x8")]
	[Token(Token = "0x60001C8")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1462F98", Offset = "0x1462F98", Length = "0x130")]
	[Token(Token = "0x60001EA")]
	internal string GetRemotingDiffGram(DataTable table) { }

	[Address(RVA = "0x145DD6C", Offset = "0x145DD6C", Length = "0x194")]
	[Token(Token = "0x60001EB")]
	internal string GetXmlSchemaForRemoting(DataTable table) { }

	[Address(RVA = "0x1463620", Offset = "0x1463620", Length = "0x37C")]
	[Token(Token = "0x60001F6")]
	internal void InferSchema(XmlDocument xdoc, String[] excludedNamespaces, XmlReadMode mode) { }

	[Address(RVA = "0x145D580", Offset = "0x145D580", Length = "0x4")]
	[Token(Token = "0x60001C9")]
	protected override void InitializeDerivedDataSet() { }

	[Address(RVA = "0x1465F38", Offset = "0x1465F38", Length = "0x2C0")]
	[Token(Token = "0x60001F7")]
	private bool IsEmpty() { }

	[Address(RVA = "0x1467144", Offset = "0x1467144", Length = "0x25C")]
	[Token(Token = "0x60001FD")]
	public void Merge(DataSet dataSet, bool preserveChanges, MissingSchemaAction missingSchemaAction) { }

	[Address(RVA = "0x14661F8", Offset = "0x14661F8", Length = "0x174")]
	[Token(Token = "0x60001FC")]
	public void Merge(DataSet dataSet) { }

	[Address(RVA = "0x146399C", Offset = "0x146399C", Length = "0x78")]
	[Token(Token = "0x60001EF")]
	private static void MoveToElement(XmlReader reader) { }

	[Address(RVA = "0x14634D0", Offset = "0x14634D0", Length = "0xB4")]
	[Token(Token = "0x60001EE")]
	internal bool MoveToElement(XmlReader reader, int depth) { }

	[Address(RVA = "0x1462030", Offset = "0x1462030", Length = "0x28")]
	[Token(Token = "0x6000202")]
	internal void OnClearFunctionCalled(DataTable table) { }

	[Address(RVA = "0x14674C4", Offset = "0x14674C4", Length = "0x28")]
	[Token(Token = "0x6000201")]
	internal void OnDataRowCreated(DataRow row) { }

	[Address(RVA = "0x14673C8", Offset = "0x14673C8", Length = "0x58")]
	[Token(Token = "0x60001FF")]
	internal void OnMergeFailed(MergeFailedEventArgs mfevent) { }

	[Address(RVA = "0x14673A0", Offset = "0x14673A0", Length = "0x28")]
	[Token(Token = "0x60001FE")]
	protected override void OnPropertyChanging(PropertyChangedEventArgs pcevent) { }

	[Address(RVA = "0x14674F0", Offset = "0x14674F0", Length = "0x24")]
	[Token(Token = "0x6000204")]
	internal void OnRemovedTable(DataTable table) { }

	[Address(RVA = "0x1467514", Offset = "0x1467514", Length = "0x4")]
	[Token(Token = "0x6000205")]
	protected override void OnRemoveRelation(DataRelation relation) { }

	[Address(RVA = "0x1467518", Offset = "0x1467518", Length = "0x10")]
	[Token(Token = "0x6000206")]
	internal void OnRemoveRelationHack(DataRelation relation) { }

	[Address(RVA = "0x14674EC", Offset = "0x14674EC", Length = "0x4")]
	[Token(Token = "0x6000203")]
	protected private override void OnRemoveTable(DataTable table) { }

	[Address(RVA = "0x1467420", Offset = "0x1467420", Length = "0xA4")]
	[Token(Token = "0x6000200")]
	internal void RaiseMergeFailed(DataTable table, string conflict, MissingSchemaAction missingSchemaAction) { }

	[Address(RVA = "0x1460B24", Offset = "0x1460B24", Length = "0x78")]
	[Token(Token = "0x6000207")]
	protected private void RaisePropertyChanging(string name) { }

	[Address(RVA = "0x1463584", Offset = "0x1463584", Length = "0x9C")]
	[Token(Token = "0x60001F0")]
	internal void ReadEndElement(XmlReader reader) { }

	[Address(RVA = "0x14630D0", Offset = "0x14630D0", Length = "0x158")]
	[Token(Token = "0x60001F2")]
	internal void ReadXDRSchema(XmlReader reader) { }

	[Address(RVA = "0x146636C", Offset = "0x146636C", Length = "0xDD8")]
	[Token(Token = "0x60001FA")]
	internal XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode, bool denyResolving) { }

	[Address(RVA = "0x145FB54", Offset = "0x145FB54", Length = "0x8")]
	[Token(Token = "0x60001F9")]
	public XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode) { }

	[Address(RVA = "0x1463C44", Offset = "0x1463C44", Length = "0x1088")]
	[Token(Token = "0x60001F5")]
	internal XmlReadMode ReadXml(XmlReader reader, bool denyResolving) { }

	[Address(RVA = "0x1463C3C", Offset = "0x1463C3C", Length = "0x8")]
	[Token(Token = "0x60001F4")]
	public XmlReadMode ReadXml(XmlReader reader) { }

	[Address(RVA = "0x1464D3C", Offset = "0x1464D3C", Length = "0x11FC")]
	[Token(Token = "0x60001F8")]
	private void ReadXmlDiffgram(XmlReader reader) { }

	[Address(RVA = "0x145F2AC", Offset = "0x145F2AC", Length = "0x8A8")]
	[Token(Token = "0x60001ED")]
	internal void ReadXmlSchema(XmlReader reader, bool denyResolving) { }

	[Address(RVA = "0x14630C8", Offset = "0x14630C8", Length = "0x8")]
	[Token(Token = "0x60001EC")]
	public void ReadXmlSchema(XmlReader reader) { }

	[Address(RVA = "0x1467A34", Offset = "0x1467A34", Length = "0x2E8")]
	[Token(Token = "0x600020D")]
	protected override void ReadXmlSerializable(XmlReader reader) { }

	[Address(RVA = "0x1463228", Offset = "0x1463228", Length = "0x2A8")]
	[Token(Token = "0x60001F1")]
	internal void ReadXSDSchema(XmlReader reader, bool denyResolving) { }

	[Address(RVA = "0x146778C", Offset = "0x146778C", Length = "0x2A8")]
	[Token(Token = "0x600020A")]
	public override void Reset() { }

	[Address(RVA = "0x1460B14", Offset = "0x1460B14", Length = "0x8")]
	[Token(Token = "0x60001D7")]
	internal void RestoreEnforceConstraints(bool value) { }

	[Address(RVA = "0x145CF80", Offset = "0x145CF80", Length = "0x600")]
	[Token(Token = "0x60001CA")]
	private void SerializeDataSet(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat) { }

	[Address(RVA = "0x145D584", Offset = "0x145D584", Length = "0x170")]
	[Token(Token = "0x60001CE")]
	private void SerializeDataSetProperties(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x145D6F4", Offset = "0x145D6F4", Length = "0x678")]
	[Token(Token = "0x60001D0")]
	private void SerializeRelations(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x145FD64", Offset = "0x145FD64", Length = "0x2F0")]
	[Token(Token = "0x60001D4")]
	public void set_CaseSensitive(bool value) { }

	[Address(RVA = "0x145CB38", Offset = "0x145CB38", Length = "0x148")]
	[Token(Token = "0x60001DA")]
	public void set_DataSetName(string value) { }

	[Address(RVA = "0x145FBEC", Offset = "0x145FBEC", Length = "0x170")]
	[Token(Token = "0x60001D6")]
	public void set_EnforceConstraints(bool value) { }

	[Address(RVA = "0x1461140", Offset = "0x1461140", Length = "0x188")]
	[Token(Token = "0x60001E1")]
	public void set_Locale(CultureInfo value) { }

	[Address(RVA = "0x14683D0", Offset = "0x14683D0", Length = "0x8")]
	[Token(Token = "0x6000213")]
	internal void set_MainTableName(string value) { }

	[Address(RVA = "0x1460BA4", Offset = "0x1460BA4", Length = "0x47C")]
	[Token(Token = "0x60001DC")]
	public void set_Namespace(string value) { }

	[Address(RVA = "0x1461028", Offset = "0x1461028", Length = "0x110")]
	[Token(Token = "0x60001DE")]
	public void set_Prefix(string value) { }

	[Address(RVA = "0x145CC88", Offset = "0x145CC88", Length = "0xA0")]
	[Token(Token = "0x60001C4")]
	public void set_RemotingFormat(SerializationFormat value) { }

	[Address(RVA = "0x14612C8", Offset = "0x14612C8", Length = "0x718")]
	[Token(Token = "0x60001E2")]
	internal void SetLocaleValue(CultureInfo value, bool userSet) { }

	[Address(RVA = "0x1461E1C", Offset = "0x1461E1C", Length = "0x8")]
	[Token(Token = "0x60001E3")]
	internal bool ShouldSerializeLocale() { }

	[Address(RVA = "0x1467F7C", Offset = "0x1467F7C", Length = "0x1C8")]
	[Token(Token = "0x600020F")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x1468144", Offset = "0x1468144", Length = "0x250")]
	[Token(Token = "0x6000210")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x1468394", Offset = "0x1468394", Length = "0x34")]
	[Token(Token = "0x6000211")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x1467528", Offset = "0x1467528", Length = "0x8")]
	[Token(Token = "0x6000208")]
	internal DataTable[] TopLevelTables() { }

	[Address(RVA = "0x1467530", Offset = "0x1467530", Length = "0x25C")]
	[Token(Token = "0x6000209")]
	internal DataTable[] TopLevelTables(bool forSchema) { }

	[Address(RVA = "0x1460054", Offset = "0x1460054", Length = "0x3E4")]
	[Token(Token = "0x600020B")]
	internal bool ValidateCaseConstraint() { }

	[Address(RVA = "0x14619E0", Offset = "0x14619E0", Length = "0x43C")]
	[Token(Token = "0x600020C")]
	internal bool ValidateLocaleConstraint() { }

	[Address(RVA = "0x145E020", Offset = "0x145E020", Length = "0x200")]
	[Token(Token = "0x60001FB")]
	public void WriteXml(XmlWriter writer, XmlWriteMode mode) { }

	[Address(RVA = "0x1463A14", Offset = "0x1463A14", Length = "0x228")]
	[Token(Token = "0x60001F3")]
	private void WriteXmlSchema(XmlWriter writer, SchemaFormat schemaFormat, Converter<Type, String> multipleTargetConverter) { }

}

