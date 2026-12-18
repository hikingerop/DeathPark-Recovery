namespace Coffee.UIExtensions;

[ExecuteInEditMode]
[Token(Token = "0x200025C")]
public abstract class BaseMeshEffect : UIBehaviour, IMeshModifier
{
	[Token(Token = "0x4000961")]
	private static readonly Material[] s_EmptyMaterials; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000962")]
	private bool _initialized; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000963")]
	private CanvasRenderer _canvasRenderer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000964")]
	private RectTransform _rectTransform; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000965")]
	private Graphic _graphic; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000966")]
	private Material[] _materials; //Field offset: 0x40

	[Token(Token = "0x17000227")]
	public CanvasRenderer canvasRenderer
	{
		[Address(RVA = "0xE85E44", Offset = "0xE85E44", Length = "0x24")]
		[Token(Token = "0x6000C43")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000226")]
	public Graphic graphic
	{
		[Address(RVA = "0xE85E20", Offset = "0xE85E20", Length = "0x24")]
		[Token(Token = "0x6000C42")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700022D")]
	protected override bool isLegacyMeshModifier
	{
		[Address(RVA = "0xE861F0", Offset = "0xE861F0", Length = "0x8")]
		[Token(Token = "0x6000C4E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700022A")]
	public bool isTMPro
	{
		[Address(RVA = "0xE85E94", Offset = "0xE85E94", Length = "0x8")]
		[Token(Token = "0x6000C46")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700022B")]
	public override Material material
	{
		[Address(RVA = "0xE85E9C", Offset = "0xE85E9C", Length = "0xB4")]
		[Token(Token = "0x6000C47")]
		 get { } //Length: 180
		[Address(RVA = "0xE85F50", Offset = "0xE85F50", Length = "0xC4")]
		[Token(Token = "0x6000C48")]
		 set { } //Length: 196
	}

	[Token(Token = "0x1700022C")]
	public override Material[] materials
	{
		[Address(RVA = "0xE86014", Offset = "0xE86014", Length = "0x120")]
		[Token(Token = "0x6000C49")]
		 get { } //Length: 288
	}

	[Token(Token = "0x17000228")]
	public RectTransform rectTransform
	{
		[Address(RVA = "0xE85E68", Offset = "0xE85E68", Length = "0x24")]
		[Token(Token = "0x6000C44")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000229")]
	public override AdditionalCanvasShaderChannels requiredChannels
	{
		[Address(RVA = "0xE85E8C", Offset = "0xE85E8C", Length = "0x8")]
		[Token(Token = "0x6000C45")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE86580", Offset = "0xE86580", Length = "0x68")]
	[Token(Token = "0x6000C55")]
	private static BaseMeshEffect() { }

	[Address(RVA = "0xE86524", Offset = "0xE86524", Length = "0x5C")]
	[Token(Token = "0x6000C54")]
	protected BaseMeshEffect() { }

	[Address(RVA = "0xE85E44", Offset = "0xE85E44", Length = "0x24")]
	[Token(Token = "0x6000C43")]
	public CanvasRenderer get_canvasRenderer() { }

	[Address(RVA = "0xE85E20", Offset = "0xE85E20", Length = "0x24")]
	[Token(Token = "0x6000C42")]
	public Graphic get_graphic() { }

	[Address(RVA = "0xE861F0", Offset = "0xE861F0", Length = "0x8")]
	[Token(Token = "0x6000C4E")]
	protected override bool get_isLegacyMeshModifier() { }

	[Address(RVA = "0xE85E94", Offset = "0xE85E94", Length = "0x8")]
	[Token(Token = "0x6000C46")]
	public bool get_isTMPro() { }

	[Address(RVA = "0xE85E9C", Offset = "0xE85E9C", Length = "0xB4")]
	[Token(Token = "0x6000C47")]
	public override Material get_material() { }

	[Address(RVA = "0xE86014", Offset = "0xE86014", Length = "0x120")]
	[Token(Token = "0x6000C49")]
	public override Material[] get_materials() { }

	[Address(RVA = "0xE85E68", Offset = "0xE85E68", Length = "0x24")]
	[Token(Token = "0x6000C44")]
	public RectTransform get_rectTransform() { }

	[Address(RVA = "0xE85E8C", Offset = "0xE85E8C", Length = "0x8")]
	[Token(Token = "0x6000C45")]
	public override AdditionalCanvasShaderChannels get_requiredChannels() { }

	[Address(RVA = "0xE861F8", Offset = "0xE861F8", Length = "0xD8")]
	[Token(Token = "0x6000C4F")]
	protected override void Initialize() { }

	[Address(RVA = "0xE86510", Offset = "0xE86510", Length = "0x4")]
	[Token(Token = "0x6000C52")]
	protected override void LateUpdate() { }

	[Address(RVA = "0xE86134", Offset = "0xE86134", Length = "0x4")]
	[Token(Token = "0x6000C4A")]
	public override void ModifyMesh(Mesh mesh) { }

	[Address(RVA = "0xE86138", Offset = "0xE86138", Length = "0x4")]
	[Token(Token = "0x6000C4B")]
	public override void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0xE86514", Offset = "0xE86514", Length = "0x10")]
	[Token(Token = "0x6000C53")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0xE86500", Offset = "0xE86500", Length = "0x10")]
	[Token(Token = "0x6000C51")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0xE862D0", Offset = "0xE862D0", Length = "0x230")]
	[Token(Token = "0x6000C50")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0xE85F50", Offset = "0xE85F50", Length = "0xC4")]
	[Token(Token = "0x6000C48")]
	public override void set_material(Material value) { }

	[Address(RVA = "0xE8613C", Offset = "0xE8613C", Length = "0xB0")]
	[Token(Token = "0x6000C4C")]
	public override void SetVerticesDirty() { }

	[Address(RVA = "0xE861EC", Offset = "0xE861EC", Length = "0x4")]
	[Token(Token = "0x6000C4D")]
	public void ShowTMProWarning(Shader shader, Shader mobileShader, Shader spriteShader, Action<Material> onCreatedMaterial) { }

}

