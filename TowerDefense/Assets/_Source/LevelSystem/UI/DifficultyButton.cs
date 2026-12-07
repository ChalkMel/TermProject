using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LevelSystem.UI
{
  [RequireComponent(typeof(Button))]
  public class DifficultyButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
  {
    [SerializeField] private Image background;
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private Color normalColor   = new(0.15f, 0.18f, 0.22f, 1f);
    [SerializeField] private Color hoverColor    = new(0.22f, 0.27f, 0.32f, 1f);
    [SerializeField] private Color selectedColor = new(0.30f, 0.55f, 0.35f, 1f);
    [SerializeField] private Color accentColor   = new(0.9f, 0.85f, 0.5f, 1f);

    private Button _button;
    private bool _selected;
    private DifficultyConfig _config;

    public DifficultyConfig Config => _config;
    public event Action<DifficultyConfig> Clicked;

    private void Awake()
    {
      _button = GetComponent<Button>();
      _button.onClick.AddListener(() => Clicked?.Invoke(_config));
    }

    public void Bind(DifficultyViewModel vm)
    {
      _config = vm.Config;

      if (label != null) label.text = vm.Label;

      if (description != null)
      {
        description.text = vm.Description;
        if (accentColor.a > 0f) description.color = accentColor;
      }

      SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
      _selected = selected;
      if (background != null)
        background.color = selected ? selectedColor : normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
      if (!_selected && background != null) background.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
      if (!_selected && background != null) background.color = normalColor;
    }
  }
}