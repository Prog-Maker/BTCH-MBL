using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[CustomEditor(typeof(AdaptiveElement))]
public class AdaptiveElementEditor : Editor
{
	AdaptiveElement adaptiveBase = null;
	RectTransform rectTransform = null;
	CanvasScaler canvasScaler = null;	
	Text text = null;
	GridLayoutGroup gridLayoutGroup = null;
	VerticalLayoutGroup verticalLayoutGroup = null;

	Vector2 stretchAnchorMin = Vector2.zero;
	Vector2 stretchAnchorMax = new Vector2(1f, 1f);

	string[] options = { "Set Aspect Ratio", "10:16", "9:16", "9:18", "3:4" };
	float[] aspectRatio = { 0f, 10f/16f, 9f/16f, 9f/18f, 3f/4f }; 
	int prevSelected = 0;

	//
	void OnEnable()
	{		
		adaptiveBase = (target as AdaptiveElement);
		rectTransform = adaptiveBase.GetComponent<RectTransform>();
		canvasScaler = adaptiveBase.GetComponent<CanvasScaler>();
		text = adaptiveBase.GetComponent<Text>();
		gridLayoutGroup = adaptiveBase.GetComponent<GridLayoutGroup>();
		verticalLayoutGroup = adaptiveBase.GetComponent<VerticalLayoutGroup>();
	}
	
	//
	public override void OnInspectorGUI()
	{
		serializedObject.Update();		

		//
		foreach(AdaptiveElement.Layout layout in adaptiveBase.layouts)
		{
			GUILayout.BeginHorizontal();

			if(!string.IsNullOrEmpty(layout.name)) GUILayout.Label(layout.name);

			int selected = 0;
			selected = EditorGUILayout.Popup("", selected, options, GUILayout.MaxWidth(120));

			if(prevSelected != selected) ProcessSelectedOption(layout, selected);	

			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();

			GUILayout.Label("ID", GUILayout.MaxWidth(30));
			layout.name = EditorGUILayout.TextField(layout.name, GUILayout.MaxWidth(50));

			GUILayout.Label("Aspect Ratio", GUILayout.MaxWidth(100));
			layout.aspectRatio = EditorGUILayout.FloatField(layout.aspectRatio, GUILayout.MaxWidth(100));			

			GUILayout.FlexibleSpace();

			if(GUILayout.Button("x", GUILayout.MaxWidth(20)))
			{
				adaptiveBase.layouts.Remove(layout);
				EditorUtility.SetDirty(target);
				break;
			}

			GUILayout.EndHorizontal();

			//
			if(canvasScaler == null) InspectorForElement(layout);
			else InspectorForCanvas(layout);		

			//
			EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);						
		}

		//
		if(GUILayout.Button("Add Layout", GUILayout.MaxWidth(90))) adaptiveBase.layouts.Add(new AdaptiveElement.Layout());

