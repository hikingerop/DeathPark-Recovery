namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200055D")]
internal struct TextCoreSettings : IEquatable<TextCoreSettings>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012C0")]
	public Color faceColor; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40012C1")]
	public Color outlineColor; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40012C2")]
	public float outlineWidth; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40012C3")]
	public Color underlayColor; //Field offset: 0x24
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40012C4")]
	public Vector2 underlayOffset; //Field offset: 0x34
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40012C5")]
	public float underlaySoftness; //Field offset: 0x3C

	[Address(RVA = "0x1BE2258", Offset = "0x1BE2258", Length = "0x90")]
	[Token(Token = "0x6002628")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1BE22E8", Offset = "0x1BE22E8", Length = "0xF4")]
	[Token(Token = "0x6002629")]
	public override bool Equals(TextCoreSettings other) { }

	[Address(RVA = "0x1BE23DC", Offset = "0x1BE23DC", Length = "0x190")]
	[Token(Token = "0x600262A")]
	public virtual int GetHashCode() { }

}

