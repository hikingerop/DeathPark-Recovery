namespace System;

[Token(Token = "0x200010A")]
public sealed class CultureAwareComparer : StringComparer, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003A1")]
	private readonly CompareInfo _compareInfo; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003A2")]
	private CompareOptions _options; //Field offset: 0x18

	[Address(RVA = "0x12AD720", Offset = "0x12AD720", Length = "0x44")]
	[Token(Token = "0x60009B4")]
	internal CultureAwareComparer(CultureInfo culture, CompareOptions options) { }

	[Address(RVA = "0x12ADB38", Offset = "0x12ADB38", Length = "0xE0")]
	[Token(Token = "0x60009B5")]
	internal CultureAwareComparer(CompareInfo compareInfo, CompareOptions options) { }

	[Address(RVA = "0x12ADC18", Offset = "0x12ADC18", Length = "0x204")]
	[Token(Token = "0x60009B6")]
	private CultureAwareComparer(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12ADE1C", Offset = "0x12ADE1C", Length = "0x4C")]
	[Token(Token = "0x60009B7")]
	public virtual int Compare(string x, string y) { }

	[Address(RVA = "0x12ADE68", Offset = "0x12ADE68", Length = "0x54")]
	[Token(Token = "0x60009B8")]
	public virtual bool Equals(string x, string y) { }

	[Address(RVA = "0x12ADF2C", Offset = "0x12ADF2C", Length = "0x90")]
	[Token(Token = "0x60009BA")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12ADEBC", Offset = "0x12ADEBC", Length = "0x70")]
	[Token(Token = "0x60009B9")]
	public virtual int GetHashCode(string obj) { }

	[Address(RVA = "0x12ADFBC", Offset = "0x12ADFBC", Length = "0x34")]
	[Token(Token = "0x60009BB")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12ADFF0", Offset = "0x12ADFF0", Length = "0xEC")]
	[Token(Token = "0x60009BC")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

