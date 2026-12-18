namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000066")]
internal struct PostProcessEventComparer : IEqualityComparer<PostProcessEvent>
{

	[Address(RVA = "0x17C3534", Offset = "0x17C3534", Length = "0xC")]
	[Token(Token = "0x6000122")]
	public override bool Equals(PostProcessEvent x, PostProcessEvent y) { }

	[Address(RVA = "0x17C3540", Offset = "0x17C3540", Length = "0x8")]
	[Token(Token = "0x6000123")]
	public override int GetHashCode(PostProcessEvent obj) { }

}

