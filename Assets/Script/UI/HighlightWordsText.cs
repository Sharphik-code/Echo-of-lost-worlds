using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class HighlightWordsText : BaseMeshEffect
{
    [System.Serializable]
    public class WordHighlight
    {
        public string word;
        public Color color = Color.yellow;
        public bool caseSensitive = false;
    }
    
    [SerializeField] private List<WordHighlight> wordHighlights = new List<WordHighlight>();
    
    private Text textComponent;
    private string currentText;
    private List<TextPosition> highlightPositions = new List<TextPosition>();
    
    protected override void Start()
    {
        base.Start();
        textComponent = GetComponent<Text>();
        UpdateHighlightData();
    }
    
    void Update()
    {
        if (textComponent != null && textComponent.text != currentText)
        {
            UpdateHighlightData();
        }
    }
    
    private void UpdateHighlightData()
    {
        if (textComponent != null)
        {
            currentText = textComponent.text;
            highlightPositions = FindHighlightPositions(currentText);
            graphic.SetVerticesDirty();
        }
    }
    
    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || wordHighlights == null || wordHighlights.Count == 0)
            return;
            
        if (vh.currentVertCount == 0) return;
        
        List<UIVertex> vertices = new List<UIVertex>();
        vh.GetUIVertexStream(vertices);
        
        ApplyHighlight(vertices, currentText);
        
        vh.Clear();
        vh.AddUIVertexTriangleStream(vertices);
    }
    
    private List<TextPosition> FindHighlightPositions(string text)
    {
        List<TextPosition> positions = new List<TextPosition>();
        
        if (string.IsNullOrEmpty(text)) return positions;
        
        foreach (WordHighlight highlight in wordHighlights)
        {
            if (string.IsNullOrEmpty(highlight.word)) continue;
            
            string pattern = Regex.Escape(highlight.word);
            RegexOptions options = highlight.caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;
            
            MatchCollection matches = Regex.Matches(text, pattern, options);
            foreach (Match match in matches)
            {
                positions.Add(new TextPosition
                {
                    startIndex = match.Index,
                    endIndex = match.Index + match.Length,
                    color = highlight.color
                });
            }
        }
        
        return positions;
    }
    
    private void ApplyHighlight(List<UIVertex> vertices, string text)
    {
        if (highlightPositions.Count == 0 || string.IsNullOrEmpty(text)) return;
        
        // Восстанавливаем текст из вершин чтобы точно знать какой символ где
        List<CharInfo> charInfos = ReconstructTextFromVertices(vertices, text);
        
        foreach (TextPosition position in highlightPositions)
        {
            for (int charIndex = position.startIndex; charIndex < position.endIndex; charIndex++)
            {
                if (charIndex < charInfos.Count && charInfos[charIndex].vertexCount > 0)
                {
                    int startVertex = charInfos[charIndex].startVertexIndex;
                    int vertexCount = charInfos[charIndex].vertexCount;
                    
                    for (int j = 0; j < vertexCount; j++)
                    {
                        if (startVertex + j < vertices.Count)
                        {
                            UIVertex vertex = vertices[startVertex + j];
                            // Сохраняем альфу из градиента, меняем только RGB
                            vertex.color = new Color(
                                position.color.r,
                                position.color.g,
                                position.color.b,
                                vertex.color.a
                            );
                            vertices[startVertex + j] = vertex;
                        }
                    }
                }
            }
        }
    }
    
    private List<CharInfo> ReconstructTextFromVertices(List<UIVertex> vertices, string text)
    {
        List<CharInfo> charInfos = new List<CharInfo>();
        
        // Инициализируем список
        for (int i = 0; i < text.Length; i++)
        {
            charInfos.Add(new CharInfo { startVertexIndex = -1, vertexCount = 0 });
        }
        
        int vertexIndex = 0;
        int currentCharIndex = 0;
        
        while (vertexIndex < vertices.Count && currentCharIndex < text.Length)
        {
            // Пропускаем невидимые символы (пробелы, табы, переносы)
            while (currentCharIndex < text.Length && IsInvisibleCharacter(text[currentCharIndex]))
            {
                currentCharIndex++;
            }
            
            if (currentCharIndex >= text.Length) break;
            
            // Создаем новую структуру и заменяем в списке
            CharInfo charInfo = new CharInfo 
            { 
                startVertexIndex = vertexIndex, 
                vertexCount = 6 // Обычно 6 вершин на символ
            };
            charInfos[currentCharIndex] = charInfo;
            
            vertexIndex += 6;
            currentCharIndex++;
        }
        
        return charInfos;
    }
    
    private bool IsInvisibleCharacter(char c)
    {
        return c == ' ' || c == '\t' || c == '\n' || c == '\r';
    }
    
    // API для управления выделением
    public void AddHighlight(string word, Color color, bool caseSensitive = false)
    {
        wordHighlights.Add(new WordHighlight 
        { 
            word = word, 
            color = color, 
            caseSensitive = caseSensitive 
        });
        UpdateHighlightData();
    }
    
    public void RemoveHighlight(string word)
    {
        wordHighlights.RemoveAll(h => h.word == word);
        UpdateHighlightData();
    }
    
    public void ClearHighlights()
    {
        wordHighlights.Clear();
        UpdateHighlightData();
    }
    
    private struct TextPosition
    {
        public int startIndex;
        public int endIndex;
        public Color color;
    }
    
    private struct CharInfo
    {
        public int startVertexIndex;
        public int vertexCount;
    }
    
    #if UNITY_2022_1_OR_NEWER
    public override void ModifyMesh(Mesh mesh)
    {
    }
    #endif
}