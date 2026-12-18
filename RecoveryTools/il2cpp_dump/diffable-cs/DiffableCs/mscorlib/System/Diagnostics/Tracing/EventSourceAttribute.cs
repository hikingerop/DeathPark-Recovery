namespace System.Diagnostics.Tracing;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x200056A")]
public sealed class EventSourceAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40016F1")]
	private string <Guid>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40016F2")]
	private string <Name>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000605")]
	public string Guid
	{
		[Address(RVA = "0x1244B38", Offset = "0x1244B38", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600284C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000606")]
	public string Name
	{
		[Address(RVA = "0x1244B40", Offset = "0x1244B40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600284D")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1244B48", Offset = "0x1244B48", Length = "0x8")]
	[Token(Token = "0x600284E")]
	public EventSourceAttribute() { }

	[Address(RVA = "0x1244B38", Offset = "0x1244B38", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600284C")]
	public void set_Guid(string value) { }

	[Address(RVA = "0x1244B40", Offset = "0x1244B40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600284D")]
	public void set_Name(string value) { }

}

