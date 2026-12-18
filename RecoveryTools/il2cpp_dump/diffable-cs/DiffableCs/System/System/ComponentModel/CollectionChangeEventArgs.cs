namespace System.ComponentModel;

[Token(Token = "0x2000112")]
public class CollectionChangeEventArgs : EventArgs
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004C8")]
	private readonly CollectionChangeAction <Action>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004C9")]
	private readonly object <Element>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700014B")]
	public override CollectionChangeAction Action
	{
		[Address(RVA = "0x1715DA4", Offset = "0x1715DA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000677")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700014C")]
	public override object Element
	{
		[Address(RVA = "0x1715DAC", Offset = "0x1715DAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000678")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1715D30", Offset = "0x1715D30", Length = "0x74")]
	[Token(Token = "0x6000676")]
	public CollectionChangeEventArgs(CollectionChangeAction action, object element) { }

	[Address(RVA = "0x1715DA4", Offset = "0x1715DA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000677")]
	public override CollectionChangeAction get_Action() { }

	[Address(RVA = "0x1715DAC", Offset = "0x1715DAC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000678")]
	public override object get_Element() { }

}

