using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpawnersView<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] private Spawner<T> _spawner;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private string _objectName;

    private void OnEnable()
    {
        _spawner.StatsUpdate += UpdateView;
    }

    private void OnDisable()
    {
        _spawner.StatsUpdate -= UpdateView;
    }

    private void UpdateView()
    {
        if (_text != null)
        {
            _text.text = $"Обьектов {_objectName}\n" +
                $"Всего заспавнилось:{_spawner.TotalSpawnedCount}\n" +
                $"Количество созданных:{_spawner.TotalCreatedCount}\n" +
                $"Сейчас на сцене:{_spawner.ActiveObjectsCount}";
        }
    }
}
