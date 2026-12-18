namespace GooglePlayGames.BasicApi.SavedGame;

[Token(Token = "0x200008C")]
public sealed class ConflictCallback : MulticastDelegate
{

	[Address(RVA = "0x10F29AC", Offset = "0x10F29AC", Length = "0x104")]
	[Token(Token = "0x60002B6")]
	public ConflictCallback(object object, IntPtr method) { }

	[Address(RVA = "0x10F2AC4", Offset = "0x10F2AC4", Length = "0x3C")]
	[Token(Token = "0x60002B8")]
	public override IAsyncResult BeginInvoke(IConflictResolver resolver, ISavedGameMetadata original, Byte[] originalData, ISavedGameMetadata unmerged, Byte[] unmergedData, AsyncCallback callback, object object) { }

	[Address(RVA = "0x10F2B00", Offset = "0x10F2B00", Length = "0xC")]
	[Token(Token = "0x60002B9")]
	public override void EndInvoke(IAsyncResult result) { }

	[Address(RVA = "0x10F2AB0", Offset = "0x10F2AB0", Length = "0x14")]
	[Token(Token = "0x60002B7")]
	public override void Invoke(IConflictResolver resolver, ISavedGameMetadata original, Byte[] originalData, ISavedGameMetadata unmerged, Byte[] unmergedData) { }

}

