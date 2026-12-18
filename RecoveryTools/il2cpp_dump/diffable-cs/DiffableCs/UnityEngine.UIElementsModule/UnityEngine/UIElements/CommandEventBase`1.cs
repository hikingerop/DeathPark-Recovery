namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Command (15))]
[Token(Token = "0x20001C2")]
public abstract class CommandEventBase : EventBase<T>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000816")]
	private string m_CommandName; //Field offset: 0x0

	[Token(Token = "0x17000248")]
	public override string commandName
	{
		[Address(RVA = "0xFA975C", Offset = "0xFA975C", Length = "0x50")]
		[Token(Token = "0x6000CD1")]
		 get { } //Length: 80
		[Address(RVA = "0xFA97AC", Offset = "0xFA97AC", Length = "0x8")]
		[Token(Token = "0x6000CD2")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xFA9948", Offset = "0xFA9948", Length = "0x78")]
	[Token(Token = "0x6000CD8")]
	protected CommandEventBase`1() { }

	[Address(RVA = "0xFA9940", Offset = "0xFA9940", Length = "0x8")]
	[Token(Token = "0x6000CD7")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0xFA975C", Offset = "0xFA975C", Length = "0x50")]
	[Token(Token = "0x6000CD1")]
	public override string get_commandName() { }

	[Address(RVA = "0xFA9804", Offset = "0xFA9804", Length = "0x98")]
	[Token(Token = "0x6000CD5")]
	public static T GetPooled(Event systemEvent) { }

	[Address(RVA = "0xFA989C", Offset = "0xFA989C", Length = "0xA4")]
	[Token(Token = "0x6000CD6")]
	public static T GetPooled(string commandName) { }

	[Address(RVA = "0xFA97B4", Offset = "0xFA97B4", Length = "0x34")]
	[Token(Token = "0x6000CD3")]
	protected virtual void Init() { }

	[Address(RVA = "0xFA97E8", Offset = "0xFA97E8", Length = "0x1C")]
	[Token(Token = "0x6000CD4")]
	private void LocalInit() { }

	[Address(RVA = "0xFA97AC", Offset = "0xFA97AC", Length = "0x8")]
	[Token(Token = "0x6000CD2")]
	protected void set_commandName(string value) { }

}

