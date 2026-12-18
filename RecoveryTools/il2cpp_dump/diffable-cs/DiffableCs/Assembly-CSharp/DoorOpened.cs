//Type is in global namespace

[Token(Token = "0x20000B4")]
public class DoorOpened : DoorBase
{
	[Token(Token = "0x4000310")]
	private static DoorOpened _instanse; //Field offset: 0x0

	[Token(Token = "0x17000087")]
	public static DoorOpened Instanse
	{
		[Address(RVA = "0xE2D30C", Offset = "0xE2D30C", Length = "0x64")]
		[Token(Token = "0x6000358")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000088")]
	public virtual bool IsOpen
	{
		[Address(RVA = "0xE2D3CC", Offset = "0xE2D3CC", Length = "0x8")]
		[Token(Token = "0x6000359")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE2D370", Offset = "0xE2D370", Length = "0x5C")]
	[Token(Token = "0x6000357")]
	private DoorOpened() { }

	[Address(RVA = "0xE2D3D4", Offset = "0xE2D3D4", Length = "0x4")]
	[Token(Token = "0x600035A")]
	public virtual void EnterState(Door door) { }

	[Address(RVA = "0xE2D3D8", Offset = "0xE2D3D8", Length = "0x4")]
	[Token(Token = "0x600035B")]
	public virtual void ExitState(Door door) { }

	[Address(RVA = "0xE2D30C", Offset = "0xE2D30C", Length = "0x64")]
	[Token(Token = "0x6000358")]
	public static DoorOpened get_Instanse() { }

	[Address(RVA = "0xE2D3CC", Offset = "0xE2D3CC", Length = "0x8")]
	[Token(Token = "0x6000359")]
	public virtual bool get_IsOpen() { }

	[Address(RVA = "0xE2D3DC", Offset = "0xE2D3DC", Length = "0xAC")]
	[Token(Token = "0x600035C")]
	public virtual void UpdateState(Door door) { }

}

