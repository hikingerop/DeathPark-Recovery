namespace Coffee.UIExtensions;

[DisallowMultipleComponent]
[Token(Token = "0x200026C")]
public abstract class UIEffectBase : BaseMeshEffect, IParameterTexture
{
	[Token(Token = "0x40009A6")]
	protected static readonly Vector2[] splitedCharacterPosition; //Field offset: 0x0
	[Token(Token = "0x40009A7")]
	protected static readonly List<UIVertex> tempVerts; //Field offset: 0x8
	[FieldOffset(Offset = "0x48")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40009A8")]
	private int m_Version; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x40009A9")]
	protected Material m_EffectMaterial; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40009AA")]
	private int <parameterIndex>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x17000237")]
	public Material effectMaterial
	{
		[Address(RVA = "0xE88368", Offset = "0xE88368", Length = "0x8")]
		[Token(Token = "0x6000C89")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000234")]
	public override int parameterIndex
	{
		[Address(RVA = "0xE8832C", Offset = "0xE8832C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C85")]
		 get { } //Length: 8
		[Address(RVA = "0xE88334", Offset = "0xE88334", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C86")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000235")]
	public override ParameterTexture ptex
	{
		[Address(RVA = "0xE8833C", Offset = "0xE8833C", Length = "0x8")]
		[Token(Token = "0x6000C87")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000236")]
	public Graphic targetGraphic
	{
		[Address(RVA = "0xE88344", Offset = "0xE88344", Length = "0x24")]
		[Token(Token = "0x6000C88")]
		 get { } //Length: 36
	}

	[Address(RVA = "0xE88550", Offset = "0xE88550", Length = "0x1B4")]
	[Token(Token = "0x6000C90")]
	private static UIEffectBase() { }

	[Address(RVA = "0xE884FC", Offset = "0xE884FC", Length = "0x54")]
	[Token(Token = "0x6000C8F")]
	protected UIEffectBase() { }

	[Address(RVA = "0xE88368", Offset = "0xE88368", Length = "0x8")]
	[Token(Token = "0x6000C89")]
	public Material get_effectMaterial() { }

	[Address(RVA = "0xE8832C", Offset = "0xE8832C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C85")]
	public override int get_parameterIndex() { }

	[Address(RVA = "0xE8833C", Offset = "0xE8833C", Length = "0x8")]
	[Token(Token = "0x6000C87")]
	public override ParameterTexture get_ptex() { }

	[Address(RVA = "0xE88344", Offset = "0xE88344", Length = "0x24")]
	[Token(Token = "0x6000C88")]
	public Graphic get_targetGraphic() { }

	[Address(RVA = "0xE88370", Offset = "0xE88370", Length = "0x5C")]
	[Token(Token = "0x6000C8A")]
	public override void ModifyMaterial() { }

	[Address(RVA = "0xE884EC", Offset = "0xE884EC", Length = "0x10")]
	[Token(Token = "0x6000C8E")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0xE88454", Offset = "0xE88454", Length = "0x88")]
	[Token(Token = "0x6000C8C")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0xE883CC", Offset = "0xE883CC", Length = "0x88")]
	[Token(Token = "0x6000C8B")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0xE88334", Offset = "0xE88334", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C86")]
	public override void set_parameterIndex(int value) { }

	[Address(RVA = "0xE884DC", Offset = "0xE884DC", Length = "0x10")]
	[Token(Token = "0x6000C8D")]
	protected override void SetDirty() { }

}