		if(!EditorApplication.isPlaying && GUI.changed)
		{
			EditorUtility.SetDirty(target);
			EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());			
		}

		serializedObject.ApplyModifiedProperties();	
		
	}

	//
	void InspectorForElement(AdaptiveElement.Layout layout)
	{
		//Size
		GUILayout.BeginHorizontal();
		GUILayout.Label("Size", GUILayout.MaxWidth(100));
		layout.changedSize = EditorGUILayout.Toggle(layout.changedSize);
		GUILayout.EndHorizontal();
		
		if(layout.changedSize)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Space(20);
			layout.size = EditorGUILayout.Vector2Field("", layout.size);
			if(GUILayout.Button("from")) layout.size = rectTransform.sizeDelta;
			if(GUILayout.Button("to")) rectTransform.sizeDelta = layout.size;
			GUILayout.EndHorizontal();			
		}

		//detect stretch
		if(rectTransform.anchorMin == stretchAnchorMin && rectTransform.anchorMax == stretchAnchorMax)
		{
			//Rect Offset Max
			GUILayout.BeginHorizontal();
			GUILayout.Label("Rect Offset Max", GUILayout.MaxWidth(100));
			layout.chRectOffsetMax = EditorGUILayout.Toggle(layout.chRectOffsetMax);
			GUILayout.EndHorizontal();

			if(layout.chRectOffsetMax)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Space(20);
				layout.offsetMax = EditorGUILayout.Vector2Field("", layout.offsetMax);
				if(GUILayout.Button("from")) layout.offsetMax = rectTransform.offsetMax;
				if(GUILayout.Button("to")) rectTransform.offsetMax = layout.offsetMax;
				GUILayout.EndHorizontal();
			}
		}
		else
		{
			//Position
			GUILayout.BeginHorizontal();
			GUILayout.Label("Local Position", GUILayout.MaxWidth(100));
			layout.changedPosition = EditorGUILayout.Toggle(layout.changedPosition);
			GUILayout.EndHorizontal();

			if(layout.changedPosition)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Space(20);
				layout.localPosition = EditorGUILayout.Vector2Field("", layout.localPosition);
				if(GUILayout.Button("from")) layout.localPosition = rectTransform.localPosition;
				if(GUILayout.Button("to")) rectTransform.localPosition = layout.localPosition;
				GUILayout.EndHorizontal();
			}

			//Anchored Position
			GUILayout.BeginHorizontal();
			GUILayout.Label("Anchored Position", GUILayout.MaxWidth(100));
			layout.changedAnchored = EditorGUILayout.Toggle(layout.changedAnchored);
			GUILayout.EndHorizontal();

			if(layout.changedAnchored)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Space(20);
				layout.anchoredPosition = EditorGUILayout.Vector2Field("", layout.anchoredPosition);
				if(GUILayout.Button("from")) layout.anchoredPosition = rectTransform.anchoredPosition;
				if(GUILayout.Button("to")) rectTransform.anchoredPosition = layout.anchoredPosition;
				GUILayout.EndHorizontal();
			}
		}

		//Scale
		GUILayout.BeginHorizontal();
		GUILayout.Label("Local Scale", GUILayout.MaxWidth(100));
		layout.changedScale = EditorGUILayout.Toggle(layout.changedScale);
		GUILayout.EndHorizontal();
		
		if(layout.changedScale)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Space(20);
			layout.localScale = EditorGUILayout.Vector3Field("", layout.localScale);
			if(GUILayout.Button("from")) layout.localScale = rectTransform.localScale;
			if(GUILayout.Button("to")) rectTransform.localScale = layout.localScale;
			GUILayout.EndHorizontal();
		}		

		//Text
		if(text != null)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label("Font Size", GUILayout.MaxWidth(100));
			layout.changedFont = EditorGUILayout.Toggle(layout.changedFont);
			GUILayout.EndHorizontal();

			if(layout.changedFont)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Space(20);
				layout.fontSize = EditorGUILayout.IntField("", layout.fontSize);
				if(GUILayout.Button("from")) layout.fontSize = text.fontSize;
				if(GUILayout.Button("to")) text.fontSize = layout.fontSize;
				GUILayout.EndHorizontal();
			}
		}

		//GridLayoutGroup
		if(gridLayoutGroup != null)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label("Grid Layout Group", GUILayout.MaxWidth(100));
			layout.chGridLayoutGroup = EditorGUILayout.Toggle(layout.chGridLayoutGroup);
			GUILayout.EndHorizontal();

			if(layout.chGridLayoutGroup)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Space(20);
				layout.gridCellSize = EditorGUILayout.Vector2Field("Cell Size", layout.gridCellSize);				
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				GUILayout.Space(20);
				layout.gridSpacing = EditorGUILayout.Vector2Field("Spacing", layout.gridSpacing);
				GUILayout.EndHorizontal();
			}
		}

		//VerticalLayoutGroup
		if(verticalLayoutGroup != null)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label("Vertical Layout Group", GUILayout.MaxWidth(100));
			layout.chVerticalLayoutGroup = EditorGUILayout.Toggle(layout.chVerticalLayoutGroup);
			GUILayout.EndHorizontal();

			if(layout.chVerticalLayoutGroup)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Space(20);
				layout.verticalGroupBottom = EditorGUILayout.IntField("Bottom", layout.verticalGroupBottom);
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				GUILayout.Space(20);
				layout.verticalGroupSpacing = EditorGUILayout.FloatField("Spacing", layout.verticalGroupSpacing);
				GUILayout.EndHorizontal();
			}
		}		
	}

	//
	void InspectorForCanvas(AdaptiveElement.Layout layout)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Canvas", GUILayout.MaxWidth(100));
		layout.changedCanvas = EditorGUILayout.Toggle(layout.changedCanvas);
		GUILayout.EndHorizontal();
		
		if(layout.changedCanvas)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Space(20);
			GUILayout.Label("Match Width Or Height", GUILayout.MaxWidth(180));
			layout.matchWidthOrHeight = EditorGUILayout.Slider(layout.matchWidthOrHeight, 0f, 1f);
			if(GUILayout.Button("from")) layout.matchWidthOrHeight = canvasScaler.matchWidthOrHeight;
			if(GUILayout.Button("to")) canvasScaler.matchWidthOrHeight = layout.matchWidthOrHeight;
			GUILayout.EndHorizontal();
		}
	}

	//
	void ProcessSelectedOption(AdaptiveElement.Layout layout, int selected)
	{
		prevSelected = selected;

		if(selected > 0)
		{
			layout.name = options[selected];
			layout.aspectRatio = aspectRatio[selected];					
		}
	}
}