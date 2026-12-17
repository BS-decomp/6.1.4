using System;
using UnityEngine;

public class Class215
{
	public static void Method00262(IntPtr intPtr949)
	{
		Class334 class334_813 = Class314.Method01031().Method00589(intPtr949);
		Type typeFromHandle = typeof(SkinnedMeshRenderer);
		Class089.Method02098(typeFromHandle, intPtr949, class334_813, 0, 3, 6, 6);
		Class089.Method02101(intPtr949, -3, "BakeMesh", Method04359);
		Class089.Method02101(intPtr949, -3, "GetBlendShapeWeight", Method04357);
		Class089.Method02101(intPtr949, -3, "SetBlendShapeWeight", Method04362);
		Class089.Method02101(intPtr949, -2, "bones", Method04350);
		Class089.Method02101(intPtr949, -2, "rootBone", Method04365);
		Class089.Method02101(intPtr949, -2, "quality", Method04348);
		Class089.Method02101(intPtr949, -2, "sharedMesh", Method04347);
		Class089.Method02101(intPtr949, -2, "updateWhenOffscreen", Method04355);
		Class089.Method02101(intPtr949, -2, "localBounds", Method04361);
		Class089.Method02101(intPtr949, -1, "bones", Method04353);
		Class089.Method02101(intPtr949, -1, "rootBone", Method04352);
		Class089.Method02101(intPtr949, -1, "quality", Method04354);
		Class089.Method02101(intPtr949, -1, "sharedMesh", Method04358);
		Class089.Method02101(intPtr949, -1, "updateWhenOffscreen", Method04356);
		Class089.Method02101(intPtr949, -1, "localBounds", Method04351);
		Class089.Method02100(typeFromHandle, intPtr949, class334_813, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr949, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr949, class334_813);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04347(IntPtr intPtr950)
	{
		try
		{
			Class334 class334_814 = Class314.Method01031().Method00589(intPtr950);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_814.Method06511(intPtr950, 1);
			class334_814.Method03480(intPtr950, skinnedMeshRenderer.sharedMesh);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr950, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04348(IntPtr intPtr951)
	{
		try
		{
			Class334 class334_815 = Class314.Method01031().Method00589(intPtr951);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_815.Method06511(intPtr951, 1);
			class334_815.Method03480(intPtr951, skinnedMeshRenderer.quality);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr951, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr952)
	{
		try
		{
			Class334 class334_816 = Class314.Method01031().Method00589(intPtr952);
			if (Class383.Method07605(intPtr952) == 1)
			{
				SkinnedMeshRenderer renderer19 = new SkinnedMeshRenderer();
				class334_816.Method03480(intPtr952, renderer19);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr952, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr952, "invalid arguments to UnityEngine.SkinnedMeshRenderer constructor!");
	}

	private static int Method04349(IntPtr intPtr953)
	{
		try
		{
			Class334 class334_817 = Class314.Method01033().Method05992(intPtr953);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_817.Method06494(intPtr953, 0);
			int index = Class383.Method07515(intPtr953, 7);
			float blendShapeWeight = skinnedMeshRenderer.GetBlendShapeWeight(index);
			Class383.Method07512(intPtr953, blendShapeWeight);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr953, "off" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04350(IntPtr intPtr954)
	{
		try
		{
			Class334 class334_818 = Class314.Method01031().Method00589(intPtr954);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_818.Method06511(intPtr954, 1);
			class334_818.Method03480(intPtr954, skinnedMeshRenderer.bones);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr954, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04351(IntPtr intPtr955)
	{
		try
		{
			Class334 class334_819 = Class314.Method01031().Method00589(intPtr955);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_819.Method06511(intPtr955, 1);
			Bounds bounds55;
			class334_819.Method00607(intPtr955, 2, out bounds55);
			skinnedMeshRenderer.localBounds = bounds55;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr955, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04352(IntPtr intPtr956)
	{
		try
		{
			Class334 class334_820 = Class314.Method01031().Method00589(intPtr956);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_820.Method06511(intPtr956, 1);
			skinnedMeshRenderer.rootBone = (Transform)class334_820.Method02215(intPtr956, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr956, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04353(IntPtr intPtr957)
	{
		try
		{
			Class334 class334_821 = Class314.Method01031().Method00589(intPtr957);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_821.Method06511(intPtr957, 1);
			skinnedMeshRenderer.bones = (Transform[])class334_821.Method02215(intPtr957, 2, typeof(Transform[]));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr957, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04354(IntPtr intPtr958)
	{
		try
		{
			Class334 class334_822 = Class314.Method01031().Method00589(intPtr958);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_822.Method06511(intPtr958, 1);
			SkinQuality skinQuality1;
			class334_822.Method00607(intPtr958, 2, out skinQuality1);
			skinnedMeshRenderer.quality = skinQuality1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr958, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04355(IntPtr intPtr959)
	{
		try
		{
			Class334 class334_823 = Class314.Method01031().Method00589(intPtr959);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_823.Method06511(intPtr959, 1);
			Class383.Method07606(intPtr959, skinnedMeshRenderer.updateWhenOffscreen);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr959, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04356(IntPtr intPtr960)
	{
		try
		{
			Class334 class334_824 = Class314.Method01031().Method00589(intPtr960);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_824.Method06511(intPtr960, 1);
			skinnedMeshRenderer.updateWhenOffscreen = Class383.Method07539(intPtr960, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr960, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04357(IntPtr intPtr961)
	{
		try
		{
			Class334 class334_825 = Class314.Method01031().Method00589(intPtr961);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_825.Method06511(intPtr961, 1);
			int index = Class383.Method07515(intPtr961, 2);
			float blendShapeWeight = skinnedMeshRenderer.GetBlendShapeWeight(index);
			Class383.Method07512(intPtr961, blendShapeWeight);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr961, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04358(IntPtr intPtr962)
	{
		try
		{
			Class334 class334_826 = Class314.Method01031().Method00589(intPtr962);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_826.Method06511(intPtr962, 1);
			skinnedMeshRenderer.sharedMesh = (Mesh)class334_826.Method02215(intPtr962, 2, typeof(Mesh));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr962, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04359(IntPtr intPtr963)
	{
		try
		{
			Class334 class334_827 = Class314.Method01031().Method00589(intPtr963);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_827.Method06511(intPtr963, 1);
			Mesh mesh = (Mesh)class334_827.Method02215(intPtr963, 2, typeof(Mesh));
			skinnedMeshRenderer.BakeMesh(mesh);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr963, "c# exception:" + ex);
		}
	}

	private static int Method04360(IntPtr intPtr964)
	{
		try
		{
			Class334 class334_828 = Class314.Method01033().Method00589(intPtr964);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_828.Method06494(intPtr964, 1);
			skinnedMeshRenderer.bones = (Transform[])class334_828.Method02215(intPtr964, 2, typeof(Transform[]));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr964, "GetHashCode" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04361(IntPtr intPtr965)
	{
		try
		{
			Class334 class334_829 = Class314.Method01031().Method00589(intPtr965);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_829.Method06511(intPtr965, 1);
			class334_829.Method06518(intPtr965, skinnedMeshRenderer.localBounds);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr965, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04362(IntPtr intPtr966)
	{
		try
		{
			Class334 class334_830 = Class314.Method01031().Method00589(intPtr966);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_830.Method06511(intPtr966, 1);
			int index = Class383.Method07515(intPtr966, 2);
			float value = (float)Class383.Method07594(intPtr966, 3);
			skinnedMeshRenderer.SetBlendShapeWeight(index, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr966, "c# exception:" + ex);
		}
	}

	private static int Method04363(IntPtr intPtr967)
	{
		try
		{
			Class334 class334_831 = Class314.Method01033().Method00589(intPtr967);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_831.Method06494(intPtr967, 0);
			class334_831.Method03480(intPtr967, skinnedMeshRenderer.rootBone);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr967, "TPkZNrshgYMjLJZ2B4F29flc542339BFjRuz/w==" + ex);
		}
		return 0;
	}

	private static int Method04364(IntPtr intPtr968)
	{
		try
		{
			Class334 class334_832 = Class314.Method01031().Method05993(intPtr968);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_832.Method06511(intPtr968, 0);
			Mesh mesh = (Mesh)class334_832.Method02215(intPtr968, 5, typeof(Mesh));
			skinnedMeshRenderer.BakeMesh(mesh);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr968, "c# exception:" + ex);
		}
	}

	private static int Method01004(IntPtr intPtr969)
	{
		try
		{
			Class334 class334_833 = Class314.Method01033().Method05992(intPtr969);
			if (Class383.Method07605(intPtr969) == 0)
			{
				SkinnedMeshRenderer renderer20 = new SkinnedMeshRenderer();
				class334_833.Method03480(intPtr969, renderer20);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr969, "2.8.49" + ex);
		}
		return Class383.Method07549(intPtr969, "AvatarUpdate");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method04365(IntPtr intPtr970)
	{
		try
		{
			Class334 class334_834 = Class314.Method01031().Method00589(intPtr970);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_834.Method06511(intPtr970, 1);
			class334_834.Method03480(intPtr970, skinnedMeshRenderer.rootBone);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr970, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method04366(IntPtr intPtr971)
	{
		try
		{
			Class334 class334_835 = Class314.Method01031().Method05993(intPtr971);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_835.Method06511(intPtr971, 0);
			skinnedMeshRenderer.sharedMesh = (Mesh)class334_835.Method02215(intPtr971, 5, typeof(Mesh));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr971, "\a" + ex);
		}
		return 0;
	}

	private static int Method04367(IntPtr intPtr972)
	{
		try
		{
			Class334 class334_836 = Class314.Method01031().Method05992(intPtr972);
			SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)class334_836.Method06511(intPtr972, 1);
			class334_836.Method06518(intPtr972, skinnedMeshRenderer.localBounds);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr972, "c# exception:" + ex);
		}
		return 0;
	}
}
