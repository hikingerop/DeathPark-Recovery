namespace UnityEngine.Rendering;

[Token(Token = "0x200021C")]
public sealed class VolumeStack : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000978")]
	internal readonly Dictionary<Type, VolumeComponent> components; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000979")]
	internal VolumeParameter[] parameters; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400097A")]
	internal bool requiresReset; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x400097B")]
	internal bool requiresResetForAllProperties; //Field offset: 0x21
	[CompilerGenerated]
	[FieldOffset(Offset = "0x22")]
	[Token(Token = "0x400097C")]
	private bool <isValid>k__BackingField; //Field offset: 0x22

	[Token(Token = "0x170001E3")]
	public private bool isValid
	{
		[Address(RVA = "0x195C98C", Offset = "0x195C98C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EAB")]
		 get { } //Length: 8
		[Address(RVA = "0x195C994", Offset = "0x195C994", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EAC")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x195C41C", Offset = "0x195C41C", Length = "0x84")]
	[Token(Token = "0x6000EA5")]
	internal VolumeStack() { }

	[Address(RVA = "0x195C4A0", Offset = "0x195C4A0", Length = "0x29C")]
	[Token(Token = "0x6000EA6")]
	internal void Clear() { }

	[Address(RVA = "0x195C974", Offset = "0x195C974", Length = "0x18")]
	[Token(Token = "0x6000EAA")]
	public override void Dispose() { }

	[Address(RVA = "0x195C98C", Offset = "0x195C98C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EAB")]
	public bool get_isValid() { }

	[Address(RVA = "0xF60588", Offset = "0xF60588", Length = "0xB0")]
	[Token(Token = "0x6000EA8")]
	public T GetComponent() { }

	[Address(RVA = "0x195C904", Offset = "0x195C904", Length = "0x70")]
	[Token(Token = "0x6000EA9")]
	public VolumeComponent GetComponent(Type type) { }

	[Address(RVA = "0x195C73C", Offset = "0x195C73C", Length = "0x1C8")]
	[Token(Token = "0x6000EA7")]
	internal void Reload(Type[] componentTypes) { }

	[Address(RVA = "0x195C994", Offset = "0x195C994", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EAC")]
	private void set_isValid(bool value) { }

}

