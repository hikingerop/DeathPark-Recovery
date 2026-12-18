namespace UnityEngine.Timeline;

[Token(Token = "0x200003F")]
internal abstract class RuntimeClipBase : RuntimeElement
{

	[Token(Token = "0x170000AA")]
	public abstract double duration
	{
		[Token(Token = "0x600025E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000AC")]
	public virtual long intervalEnd
	{
		[Address(RVA = "0x19BD9C4", Offset = "0x19BD9C4", Length = "0x84")]
		[Token(Token = "0x6000260")]
		 get { } //Length: 132
	}

	[Token(Token = "0x170000AB")]
	public virtual long intervalStart
	{
		[Address(RVA = "0x19BD954", Offset = "0x19BD954", Length = "0x70")]
		[Token(Token = "0x600025F")]
		 get { } //Length: 112
	}

	[Token(Token = "0x170000A9")]
	public abstract double start
	{
		[Token(Token = "0x600025D")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x19BD304", Offset = "0x19BD304", Length = "0x8")]
	[Token(Token = "0x6000261")]
	protected RuntimeClipBase() { }

	[Token(Token = "0x600025E")]
	public abstract double get_duration() { }

	[Address(RVA = "0x19BD9C4", Offset = "0x19BD9C4", Length = "0x84")]
	[Token(Token = "0x6000260")]
	public virtual long get_intervalEnd() { }

	[Address(RVA = "0x19BD954", Offset = "0x19BD954", Length = "0x70")]
	[Token(Token = "0x600025F")]
	public virtual long get_intervalStart() { }

	[Token(Token = "0x600025D")]
	public abstract double get_start() { }

}

