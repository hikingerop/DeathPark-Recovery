namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
[Token(Token = "0x200037E")]
public class AsyncResult : IAsyncResult, IMessageSink, IThreadPoolWorkItem
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E00")]
	private object async_state; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E01")]
	private WaitHandle handle; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E02")]
	private object async_delegate; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E03")]
	private IntPtr data; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E04")]
	private object object_data; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E05")]
	private bool sync_completed; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000E06")]
	private bool completed; //Field offset: 0x39
	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x4000E07")]
	private bool endinvoke_called; //Field offset: 0x3A
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E08")]
	private object async_callback; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E09")]
	private ExecutionContext current; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000E0A")]
	private ExecutionContext original; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000E0B")]
	private long add_time; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000E0C")]
	private MonoMethodMessage call_message; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000E0D")]
	private IMessageCtrl message_ctrl; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000E0E")]
	private IMessage reply_message; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000E0F")]
	private WaitCallback orig_cb; //Field offset: 0x78

	[Token(Token = "0x17000331")]
	public override object AsyncDelegate
	{
		[Address(RVA = "0x11AB5A0", Offset = "0x11AB5A0", Length = "0x8")]
		[Token(Token = "0x6001BC2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700032C")]
	public override object AsyncState
	{
		[Address(RVA = "0x11AB458", Offset = "0x11AB458", Length = "0x8")]
		[Token(Token = "0x6001BBC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700032D")]
	public override WaitHandle AsyncWaitHandle
	{
		[Address(RVA = "0x11AB460", Offset = "0x11AB460", Length = "0x120")]
		[Token(Token = "0x6001BBD")]
		 get { } //Length: 288
	}

	[Token(Token = "0x17000333")]
	internal MonoMethodMessage CallMessage
	{
		[Address(RVA = "0x11AB8B4", Offset = "0x11AB8B4", Length = "0x8")]
		[Token(Token = "0x6001BCA")]
		internal get { } //Length: 8
		[Address(RVA = "0x11AB8BC", Offset = "0x11AB8BC", Length = "0x8")]
		[Token(Token = "0x6001BCB")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700032E")]
	public override bool CompletedSynchronously
	{
		[Address(RVA = "0x11AB580", Offset = "0x11AB580", Length = "0x8")]
		[Token(Token = "0x6001BBE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000330")]
	public bool EndInvokeCalled
	{
		[Address(RVA = "0x11AB590", Offset = "0x11AB590", Length = "0x8")]
		[Token(Token = "0x6001BC0")]
		 get { } //Length: 8
		[Address(RVA = "0x11AB598", Offset = "0x11AB598", Length = "0x8")]
		[Token(Token = "0x6001BC1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700032F")]
	public override bool IsCompleted
	{
		[Address(RVA = "0x11AB588", Offset = "0x11AB588", Length = "0x8")]
		[Token(Token = "0x6001BBF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000332")]
	public override IMessageSink NextSink
	{
		[Address(RVA = "0x11AB5A8", Offset = "0x11AB5A8", Length = "0x8")]
		[Token(Token = "0x6001BC3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11AB450", Offset = "0x11AB450", Length = "0x8")]
	[Token(Token = "0x6001BBB")]
	internal AsyncResult() { }

	[Address(RVA = "0x11AB5B0", Offset = "0x11AB5B0", Length = "0x38")]
	[Token(Token = "0x6001BC4")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x11AB600", Offset = "0x11AB600", Length = "0x11C")]
	[Token(Token = "0x6001BC8")]
	internal IMessage EndInvoke() { }

	[Address(RVA = "0x11AB5A0", Offset = "0x11AB5A0", Length = "0x8")]
	[Token(Token = "0x6001BC2")]
	public override object get_AsyncDelegate() { }

	[Address(RVA = "0x11AB458", Offset = "0x11AB458", Length = "0x8")]
	[Token(Token = "0x6001BBC")]
	public override object get_AsyncState() { }

	[Address(RVA = "0x11AB460", Offset = "0x11AB460", Length = "0x120")]
	[Token(Token = "0x6001BBD")]
	public override WaitHandle get_AsyncWaitHandle() { }

	[Address(RVA = "0x11AB8B4", Offset = "0x11AB8B4", Length = "0x8")]
	[Token(Token = "0x6001BCA")]
	internal MonoMethodMessage get_CallMessage() { }

	[Address(RVA = "0x11AB580", Offset = "0x11AB580", Length = "0x8")]
	[Token(Token = "0x6001BBE")]
	public override bool get_CompletedSynchronously() { }

	[Address(RVA = "0x11AB590", Offset = "0x11AB590", Length = "0x8")]
	[Token(Token = "0x6001BC0")]
	public bool get_EndInvokeCalled() { }

	[Address(RVA = "0x11AB588", Offset = "0x11AB588", Length = "0x8")]
	[Token(Token = "0x6001BBF")]
	public override bool get_IsCompleted() { }

	[Address(RVA = "0x11AB5A8", Offset = "0x11AB5A8", Length = "0x8")]
	[Token(Token = "0x6001BC3")]
	public override IMessageSink get_NextSink() { }

	[Address(RVA = "0x11AB5E8", Offset = "0x11AB5E8", Length = "0x8")]
	[Token(Token = "0x6001BC5")]
	public override IMessage GetReplyMessage() { }

	[Address(RVA = "0x11AB8C8", Offset = "0x11AB8C8", Length = "0x4")]
	[Token(Token = "0x6001BCE")]
	internal object Invoke() { }

	[Address(RVA = "0x11AB8BC", Offset = "0x11AB8BC", Length = "0x8")]
	[Token(Token = "0x6001BCB")]
	internal void set_CallMessage(MonoMethodMessage value) { }

	[Address(RVA = "0x11AB598", Offset = "0x11AB598", Length = "0x8")]
	[Token(Token = "0x6001BC1")]
	public void set_EndInvokeCalled(bool value) { }

	[Address(RVA = "0x11AB5F8", Offset = "0x11AB5F8", Length = "0x8")]
	[Token(Token = "0x6001BC7")]
	internal void SetCompletedSynchronously(bool completed) { }

	[Address(RVA = "0x11AB5F0", Offset = "0x11AB5F0", Length = "0x8")]
	[Token(Token = "0x6001BC6")]
	public override void SetMessageCtrl(IMessageCtrl mc) { }

	[Address(RVA = "0x11AB71C", Offset = "0x11AB71C", Length = "0x198")]
	[Token(Token = "0x6001BC9")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

	[Address(RVA = "0x11AB8C4", Offset = "0x11AB8C4", Length = "0x4")]
	[Token(Token = "0x6001BCC")]
	private override void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	[Address(RVA = "0x11AB8CC", Offset = "0x11AB8CC", Length = "0x4")]
	[Token(Token = "0x6001BCD")]
	private override void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

}

