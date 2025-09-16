// UIBatchCounter
// Purpose: Estimate the number of UI draw calls (batches) a prefab would produce in Unity uGUI.
// Approach: Traverse the hierarchy in the same order uGUI typically renders (depth-first),
//           and open a new batch whenever key render properties change (Canvas/Shader/Texture/Mask/Stencil).
// Notes: This is an offline approximation for prefabs. Actual runtime batching can differ due to
//        additional factors (material keywords/variants, added materials, sorting overrides, etc.).
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif
// Editor window tooling
#if UNITY_EDITOR
[CustomEditor(typeof(UIBatchCounter))]
public class UIBatchCounterEditor : Editor { }

public class UIBatchCounterWindow : EditorWindow
{
	// Prefab root (or any GameObject containing a Canvas/Graphics)
	private GameObject uiRoot;
	private int drawCallResult = -1;

	[MenuItem("Tools/UI/Batch Counter")]
	public static void ShowWindow()
	{
		var win = GetWindow<UIBatchCounterWindow>(false, "UI Batch Counter");
		win.Show();
	}

	void OnGUI()
	{
		EditorGUILayout.LabelField("Prefab:", EditorStyles.boldLabel);
		uiRoot = (GameObject)EditorGUILayout.ObjectField(uiRoot, typeof(GameObject), true);
		if (uiRoot != null)
		{
			if (GUILayout.Button("Calculate"))
			{
				drawCallResult = UIBatchCounter.CalculateDrawCall(uiRoot);
			}
		}
		if (drawCallResult >= 0)
		{
			EditorGUILayout.Space();
			EditorGUILayout.LabelField($"Batch Count: {drawCallResult}", EditorStyles.helpBox);
		}
	}
}
#endif

public class UIBatchCounter : MonoBehaviour
{
	/// <summary>
	/// Approximate the number of UI draw calls (batches).
	/// </summary>
	/// <param name="root">UI root GameObject or a Canvas GameObject.</param>
	/// <returns>Estimated draw call (batch) count.</returns>
	public static int CalculateDrawCall(GameObject root)
	{
		if (root == null) return 0;

		int drawCallCount = 0; // Incremented when a new batch is started
		bool hasLastKey = false;
		BatchKey lastKey = default;
		int maskDepth = 0; // Tracks nesting of Mask/RectMask2D; only affects descendants

		void Traverse(Transform node)
		{
			if (node == null) return;
			if (!node.gameObject.activeSelf) return;

			// Masks affect their subtree 
			bool opensMask = IsMaskOpening(node);

			var graphic = node.GetComponent<Graphic>();
			if (graphic != null && graphic.enabled)
			{
				// Build the BatchKey for this Graphic at current mask depth
				var key = MakeBatchKey(graphic, maskDepth);
				if (!hasLastKey || !key.Equals(lastKey))
				{
					// Any change in key properties starts a new batch
					drawCallCount++;
					lastKey = key;
					hasLastKey = true;
				}
			}

			// Only descendants are affected by this node’s mask
			if (opensMask) maskDepth++;
			for (int i = 0; i < node.childCount; i++)
			{
				Traverse(node.GetChild(i));
			}
			if (opensMask) maskDepth--;
		}

		Traverse(root.transform);
		return drawCallCount;
	}

	// Returns true if this node opens a Mask/RectMask2D region (enabled).
	private static bool IsMaskOpening(Transform node)
	{
		var m = node.GetComponent<Mask>();
		if (m != null && m.enabled) return true;
		var r = node.GetComponent<RectMask2D>();
		return r != null && r.enabled;
	}

	private struct BatchKey
	{
		// Batching is only possible within the same Canvas
		public Canvas canvas;
		// Shader differences force a split even if the textures match
		public Shader shader;
		// The main texture (sprite atlas / font atlas) must match for batching
		public Texture texture;
		// Entering/exiting mask regions generally changes stencil state
		public int maskDepth;
		// Common stencil parameters used by uGUI masking shaders; differences typically break batching
		public int stencil;
		public int stencilComp;
		public int stencilReadMask;
		public int stencilWriteMask;

		public bool Equals(BatchKey other)
		{
			return canvas == other.canvas
				&& shader == other.shader
				&& texture == other.texture
				&& maskDepth == other.maskDepth
				&& stencil == other.stencil
				&& stencilComp == other.stencilComp
				&& stencilReadMask == other.stencilReadMask
				&& stencilWriteMask == other.stencilWriteMask;
		}
	}

	// Compose the BatchKey from a Graphic at a given mask depth.
	private static BatchKey MakeBatchKey(Graphic g, int maskDepth)
	{
		var canvas = g != null ? g.canvas : null;
		Material mat = g != null ? g.materialForRendering : null;
		Texture tex = mat != null ? mat.mainTexture : null;

		// Defaults mirror typical values when a property doesn’t exist on the material
		int stencil = 0, stencilComp = 0, readMask = 255, writeMask = 255;
		if (mat != null)
		{
			if (mat.HasProperty("_Stencil")) stencil = mat.GetInt("_Stencil");
			if (mat.HasProperty("_StencilComp")) stencilComp = mat.GetInt("_StencilComp");
			if (mat.HasProperty("_StencilReadMask")) readMask = mat.GetInt("_StencilReadMask");
			if (mat.HasProperty("_StencilWriteMask")) writeMask = mat.GetInt("_StencilWriteMask");
		}

		return new BatchKey
		{
			canvas = canvas,
			shader = mat != null ? mat.shader : null,
			texture = tex,
			maskDepth = maskDepth,
			stencil = stencil,
			stencilComp = stencilComp,
			stencilReadMask = readMask,
			stencilWriteMask = writeMask
		};
	}
}