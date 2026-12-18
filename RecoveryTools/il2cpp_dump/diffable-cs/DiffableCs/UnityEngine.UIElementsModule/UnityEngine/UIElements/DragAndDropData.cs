namespace UnityEngine.UIElements;

[Token(Token = "0x2000195")]
public abstract class DragAndDropData
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007A2")]
	private String[] <paths>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000222")]
	public override String[] paths
	{
		[Address(RVA = "0x1C7834C", Offset = "0x1C7834C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C17")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000221")]
	public abstract object source
	{
		[Token(Token = "0x6000C16")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1C78354", Offset = "0x1C78354", Length = "0x8")]
	[Token(Token = "0x6000C18")]
	protected DragAndDropData() { }

	[Token(Token = "0x6000C16")]
	public abstract object get_source() { }

	[Token(Token = "0x6000C15")]
	public abstract object GetGenericData(string key) { }

	[Address(RVA = "0x1C7834C", Offset = "0x1C7834C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C17")]
	public override void set_paths(String[] value) { }

}

