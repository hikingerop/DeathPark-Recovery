namespace Unity.Collections;

[AttributeUsage(224)]
[Token(Token = "0x200001A")]
public class ExcludeFromBurstCompatTestingAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000055")]
	private string <Reason>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700000B")]
	public string Reason
	{
		[Address(RVA = "0x17A9570", Offset = "0x17A9570", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600003B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17A9578", Offset = "0x17A9578", Length = "0x28")]
	[Token(Token = "0x600003C")]
	public ExcludeFromBurstCompatTestingAttribute(string _reason) { }

	[Address(RVA = "0x17A9570", Offset = "0x17A9570", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600003B")]
	public void set_Reason(string value) { }

}

