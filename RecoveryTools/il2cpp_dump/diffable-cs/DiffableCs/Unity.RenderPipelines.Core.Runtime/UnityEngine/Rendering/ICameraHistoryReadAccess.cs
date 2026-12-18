namespace UnityEngine.Rendering;

[Token(Token = "0x2000018")]
public interface ICameraHistoryReadAccess
{
	[Token(Token = "0x2000019")]
	internal sealed class HistoryRequestDelegate : MulticastDelegate
	{

		[Address(RVA = "0x18DB95C", Offset = "0x18DB95C", Length = "0x100")]
		[Token(Token = "0x600009F")]
		public HistoryRequestDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x18DBA70", Offset = "0x18DBA70", Length = "0x20")]
		[Token(Token = "0x60000A1")]
		public override IAsyncResult BeginInvoke(IPerFrameHistoryAccessTracker historyAccess, AsyncCallback callback, object object) { }

		[Address(RVA = "0x18DBA90", Offset = "0x18DBA90", Length = "0xC")]
		[Token(Token = "0x60000A2")]
		public override void EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x18DBA5C", Offset = "0x18DBA5C", Length = "0x14")]
		[Token(Token = "0x60000A0")]
		public override void Invoke(IPerFrameHistoryAccessTracker historyAccess) { }

	}


	[Token(Token = "0x14000001")]
	public event HistoryRequestDelegate OnGatherHistoryRequests
	{
		[CompilerGenerated]
		[Token(Token = "0x600009D")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600009E")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x600009D")]
	public void add_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

	[Token(Token = "0x600009C")]
	public Type GetHistoryForRead() { }

	[CompilerGenerated]
	[Token(Token = "0x600009E")]
	public void remove_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

}

