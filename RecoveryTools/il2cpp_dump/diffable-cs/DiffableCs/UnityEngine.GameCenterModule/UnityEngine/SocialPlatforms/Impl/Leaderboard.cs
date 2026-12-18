namespace UnityEngine.SocialPlatforms.Impl;

[Obsolete("Leaderboard is deprecated and will be removed in a future release.", False)]
[Token(Token = "0x2000014")]
public class Leaderboard : ILeaderboard
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000020")]
	private string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000021")]
	private UserScope <userScope>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000022")]
	private Range <range>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000023")]
	private TimeScope <timeScope>k__BackingField; //Field offset: 0x24

	[Token(Token = "0x17000010")]
	public override string id
	{
		[Address(RVA = "0x1A72FC8", Offset = "0x1A72FC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public override bool loading
	{
		[Address(RVA = "0x1A72B2C", Offset = "0x1A72B2C", Length = "0xA8")]
		[Token(Token = "0x6000019")]
		 get { } //Length: 168
	}

	[Token(Token = "0x17000012")]
	public override Range range
	{
		[Address(RVA = "0x1A72FD8", Offset = "0x1A72FD8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000013")]
	public override TimeScope timeScope
	{
		[Address(RVA = "0x1A72FE0", Offset = "0x1A72FE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public override UserScope userScope
	{
		[Address(RVA = "0x1A72FD0", Offset = "0x1A72FD0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A72FC8", Offset = "0x1A72FC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001A")]
	public override string get_id() { }

	[Address(RVA = "0x1A72B2C", Offset = "0x1A72B2C", Length = "0xA8")]
	[Token(Token = "0x6000019")]
	public override bool get_loading() { }

	[Address(RVA = "0x1A72FD8", Offset = "0x1A72FD8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001C")]
	public override Range get_range() { }

	[Address(RVA = "0x1A72FE0", Offset = "0x1A72FE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001D")]
	public override TimeScope get_timeScope() { }

	[Address(RVA = "0x1A72FD0", Offset = "0x1A72FD0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001B")]
	public override UserScope get_userScope() { }

}

