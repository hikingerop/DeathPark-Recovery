//Type is in global namespace

[Token(Token = "0x20000A6")]
public class ChangeLevelDoor : MonoBehaviour, IDoorActions
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002DE")]
	public LevelInfo nextLevel; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40002DF")]
	public PlayerStartPoint playerStartPoint; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002E0")]
	public bool Locked; //Field offset: 0x28

	[Address(RVA = "0xE2B1B8", Offset = "0xE2B1B8", Length = "0x8")]
	[Token(Token = "0x6000307")]
	public ChangeLevelDoor() { }

	[Address(RVA = "0xE2AFA0", Offset = "0xE2AFA0", Length = "0xB4")]
	[Token(Token = "0x6000306")]
	public override void Unlock() { }

}

