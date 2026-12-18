namespace GooglePlayGames.BasicApi.SavedGame;

[Token(Token = "0x200008E")]
public interface IConflictResolver
{

	[Token(Token = "0x60002C1")]
	public void ChooseMetadata(ISavedGameMetadata chosenMetadata) { }

	[Token(Token = "0x60002C2")]
	public void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, Byte[] updatedData) { }

}

