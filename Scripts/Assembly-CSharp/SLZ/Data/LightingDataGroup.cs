using System;
using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
#endif

namespace SLZ.Data
{
	[Serializable]
	[CreateAssetMenu(fileName = "LightingDataGroup", menuName = "Variables/LightingDataGroup")]
	public class LightingDataGroup : ScriptableObject
	{
        public SerializedDictionary<string, Texture2D> lightmapDir;
        public SerializedDictionary<string, Texture2D> lightmapColor;
        public Texture[] reflectionProbes;
		public SphericalHarmonicsL2[] bakedProbes;
		public Texture3D[] bakedFog;
	}

#if UNITY_EDITOR
    //Most of the code here was given by Doge! Thank you Doge!!

    [CustomEditor(typeof(LightingDataGroup))]
    public class SLZLightmapDataMaker : Editor
    {
        public override void OnInspectorGUI()
        {
            // This method is called when the user selects the menu item in the Editor
            var num1 = 1;

            EditorGUILayout.Space();
            if (GUILayout.Button("Fill out LightingDataGroup based on scene"))
            {
                LightingDataGroup data = (LightingDataGroup)target;

                SerializedDictionary<string, Texture2D> LMColor = new SerializedDictionary<string, Texture2D> { };
                SerializedDictionary<string, Texture2D> LMDir = new SerializedDictionary<string, Texture2D> { };


                LightmapData[] lightmaps = LightmapSettings.lightmaps;
                foreach (LightmapData lightmap in lightmaps)
                {
                    LMColor.Add(lightmap.lightmapColor.name, lightmap.lightmapColor);
                    LMDir.Add(lightmap.lightmapDir.name, lightmap.lightmapDir);
                }

                var ReflectionProbeObjects = Component.FindObjectsOfType<ReflectionProbe>();
                List<Texture> textures = new List<Texture>();
                foreach (ReflectionProbe obj in ReflectionProbeObjects)
                {
                    textures.Add(obj.bakedTexture);
                }

                SphericalHarmonicsL2[] bakedProbes = LightmapSettings.lightProbes.bakedProbes;

                var BakedFogObjects = Component.FindObjectsOfType<BakedVolumetricArea>();
                List<Texture3D> texture3Ds = new List<Texture3D>();
                foreach (BakedVolumetricArea obj in BakedFogObjects)
                {
                    texture3Ds.Add(obj.bakedTexture);
                }

                data.lightmapColor = LMColor;
                data.lightmapDir = LMDir;
                data.reflectionProbes = textures.ToArray();
                data.bakedProbes = bakedProbes;
                data.bakedFog = texture3Ds.ToArray();

                AssetDatabase.SaveAssets();
            }

            EditorGUILayout.Space();

            serializedObject.ApplyModifiedProperties();
            DrawDefaultInspector();
        }
    }
#endif
}
