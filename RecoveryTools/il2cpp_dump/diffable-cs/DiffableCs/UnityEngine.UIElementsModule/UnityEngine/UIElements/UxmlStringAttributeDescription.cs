namespace UnityEngine.UIElements;

[Token(Token = "0x2000493")]
public class UxmlStringAttributeDescription : TypedUxmlAttributeDescription<String>
{
	[CompilerGenerated]
	[Token(Token = "0x2000494")]
	private sealed class <>c
	{
		[Token(Token = "0x4000F41")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000F42")]
		public static Func<String, String, String> <>9__3_0; //Field offset: 0x8
		[Token(Token = "0x4000F43")]
		public static Func<String, String, String> <>9__4_0; //Field offset: 0x10

		[Address(RVA = "0x1BAE380", Offset = "0x1BAE380", Length = "0x5C")]
		[Token(Token = "0x600225A")]
		private static <>c() { }

		[Address(RVA = "0x1BAE3DC", Offset = "0x1BAE3DC", Length = "0x8")]
		[Token(Token = "0x600225B")]
		public <>c() { }

		[Address(RVA = "0x1BAE3E4", Offset = "0x1BAE3E4", Length = "0x8")]
		[Token(Token = "0x600225C")]
		internal string <GetValueFromBag>b__3_0(string s, string t) { }

		[Address(RVA = "0x1BAE3EC", Offset = "0x1BAE3EC", Length = "0x8")]
		[Token(Token = "0x600225D")]
		internal string <TryGetValueFromBag>b__4_0(string s, string t) { }

	}


	[Address(RVA = "0x1BA242C", Offset = "0x1BA242C", Length = "0xC4")]
	[Token(Token = "0x6002257")]
	public UxmlStringAttributeDescription() { }

	[Address(RVA = "0x1BADF70", Offset = "0x1BADF70", Length = "0x200")]
	[Token(Token = "0x6002258")]
	public virtual string GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0x1BAE170", Offset = "0x1BAE170", Length = "0x210")]
	[Token(Token = "0x6002259")]
	public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref string value) { }

}

