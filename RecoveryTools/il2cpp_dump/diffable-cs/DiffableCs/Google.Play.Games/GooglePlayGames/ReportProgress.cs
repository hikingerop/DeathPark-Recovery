namespace GooglePlayGames;

[Token(Token = "0x2000005")]
internal sealed class ReportProgress : MulticastDelegate
{

	[Address(RVA = "0x10CC00C", Offset = "0x10CC00C", Length = "0xA0")]
	[Token(Token = "0x6000008")]
	public ReportProgress(object object, IntPtr method) { }

	[Address(RVA = "0x10CC0C0", Offset = "0x10CC0C0", Length = "0x70")]
	[Token(Token = "0x600000A")]
	public override IAsyncResult BeginInvoke(string id, double progress, Action<Boolean> callback, AsyncCallback __callback, object object) { }

	[Address(RVA = "0x10CC130", Offset = "0x10CC130", Length = "0xC")]
	[Token(Token = "0x600000B")]
	public override void EndInvoke(IAsyncResult result) { }

	[Address(RVA = "0x10CC0AC", Offset = "0x10CC0AC", Length = "0x14")]
	[Token(Token = "0x6000009")]
	public override void Invoke(string id, double progress, Action<Boolean> callback) { }

}

