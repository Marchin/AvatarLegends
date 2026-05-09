using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CharacterElement : MonoBehaviour, IDataUIElement<PC>
{
    [SerializeField] private TextMeshProUGUI _name;
    [SerializeField] private TextMeshProUGUI _masteries;
    [SerializeField] private TextMeshProUGUI _playbook;

    public void Populate(PC data) {
        _name.text = data.Name;
        _playbook.text = data.Playbook;
    }
}
