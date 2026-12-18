namespace System.Net;

[Token(Token = "0x2000211")]
internal class LazyAsyncResult : IAsyncResult
{
	[Token(Token = "0x2000212")]
	private class ThreadContext
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000846")]
		internal int m_NestedIOCount; //Field offset: 0x10

		[Address(RVA = "0x17664B8", Offset = "0x17664B8", Length = "0x8")]
		[Token(Token = "0x6000DB6")]
		public ThreadContext() { }

	}

	[ThreadStatic]
	[Token(Token = "0x400083D")]
	private static ThreadContext t_ThreadContext; //Field offset: 0x80000000
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400083E")]
	private object m_AsyncObject; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400083F")]
	private object m_AsyncState; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000840")]
	private AsyncCallback m_AsyncCallback; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000841")]
	private object m_Result; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000842")]
	private int m_IntCompleted; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000843")]
	private bool m_EndCalled; //Field offset: 0x34
	[FieldOffset(Offset = "0x35")]
	[Token(Token = "0x4000844")]
	private bool m_UserEvent; //Field offset: 0x35
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000845")]
	private object m_Event; //Field offset: 0x38

	[Token(Token = "0x170002E2")]
	protected AsyncCallback AsyncCallback
	{
		[Address(RVA = "0x1766560", Offset = "0x1766560", Length = "0x8")]
		[Token(Token = "0x6000DA6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002E0")]
	internal object AsyncObject
	{
		[Address(RVA = "0x1766550", Offset = "0x1766550", Length = "0x8")]
		[Token(Token = "0x6000DA4")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170002E1")]
	public override object AsyncState
	{
		[Address(RVA = "0x1766558", Offset = "0x1766558", Length = "0x8")]
		[Token(Token = "0x6000DA5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002E3")]
	public override WaitHandle AsyncWaitHandle
	{
		[Address(RVA = "0x1766568", Offset = "0x1766568", Length = "0xA4")]
		[Token(Token = "0x6000DA7")]
		 get { } //Length: 164
	}

	[Token(Token = "0x170002E4")]
	public override bool CompletedSynchronously
	{
		[Address(RVA = "0x17667B8", Offset = "0x17667B8", Length = "0x30")]
		[Token(Token = "0x6000DA9")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170002DF")]
	private static ThreadContext CurrentThreadContext
	{
		[Address(RVA = "0x176642C", Offset = "0x176642C", Length = "0x8C")]
		[Token(Token = "0x6000DA2")]
		private get { } //Length: 140
	}

	[Token(Token = "0x170002E7")]
	internal bool EndCalled
	{
		[Address(RVA = "0x1766818", Offset = "0x1766818", Length = "0x8")]
		[Token(Token = "0x6000DAC")]
		internal get { } //Length: 8
		[Address(RVA = "0x1766820", Offset = "0x1766820", Length = "0x8")]
		[Token(Token = "0x6000DAD")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170002E6")]
	internal bool InternalPeekCompleted
	{
		[Address(RVA = "0x17667A8", Offset = "0x17667A8", Length = "0x10")]
		[Token(Token = "0x6000DAB")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x170002E5")]
	public override bool IsCompleted
	{
		[Address(RVA = "0x17667E8", Offset = "0x17667E8", Length = "0x30")]
		[Token(Token = "0x6000DAA")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x17664C0", Offset = "0x17664C0", Length = "0x90")]
	[Token(Token = "0x6000DA3")]
	internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack) { }

	[Address(RVA = "0x1766C3C", Offset = "0x1766C3C", Length = "0x4")]
	[Token(Token = "0x6000DB3")]
	protected override void Cleanup() { }

	[Address(RVA = "0x1766A10", Offset = "0x1766A10", Length = "0x188")]
	[Token(Token = "0x6000DB1")]
	protected override void Complete(IntPtr userToken) { }

	[Address(RVA = "0x1766560", Offset = "0x1766560", Length = "0x8")]
	[Token(Token = "0x6000DA6")]
	protected AsyncCallback get_AsyncCallback() { }

	[Address(RVA = "0x1766550", Offset = "0x1766550", Length = "0x8")]
	[Token(Token = "0x6000DA4")]
	internal object get_AsyncObject() { }

	[Address(RVA = "0x1766558", Offset = "0x1766558", Length = "0x8")]
	[Token(Token = "0x6000DA5")]
	public override object get_AsyncState() { }

	[Address(RVA = "0x1766568", Offset = "0x1766568", Length = "0xA4")]
	[Token(Token = "0x6000DA7")]
	public override WaitHandle get_AsyncWaitHandle() { }

	[Address(RVA = "0x17667B8", Offset = "0x17667B8", Length = "0x30")]
	[Token(Token = "0x6000DA9")]
	public override bool get_CompletedSynchronously() { }

	[Address(RVA = "0x176642C", Offset = "0x176642C", Length = "0x8C")]
	[Token(Token = "0x6000DA2")]
	private static ThreadContext get_CurrentThreadContext() { }

	[Address(RVA = "0x1766818", Offset = "0x1766818", Length = "0x8")]
	[Token(Token = "0x6000DAC")]
	internal bool get_EndCalled() { }

	[Address(RVA = "0x17667A8", Offset = "0x17667A8", Length = "0x10")]
	[Token(Token = "0x6000DAB")]
	internal bool get_InternalPeekCompleted() { }

	[Address(RVA = "0x17667E8", Offset = "0x17667E8", Length = "0x30")]
	[Token(Token = "0x6000DAA")]
	public override bool get_IsCompleted() { }

	[Address(RVA = "0x1766C40", Offset = "0x1766C40", Length = "0x8")]
	[Token(Token = "0x6000DB4")]
	internal object InternalWaitForCompletion() { }

	[Address(RVA = "0x17669FC", Offset = "0x17669FC", Length = "0x8")]
	[Token(Token = "0x6000DAF")]
	internal void InvokeCallback(object result) { }

	[Address(RVA = "0x1766A04", Offset = "0x1766A04", Length = "0xC")]
	[Token(Token = "0x6000DB0")]
	internal void InvokeCallback() { }

	[Address(RVA = "0x176660C", Offset = "0x176660C", Length = "0x19C")]
	[Token(Token = "0x6000DA8")]
	private bool LazilyCreateEvent(out ManualResetEvent waitHandle) { }

	[Address(RVA = "0x1766828", Offset = "0x1766828", Length = "0x1D4")]
	[Token(Token = "0x6000DAE")]
	protected void ProtectedInvokeCallback(object result, IntPtr userToken) { }

	[Address(RVA = "0x1766820", Offset = "0x1766820", Length = "0x8")]
	[Token(Token = "0x6000DAD")]
	internal void set_EndCalled(bool value) { }

	[Address(RVA = "0x1766C48", Offset = "0x1766C48", Length = "0x2BC")]
	[Token(Token = "0x6000DB5")]
	private object WaitForCompletion(bool snap) { }

	[Address(RVA = "0x1766B98", Offset = "0x1766B98", Length = "0xA4")]
	[Token(Token = "0x6000DB2")]
	private void WorkerThreadComplete(object state) { }

}

