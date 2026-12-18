namespace System;

[Token(Token = "0x20001A7")]
internal class TypeIdentifiers
{
	[Token(Token = "0x20001A8")]
	private class Display : ATypeName, TypeIdentifier, TypeName, IEquatable<TypeName>
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000862")]
		private string displayName; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000863")]
		private string internal_name; //Field offset: 0x18

		[Token(Token = "0x1700016A")]
		public virtual string DisplayName
		{
			[Address(RVA = "0x12ECFF4", Offset = "0x12ECFF4", Length = "0x8")]
			[Token(Token = "0x6000FE7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700016B")]
		public override string InternalName
		{
			[Address(RVA = "0x12ECFFC", Offset = "0x12ECFFC", Length = "0x24")]
			[Token(Token = "0x6000FE8")]
			 get { } //Length: 36
		}

		[Address(RVA = "0x12ECFEC", Offset = "0x12ECFEC", Length = "0x8")]
		[Token(Token = "0x6000FE6")]
		internal Display(string displayName) { }

		[Address(RVA = "0x12ECFF4", Offset = "0x12ECFF4", Length = "0x8")]
		[Token(Token = "0x6000FE7")]
		public virtual string get_DisplayName() { }

		[Address(RVA = "0x12ECFFC", Offset = "0x12ECFFC", Length = "0x24")]
		[Token(Token = "0x6000FE8")]
		public override string get_InternalName() { }

		[Address(RVA = "0x12ED020", Offset = "0x12ED020", Length = "0x8")]
		[Token(Token = "0x6000FE9")]
		private string GetInternalName() { }

	}


	[Address(RVA = "0x12ECFA0", Offset = "0x12ECFA0", Length = "0x4C")]
	[Token(Token = "0x6000FE5")]
	internal static TypeIdentifier FromDisplay(string displayName) { }

}

