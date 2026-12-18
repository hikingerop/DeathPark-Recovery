namespace System.Data;

[Token(Token = "0x2000052")]
public class DataViewManager : MarshalByValueComponent
{
	[Token(Token = "0x4000197")]
	private static NotSupportedException s_notSupported; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000195")]
	private DataViewSettingCollection _dataViewSettingsCollection; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000196")]
	internal int _nViews; //Field offset: 0x28

	[DesignerSerializationVisibility(DesignerSerializationVisibility::Content (2))]
	[Token(Token = "0x170000D9")]
	public DataViewSettingCollection DataViewSettings
	{
		[Address(RVA = "0x1486914", Offset = "0x1486914", Length = "0x8")]
		[Token(Token = "0x6000513")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x148691C", Offset = "0x148691C", Length = "0x70")]
	[Token(Token = "0x6000514")]
	private static DataViewManager() { }

	[Address(RVA = "0x1486914", Offset = "0x1486914", Length = "0x8")]
	[Token(Token = "0x6000513")]
	public DataViewSettingCollection get_DataViewSettings() { }

}

