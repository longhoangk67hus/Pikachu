using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pokemon : MonoBehaviour
{
    [Header("Pokemon Settings")]
    [SerializeField] private PokemonType _type;
    [SerializeField] private SpriteRenderer _iconSprite;
    [SerializeField] private SpriteRenderer _backgroundSprite;
    
    
    [Header("Hint Settings")]
    private Color _originalColor;
    private Coroutine _highlightCoroutine;

    private Coroutine _moveInitCoroutine;
    public PokemonType Type
    {
        get => _type;
        set => _type = value;
    }

    private void Awake()
    {
        if (_iconSprite == null)
        {
            _iconSprite = GetComponent<SpriteRenderer>();
            if (_iconSprite == null)
            {
                Debug.LogError("[Pokemon] SpriteRenderer component not found on this GameObject or assigned!");
            }
        }
        // Lưu lại màu gốc khi khởi tạo
        if (_iconSprite != null)
        {
            _originalColor = _iconSprite.color;
        }
    }
    public void OnInit(PokemonType type)
    {
        _type = type;
        if(_iconSprite != null)
        {
            _iconSprite.sprite = type.sprite;
        }
        gameObject.SetActive(true);
    }

    public void OnDespawn(float duration)
    {
        if (gameObject != null)
            StartCoroutine(Utilities.FadeOutAndDestroy(gameObject, duration));
    }
    public void Select()
    {
        if (_backgroundSprite != null)
        {
            if (ColorUtility.TryParseHtmlString("#4EFF4E", out var selectColor))
            {
                _backgroundSprite.color = selectColor;
            }
        }
        Debug.Log($"[Pokemon] {Type.typeName} at {transform.position} selected.");
    }

    
    public void Deselect()
    {
        if (_backgroundSprite != null)
        {
            _backgroundSprite.color = _originalColor; // Đặt lại màu gốc
        }
        Debug.Log($"[Pokemon] {Type.typeName} at {transform.position} deselected.");
    }

    public void Highlight(float hintHighlightDuration, Color hintColor)
    {
        if (_highlightCoroutine != null)
        {
            StopCoroutine(_highlightCoroutine);
        }
        _highlightCoroutine = StartCoroutine(HighLightRoutine(hintHighlightDuration, hintColor));
    }

    private IEnumerator HighLightRoutine(float hintHighlightDuration, Color hintColor)
    {
        if (_backgroundSprite != null)
        {
            Color prevColor = _backgroundSprite.color;
            _backgroundSprite.color = hintColor; // Đặt màu nền thành màu gợi ý
            yield return new WaitForSeconds(hintHighlightDuration);
            _backgroundSprite.color = prevColor; // Đặt lại màu nền về màu gốc
        }
        _highlightCoroutine = null; // Đặt lại coroutine để có thể bắt đầu một lần nữa nếu cần
    }

    public void SetPosition(Vector2 position)
    {
        transform.position = position;
    }
    public Vector2 GetPosition()
    {
        return transform.position;
    }
    private void MoveTo(Vector2 targetPosition, float duration)
    {
        if (_moveInitCoroutine != null)
        {
            StopCoroutine(_moveInitCoroutine);
        }
        _moveInitCoroutine = StartCoroutine(Utilities.MoveFastToSlow(transform, transform.position, targetPosition, duration));
    }

    public void EffectShow(float timeDelay, Vector2 targetPosition, float duration)
    {
        StartCoroutine(Utilities.DelayThenDo(timeDelay, () =>
        {
            MoveTo(targetPosition, duration);
        }));
    }
}