namespace GooglePlayGames.BasicApi.SavedGame;

[Token(Token = "0x200008D")]
public interface ISavedGameClient
{

	[Token(Token = "0x60002BE")]
	public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, Byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback) { }

	[Token(Token = "0x60002C0")]
	public void Delete(ISavedGameMetadata metadata) { }

	[Token(Token = "0x60002BF")]
	public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List`1<ISavedGameMetadata>> callback) { }

	[Token(Token = "0x60002BA")]
	public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> callback) { }

	[Token(Token = "0x60002BB")]
	public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }

	[Token(Token = "0x60002BC")]
	public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, Byte[]> completedCallback) { }

	[Token(Token = "0x60002BD")]
	public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback) { }

}

