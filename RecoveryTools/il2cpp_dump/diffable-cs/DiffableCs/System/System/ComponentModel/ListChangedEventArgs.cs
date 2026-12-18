namespace System.ComponentModel;

[Token(Token = "0x2000130")]
public class ListChangedEventArgs : EventArgs
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004F3")]
	private readonly ListChangedType <ListChangedType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40004F4")]
	private readonly int <NewIndex>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004F5")]
	private readonly int <OldIndex>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004F6")]
	private readonly PropertyDescriptor <PropertyDescriptor>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700016F")]
	public ListChangedType ListChangedType
	{
		[Address(RVA = "0x1720A08", Offset = "0x1720A08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600072B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000170")]
	public int NewIndex
	{
		[Address(RVA = "0x1720A10", Offset = "0x1720A10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600072C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000171")]
	public int OldIndex
	{
		[Address(RVA = "0x1720A18", Offset = "0x1720A18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600072D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17208DC", Offset = "0x17208DC", Length = "0x8")]
	[Token(Token = "0x6000727")]
	public ListChangedEventArgs(ListChangedType listChangedType, int newIndex) { }

	[Address(RVA = "0x1720964", Offset = "0x1720964", Length = "0x30")]
	[Token(Token = "0x6000728")]
	public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, PropertyDescriptor propDesc) { }

	[Address(RVA = "0x1720994", Offset = "0x1720994", Length = "0x74")]
	[Token(Token = "0x6000729")]
	public ListChangedEventArgs(ListChangedType listChangedType, PropertyDescriptor propDesc) { }

	[Address(RVA = "0x17208E4", Offset = "0x17208E4", Length = "0x80")]
	[Token(Token = "0x600072A")]
	public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, int oldIndex) { }

	[Address(RVA = "0x1720A08", Offset = "0x1720A08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600072B")]
	public ListChangedType get_ListChangedType() { }

	[Address(RVA = "0x1720A10", Offset = "0x1720A10", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600072C")]
	public int get_NewIndex() { }

	[Address(RVA = "0x1720A18", Offset = "0x1720A18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600072D")]
	public int get_OldIndex() { }

}

