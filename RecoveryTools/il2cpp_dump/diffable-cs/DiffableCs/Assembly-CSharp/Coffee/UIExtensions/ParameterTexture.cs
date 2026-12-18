namespace Coffee.UIExtensions;

[Token(Token = "0x2000268")]
public class ParameterTexture
{
	[CompilerGenerated]
	[Token(Token = "0x2000269")]
	private sealed class <>c
	{
		[Token(Token = "0x4000998")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000999")]
		public static WillRenderCanvases <>9__16_0; //Field offset: 0x8

		[Address(RVA = "0xE881FC", Offset = "0xE881FC", Length = "0x5C")]
		[Token(Token = "0x6000C82")]
		private static <>c() { }

		[Address(RVA = "0xE88258", Offset = "0xE88258", Length = "0x8")]
		[Token(Token = "0x6000C83")]
		public <>c() { }

		[Address(RVA = "0xE88260", Offset = "0xE88260", Length = "0xCC")]
		[Token(Token = "0x6000C84")]
		internal void <Initialize>b__16_0() { }

	}

	[Token(Token = "0x4000997")]
	private static List<Action> updates; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400098F")]
	private Texture2D _texture; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000990")]
	private bool _needUpload; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000991")]
	private int _propertyId; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000992")]
	private readonly string _propertyName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000993")]
	private readonly int _channels; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000994")]
	private readonly int _instanceLimit; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000995")]
	private readonly Byte[] _data; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000996")]
	private readonly Stack<Int32> _stack; //Field offset: 0x38

	[Address(RVA = "0xE87770", Offset = "0xE87770", Length = "0x164")]
	[Token(Token = "0x6000C79")]
	public ParameterTexture(int channels, int instanceLimit, string propertyName) { }

	[Address(RVA = "0xE88098", Offset = "0xE88098", Length = "0xBC")]
	[Token(Token = "0x6000C7F")]
	public float GetNormalizedIndex(IParameterTexture target) { }

	[Address(RVA = "0xE87A34", Offset = "0xE87A34", Length = "0x294")]
	[Token(Token = "0x6000C80")]
	private void Initialize() { }

	[Address(RVA = "0xE878D4", Offset = "0xE878D4", Length = "0x160")]
	[Token(Token = "0x6000C7A")]
	public void Register(IParameterTexture target) { }

	[Address(RVA = "0xE87FF8", Offset = "0xE87FF8", Length = "0xA0")]
	[Token(Token = "0x6000C7E")]
	public void RegisterMaterial(Material mat) { }

	[Address(RVA = "0xE87E64", Offset = "0xE87E64", Length = "0x160")]
	[Token(Token = "0x6000C7C")]
	public void SetData(IParameterTexture target, int channelId, byte value) { }

	[Address(RVA = "0xE87FC4", Offset = "0xE87FC4", Length = "0x34")]
	[Token(Token = "0x6000C7D")]
	public void SetData(IParameterTexture target, int channelId, float value) { }

	[Address(RVA = "0xE87CC8", Offset = "0xE87CC8", Length = "0x19C")]
	[Token(Token = "0x6000C7B")]
	public void Unregister(IParameterTexture target) { }

	[Address(RVA = "0xE88154", Offset = "0xE88154", Length = "0xA8")]
	[Token(Token = "0x6000C81")]
	private void UpdateParameterTexture() { }

}

