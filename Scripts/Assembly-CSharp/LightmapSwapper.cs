using SLZ.Data;
using UnityEngine;

public class LightmapSwapper : MonoBehaviour
{
	public LightingDataGroup lighting_A;
	public LightingDataGroup lighting_B;
	private bool swaped;
	public MeshRenderer greenLamp;
	public MeshRenderer purpleLamp;
	public Material greenMat;
	public Material purpleMat;
	public Material offMat;

	[ContextMenu("Swap Lightmaps")]
	public void SwapLightmaps()
	{
		if (swaped)
		{
			Swapper(lighting_A);
		}
		else
		{
			Swapper(lighting_B);
		}
		swaped = !swaped;
	}

	[ContextMenu("Mats On")]
	public void MatsOn()
	{
	}

	[ContextMenu("Mats Off")]
	public void MatsOff()
	{
	}

	private void Swapper(LightingDataGroup lightingDataGroup)
	{
		//lightmaps
		LightmapData[] lightmaps = LightmapSettings.lightmaps;

        for (int i = 0; i < LightmapSettings.lightmaps.Length; i++)
        {
            if (lightmaps[i].lightmapDir != null && lightingDataGroup.lightmapDir.ContainsKey(lightmaps[i].lightmapDir.name))
            {
                lightmaps[i].lightmapDir = lightingDataGroup.lightmapDir[lightmaps[i].lightmapDir.name];
            }

            if (lightmaps[i].lightmapColor != null && lightingDataGroup.lightmapColor.ContainsKey(lightmaps[i].lightmapColor.name))
            {
                lightmaps[i].lightmapColor = lightingDataGroup.lightmapColor[lightmaps[i].lightmapColor.name];
            }
        }

		LightmapSettings.lightmaps = lightmaps;

        //reflection probes
        ReflectionProbe[] ReflectionProbeObjects = Component.FindObjectsOfType<ReflectionProbe>();

		for(int i = 0; i < ReflectionProbeObjects.Length; i++)
		{
			ReflectionProbeObjects[i].bakedTexture = lightingDataGroup.reflectionProbes[i];
		}

		//light probes
		LightmapSettings.lightProbes.bakedProbes = lightingDataGroup.bakedProbes;

        //fog
        BakedVolumetricArea[] BakedFogObjects = Component.FindObjectsOfType<BakedVolumetricArea>();

        for (int i = 0; i < BakedFogObjects.Length; i++)
        {
			BakedFogObjects[i].bakedTexture = lightingDataGroup.bakedFog[i];
        }
    }
}
