namespace Coffee.UIExtensions;

[AddComponentMenu("UI/UIEffect/UIShiny", 2)]
[Token(Token = "0x200027B")]
public class UIShiny : UIEffectBase
{
	[Token(Token = "0x4000A23")]
	public const string shaderName = "UI/Hidden/UI-Effect-Shiny"; //Field offset: 0x0
	[Token(Token = "0x4000A24")]
	private static readonly ParameterTexture _ptex; //Field offset: 0x0
	[FieldOffset(Offset = "0x5C")]
	[FormerlySerializedAs("m_Location")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000A25")]
	[Tooltip("Location for shiny effect.")]
	private float m_EffectFactor; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000A26")]
	[Tooltip("Width for shiny effect.")]
	private float m_Width; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Range(-180, 180)]
	[SerializeField]
	[Token(Token = "0x4000A27")]
	[Tooltip("Rotation for shiny effect.")]
	private float m_Rotation; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Range(0.01, 1)]
	[SerializeField]
	[Token(Token = "0x4000A28")]
	[Tooltip("Softness for shiny effect.")]
	private float m_Softness; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[FormerlySerializedAs("m_Alpha")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000A29")]
	[Tooltip("Brightness for shiny effect.")]
	private float m_Brightness; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[FormerlySerializedAs("m_Highlight")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000A2A")]
	[Tooltip("Gloss factor for shiny effect.")]
	private float m_Gloss; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Header("Advanced Option")]
	[SerializeField]
	[Token(Token = "0x4000A2B")]
	[Tooltip("The area for effect.")]
	protected EffectArea m_EffectArea; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x4000A2C")]
	private EffectPlayer m_Player; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x4000A2D")]
	private bool m_Play; //Field offset: 0x80
	[FieldOffset(Offset = "0x81")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x4000A2E")]
	private bool m_Loop; //Field offset: 0x81
	[FieldOffset(Offset = "0x84")]
	[HideInInspector]
	[Obsolete]
	[Range(0.1, 10)]
	[SerializeField]
	[Token(Token = "0x4000A2F")]
	private float m_Duration; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[HideInInspector]
	[Obsolete]
	[Range(0, 10)]
	[SerializeField]
	[Token(Token = "0x4000A30")]
	private float m_LoopDelay; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x4000A31")]
	private AnimatorUpdateMode m_UpdateMode; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000A32")]
	private float _lastRotation; //Field offset: 0x90

	[Token(Token = "0x17000299")]
	private EffectPlayer _player
	{
		[Address(RVA = "0xE8ED60", Offset = "0xE8ED60", Length = "0x6C")]
		[Token(Token = "0x6000D7A")]
		private get { } //Length: 108
	}

	[Obsolete("Use brightness instead (UnityUpgradable) -> brightness")]
	[Token(Token = "0x1700028D")]
	public float alpha
	{
		[Address(RVA = "0xE8E900", Offset = "0xE8E900", Length = "0x8")]
		[Token(Token = "0x6000D5D")]
		 get { } //Length: 8
		[Address(RVA = "0xE8E908", Offset = "0xE8E908", Length = "0xCC")]
		[Token(Token = "0x6000D5E")]
		 set { } //Length: 204
	}

	[Token(Token = "0x1700028E")]
	public float brightness
	{
		[Address(RVA = "0xE8E9D4", Offset = "0xE8E9D4", Length = "0x8")]
		[Token(Token = "0x6000D5F")]
		 get { } //Length: 8
		[Address(RVA = "0xE8E9DC", Offset = "0xE8E9DC", Length = "0xCC")]
		[Token(Token = "0x6000D60")]
		 set { } //Length: 204
	}

	[Token(Token = "0x17000295")]
	public float duration
	{
		[Address(RVA = "0xE8EE30", Offset = "0xE8EE30", Length = "0x1C")]
		[Token(Token = "0x6000D6D")]
		 get { } //Length: 28
		[Address(RVA = "0xE8EE4C", Offset = "0xE8EE4C", Length = "0x34")]
		[Token(Token = "0x6000D6E")]
		 set { } //Length: 52
	}

	[Token(Token = "0x17000292")]
	public EffectArea effectArea
	{
		[Address(RVA = "0xE8ED14", Offset = "0xE8ED14", Length = "0x8")]
		[Token(Token = "0x6000D67")]
		 get { } //Length: 8
		[Address(RVA = "0xE8ED1C", Offset = "0xE8ED1C", Length = "0x28")]
		[Token(Token = "0x6000D68")]
		 set { } //Length: 40
	}

	[Token(Token = "0x1700028A")]
	public float effectFactor
	{
		[Address(RVA = "0xE8E680", Offset = "0xE8E680", Length = "0x8")]
		[Token(Token = "0x6000D57")]
		 get { } //Length: 8
		[Address(RVA = "0xE8E688", Offset = "0xE8E688", Length = "0xCC")]
		[Token(Token = "0x6000D58")]
		 set { } //Length: 204
	}

	[Token(Token = "0x17000290")]
	public float gloss
	{
		[Address(RVA = "0xE8EB7C", Offset = "0xE8EB7C", Length = "0x8")]
		[Token(Token = "0x6000D63")]
		 get { } //Length: 8
		[Address(RVA = "0xE8EB84", Offset = "0xE8EB84", Length = "0xCC")]
		[Token(Token = "0x6000D64")]
		 set { } //Length: 204
	}

	[Obsolete("Use gloss instead (UnityUpgradable) -> gloss")]
	[Token(Token = "0x1700028F")]
	public float highlight
	{
		[Address(RVA = "0xE8EAA8", Offset = "0xE8EAA8", Length = "0x8")]
		[Token(Token = "0x6000D61")]
		 get { } //Length: 8
		[Address(RVA = "0xE8EAB0", Offset = "0xE8EAB0", Length = "0xCC")]
		[Token(Token = "0x6000D62")]
		 set { } //Length: 204
	}

	[Obsolete("Use effectFactor instead (UnityUpgradable) -> effectFactor")]
	[Token(Token = "0x17000289")]
	public float location
	{
		[Address(RVA = "0xE8E5AC", Offset = "0xE8E5AC", Length = "0x8")]
		[Token(Token = "0x6000D55")]
		 get { } //Length: 8
		[Address(RVA = "0xE8E5B4", Offset = "0xE8E5B4", Length = "0xCC")]
		[Token(Token = "0x6000D56")]
		 set { } //Length: 204
	}

	[Obsolete]
	[Token(Token = "0x17000294")]
	public bool loop
	{
		[Address(RVA = "0xE8EDF0", Offset = "0xE8EDF0", Length = "0x1C")]
		[Token(Token = "0x6000D6B")]
		 get { } //Length: 28
		[Address(RVA = "0xE8EE0C", Offset = "0xE8EE0C", Length = "0x24")]
		[Token(Token = "0x6000D6C")]
		 set { } //Length: 36
	}

	[Obsolete]
	[Token(Token = "0x17000296")]
	public float loopDelay
	{
		[Address(RVA = "0xE8EE80", Offset = "0xE8EE80", Length = "0x1C")]
		[Token(Token = "0x6000D6F")]
		 get { } //Length: 28
		[Address(RVA = "0xE8EE9C", Offset = "0xE8EE9C", Length = "0x30")]
		[Token(Token = "0x6000D70")]
		 set { } //Length: 48
	}

	[Obsolete("Use Play/Stop method instead")]
	[Token(Token = "0x17000293")]
	public bool play
	{
		[Address(RVA = "0xE8ED44", Offset = "0xE8ED44", Length = "0x1C")]
		[Token(Token = "0x6000D69")]
		 get { } //Length: 28
		[Address(RVA = "0xE8EDCC", Offset = "0xE8EDCC", Length = "0x24")]
		[Token(Token = "0x6000D6A")]
		 set { } //Length: 36
	}

	[Token(Token = "0x17000298")]
	public virtual ParameterTexture ptex
	{
		[Address(RVA = "0xE8EF08", Offset = "0xE8EF08", Length = "0x58")]
		[Token(Token = "0x6000D73")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000291")]
	public float rotation
	{
		[Address(RVA = "0xE8EC50", Offset = "0xE8EC50", Length = "0x8")]
		[Token(Token = "0x6000D65")]
		 get { } //Length: 8
		[Address(RVA = "0xE8EC58", Offset = "0xE8EC58", Length = "0xBC")]
		[Token(Token = "0x6000D66")]
		 set { } //Length: 188
	}

	[Token(Token = "0x1700028C")]
	public float softness
	{
		[Address(RVA = "0xE8E828", Offset = "0xE8E828", Length = "0x8")]
		[Token(Token = "0x6000D5B")]
		 get { } //Length: 8
		[Address(RVA = "0xE8E830", Offset = "0xE8E830", Length = "0xD0")]
		[Token(Token = "0x6000D5C")]
		 set { } //Length: 208
	}

	[Token(Token = "0x17000297")]
	public AnimatorUpdateMode updateMode
	{
		[Address(RVA = "0xE8EECC", Offset = "0xE8EECC", Length = "0x1C")]
		[Token(Token = "0x6000D71")]
		 get { } //Length: 28
		[Address(RVA = "0xE8EEE8", Offset = "0xE8EEE8", Length = "0x20")]
		[Token(Token = "0x6000D72")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700028B")]
	public float width
	{
		[Address(RVA = "0xE8E754", Offset = "0xE8E754", Length = "0x8")]
		[Token(Token = "0x6000D59")]
		 get { } //Length: 8
		[Address(RVA = "0xE8E75C", Offset = "0xE8E75C", Length = "0xCC")]
		[Token(Token = "0x6000D5A")]
		 set { } //Length: 204
	}

	[Address(RVA = "0xE8F734", Offset = "0xE8F734", Length = "0x94")]
	[Token(Token = "0x6000D7C")]
	private static UIShiny() { }

	[Address(RVA = "0xE8F6C4", Offset = "0xE8F6C4", Length = "0x70")]
	[Token(Token = "0x6000D7B")]
	public UIShiny() { }

	[Address(RVA = "0xE8F7C8", Offset = "0xE8F7C8", Length = "0x4")]
	[CompilerGenerated]
	[Token(Token = "0x6000D7D")]
	private void <OnEnable>b__62_0(float f) { }

	[Address(RVA = "0xE8ED60", Offset = "0xE8ED60", Length = "0x6C")]
	[Token(Token = "0x6000D7A")]
	private EffectPlayer get__player() { }

	[Address(RVA = "0xE8E900", Offset = "0xE8E900", Length = "0x8")]
	[Token(Token = "0x6000D5D")]
	public float get_alpha() { }

	[Address(RVA = "0xE8E9D4", Offset = "0xE8E9D4", Length = "0x8")]
	[Token(Token = "0x6000D5F")]
	public float get_brightness() { }

	[Address(RVA = "0xE8EE30", Offset = "0xE8EE30", Length = "0x1C")]
	[Token(Token = "0x6000D6D")]
	public float get_duration() { }

	[Address(RVA = "0xE8ED14", Offset = "0xE8ED14", Length = "0x8")]
	[Token(Token = "0x6000D67")]
	public EffectArea get_effectArea() { }

	[Address(RVA = "0xE8E680", Offset = "0xE8E680", Length = "0x8")]
	[Token(Token = "0x6000D57")]
	public float get_effectFactor() { }

	[Address(RVA = "0xE8EB7C", Offset = "0xE8EB7C", Length = "0x8")]
	[Token(Token = "0x6000D63")]
	public float get_gloss() { }

	[Address(RVA = "0xE8EAA8", Offset = "0xE8EAA8", Length = "0x8")]
	[Token(Token = "0x6000D61")]
	public float get_highlight() { }

	[Address(RVA = "0xE8E5AC", Offset = "0xE8E5AC", Length = "0x8")]
	[Token(Token = "0x6000D55")]
	public float get_location() { }

	[Address(RVA = "0xE8EDF0", Offset = "0xE8EDF0", Length = "0x1C")]
	[Token(Token = "0x6000D6B")]
	public bool get_loop() { }

	[Address(RVA = "0xE8EE80", Offset = "0xE8EE80", Length = "0x1C")]
	[Token(Token = "0x6000D6F")]
	public float get_loopDelay() { }

	[Address(RVA = "0xE8ED44", Offset = "0xE8ED44", Length = "0x1C")]
	[Token(Token = "0x6000D69")]
	public bool get_play() { }

	[Address(RVA = "0xE8EF08", Offset = "0xE8EF08", Length = "0x58")]
	[Token(Token = "0x6000D73")]
	public virtual ParameterTexture get_ptex() { }

	[Address(RVA = "0xE8EC50", Offset = "0xE8EC50", Length = "0x8")]
	[Token(Token = "0x6000D65")]
	public float get_rotation() { }

	[Address(RVA = "0xE8E828", Offset = "0xE8E828", Length = "0x8")]
	[Token(Token = "0x6000D5B")]
	public float get_softness() { }

	[Address(RVA = "0xE8EECC", Offset = "0xE8EECC", Length = "0x1C")]
	[Token(Token = "0x6000D71")]
	public AnimatorUpdateMode get_updateMode() { }

	[Address(RVA = "0xE8E754", Offset = "0xE8E754", Length = "0x8")]
	[Token(Token = "0x6000D59")]
	public float get_width() { }

	[Address(RVA = "0xE8F024", Offset = "0xE8F024", Length = "0x3B8")]
	[Token(Token = "0x6000D76")]
	public virtual void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0xE8F000", Offset = "0xE8F000", Length = "0x24")]
	[Token(Token = "0x6000D75")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0xE8EF60", Offset = "0xE8EF60", Length = "0xA0")]
	[Token(Token = "0x6000D74")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0xE8F3DC", Offset = "0xE8F3DC", Length = "0x2C")]
	[Token(Token = "0x6000D77")]
	public void Play(bool reset = true) { }

	[Address(RVA = "0xE8E908", Offset = "0xE8E908", Length = "0xCC")]
	[Token(Token = "0x6000D5E")]
	public void set_alpha(float value) { }

	[Address(RVA = "0xE8E9DC", Offset = "0xE8E9DC", Length = "0xCC")]
	[Token(Token = "0x6000D60")]
	public void set_brightness(float value) { }

	[Address(RVA = "0xE8EE4C", Offset = "0xE8EE4C", Length = "0x34")]
	[Token(Token = "0x6000D6E")]
	public void set_duration(float value) { }

	[Address(RVA = "0xE8ED1C", Offset = "0xE8ED1C", Length = "0x28")]
	[Token(Token = "0x6000D68")]
	public void set_effectArea(EffectArea value) { }

	[Address(RVA = "0xE8E688", Offset = "0xE8E688", Length = "0xCC")]
	[Token(Token = "0x6000D58")]
	public void set_effectFactor(float value) { }

	[Address(RVA = "0xE8EB84", Offset = "0xE8EB84", Length = "0xCC")]
	[Token(Token = "0x6000D64")]
	public void set_gloss(float value) { }

	[Address(RVA = "0xE8EAB0", Offset = "0xE8EAB0", Length = "0xCC")]
	[Token(Token = "0x6000D62")]
	public void set_highlight(float value) { }

	[Address(RVA = "0xE8E5B4", Offset = "0xE8E5B4", Length = "0xCC")]
	[Token(Token = "0x6000D56")]
	public void set_location(float value) { }

	[Address(RVA = "0xE8EE0C", Offset = "0xE8EE0C", Length = "0x24")]
	[Token(Token = "0x6000D6C")]
	public void set_loop(bool value) { }

	[Address(RVA = "0xE8EE9C", Offset = "0xE8EE9C", Length = "0x30")]
	[Token(Token = "0x6000D70")]
	public void set_loopDelay(float value) { }

	[Address(RVA = "0xE8EDCC", Offset = "0xE8EDCC", Length = "0x24")]
	[Token(Token = "0x6000D6A")]
	public void set_play(bool value) { }

	[Address(RVA = "0xE8EC58", Offset = "0xE8EC58", Length = "0xBC")]
	[Token(Token = "0x6000D66")]
	public void set_rotation(float value) { }

	[Address(RVA = "0xE8E830", Offset = "0xE8E830", Length = "0xD0")]
	[Token(Token = "0x6000D5C")]
	public void set_softness(float value) { }

	[Address(RVA = "0xE8EEE8", Offset = "0xE8EEE8", Length = "0x20")]
	[Token(Token = "0x6000D72")]
	public void set_updateMode(AnimatorUpdateMode value) { }

	[Address(RVA = "0xE8E75C", Offset = "0xE8E75C", Length = "0xCC")]
	[Token(Token = "0x6000D5A")]
	public void set_width(float value) { }

	[Address(RVA = "0xE8F45C", Offset = "0xE8F45C", Length = "0x268")]
	[Token(Token = "0x6000D79")]
	protected virtual void SetDirty() { }

	[Address(RVA = "0xE8F408", Offset = "0xE8F408", Length = "0x54")]
	[Token(Token = "0x6000D78")]
	public void Stop(bool reset = true) { }

}

