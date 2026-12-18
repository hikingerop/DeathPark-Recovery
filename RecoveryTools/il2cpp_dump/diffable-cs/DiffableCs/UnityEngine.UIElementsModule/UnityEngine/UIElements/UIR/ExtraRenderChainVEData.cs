namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000550")]
internal class ExtraRenderChainVEData : LinkedPoolItem<ExtraRenderChainVEData>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400128E")]
	public BasicNode<MeshHandle> extraMesh; //Field offset: 0x18

	[Address(RVA = "0x1BDD41C", Offset = "0x1BDD41C", Length = "0x48")]
	[Token(Token = "0x60025DE")]
	public ExtraRenderChainVEData() { }

	[Address(RVA = "0x1BDD478", Offset = "0x1BDD478", Length = "0x60")]
	[Token(Token = "0x60025DD")]
	public void Reset() { }

}

