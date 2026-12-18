namespace UnityEngine.UIElements;

[Token(Token = "0x200028B")]
internal class RepaintData
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A2E")]
	private Matrix4x4 <currentOffset>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A2F")]
	private Vector2 <mousePosition>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000A30")]
	private Rect <currentWorldClip>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000A31")]
	private Event <repaintEvent>k__BackingField; //Field offset: 0x68

	[Token(Token = "0x17000339")]
	public Matrix4x4 currentOffset
	{
		[Address(RVA = "0x1CA3554", Offset = "0x1CA3554", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x6001165")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700033A")]
	public Rect currentWorldClip
	{
		[Address(RVA = "0x1CA3568", Offset = "0x1CA3568", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6001166")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700033B")]
	public Event repaintEvent
	{
		[Address(RVA = "0x1CA3574", Offset = "0x1CA3574", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001167")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA357C", Offset = "0x1CA357C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001168")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CA3584", Offset = "0x1CA3584", Length = "0x60")]
	[Token(Token = "0x6001169")]
	public RepaintData() { }

	[Address(RVA = "0x1CA3554", Offset = "0x1CA3554", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6001165")]
	public Matrix4x4 get_currentOffset() { }

	[Address(RVA = "0x1CA3568", Offset = "0x1CA3568", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6001166")]
	public Rect get_currentWorldClip() { }

	[Address(RVA = "0x1CA3574", Offset = "0x1CA3574", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001167")]
	public Event get_repaintEvent() { }

	[Address(RVA = "0x1CA357C", Offset = "0x1CA357C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001168")]
	public void set_repaintEvent(Event value) { }

}

