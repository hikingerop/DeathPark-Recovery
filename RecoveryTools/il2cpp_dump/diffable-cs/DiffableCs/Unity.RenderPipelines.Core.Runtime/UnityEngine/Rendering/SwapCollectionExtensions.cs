namespace UnityEngine.Rendering;

[Extension]
[Token(Token = "0x2000067")]
public static class SwapCollectionExtensions
{

	[Address(RVA = "0xF5442C", Offset = "0xF5442C", Length = "0x5E4")]
	[CollectionAccess(CollectionAccessType::ModifyExistingContent (2))]
	[Extension]
	[MustUseReturnValue]
	[Token(Token = "0x60004EE")]
	public static bool TrySwap(IList<TValue> list, int from, int to, out Exception error) { }

}

