namespace Unity.Services.Core.Scheduler.Internal;

[Token(Token = "0x2000006")]
internal class ScheduledInvocation
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000010")]
	public Action Action; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000011")]
	public DateTime InvocationTime; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000012")]
	public long ActionId; //Field offset: 0x20

}

