namespace System.Data;

[Token(Token = "0x2000032")]
internal sealed class DataColumnPropertyDescriptor : PropertyDescriptor
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400010C")]
	private readonly DataColumn <Column>k__BackingField; //Field offset: 0x88

	[Token(Token = "0x17000088")]
	public virtual AttributeCollection Attributes
	{
		[Address(RVA = "0x1474DA8", Offset = "0x1474DA8", Length = "0x1B0")]
		[Token(Token = "0x60003A3")]
		 get { } //Length: 432
	}

	[Token(Token = "0x17000089")]
	internal DataColumn Column
	{
		[Address(RVA = "0x1474F58", Offset = "0x1474F58", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003A4")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700008A")]
	public virtual Type ComponentType
	{
		[Address(RVA = "0x1474F60", Offset = "0x1474F60", Length = "0x60")]
		[Token(Token = "0x60003A5")]
		 get { } //Length: 96
	}

	[Token(Token = "0x1700008B")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x1474FC0", Offset = "0x1474FC0", Length = "0x18")]
		[Token(Token = "0x60003A6")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700008C")]
	public virtual Type PropertyType
	{
		[Address(RVA = "0x1474FD8", Offset = "0x1474FD8", Length = "0x18")]
		[Token(Token = "0x60003A7")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1474D70", Offset = "0x1474D70", Length = "0x38")]
	[Token(Token = "0x60003A2")]
	internal DataColumnPropertyDescriptor(DataColumn dataColumn) { }

	[Address(RVA = "0x147507C", Offset = "0x147507C", Length = "0x12C")]
	[Token(Token = "0x60003AA")]
	public virtual bool CanResetValue(object component) { }

	[Address(RVA = "0x1474FF0", Offset = "0x1474FF0", Length = "0x70")]
	[Token(Token = "0x60003A8")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1474DA8", Offset = "0x1474DA8", Length = "0x1B0")]
	[Token(Token = "0x60003A3")]
	public virtual AttributeCollection get_Attributes() { }

	[Address(RVA = "0x1474F58", Offset = "0x1474F58", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003A4")]
	internal DataColumn get_Column() { }

	[Address(RVA = "0x1474F60", Offset = "0x1474F60", Length = "0x60")]
	[Token(Token = "0x60003A5")]
	public virtual Type get_ComponentType() { }

	[Address(RVA = "0x1474FC0", Offset = "0x1474FC0", Length = "0x18")]
	[Token(Token = "0x60003A6")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x1474FD8", Offset = "0x1474FD8", Length = "0x18")]
	[Token(Token = "0x60003A7")]
	public virtual Type get_PropertyType() { }

	[Address(RVA = "0x1475060", Offset = "0x1475060", Length = "0x1C")]
	[Token(Token = "0x60003A9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14751DC", Offset = "0x14751DC", Length = "0x88")]
	[Token(Token = "0x60003AB")]
	public virtual object GetValue(object component) { }

	[Address(RVA = "0x1475264", Offset = "0x1475264", Length = "0xC4")]
	[Token(Token = "0x60003AC")]
	public virtual void ResetValue(object component) { }

	[Address(RVA = "0x14753B4", Offset = "0x14753B4", Length = "0xE0")]
	[Token(Token = "0x60003AD")]
	public virtual void SetValue(object component, object value) { }

	[Address(RVA = "0x1475494", Offset = "0x1475494", Length = "0x8")]
	[Token(Token = "0x60003AE")]
	public virtual bool ShouldSerializeValue(object component) { }

}

