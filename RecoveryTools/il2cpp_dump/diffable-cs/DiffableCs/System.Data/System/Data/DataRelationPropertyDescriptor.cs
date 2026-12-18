namespace System.Data;

[Token(Token = "0x200003A")]
internal sealed class DataRelationPropertyDescriptor : PropertyDescriptor
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000133")]
	private readonly DataRelation <Relation>k__BackingField; //Field offset: 0x88

	[Token(Token = "0x170000AE")]
	public virtual Type ComponentType
	{
		[Address(RVA = "0x147C054", Offset = "0x147C054", Length = "0x60")]
		[Token(Token = "0x6000423")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170000AF")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x147C0B4", Offset = "0x147C0B4", Length = "0x8")]
		[Token(Token = "0x6000424")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000B0")]
	public virtual Type PropertyType
	{
		[Address(RVA = "0x147C0BC", Offset = "0x147C0BC", Length = "0x60")]
		[Token(Token = "0x6000425")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170000AD")]
	internal DataRelation Relation
	{
		[Address(RVA = "0x147C04C", Offset = "0x147C04C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000422")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x147C000", Offset = "0x147C000", Length = "0x4C")]
	[Token(Token = "0x6000421")]
	internal DataRelationPropertyDescriptor(DataRelation dataRelation) { }

	[Address(RVA = "0x147C1A8", Offset = "0x147C1A8", Length = "0x8")]
	[Token(Token = "0x6000428")]
	public virtual bool CanResetValue(object component) { }

	[Address(RVA = "0x147C11C", Offset = "0x147C11C", Length = "0x70")]
	[Token(Token = "0x6000426")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x147C054", Offset = "0x147C054", Length = "0x60")]
	[Token(Token = "0x6000423")]
	public virtual Type get_ComponentType() { }

	[Address(RVA = "0x147C0B4", Offset = "0x147C0B4", Length = "0x8")]
	[Token(Token = "0x6000424")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x147C0BC", Offset = "0x147C0BC", Length = "0x60")]
	[Token(Token = "0x6000425")]
	public virtual Type get_PropertyType() { }

	[Address(RVA = "0x147C04C", Offset = "0x147C04C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000422")]
	internal DataRelation get_Relation() { }

	[Address(RVA = "0x147C18C", Offset = "0x147C18C", Length = "0x1C")]
	[Token(Token = "0x6000427")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x147C1B0", Offset = "0x147C1B0", Length = "0x8C")]
	[Token(Token = "0x6000429")]
	public virtual object GetValue(object component) { }

	[Address(RVA = "0x147C244", Offset = "0x147C244", Length = "0x4")]
	[Token(Token = "0x600042A")]
	public virtual void ResetValue(object component) { }

	[Address(RVA = "0x147C248", Offset = "0x147C248", Length = "0x4")]
	[Token(Token = "0x600042B")]
	public virtual void SetValue(object component, object value) { }

	[Address(RVA = "0x147C24C", Offset = "0x147C24C", Length = "0x8")]
	[Token(Token = "0x600042C")]
	public virtual bool ShouldSerializeValue(object component) { }

}

