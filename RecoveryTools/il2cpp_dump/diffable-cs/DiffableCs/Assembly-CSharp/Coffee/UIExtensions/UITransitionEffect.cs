namespace Coffee.UIExtensions;

[AddComponentMenu("UI/UIEffect/UITransitionEffect", 5)]
[Token(Token = "0x200027C")]
public class UITransitionEffect : UIEffectBase
{
	[Token(Token = "0x200027D")]
	internal enum EffectMode
	{
		Fade = 1,
		Cutoff = 2,
		Dissolve = 3,
	}

	[Token(Token = "0x4000A33")]
	public const string shaderName = "UI/Hidden/UI-Effect-Transition"; //Field offset: 0x0
	[Token(Token = "0x4000A34")]
	private static readonly ParameterTexture _ptex; //Field offset: 0x0
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	[Token(Token = "0x4000A35")]
	[Tooltip("Effect mode.")]
	private EffectMode m_EffectMode; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000A36")]
	[Tooltip("Effect factor between 0(hidden) and 1(shown).")]
	private float m_EffectFactor; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x4000A37")]
	[Tooltip("Transition texture (single channel texture).")]
	private Texture m_TransitionTexture; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Header("Advanced Option")]
	[SerializeField]
	[Token(Token = "0x4000A38")]
	[Tooltip("The area for effect.")]
	private EffectArea m_EffectArea; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[SerializeField]
	[Token(Token = "0x4000A39")]
	[Tooltip("Keep effect aspect ratio.")]
	private bool m_KeepAspectRatio; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000A3A")]
	[Tooltip("Dissolve edge width.")]
	private float m_DissolveWidth; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000A3B")]
	[Tooltip("Dissolve edge softness.")]
	private float m_DissolveSoftness; //Field offset: 0x7C
	[ColorUsage(False)]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[Token(Token = "0x4000A3C")]
	[Tooltip("Dissolve edge color.")]
	private Color m_DissolveColor; //Field offset: 0x80
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	[Token(Token = "0x4000A3D")]
	[Tooltip("Disable graphic's raycast target on hidden.")]
	private bool m_PassRayOnHidden; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Header("Effect Player")]
	[SerializeField]
	[Token(Token = "0x4000A3E")]
	private EffectPlayer m_Player; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000A3F")]
	private MaterialCache _materialCache; //Field offset: 0xA0

	[Token(Token = "0x170002A5")]
	private EffectPlayer _player
	{
		[Address(RVA = "0xE8FC64", Offset = "0xE8FC64", Length = "0x6C")]
		[Token(Token = "0x6000D99")]
		private get { } //Length: 108
	}

	[Token(Token = "0x170002A1")]
	public Color dissolveColor
	{
		[Address(RVA = "0xE8FBDC", Offset = "0xE8FBDC", Length = "0xC")]
		[Token(Token = "0x6000D8A")]
		 get { } //Length: 12
		[Address(RVA = "0xE8FBE8", Offset = "0xE8FBE8", Length = "0x60")]
		[Token(Token = "0x6000D8B")]
		 set { } //Length: 96
	}

	[Token(Token = "0x170002A0")]
	public float dissolveSoftness
	{
		[Address(RVA = "0xE8FB08", Offset = "0xE8FB08", Length = "0x8")]
		[Token(Token = "0x6000D88")]
		 get { } //Length: 8
		[Address(RVA = "0xE8FB10", Offset = "0xE8FB10", Length = "0xCC")]
		[Token(Token = "0x6000D89")]
		 set { } //Length: 204
	}

	[Token(Token = "0x1700029F")]
	public float dissolveWidth
	{
		[Address(RVA = "0xE8FA34", Offset = "0xE8FA34", Length = "0x8")]
		[Token(Token = "0x6000D86")]
		 get { } //Length: 8
		[Address(RVA = "0xE8FA3C", Offset = "0xE8FA3C", Length = "0xCC")]
		[Token(Token = "0x6000D87")]
		 set { } //Length: 204
	}

	[Token(Token = "0x170002A2")]
	public float duration
	{
		[Address(RVA = "0xE8FC48", Offset = "0xE8FC48", Length = "0x1C")]
		[Token(Token = "0x6000D8C")]
		 get { } //Length: 28
		[Address(RVA = "0xE8FCD0", Offset = "0xE8FCD0", Length = "0x34")]
		[Token(Token = "0x6000D8D")]
		 set { } //Length: 52
	}

	[Token(Token = "0x1700029A")]
	public float effectFactor
	{
		[Address(RVA = "0xE8F7CC", Offset = "0xE8F7CC", Length = "0x8")]
		[Token(Token = "0x6000D7E")]
		 get { } //Length: 8
		[Address(RVA = "0xE8F7D4", Offset = "0xE8F7D4", Length = "0xCC")]
		[Token(Token = "0x6000D7F")]
		 set { } //Length: 204
	}

	[Token(Token = "0x1700029C")]
	public EffectMode effectMode
	{
		[Address(RVA = "0xE8F978", Offset = "0xE8F978", Length = "0x8")]
		[Token(Token = "0x6000D82")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700029D")]
	public bool keepAspectRatio
	{
		[Address(RVA = "0xE8F980", Offset = "0xE8F980", Length = "0x8")]
		[Token(Token = "0x6000D83")]
		 get { } //Length: 8
		[Address(RVA = "0xE8F988", Offset = "0xE8F988", Length = "0x54")]
		[Token(Token = "0x6000D84")]
		 set { } //Length: 84
	}

	[Token(Token = "0x170002A3")]
	public bool passRayOnHidden
	{
		[Address(RVA = "0xE8FD04", Offset = "0xE8FD04", Length = "0x8")]
		[Token(Token = "0x6000D8E")]
		 get { } //Length: 8
		[Address(RVA = "0xE8FD0C", Offset = "0xE8FD0C", Length = "0x8")]
		[Token(Token = "0x6000D8F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700029E")]
	public virtual ParameterTexture ptex
	{
		[Address(RVA = "0xE8F9DC", Offset = "0xE8F9DC", Length = "0x58")]
		[Token(Token = "0x6000D85")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700029B")]
	public Texture transitionTexture
	{
		[Address(RVA = "0xE8F8A0", Offset = "0xE8F8A0", Length = "0x8")]
		[Token(Token = "0x6000D80")]
		 get { } //Length: 8
		[Address(RVA = "0xE8F8A8", Offset = "0xE8F8A8", Length = "0xD0")]
		[Token(Token = "0x6000D81")]
		 set { } //Length: 208
	}

	[Token(Token = "0x170002A4")]
	public AnimatorUpdateMode updateMode
	{
		[Address(RVA = "0xE8FD14", Offset = "0xE8FD14", Length = "0x1C")]
		[Token(Token = "0x6000D90")]
		 get { } //Length: 28
		[Address(RVA = "0xE8FD30", Offset = "0xE8FD30", Length = "0x20")]
		[Token(Token = "0x6000D91")]
		 set { } //Length: 32
	}

	[Address(RVA = "0xE90704", Offset = "0xE90704", Length = "0x94")]
	[Token(Token = "0x6000D9B")]
	private static UITransitionEffect() { }

	[Address(RVA = "0xE90690", Offset = "0xE90690", Length = "0x74")]
	[Token(Token = "0x6000D9A")]
	public UITransitionEffect() { }

	[Address(RVA = "0xE9079C", Offset = "0xE9079C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000D9D")]
	private void <Hide>b__45_0(float f) { }

	[Address(RVA = "0xE907A8", Offset = "0xE907A8", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x6000D9E")]
	private Material <ModifyMaterial>b__46_0() { }

	[Address(RVA = "0xE90798", Offset = "0xE90798", Length = "0x4")]
	[CompilerGenerated]
	[Token(Token = "0x6000D9C")]
	private void <Show>b__44_0(float f) { }

	[Address(RVA = "0xE8FC64", Offset = "0xE8FC64", Length = "0x6C")]
	[Token(Token = "0x6000D99")]
	private EffectPlayer get__player() { }

	[Address(RVA = "0xE8FBDC", Offset = "0xE8FBDC", Length = "0xC")]
	[Token(Token = "0x6000D8A")]
	public Color get_dissolveColor() { }

	[Address(RVA = "0xE8FB08", Offset = "0xE8FB08", Length = "0x8")]
	[Token(Token = "0x6000D88")]
	public float get_dissolveSoftness() { }

	[Address(RVA = "0xE8FA34", Offset = "0xE8FA34", Length = "0x8")]
	[Token(Token = "0x6000D86")]
	public float get_dissolveWidth() { }

	[Address(RVA = "0xE8FC48", Offset = "0xE8FC48", Length = "0x1C")]
	[Token(Token = "0x6000D8C")]
	public float get_duration() { }

	[Address(RVA = "0xE8F7CC", Offset = "0xE8F7CC", Length = "0x8")]
	[Token(Token = "0x6000D7E")]
	public float get_effectFactor() { }

	[Address(RVA = "0xE8F978", Offset = "0xE8F978", Length = "0x8")]
	[Token(Token = "0x6000D82")]
	public EffectMode get_effectMode() { }

	[Address(RVA = "0xE8F980", Offset = "0xE8F980", Length = "0x8")]
	[Token(Token = "0x6000D83")]
	public bool get_keepAspectRatio() { }

	[Address(RVA = "0xE8FD04", Offset = "0xE8FD04", Length = "0x8")]
	[Token(Token = "0x6000D8E")]
	public bool get_passRayOnHidden() { }

	[Address(RVA = "0xE8F9DC", Offset = "0xE8F9DC", Length = "0x58")]
	[Token(Token = "0x6000D85")]
	public virtual ParameterTexture get_ptex() { }

	[Address(RVA = "0xE8F8A0", Offset = "0xE8F8A0", Length = "0x8")]
	[Token(Token = "0x6000D80")]
	public Texture get_transitionTexture() { }

	[Address(RVA = "0xE8FD14", Offset = "0xE8FD14", Length = "0x1C")]
	[Token(Token = "0x6000D90")]
	public AnimatorUpdateMode get_updateMode() { }

	[Address(RVA = "0xE8FE0C", Offset = "0xE8FE0C", Length = "0xBC")]
	[Token(Token = "0x6000D93")]
	public void Hide(bool reset = true) { }

	[Address(RVA = "0xE8FEC8", Offset = "0xE8FEC8", Length = "0x21C")]
	[Token(Token = "0x6000D94")]
	public virtual void ModifyMaterial() { }

	[Address(RVA = "0xE900E4", Offset = "0xE900E4", Length = "0x31C")]
	[Token(Token = "0x6000D95")]
	public virtual void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0xE9043C", Offset = "0xE9043C", Length = "0x78")]
	[Token(Token = "0x6000D97")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0xE90400", Offset = "0xE90400", Length = "0x3C")]
	[Token(Token = "0x6000D96")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0xE8FBE8", Offset = "0xE8FBE8", Length = "0x60")]
	[Token(Token = "0x6000D8B")]
	public void set_dissolveColor(Color value) { }

	[Address(RVA = "0xE8FB10", Offset = "0xE8FB10", Length = "0xCC")]
	[Token(Token = "0x6000D89")]
	public void set_dissolveSoftness(float value) { }

	[Address(RVA = "0xE8FA3C", Offset = "0xE8FA3C", Length = "0xCC")]
	[Token(Token = "0x6000D87")]
	public void set_dissolveWidth(float value) { }

	[Address(RVA = "0xE8FCD0", Offset = "0xE8FCD0", Length = "0x34")]
	[Token(Token = "0x6000D8D")]
	public void set_duration(float value) { }

	[Address(RVA = "0xE8F7D4", Offset = "0xE8F7D4", Length = "0xCC")]
	[Token(Token = "0x6000D7F")]
	public void set_effectFactor(float value) { }

	[Address(RVA = "0xE8F988", Offset = "0xE8F988", Length = "0x54")]
	[Token(Token = "0x6000D84")]
	public void set_keepAspectRatio(bool value) { }

	[Address(RVA = "0xE8FD0C", Offset = "0xE8FD0C", Length = "0x8")]
	[Token(Token = "0x6000D8F")]
	public void set_passRayOnHidden(bool value) { }

	[Address(RVA = "0xE8F8A8", Offset = "0xE8F8A8", Length = "0xD0")]
	[Token(Token = "0x6000D81")]
	public void set_transitionTexture(Texture value) { }

	[Address(RVA = "0xE8FD30", Offset = "0xE8FD30", Length = "0x20")]
	[Token(Token = "0x6000D91")]
	public void set_updateMode(AnimatorUpdateMode value) { }

	[Address(RVA = "0xE904B4", Offset = "0xE904B4", Length = "0x1DC")]
	[Token(Token = "0x6000D98")]
	protected virtual void SetDirty() { }

	[Address(RVA = "0xE8FD50", Offset = "0xE8FD50", Length = "0xBC")]
	[Token(Token = "0x6000D92")]
	public void Show(bool reset = true) { }

}

