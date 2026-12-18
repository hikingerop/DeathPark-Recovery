namespace JetBrains.Annotations;

[Flags]
[Token(Token = "0x200007A")]
public enum CollectionAccessType
{
	None = 0,
	Read = 1,
	ModifyExistingContent = 2,
	UpdatedContent = 6,
}

