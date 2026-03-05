using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ColorChanger : MonoBehaviour
{
    private Renderer _renderer;
    private Color _defaultColor;
    private bool _isColored = false;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();

        _defaultColor = _renderer.material.color;
    }

    public bool TryApplyRandomColor()
    {
        if (_isColored)
        { 
            return false; 
        }

        _renderer.material.color = Random.ColorHSV();
        _isColored = true;
        return true;
    }

    public void ResetColor()
    {
        _renderer.material.color = _defaultColor;
        _isColored = false;
    }
}