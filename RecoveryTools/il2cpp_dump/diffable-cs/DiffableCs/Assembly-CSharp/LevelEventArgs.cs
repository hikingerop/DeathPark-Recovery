//Type is in global namespace

[Token(Token = "0x20001D4")]
public class LevelEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000769")]
	public PlayerLevel playerLevel; //Field offset: 0x10

	[Address(RVA = "0xE672DC", Offset = "0xE672DC", Length = "0x6C")]
	[Token(Token = "0x6000932")]
	public LevelEventArgs(PlayerLevel level) { }

}

