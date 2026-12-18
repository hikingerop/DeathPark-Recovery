namespace UnityEngine;

[Token(Token = "0x200019E")]
public class WaitForSecondsRealtime : CustomYieldInstruction
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000617")]
	private float <waitTime>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000618")]
	private float m_WaitUntilTime; //Field offset: 0x14

	[Token(Token = "0x170001CB")]
	public virtual bool keepWaiting
	{
		[Address(RVA = "0x1A39B18", Offset = "0x1A39B18", Length = "0x9C")]
		[Token(Token = "0x6000B47")]
		 get { } //Length: 156
	}

	[Token(Token = "0x170001CA")]
	public float waitTime
	{
		[Address(RVA = "0x1A39B08", Offset = "0x1A39B08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B45")]
		 get { } //Length: 8
		[Address(RVA = "0x1A39B10", Offset = "0x1A39B10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B46")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A39BDC", Offset = "0x1A39BDC", Length = "0x30")]
	[Token(Token = "0x6000B48")]
	public WaitForSecondsRealtime(float time) { }

	[Address(RVA = "0x1A39B18", Offset = "0x1A39B18", Length = "0x9C")]
	[Token(Token = "0x6000B47")]
	public virtual bool get_keepWaiting() { }

	[Address(RVA = "0x1A39B08", Offset = "0x1A39B08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B45")]
	public float get_waitTime() { }

	[Address(RVA = "0x1A39C0C", Offset = "0x1A39C0C", Length = "0xC")]
	[Token(Token = "0x6000B49")]
	public virtual void Reset() { }

	[Address(RVA = "0x1A39B10", Offset = "0x1A39B10", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B46")]
	public void set_waitTime(float value) { }

}

