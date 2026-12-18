namespace System.ComponentModel;

[Token(Token = "0x2000156")]
public class EnumConverter : TypeConverter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400052B")]
	private StandardValuesCollection values; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400052C")]
	private Type type; //Field offset: 0x18

	[Token(Token = "0x1700019C")]
	protected override IComparer Comparer
	{
		[Address(RVA = "0x17295CC", Offset = "0x17295CC", Length = "0x58")]
		[Token(Token = "0x600080B")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700019A")]
	protected Type EnumType
	{
		[Address(RVA = "0x17293D8", Offset = "0x17293D8", Length = "0x8")]
		[Token(Token = "0x6000806")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700019B")]
	protected StandardValuesCollection Values
	{
		[Address(RVA = "0x17293E0", Offset = "0x17293E0", Length = "0x8")]
		[Token(Token = "0x6000807")]
		 get { } //Length: 8
		[Address(RVA = "0x17293E8", Offset = "0x17293E8", Length = "0x8")]
		[Token(Token = "0x6000808")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17293B0", Offset = "0x17293B0", Length = "0x28")]
	[Token(Token = "0x6000805")]
	public EnumConverter(Type type) { }

	[Address(RVA = "0x17293F0", Offset = "0x17293F0", Length = "0xE4")]
	[Token(Token = "0x6000809")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x17294D4", Offset = "0x17294D4", Length = "0xF8")]
	[Token(Token = "0x600080A")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x1729624", Offset = "0x1729624", Length = "0x4CC")]
	[Token(Token = "0x600080C")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x1729AF0", Offset = "0x1729AF0", Length = "0xCB0")]
	[Token(Token = "0x600080D")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x17295CC", Offset = "0x17295CC", Length = "0x58")]
	[Token(Token = "0x600080B")]
	protected override IComparer get_Comparer() { }

	[Address(RVA = "0x17293D8", Offset = "0x17293D8", Length = "0x8")]
	[Token(Token = "0x6000806")]
	protected Type get_EnumType() { }

	[Address(RVA = "0x17293E0", Offset = "0x17293E0", Length = "0x8")]
	[Token(Token = "0x6000807")]
	protected StandardValuesCollection get_Values() { }

	[Address(RVA = "0x172A7A0", Offset = "0x172A7A0", Length = "0x3D4")]
	[Token(Token = "0x600080E")]
	public virtual StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	[Address(RVA = "0x172AB74", Offset = "0x172AB74", Length = "0x94")]
	[Token(Token = "0x600080F")]
	public virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	[Address(RVA = "0x172AC08", Offset = "0x172AC08", Length = "0x8")]
	[Token(Token = "0x6000810")]
	public virtual bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

	[Address(RVA = "0x172AC10", Offset = "0x172AC10", Length = "0x44")]
	[Token(Token = "0x6000811")]
	public virtual bool IsValid(ITypeDescriptorContext context, object value) { }

	[Address(RVA = "0x17293E8", Offset = "0x17293E8", Length = "0x8")]
	[Token(Token = "0x6000808")]
	protected void set_Values(StandardValuesCollection value) { }

}

