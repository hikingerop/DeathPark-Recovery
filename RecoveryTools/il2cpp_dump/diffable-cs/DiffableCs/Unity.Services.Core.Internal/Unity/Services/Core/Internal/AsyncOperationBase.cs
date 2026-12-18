namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000011")]
internal abstract class AsyncOperationBase : CustomYieldInstruction
{

	[Token(Token = "0x17000003")]
	public abstract bool IsCompleted
	{
		[Token(Token = "0x600000B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000002")]
	public virtual bool keepWaiting
	{
		[Address(RVA = "0x199B374", Offset = "0x199B374", Length = "0x20")]
		[Token(Token = "0x600000A")]
		 get { } //Length: 32
	}

	[Token(Token = "0x600000B")]
	public abstract bool get_IsCompleted() { }

	[Address(RVA = "0x199B374", Offset = "0x199B374", Length = "0x20")]
	[Token(Token = "0x600000A")]
	public virtual bool get_keepWaiting() { }

}

