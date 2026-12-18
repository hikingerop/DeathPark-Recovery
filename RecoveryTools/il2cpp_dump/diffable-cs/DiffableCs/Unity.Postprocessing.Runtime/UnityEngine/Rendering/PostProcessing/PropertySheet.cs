namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000083")]
public sealed class PropertySheet
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000252")]
	private MaterialPropertyBlock <properties>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000253")]
	private Material <material>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000034")]
	internal Material material
	{
		[Address(RVA = "0x17D0244", Offset = "0x17D0244", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001F4")]
		internal get { } //Length: 8
		[Address(RVA = "0x17D024C", Offset = "0x17D024C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001F5")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000033")]
	public private MaterialPropertyBlock properties
	{
		[Address(RVA = "0x17D0234", Offset = "0x17D0234", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001F2")]
		 get { } //Length: 8
		[Address(RVA = "0x17D023C", Offset = "0x17D023C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001F3")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x17D0254", Offset = "0x17D0254", Length = "0x74")]
	[Token(Token = "0x60001F6")]
	internal PropertySheet(Material material) { }

	[Address(RVA = "0x17BE770", Offset = "0x17BE770", Length = "0x1C")]
	[Token(Token = "0x60001F7")]
	public void ClearKeywords() { }

	[Address(RVA = "0x17D02C8", Offset = "0x17D02C8", Length = "0x18")]
	[Token(Token = "0x60001F9")]
	public void DisableKeyword(string keyword) { }

	[Address(RVA = "0x17BE7B4", Offset = "0x17BE7B4", Length = "0x18")]
	[Token(Token = "0x60001F8")]
	public void EnableKeyword(string keyword) { }

	[Address(RVA = "0x17D0244", Offset = "0x17D0244", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001F4")]
	internal Material get_material() { }

	[Address(RVA = "0x17D0234", Offset = "0x17D0234", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001F2")]
	public MaterialPropertyBlock get_properties() { }

	[Address(RVA = "0x17D02E0", Offset = "0x17D02E0", Length = "0x60")]
	[Token(Token = "0x60001FA")]
	internal void Release() { }

	[Address(RVA = "0x17D024C", Offset = "0x17D024C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001F5")]
	private void set_material(Material value) { }

	[Address(RVA = "0x17D023C", Offset = "0x17D023C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001F3")]
	private void set_properties(MaterialPropertyBlock value) { }

}

