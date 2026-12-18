namespace System.Data;

[DefaultMember("Item")]
[Token(Token = "0x2000046")]
public class DataRowView : ICustomTypeDescriptor, INotifyPropertyChanged
{
	[Token(Token = "0x4000162")]
	private static readonly PropertyDescriptorCollection s_zeroPropertyDescriptorCollection; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400015F")]
	private readonly DataView _dataView; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000160")]
	private readonly DataRow _row; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000161")]
	private bool _delayBeginEdit; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000163")]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x28

	[Token(Token = "0x14000005")]
	public override event PropertyChangedEventHandler PropertyChanged
	{
		[Address(RVA = "0x14803AC", Offset = "0x14803AC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000496")]
		 add { } //Length: 156
		[Address(RVA = "0x1480448", Offset = "0x1480448", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000497")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x170000BF")]
	public DataView DataView
	{
		[Address(RVA = "0x14800F0", Offset = "0x14800F0", Length = "0x8")]
		[Token(Token = "0x600048B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C2")]
	public bool IsNew
	{
		[Address(RVA = "0x1480388", Offset = "0x1480388", Length = "0x24")]
		[Token(Token = "0x6000495")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170000C1")]
	public DataRow Row
	{
		[Address(RVA = "0x1480334", Offset = "0x1480334", Length = "0x8")]
		[Token(Token = "0x6000493")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C0")]
	private DataRowVersion RowVersionDefault
	{
		[Address(RVA = "0x14800F8", Offset = "0x14800F8", Length = "0x58")]
		[Token(Token = "0x600048C")]
		private get { } //Length: 88
	}

	[Address(RVA = "0x14806FC", Offset = "0x14806FC", Length = "0x74")]
	[Token(Token = "0x600049E")]
	private static DataRowView() { }

	[Address(RVA = "0x148009C", Offset = "0x148009C", Length = "0x2C")]
	[Token(Token = "0x6000488")]
	internal DataRowView(DataView dataView, DataRow row) { }

	[Address(RVA = "0x14803AC", Offset = "0x14803AC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000496")]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x147C23C", Offset = "0x147C23C", Length = "0x8")]
	[Token(Token = "0x6000492")]
	public DataView CreateChildView(DataRelation relation) { }

	[Address(RVA = "0x1480198", Offset = "0x1480198", Length = "0x19C")]
	[Token(Token = "0x6000491")]
	public DataView CreateChildView(DataRelation relation, bool followParent) { }

	[Address(RVA = "0x148033C", Offset = "0x148033C", Length = "0x4C")]
	[Token(Token = "0x6000494")]
	public override void EndEdit() { }

	[Address(RVA = "0x14800C8", Offset = "0x14800C8", Length = "0xC")]
	[Token(Token = "0x6000489")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x14800F0", Offset = "0x14800F0", Length = "0x8")]
	[Token(Token = "0x600048B")]
	public DataView get_DataView() { }

	[Address(RVA = "0x1480388", Offset = "0x1480388", Length = "0x24")]
	[Token(Token = "0x6000495")]
	public bool get_IsNew() { }

	[Address(RVA = "0x1480334", Offset = "0x1480334", Length = "0x8")]
	[Token(Token = "0x6000493")]
	public DataRow get_Row() { }

	[Address(RVA = "0x14800F8", Offset = "0x14800F8", Length = "0x58")]
	[Token(Token = "0x600048C")]
	private DataRowVersion get_RowVersionDefault() { }

	[Address(RVA = "0x14751A8", Offset = "0x14751A8", Length = "0x34")]
	[Token(Token = "0x600048F")]
	internal object GetColumnValue(DataColumn column) { }

	[Address(RVA = "0x14800D4", Offset = "0x14800D4", Length = "0x1C")]
	[Token(Token = "0x600048A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1480150", Offset = "0x1480150", Length = "0x24")]
	[Token(Token = "0x600048D")]
	internal int GetRecord() { }

	[Address(RVA = "0x1480174", Offset = "0x1480174", Length = "0x24")]
	[Token(Token = "0x600048E")]
	internal bool HasRecord() { }

	[Address(RVA = "0x14804E4", Offset = "0x14804E4", Length = "0x90")]
	[Token(Token = "0x6000498")]
	internal void RaisePropertyChangedEvent(string propName) { }

	[Address(RVA = "0x1480448", Offset = "0x1480448", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000497")]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x1475328", Offset = "0x1475328", Length = "0x8C")]
	[Token(Token = "0x6000490")]
	internal void SetColumnValue(DataColumn column, object value) { }

	[Address(RVA = "0x1480574", Offset = "0x1480574", Length = "0x58")]
	[Token(Token = "0x6000499")]
	private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

	[Address(RVA = "0x14805CC", Offset = "0x14805CC", Length = "0x8")]
	[Token(Token = "0x600049A")]
	private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

	[Address(RVA = "0x14805D4", Offset = "0x14805D4", Length = "0x9C")]
	[Token(Token = "0x600049B")]
	private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

	[Address(RVA = "0x1480670", Offset = "0x1480670", Length = "0x88")]
	[Token(Token = "0x600049C")]
	private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

	[Address(RVA = "0x14806F8", Offset = "0x14806F8", Length = "0x4")]
	[Token(Token = "0x600049D")]
	private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

}

