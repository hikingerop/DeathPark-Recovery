namespace Coffee.UIExtensions;

[Token(Token = "0x2000261")]
public class EffectPlayer
{
	[CompilerGenerated]
	[Token(Token = "0x2000262")]
	private sealed class <>c
	{
		[Token(Token = "0x4000980")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000981")]
		public static WillRenderCanvases <>9__7_0; //Field offset: 0x8

		[Address(RVA = "0xE8700C", Offset = "0xE8700C", Length = "0x5C")]
		[Token(Token = "0x6000C60")]
		private static <>c() { }

		[Address(RVA = "0xE87068", Offset = "0xE87068", Length = "0x8")]
		[Token(Token = "0x6000C61")]
		public <>c() { }

		[Address(RVA = "0xE87070", Offset = "0xE87070", Length = "0xCC")]
		[Token(Token = "0x6000C62")]
		internal void <OnEnable>b__7_0() { }

	}

	[Token(Token = "0x400097D")]
	private static List<Action> s_UpdateActions; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Header("Effect Player")]
	[Token(Token = "0x4000977")]
	[Tooltip("Playing.")]
	public bool play; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Range(0, 10)]
	[Token(Token = "0x4000978")]
	[Tooltip("Initial play delay.")]
	public float initialPlayDelay; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Range(0.01, 10)]
	[Token(Token = "0x4000979")]
	[Tooltip("Duration.")]
	public float duration; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400097A")]
	[Tooltip("Loop.")]
	public bool loop; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Range(0, 10)]
	[Token(Token = "0x400097B")]
	[Tooltip("Delay before looping.")]
	public float loopDelay; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400097C")]
	[Tooltip("Update mode")]
	public AnimatorUpdateMode updateMode; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400097E")]
	private float _time; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400097F")]
	private Action<Single> _callback; //Field offset: 0x30

	[Address(RVA = "0xE86FFC", Offset = "0xE86FFC", Length = "0x10")]
	[Token(Token = "0x6000C5F")]
	public EffectPlayer() { }

	[Address(RVA = "0xE86DDC", Offset = "0xE86DDC", Length = "0xC4")]
	[Token(Token = "0x6000C5B")]
	public void OnDisable() { }

	[Address(RVA = "0xE86BE4", Offset = "0xE86BE4", Length = "0x1F8")]
	[Token(Token = "0x6000C5A")]
	public void OnEnable(Action<Single> callback = null) { }

	[Address(RVA = "0xE86F00", Offset = "0xE86F00", Length = "0xFC")]
	[Token(Token = "0x6000C5E")]
	private void OnWillRenderCanvases() { }

	[Address(RVA = "0xE86EA0", Offset = "0xE86EA0", Length = "0x1C")]
	[Token(Token = "0x6000C5C")]
	public void Play(bool reset, Action<Single> callback = null) { }

	[Address(RVA = "0xE86EBC", Offset = "0xE86EBC", Length = "0x44")]
	[Token(Token = "0x6000C5D")]
	public void Stop(bool reset) { }

}

