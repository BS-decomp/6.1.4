using System;
using UnityEngine;

public class Class125
{
	private static int Method02597(IntPtr intPtr452)
	{
		try
		{
			Class334 class334_426 = Class314.Method01031().Method05993(intPtr452);
			Renderer renderer = (Renderer)class334_426.Method06511(intPtr452, 0);
			class334_426.Method03480(intPtr452, renderer.material);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr452, "__add" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01897(IntPtr intPtr453)
	{
		try
		{
			Class334 class334_427 = Class314.Method01031().Method00589(intPtr453);
			Renderer renderer = (Renderer)class334_427.Method06511(intPtr453, 1);
			class334_427.Method03480(intPtr453, renderer.worldToLocalMatrix);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr453, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02598(IntPtr intPtr454)
	{
		try
		{
			Class334 class334_428 = Class314.Method01031().Method00589(intPtr454);
			Renderer renderer = (Renderer)class334_428.Method06511(intPtr454, 1);
			renderer.material = (Material)class334_428.Method02215(intPtr454, 2, typeof(Material));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr454, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02599(IntPtr intPtr455)
	{
		try
		{
			Class334 class334_429 = Class314.Method01031().Method00589(intPtr455);
			Renderer renderer = (Renderer)class334_429.Method06511(intPtr455, 1);
			class334_429.Method06554(intPtr455, renderer.lightmapScaleOffset);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr455, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02600(IntPtr intPtr456)
	{
		try
		{
			Class334 class334_430 = Class314.Method01031().Method00589(intPtr456);
			Renderer renderer = (Renderer)class334_430.Method06511(intPtr456, 1);
			renderer.probeAnchor = (Transform)class334_430.Method02215(intPtr456, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr456, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02601(IntPtr intPtr457)
	{
		try
		{
			Class334 class334_431 = Class314.Method01031().Method00589(intPtr457);
			Renderer renderer = (Renderer)class334_431.Method06511(intPtr457, 1);
			class334_431.Method03480(intPtr457, renderer.sharedMaterial);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr457, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02602(IntPtr intPtr458)
	{
		try
		{
			Class334 class334_432 = Class314.Method01031().Method00589(intPtr458);
			Renderer renderer = (Renderer)class334_432.Method06511(intPtr458, 1);
			Class383.Method07606(intPtr458, renderer.receiveShadows);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr458, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02603(IntPtr intPtr459)
	{
		try
		{
			Class334 class334_433 = Class314.Method01031().Method00589(intPtr459);
			Renderer renderer = (Renderer)class334_433.Method06511(intPtr459, 1);
			MaterialPropertyBlock propertyBlock = (MaterialPropertyBlock)class334_433.Method02215(intPtr459, 2, typeof(MaterialPropertyBlock));
			renderer.SetPropertyBlock(propertyBlock);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr459, "c# exception:" + ex);
		}
	}

	private static int Method02604(IntPtr intPtr460)
	{
		try
		{
			Class334 class334_434 = Class314.Method01031().Method00589(intPtr460);
			Renderer renderer = (Renderer)class334_434.Method06511(intPtr460, 0);
			Class383.Method07606(intPtr460, renderer.isVisible);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr460, "Blue Win" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02605(IntPtr intPtr461)
	{
		try
		{
			Class334 class334_435 = Class314.Method01031().Method00589(intPtr461);
			Renderer renderer = (Renderer)class334_435.Method06511(intPtr461, 1);
			class334_435.Method03480(intPtr461, renderer.material);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr461, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02606(IntPtr intPtr462)
	{
		try
		{
			Class334 class334_436 = Class314.Method01031().Method00589(intPtr462);
			Renderer renderer = (Renderer)class334_436.Method06511(intPtr462, 1);
			Class383.Method07616(intPtr462, renderer.lightmapIndex);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr462, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method02607(IntPtr intPtr463)
	{
		try
		{
			Class334 class334_437 = Class314.Method01033().Method00589(intPtr463);
			Renderer renderer = (Renderer)class334_437.Method06494(intPtr463, 1);
			Class383.Method07606(intPtr463, renderer.castShadows);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr463, "{0:0.#######}" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02608(IntPtr intPtr464)
	{
		try
		{
			Class334 class334_438 = Class314.Method01031().Method00589(intPtr464);
			Renderer renderer = (Renderer)class334_438.Method06511(intPtr464, 1);
			Vector4 vector4_47;
			class334_438.Method00607(intPtr464, 2, out vector4_47);
			renderer.lightmapScaleOffset = vector4_47;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr464, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02609(IntPtr intPtr465)
	{
		try
		{
			Class334 class334_439 = Class314.Method01031().Method00589(intPtr465);
			Renderer renderer = (Renderer)class334_439.Method06511(intPtr465, 1);
			renderer.sortingLayerID = Class383.Method07515(intPtr465, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr465, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr466)
	{
		try
		{
			Class334 class334_440 = Class314.Method01031().Method00589(intPtr466);
			if (Class383.Method07605(intPtr466) == 1)
			{
				Renderer renderer18 = new Renderer();
				class334_440.Method03480(intPtr466, renderer18);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr466, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr466, "invalid arguments to UnityEngine.Renderer constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02610(IntPtr intPtr467)
	{
		try
		{
			Class334 class334_441 = Class314.Method01031().Method00589(intPtr467);
			Renderer renderer = (Renderer)class334_441.Method06511(intPtr467, 1);
			Class383.Method07555(intPtr467, renderer.sortingLayerName);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr467, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02611(IntPtr intPtr468)
	{
		try
		{
			Class334 class334_442 = Class314.Method01031().Method00589(intPtr468);
			Renderer renderer = (Renderer)class334_442.Method06511(intPtr468, 1);
			Class383.Method07606(intPtr468, renderer.enabled);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr468, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02612(IntPtr intPtr469)
	{
		try
		{
			Class334 class334_443 = Class314.Method01031().Method00589(intPtr469);
			Renderer renderer = (Renderer)class334_443.Method06511(intPtr469, 1);
			renderer.sortingLayerName = Class383.Method07607(intPtr469, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr469, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02613(IntPtr intPtr470)
	{
		try
		{
			Class334 class334_444 = Class314.Method01031().Method00589(intPtr470);
			Renderer renderer = (Renderer)class334_444.Method06511(intPtr470, 1);
			renderer.enabled = Class383.Method07539(intPtr470, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr470, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02614(IntPtr intPtr471)
	{
		try
		{
			Class334 class334_445 = Class314.Method01031().Method00589(intPtr471);
			Renderer renderer = (Renderer)class334_445.Method06511(intPtr471, 1);
			Class383.Method07616(intPtr471, renderer.sortingLayerID);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr471, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method02615(IntPtr intPtr472)
	{
		try
		{
			Class334 class334_446 = Class314.Method01033().Method05993(intPtr472);
			Renderer renderer = (Renderer)class334_446.Method06511(intPtr472, 0);
			class334_446.Method06518(intPtr472, renderer.bounds);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr472, "D2" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02616(IntPtr intPtr473)
	{
		try
		{
			Class334 class334_447 = Class314.Method01031().Method00589(intPtr473);
			Renderer renderer = (Renderer)class334_447.Method06511(intPtr473, 1);
			class334_447.Method03480(intPtr473, renderer.sharedMaterials);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr473, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02617(IntPtr intPtr474)
	{
		try
		{
			Class334 class334_448 = Class314.Method01031().Method00589(intPtr474);
			Renderer renderer = (Renderer)class334_448.Method06511(intPtr474, 1);
			renderer.sharedMaterial = (Material)class334_448.Method02215(intPtr474, 2, typeof(Material));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr474, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02618(IntPtr intPtr475)
	{
		try
		{
			Class334 class334_449 = Class314.Method01031().Method00589(intPtr475);
			Renderer renderer = (Renderer)class334_449.Method06511(intPtr475, 1);
			int material = Class383.Method07515(intPtr475, 2);
			// Renderer.Render(int) removed in Unity 5; renderer.Render(material);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr475, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02619(IntPtr intPtr476)
	{
		try
		{
			Class334 class334_450 = Class314.Method01031().Method00589(intPtr476);
			Renderer renderer = (Renderer)class334_450.Method06511(intPtr476, 1);
			renderer.castShadows = Class383.Method07539(intPtr476, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr476, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02620(IntPtr intPtr477)
	{
		try
		{
			Class334 class334_451 = Class314.Method01031().Method00589(intPtr477);
			Renderer renderer = (Renderer)class334_451.Method06511(intPtr477, 1);
			class334_451.Method03480(intPtr477, renderer.materials);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr477, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02621(IntPtr intPtr478)
	{
		try
		{
			Class334 class334_452 = Class314.Method01031().Method00589(intPtr478);
			Renderer renderer = (Renderer)class334_452.Method06511(intPtr478, 1);
			renderer.materials = (Material[])class334_452.Method02215(intPtr478, 2, typeof(Material[]));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr478, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01880(IntPtr intPtr479)
	{
		try
		{
			Class334 class334_453 = Class314.Method01031().Method00589(intPtr479);
			Renderer renderer = (Renderer)class334_453.Method06511(intPtr479, 1);
			class334_453.Method03480(intPtr479, renderer.localToWorldMatrix);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr479, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02622(IntPtr intPtr480)
	{
		try
		{
			Class334 class334_454 = Class314.Method01031().Method00589(intPtr480);
			Renderer renderer = (Renderer)class334_454.Method06511(intPtr480, 1);
			renderer.sharedMaterials = (Material[])class334_454.Method02215(intPtr480, 2, typeof(Material[]));
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr480, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02623(IntPtr intPtr481)
	{
		try
		{
			Class334 class334_455 = Class314.Method01031().Method00589(intPtr481);
			Renderer renderer = (Renderer)class334_455.Method06511(intPtr481, 1);
			renderer.sortingOrder = Class383.Method07515(intPtr481, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr481, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02624(IntPtr intPtr482)
	{
		try
		{
			Class334 class334_456 = Class314.Method01031().Method00589(intPtr482);
			Renderer renderer = (Renderer)class334_456.Method06511(intPtr482, 1);
			Class383.Method07606(intPtr482, renderer.isPartOfStaticBatch);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr482, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02625(IntPtr intPtr483)
	{
		try
		{
			Class334 class334_457 = Class314.Method01031().Method00589(intPtr483);
			Renderer renderer = (Renderer)class334_457.Method06511(intPtr483, 1);
			renderer.lightmapIndex = Class383.Method07515(intPtr483, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr483, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02626(IntPtr intPtr484)
	{
		try
		{
			Class334 class334_458 = Class314.Method01031().Method00589(intPtr484);
			Renderer renderer = (Renderer)class334_458.Method06511(intPtr484, 1);
			renderer.useLightProbes = Class383.Method07539(intPtr484, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr484, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02627(IntPtr intPtr485)
	{
		try
		{
			Class334 class334_459 = Class314.Method01031().Method00589(intPtr485);
			Renderer renderer = (Renderer)class334_459.Method06511(intPtr485, 1);
			class334_459.Method06518(intPtr485, renderer.bounds);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr485, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02628(IntPtr intPtr486)
	{
		try
		{
			Class334 class334_460 = Class314.Method01031().Method00589(intPtr486);
			Renderer renderer = (Renderer)class334_460.Method06511(intPtr486, 1);
			Class383.Method07616(intPtr486, renderer.sortingOrder);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr486, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02629(IntPtr intPtr487)
	{
		try
		{
			Class334 class334_461 = Class314.Method01031().Method00589(intPtr487);
			Renderer renderer = (Renderer)class334_461.Method06511(intPtr487, 1);
			renderer.receiveShadows = Class383.Method07539(intPtr487, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr487, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method02630(IntPtr intPtr488)
	{
		try
		{
			Class334 class334_462 = Class314.Method01031().Method00589(intPtr488);
			Renderer renderer = (Renderer)class334_462.Method06511(intPtr488, 1);
			class334_462.Method03480(intPtr488, renderer.sharedMaterials);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr488, "Display" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02631(IntPtr intPtr489)
	{
		try
		{
			Class334 class334_463 = Class314.Method01031().Method00589(intPtr489);
			Renderer renderer = (Renderer)class334_463.Method06511(intPtr489, 1);
			class334_463.Method03480(intPtr489, renderer.probeAnchor);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr489, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method02632(IntPtr intPtr490)
	{
		try
		{
			Class334 class334_464 = Class314.Method01033().Method00589(intPtr490);
			Renderer renderer = (Renderer)class334_464.Method06494(intPtr490, 0);
			renderer.sortingLayerName = Class383.Method07607(intPtr490, 8);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr490, "TuEVeKAQj4UqJow8ecMToawDj9n9h4sF0BS14/+kkzvL0430t2g6" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02633(IntPtr intPtr491)
	{
		try
		{
			Class334 class334_465 = Class314.Method01031().Method00589(intPtr491);
			Renderer renderer = (Renderer)class334_465.Method06511(intPtr491, 1);
			Class383.Method07606(intPtr491, renderer.castShadows);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr491, "c# exception:" + ex);
		}
		return 1;
	}

	public static void Method00262(IntPtr intPtr492)
	{
		Class334 class334_466 = Class314.Method01031().Method00589(intPtr492);
		Type typeFromHandle = typeof(Renderer);
		Class089.Method02098(typeFromHandle, intPtr492, class334_466, 0, 3, 19, 14);
		Class089.Method02101(intPtr492, -3, "SetPropertyBlock", Method02603);
		Class089.Method02101(intPtr492, -3, "GetPropertyBlock", Method02636);
		Class089.Method02101(intPtr492, -3, "Render", Method02618);
		Class089.Method02101(intPtr492, -2, "isPartOfStaticBatch", Method02624);
		Class089.Method02101(intPtr492, -2, "worldToLocalMatrix", Method01897);
		Class089.Method02101(intPtr492, -2, "localToWorldMatrix", Method01880);
		Class089.Method02101(intPtr492, -2, "enabled", Method02611);
		Class089.Method02101(intPtr492, -2, "castShadows", Method02633);
		Class089.Method02101(intPtr492, -2, "receiveShadows", Method02602);
		Class089.Method02101(intPtr492, -2, "material", Method02605);
		Class089.Method02101(intPtr492, -2, "sharedMaterial", Method02601);
		Class089.Method02101(intPtr492, -2, "sharedMaterials", Method02616);
		Class089.Method02101(intPtr492, -2, "materials", Method02620);
		Class089.Method02101(intPtr492, -2, "bounds", Method02627);
		Class089.Method02101(intPtr492, -2, "lightmapIndex", Method02606);
		Class089.Method02101(intPtr492, -2, "lightmapTilingOffset", Method02599);
		Class089.Method02101(intPtr492, -2, "isVisible", Method02637);
		Class089.Method02101(intPtr492, -2, "useLightProbes", Method02634);
		Class089.Method02101(intPtr492, -2, "lightProbeAnchor", Method02631);
		Class089.Method02101(intPtr492, -2, "sortingLayerName", Method02610);
		Class089.Method02101(intPtr492, -2, "sortingLayerID", Method02614);
		Class089.Method02101(intPtr492, -2, "sortingOrder", Method02628);
		Class089.Method02101(intPtr492, -1, "enabled", Method02613);
		Class089.Method02101(intPtr492, -1, "castShadows", Method02619);
		Class089.Method02101(intPtr492, -1, "receiveShadows", Method02629);
		Class089.Method02101(intPtr492, -1, "material", Method02598);
		Class089.Method02101(intPtr492, -1, "sharedMaterial", Method02617);
		Class089.Method02101(intPtr492, -1, "sharedMaterials", Method02622);
		Class089.Method02101(intPtr492, -1, "materials", Method02621);
		Class089.Method02101(intPtr492, -1, "lightmapIndex", Method02625);
		Class089.Method02101(intPtr492, -1, "lightmapTilingOffset", Method02608);
		Class089.Method02101(intPtr492, -1, "useLightProbes", Method02626);
		Class089.Method02101(intPtr492, -1, "lightProbeAnchor", Method02600);
		Class089.Method02101(intPtr492, -1, "sortingLayerName", Method02612);
		Class089.Method02101(intPtr492, -1, "sortingLayerID", Method02609);
		Class089.Method02101(intPtr492, -1, "sortingOrder", Method02623);
		Class089.Method02100(typeFromHandle, intPtr492, class334_466, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr492, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr492, class334_466);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02634(IntPtr intPtr493)
	{
		try
		{
			Class334 class334_467 = Class314.Method01031().Method00589(intPtr493);
			Renderer renderer = (Renderer)class334_467.Method06511(intPtr493, 1);
			Class383.Method07606(intPtr493, renderer.useLightProbes);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr493, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method02635(IntPtr intPtr494)
	{
		try
		{
			Class334 class334_468 = Class314.Method01031().Method05992(intPtr494);
			Renderer renderer = (Renderer)class334_468.Method06511(intPtr494, 1);
			Class383.Method07606(intPtr494, renderer.isPartOfStaticBatch);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr494, "Fire" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02636(IntPtr intPtr495)
	{
		try
		{
			Class334 class334_469 = Class314.Method01031().Method00589(intPtr495);
			Renderer renderer = (Renderer)class334_469.Method06511(intPtr495, 1);
			MaterialPropertyBlock dest = (MaterialPropertyBlock)class334_469.Method02215(intPtr495, 2, typeof(MaterialPropertyBlock));
			renderer.GetPropertyBlock(dest);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr495, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02637(IntPtr intPtr496)
	{
		try
		{
			Class334 class334_470 = Class314.Method01031().Method00589(intPtr496);
			Renderer renderer = (Renderer)class334_470.Method06511(intPtr496, 1);
			Class383.Method07606(intPtr496, renderer.isVisible);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr496, "c# exception:" + ex);
		}
		return 1;
	}
}
