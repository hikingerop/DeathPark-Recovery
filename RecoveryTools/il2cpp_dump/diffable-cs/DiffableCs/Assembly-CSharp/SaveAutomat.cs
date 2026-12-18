//Type is in global namespace

[Token(Token = "0x20000C8")]
public class SaveAutomat : MonoBehaviour
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400034F")]
	private PlayerStartPoint <SavePoint>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000095")]
	public private PlayerStartPoint SavePoint
	{
		[Address(RVA = "0xE30898", Offset = "0xE30898", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003B4")]
		 get { } //Length: 8
		[Address(RVA = "0xE308A0", Offset = "0xE308A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003B5")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xE30914", Offset = "0xE30914", Length = "0x8")]
	[Token(Token = "0x60003B7")]
	public SaveAutomat() { }

	[Address(RVA = "0xE30898", Offset = "0xE30898", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003B4")]
	public PlayerStartPoint get_SavePoint() { }

	[Address(RVA = "0xE308A0", Offset = "0xE308A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003B5")]
	private void set_SavePoint(PlayerStartPoint value) { }

	[Address(RVA = "0xE308A8", Offset = "0xE308A8", Length = "0x6C")]
	[Token(Token = "0x60003B6")]
	private void Start() { }

}

