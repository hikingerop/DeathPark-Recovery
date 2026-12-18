namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True)]
[Token(Token = "0x2000139")]
public sealed class ProvidePropertyAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000518")]
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000519")]
	private readonly string <ReceiverTypeName>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700018B")]
	public string PropertyName
	{
		[Address(RVA = "0x1724CE4", Offset = "0x1724CE4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000795")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700018C")]
	public string ReceiverTypeName
	{
		[Address(RVA = "0x1724CEC", Offset = "0x1724CEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000796")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1724CE4", Offset = "0x1724CE4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000795")]
	public string get_PropertyName() { }

	[Address(RVA = "0x1724CEC", Offset = "0x1724CEC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000796")]
	public string get_ReceiverTypeName() { }

}

