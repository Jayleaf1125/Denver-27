using UnityEngine;
using System.Collections.Generic;

public class CombatClassSystem : MonoBehaviour, IIntialize
{
    CombatClass _selectedClass;
    List<CombatClass> _availableClasses = new();

    StatsSO _stats;

    public CombatClass SelectedClass => _selectedClass;

    public void Intialize(StatsSO stats)
    {
        _stats = stats;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _selectedClass = null;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   public void SwitchClass(CombatClassType newClass)
   {
        if (_availableClasses.Count != 0)
        {
            CombatClass foundClass = _availableClasses.Find(x => x.ClassType == newClass) ?? null;

            if (foundClass != null && foundClass != _selectedClass)
            {
                Debug.Log("Found Class Successful");
                if (_selectedClass != null) _selectedClass.RemoveClassStatBuff(_stats);
                _selectedClass = foundClass;
                _selectedClass.AddClassStatBuff(_stats);
            } else {
                Debug.Log("Found Class Unsuccessful");
            }
        }
    }

    public void AddClass(CombatClassType combatClass)
    {
        switch(combatClass)
        {
            case CombatClassType.Breacher:
                Breacher b = new Breacher();
                _availableClasses.Add(b);
                Debug.Log("Added Breacher Class");
                break;
        }
    }
}
