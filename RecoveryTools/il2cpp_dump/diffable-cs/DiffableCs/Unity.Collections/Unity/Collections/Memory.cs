namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[Token(Token = "0x200001B")]
internal struct Memory
{
	[GenerateTestsForBurstCompatibility]
	[Token(Token = "0x200001C")]
	public struct Unmanaged
	{
		[GenerateTestsForBurstCompatibility]
		[Token(Token = "0x200001D")]
		public struct Array
		{

			[Address(RVA = "0x17A968C", Offset = "0x17A968C", Length = "0xEC")]
			[Token(Token = "0x6000041")]
			private static Void* CustomResize(Void* oldPointer, long oldCount, long newCount, AllocatorHandle allocator, long size, int align) { }

			[Address(RVA = "0x17A9680", Offset = "0x17A9680", Length = "0xC")]
			[Token(Token = "0x6000040")]
			private static bool IsCustom(AllocatorHandle allocator) { }

			[Address(RVA = "0x17A95A0", Offset = "0x17A95A0", Length = "0xE0")]
			[Token(Token = "0x6000042")]
			internal static Void* Resize(Void* oldPointer, long oldCount, long newCount, AllocatorHandle allocator, long size, int align) { }

			[Address(RVA = "0xF62920", Offset = "0xF62920", Length = "0x3334")]
			[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
			[Token(Token = "0x6000043")]
			internal static T* Resize(T* oldPointer, long oldCount, long newCount, AllocatorHandle allocator) { }

		}


		[Address(RVA = "0x17A8FAC", Offset = "0x17A8FAC", Length = "0x1C")]
		[Token(Token = "0x600003D")]
		internal static Void* Allocate(long size, int align, AllocatorHandle allocator) { }

		[Address(RVA = "0x17A8FC8", Offset = "0x17A8FC8", Length = "0x20")]
		[Token(Token = "0x600003E")]
		internal static void Free(Void* pointer, AllocatorHandle allocator) { }

		[Address(RVA = "0xF62420", Offset = "0xF62420", Length = "0x5C")]
		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		[Token(Token = "0x600003F")]
		internal static void Free(T* pointer, AllocatorHandle allocator) { }

	}


}

