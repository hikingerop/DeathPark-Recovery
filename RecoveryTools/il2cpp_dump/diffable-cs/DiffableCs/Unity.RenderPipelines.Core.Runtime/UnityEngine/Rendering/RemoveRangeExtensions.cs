namespace UnityEngine.Rendering;

[Extension]
[Token(Token = "0x2000062")]
public static class RemoveRangeExtensions
{

	[Address(RVA = "0xF4D694", Offset = "0xF4D694", Length = "0x1CC")]
	[CollectionAccess(CollectionAccessType::ModifyExistingContent (2))]
	[Extension]
	[MustUseReturnValue]
	[Token(Token = "0x60004DC")]
	public static bool TryRemoveElementsInRange(IList<TValue> list, int index, int count, out Exception error) { }

}

