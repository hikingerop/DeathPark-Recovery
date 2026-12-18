namespace UnityEngine.InputForUI;

[Token(Token = "0x200002D")]
internal struct EventSanitizer
{
	[Token(Token = "0x200002E")]
	private interface IEventSanitizer
	{

		[Token(Token = "0x60000ED")]
		public void AfterProviderUpdate() { }

		[Token(Token = "0x60000EC")]
		public void BeforeProviderUpdate() { }

		[Token(Token = "0x60000EE")]
		public void Inspect(in Event ev) { }

		[Token(Token = "0x60000EB")]
		public void Reset() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000DC")]
	private IEventSanitizer[] _sanitizers; //Field offset: 0x0

	[Address(RVA = "0x1A9CC70", Offset = "0x1A9CC70", Length = "0xF8")]
	[Token(Token = "0x60000E9")]
	public void AfterProviderUpdate() { }

	[Address(RVA = "0x1A9CB78", Offset = "0x1A9CB78", Length = "0xF8")]
	[Token(Token = "0x60000E8")]
	public void BeforeProviderUpdate() { }

	[Address(RVA = "0x1A9C710", Offset = "0x1A9C710", Length = "0x100")]
	[Token(Token = "0x60000EA")]
	public void Inspect(in Event ev) { }

	[Address(RVA = "0x1A9C810", Offset = "0x1A9C810", Length = "0x108")]
	[Token(Token = "0x60000E7")]
	public void Reset() { }

}

