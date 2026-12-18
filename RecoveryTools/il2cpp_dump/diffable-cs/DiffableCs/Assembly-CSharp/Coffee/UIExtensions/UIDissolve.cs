namespace Coffee.UIExtensions;

[AddComponentMenu("UI/UIEffect/UIDissolve", 3)]
[Token(Token = "0x200026D")]
public class UIDissolve : UIEffectBase
{
	[Token(Token = "0x40009AB")]
	public const string shaderName = "UI/Hidden/UI-Effect-Dissolve"; //Field offset: 0x0
	[Token(Token = "0x40009AC")]
	private static readonly ParameterTexture _ptex; //Field offset: 0x0
	[FieldOffset(Offset = "0x5C")]
	[FormerlySerializedAs("m_Location")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40009AD")]
	[Tooltip("Current location[0-1] for dissolve effect. 0 is not dissolved, 1 is completely dissolved.")]
	private float m_EffectFactor; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40009AE")]
	[Tooltip("Edge width.")]
	private float m_Width; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40009AF")]
	[Tooltip("Edge softness.")]
	private float m_Softness; //Field offset: 0x64
	[ColorUsage(False)]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x40009B0")]
	[Tooltip("Edge color.")]
	private Color m_Color; //Field offset: 0x68
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x40009B1")]
	[Tooltip("Edge color effect mode.")]
	private ColorMode m_ColorMode; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[Token(Token = "0x40009B2")]
	[Tooltip("Noise texture for dissolving (single channel texture).")]
	private Texture m_NoiseTexture; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Header("Advanced Option")]
	[SerializeField]
	[Token(Token = "0x40009B3")]
	[Tooltip("The area for effect.")]
	protected EffectArea m_EffectArea; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[SerializeField]
	[Token(Token = "0x40009B4")]
	[Tooltip("Keep effect aspect ratio.")]
	private bool m_KeepAspectRatio; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Header("Effect Player")]
	[SerializeField]
	[Token(Token = "0x40009B5")]
	private EffectPlayer m_Player; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[FormerlySerializedAs("m_ReverseAnimation")]
	[SerializeField]
	[Token(Token = "0x40009B6")]
	[Tooltip("Reverse the dissolve effect.")]
	private bool m_Reverse; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[HideInInspector]
	[Obsolete]
	[Range(0.1, 10)]
	[SerializeField]
	[Token(Token = "0x40009B7")]
	private float m_Duration; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x40009B8")]
	private AnimatorUpdateMode m_UpdateMode; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40009B9")]
	private MaterialCache _materialCache; //Field offset: 0xA8

	[Token(Token = "0x17000248")]
	private EffectPlayer _player
	{
		[Address(RVA = "0xE88C8C", Offset = "0xE88C8C", Length = "0x6C")]
		[Token(Token = "0x6000CB6")]
		private get { } //Length: 108
	}

	[Token(Token = "0x1700023C")]
	public Color color
	{
		[Address(RVA = "0xE88A54", Offset = "0xE88A54", Length = "0xC")]
		[Token(Token = "0x6000C99")]
		 get { } //Length: 12
		[Address(RVA = "0xE88A60", Offset = "0xE88A60", Length = "0x60")]
		[Token(Token = "0x6000C9A")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000240")]
	public ColorMode colorMode
	{
		[Address(RVA = "0xE88C68", Offset = "0xE88C68", Length = "0x8")]
		[Token(Token = "0x6000CA1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000243")]
	public float duration
	{
		[Address(RVA = "0xE88D5C", Offset = "0xE88D5C", Length = "0x1C")]
		[Token(Token = "0x6000CA6")]
		 get { } //Length: 28
		[Address(RVA = "0xE88D78", Offset = "0xE88D78", Length = "0x34")]
		[Token(Token = "0x6000CA7")]
		 set { } //Length: 52
	}

	[Token(Token = "0x1700023E")]
	public EffectArea effectArea
	{
		[Address(RVA = "0xE88C08", Offset = "0xE88C08", Length = "0x8")]
		[Token(Token = "0x6000C9D")]
		 get { } //Length: 8
		[Address(RVA = "0xE88C10", Offset = "0xE88C10", Length = "0x28")]
		[Token(Token = "0x6000C9E")]
		 set { } //Length: 40
	}

	[Token(Token = "0x17000239")]
	public float effectFactor
	{
		[Address(RVA = "0xE887D8", Offset = "0xE887D8", Length = "0x8")]
		[Token(Token = "0x6000C93")]
		 get { } //Length: 8
		[Address(RVA = "0xE887E0", Offset = "0xE887E0", Length = "0xCC")]
		[Token(Token = "0x6000C94")]
		 set { } //Length: 204
	}

	[Token(Token = "0x1700023F")]
	public bool keepAspectRatio
	{
		[Address(RVA = "0xE88C38", Offset = "0xE88C38", Length = "0x8")]
		[Token(Token = "0x6000C9F")]
		 get { } //Length: 8
		[Address(RVA = "0xE88C40", Offset = "0xE88C40", Length = "0x28")]
		[Token(Token = "0x6000CA0")]
		 set { } //Length: 40
	}

	[Obsolete("Use effectFactor instead (UnityUpgradable) -> effectFactor")]
	[Token(Token = "0x17000238")]
	public float location
	{
		[Address(RVA = "0xE88704", Offset = "0xE88704", Length = "0x8")]
		[Token(Token = "0x6000C91")]
		 get { } //Length: 8
		[Address(RVA = "0xE8870C", Offset = "0xE8870C", Length = "0xCC")]
		[Token(Token = "0x6000C92")]
		 set { } //Length: 204
	}

	[Obsolete]
	[Token(Token = "0x17000242")]
	public bool loop
	{
		[Address(RVA = "0xE88D1C", Offset = "0xE88D1C", Length = "0x1C")]
		[Token(Token = "0x6000CA4")]
		 get { } //Length: 28
		[Address(RVA = "0xE88D38", Offset = "0xE88D38", Length = "0x24")]
		[Token(Token = "0x6000CA5")]
		 set { } //Length: 36
	}

	[Obsolete]
	[Token(Token = "0x17000244")]
	public float loopDelay
	{
		[Address(RVA = "0xE88DAC", Offset = "0xE88DAC", Length = "0x1C")]
		[Token(Token = "0x6000CA8")]
		 get { } //Length: 28
		[Address(RVA = "0xE88DC8", Offset = "0xE88DC8", Length = "0x30")]
		[Token(Token = "0x6000CA9")]
		 set { } //Length: 48
	}

	[Token(Token = "0x1700023D")]
	public Texture noiseTexture
	{
		[Address(RVA = "0xE88AC0", Offset = "0xE88AC0", Length = "0x78")]
		[Token(Token = "0x6000C9B")]
		 get { } //Length: 120
		[Address(RVA = "0xE88B38", Offset = "0xE88B38", Length = "0xD0")]
		[Token(Token = "0x6000C9C")]
		 set { } //Length: 208
	}

	[Obsolete("Use Play/Stop method instead")]
	[Token(Token = "0x17000241")]
	public bool play
	{
		[Address(RVA = "0xE88C70", Offset = "0xE88C70", Length = "0x1C")]
		[Token(Token = "0x6000CA2")]
		 get { } //Length: 28
		[Address(RVA = "0xE88CF8", Offset = "0xE88CF8", Length = "0x24")]
		[Token(Token = "0x6000CA3")]
		 set { } //Length: 36
	}

	[Token(Token = "0x17000247")]
	public virtual ParameterTexture ptex
	{
		[Address(RVA = "0xE88E44", Offset = "0xE88E44", Length = "0x58")]
		[Token(Token = "0x6000CAE")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000246")]
	public bool reverse
	{
		[Address(RVA = "0xE88E34", Offset = "0xE88E34", Length = "0x8")]
		[Token(Token = "0x6000CAC")]
		 get { } //Length: 8
		[Address(RVA = "0xE88E3C", Offset = "0xE88E3C", Length = "0x8")]
		[Token(Token = "0x6000CAD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700023B")]
	public float softness
	{
		[Address(RVA = "0xE88980", Offset = "0xE88980", Length = "0x8")]
		[Token(Token = "0x6000C97")]
		 get { } //Length: 8
		[Address(RVA = "0xE88988", Offset = "0xE88988", Length = "0xCC")]
		[Token(Token = "0x6000C98")]
		 set { } //Length: 204
	}

	[Token(Token = "0x17000245")]
	public AnimatorUpdateMode updateMode
	{
		[Address(RVA = "0xE88DF8", Offset = "0xE88DF8", Length = "0x1C")]
		[Token(Token = "0x6000CAA")]
		 get { } //Length: 28
		[Address(RVA = "0xE88E14", Offset = "0xE88E14", Length = "0x20")]
		[Token(Token = "0x6000CAB")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700023A")]
	public float width
	{
		[Address(RVA = "0xE888AC", Offset = "0xE888AC", Length = "0x8")]
		[Token(Token = "0x6000C95")]
		 get { } //Length: 8
		[Address(RVA = "0xE888B4", Offset = "0xE888B4", Length = "0xCC")]
		[Token(Token = "0x6000C96")]
		 set { } //Length: 204
	}

	[Address(RVA = "0xE89774", Offset = "0xE89774", Length = "0x94")]
	[Token(Token = "0x6000CB8")]
	private static UIDissolve() { }

	[Address(RVA = "0xE896F4", Offset = "0xE896F4", Length = "0x80")]
	[Token(Token = "0x6000CB7")]
	public UIDissolve() { }

	[Address(RVA = "0xE89808", Offset = "0xE89808", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x6000CB9")]
	private Material <ModifyMaterial>b__60_0() { }

	[Address(RVA = "0xE898FC", Offset = "0xE898FC", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000CBA")]
	private void <OnEnable>b__65_0(float f) { }

	[Address(RVA = "0xE88C8C", Offset = "0xE88C8C", Length = "0x6C")]
	[Token(Token = "0x6000CB6")]
	private EffectPlayer get__player() { }

	[Address(RVA = "0xE88A54", Offset = "0xE88A54", Length = "0xC")]
	[Token(Token = "0x6000C99")]
	public Color get_color() { }

	[Address(RVA = "0xE88C68", Offset = "0xE88C68", Length = "0x8")]
	[Token(Token = "0x6000CA1")]
	public ColorMode get_colorMode() { }

	[Address(RVA = "0xE88D5C", Offset = "0xE88D5C", Length = "0x1C")]
	[Token(Token = "0x6000CA6")]
	public float get_duration() { }

	[Address(RVA = "0xE88C08", Offset = "0xE88C08", Length = "0x8")]
	[Token(Token = "0x6000C9D")]
	public EffectArea get_effectArea() { }

	[Address(RVA = "0xE887D8", Offset = "0xE887D8", Length = "0x8")]
	[Token(Token = "0x6000C93")]
	public float get_effectFactor() { }

	[Address(RVA = "0xE88C38", Offset = "0xE88C38", Length = "0x8")]
	[Token(Token = "0x6000C9F")]
	public bool get_keepAspectRatio() { }

	[Address(RVA = "0xE88704", Offset = "0xE88704", Length = "0x8")]
	[Token(Token = "0x6000C91")]
	public float get_location() { }

	[Address(RVA = "0xE88D1C", Offset = "0xE88D1C", Length = "0x1C")]
	[Token(Token = "0x6000CA4")]
	public bool get_loop() { }

	[Address(RVA = "0xE88DAC", Offset = "0xE88DAC", Length = "0x1C")]
	[Token(Token = "0x6000CA8")]
	public float get_loopDelay() { }

	[Address(RVA = "0xE88AC0", Offset = "0xE88AC0", Length = "0x78")]
	[Token(Token = "0x6000C9B")]
	public Texture get_noiseTexture() { }

	[Address(RVA = "0xE88C70", Offset = "0xE88C70", Length = "0x1C")]
	[Token(Token = "0x6000CA2")]
	public bool get_play() { }

	[Address(RVA = "0xE88E44", Offset = "0xE88E44", Length = "0x58")]
	[Token(Token = "0x6000CAE")]
	public virtual ParameterTexture get_ptex() { }

	[Address(RVA = "0xE88E34", Offset = "0xE88E34", Length = "0x8")]
	[Token(Token = "0x6000CAC")]
	public bool get_reverse() { }

	[Address(RVA = "0xE88980", Offset = "0xE88980", Length = "0x8")]
	[Token(Token = "0x6000C97")]
	public float get_softness() { }

	[Address(RVA = "0xE88DF8", Offset = "0xE88DF8", Length = "0x1C")]
	[Token(Token = "0x6000CAA")]
	public AnimatorUpdateMode get_updateMode() { }

	[Address(RVA = "0xE888AC", Offset = "0xE888AC", Length = "0x8")]
	[Token(Token = "0x6000C95")]
	public float get_width() { }

	[Address(RVA = "0xE88E9C", Offset = "0xE88E9C", Length = "0x21C")]
	[Token(Token = "0x6000CAF")]
	public virtual void ModifyMaterial() { }

	[Address(RVA = "0xE890B8", Offset = "0xE890B8", Length = "0x324")]
	[Token(Token = "0x6000CB0")]
	public virtual void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0xE8967C", Offset = "0xE8967C", Length = "0x78")]
	[Token(Token = "0x6000CB5")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0xE895DC", Offset = "0xE895DC", Length = "0xA0")]
	[Token(Token = "0x6000CB4")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0xE8955C", Offset = "0xE8955C", Length = "0x2C")]
	[Token(Token = "0x6000CB2")]
	public void Play(bool reset = true) { }

	[Address(RVA = "0xE88A60", Offset = "0xE88A60", Length = "0x60")]
	[Token(Token = "0x6000C9A")]
	public void set_color(Color value) { }

	[Address(RVA = "0xE88D78", Offset = "0xE88D78", Length = "0x34")]
	[Token(Token = "0x6000CA7")]
	public void set_duration(float value) { }

	[Address(RVA = "0xE88C10", Offset = "0xE88C10", Length = "0x28")]
	[Token(Token = "0x6000C9E")]
	public void set_effectArea(EffectArea value) { }

	[Address(RVA = "0xE887E0", Offset = "0xE887E0", Length = "0xCC")]
	[Token(Token = "0x6000C94")]
	public void set_effectFactor(float value) { }

	[Address(RVA = "0xE88C40", Offset = "0xE88C40", Length = "0x28")]
	[Token(Token = "0x6000CA0")]
	public void set_keepAspectRatio(bool value) { }

	[Address(RVA = "0xE8870C", Offset = "0xE8870C", Length = "0xCC")]
	[Token(Token = "0x6000C92")]
	public void set_location(float value) { }

	[Address(RVA = "0xE88D38", Offset = "0xE88D38", Length = "0x24")]
	[Token(Token = "0x6000CA5")]
	public void set_loop(bool value) { }

	[Address(RVA = "0xE88DC8", Offset = "0xE88DC8", Length = "0x30")]
	[Token(Token = "0x6000CA9")]
	public void set_loopDelay(float value) { }

	[Address(RVA = "0xE88B38", Offset = "0xE88B38", Length = "0xD0")]
	[Token(Token = "0x6000C9C")]
	public void set_noiseTexture(Texture value) { }

	[Address(RVA = "0xE88CF8", Offset = "0xE88CF8", Length = "0x24")]
	[Token(Token = "0x6000CA3")]
	public void set_play(bool value) { }

	[Address(RVA = "0xE88E3C", Offset = "0xE88E3C", Length = "0x8")]
	[Token(Token = "0x6000CAD")]
	public void set_reverse(bool value) { }

	[Address(RVA = "0xE88988", Offset = "0xE88988", Length = "0xCC")]
	[Token(Token = "0x6000C98")]
	public void set_softness(float value) { }

	[Address(RVA = "0xE88E14", Offset = "0xE88E14", Length = "0x20")]
	[Token(Token = "0x6000CAB")]
	public void set_updateMode(AnimatorUpdateMode value) { }

	[Address(RVA = "0xE888B4", Offset = "0xE888B4", Length = "0xCC")]
	[Token(Token = "0x6000C96")]
	public void set_width(float value) { }

	[Address(RVA = "0xE893DC", Offset = "0xE893DC", Length = "0x180")]
	[Token(Token = "0x6000CB1")]
	protected virtual void SetDirty() { }

	[Address(RVA = "0xE89588", Offset = "0xE89588", Length = "0x54")]
	[Token(Token = "0x6000CB3")]
	public void Stop(bool reset = true) { }

}

