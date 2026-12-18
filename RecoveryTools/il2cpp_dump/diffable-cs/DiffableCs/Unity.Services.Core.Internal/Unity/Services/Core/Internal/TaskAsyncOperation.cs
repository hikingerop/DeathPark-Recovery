namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000012")]
internal class TaskAsyncOperation : AsyncOperationBase
{
	[Token(Token = "0x4000001")]
	internal static TaskScheduler Scheduler; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000002")]
	private Task m_Task; //Field offset: 0x10

	[Token(Token = "0x17000004")]
	public virtual bool IsCompleted
	{
		[Address(RVA = "0x199B394", Offset = "0x199B394", Length = "0x18")]
		[Token(Token = "0x600000C")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x199B394", Offset = "0x199B394", Length = "0x18")]
	[Token(Token = "0x600000C")]
	public virtual bool get_IsCompleted() { }

	[Address(RVA = "0x199B3AC", Offset = "0x199B3AC", Length = "0x74")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	[Token(Token = "0x600000D")]
	internal static void SetScheduler() { }

}

