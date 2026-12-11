using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LevelSystem.UI
{
  [RequireComponent(typeof(Button))]
  public class DifficultyButton : MonoBehaviour
  {
    [SerializeField] private Image background;
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private TextMeshProUGUI description;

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
      }

      SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
      _selected = selected;
    }
  }
}