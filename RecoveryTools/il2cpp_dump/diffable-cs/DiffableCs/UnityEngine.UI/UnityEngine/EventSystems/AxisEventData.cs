namespace UnityEngine.EventSystems;

[Token(Token = "0x2000096")]
public class AxisEventData : BaseEventData
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002AB")]
	private Vector2 <moveVector>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002AC")]
	private MoveDirection <moveDir>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x1700018D")]
	public MoveDirection moveDir
	{
		[Address(RVA = "0x1D02D30", Offset = "0x1D02D30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005EF")]
		 get { } //Length: 8
		[Address(RVA = "0x1D02D38", Offset = "0x1D02D38", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005F0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700018C")]
	public Vector2 moveVector
	{
		[Address(RVA = "0x1D02D20", Offset = "0x1D02D20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005ED")]
		 get { } //Length: 8
		[Address(RVA = "0x1D02D28", Offset = "0x1D02D28", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005EE")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1D02D40", Offset = "0x1D02D40", Length = "0x68")]
	[Token(Token = "0x60005F1")]
	public AxisEventData(EventSystem eventSystem) { }

	[Address(RVA = "0x1D02D30", Offset = "0x1D02D30", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005EF")]
	public MoveDirection get_moveDir() { }

	[Address(RVA = "0x1D02D20", Offset = "0x1D02D20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005ED")]
	public Vector2 get_moveVector() { }

	[Address(RVA = "0x1D02D38", Offset = "0x1D02D38", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005F0")]
	public void set_moveDir(MoveDirection value) { }

	[Address(RVA = "0x1D02D28", Offset = "0x1D02D28", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005EE")]
	public void set_moveVector(Vector2 value) { }

}

