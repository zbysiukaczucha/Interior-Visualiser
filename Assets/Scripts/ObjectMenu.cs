using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.XR.Templates.AR;
using Unity.XR.CoreUtils;

public class ObjectMenu : MonoBehaviour
{
    [SerializeField]
    List<GameObject> buttonObjects = new List<GameObject>();

    [SerializeField]
    GameObject[] objectPrefabs;

    [SerializeField]
    GameObject buttonPrefab;

    [SerializeField]
    GameObject container;

    [SerializeField]
    ARTemplateMenuManager templateMenuManager;

    [SerializeField]
    ObjectSpawner objectSpawner;

    private void Start()
    {
        Setup();
        CreateButtons();
    }

    // Za³adowanie prefabów i ustawienie ObjectSpawnera
    public void Setup()
    {
        objectPrefabs = LoadObjectPrefabs();
        if (objectSpawner == null)
        {
            objectSpawner = GameObject.FindGameObjectWithTag("ObjectSpawner").GetComponent<ObjectSpawner>();
        }
        objectSpawner.objectPrefabs = objectPrefabs.ToList();
    }

    public void CreateButtons()
    {
        // Utworzenie buttona dla ka¿dego wczytanego prefaba
        foreach (GameObject obj in objectPrefabs)
        {
            // Tworzenie buttona z buttonPrefab
            GameObject newButton = Instantiate(buttonPrefab, container.transform);
            buttonObjects.Add(newButton);
            newButton.GetNamedChild("SelectionBox").SetActive(false);

            // Ustawianie ikony buttona
            Sprite icon = Resources.Load<Sprite>($"ObjectIcons/{obj.name}");

            // W przypadku braku odpowiadaj¹cej ikony w folderze ustawiona jest defaultowa pusta
            // ikona (¿eby obiekt by³ mimo wszystko dostêpny w menu)
            if (icon == null)
                icon = Resources.Load<Sprite>($"ObjectIcons/Empty2");

            Image objectImage = newButton.GetNamedChild("ObjectIcon").GetComponent<Image>();
            if (objectImage != null && icon != null)
                objectImage.sprite = icon;
        }

        // Dodanie dzia³añ OnClick
        for (int i = 0; i < buttonObjects.Count; i++)
        {
            int index = i;  // kopia bo inaczej ustawia ten sam indeks dla wszystkich obiektów
            GameObject currentButtonObj = buttonObjects[index];
            Button button = currentButtonObj.GetComponent<Button>();
            button.onClick.AddListener(() => DeselectAllOtherButtons(currentButtonObj));  // wy³¹cza SelectionBox w innych przyciskach
            button.onClick.AddListener(() => templateMenuManager.SetObjectToSpawn(index));  // ustawia obiekt w spawnerze
        }
    }

    public GameObject[] LoadObjectPrefabs()
    {
        return Resources.LoadAll<GameObject>("ObjectPrefabs");
    }

    public void DeselectAllOtherButtons(GameObject currentButtonObj)
    {
        foreach (GameObject otherObject in buttonObjects)
        {
            // Pomiñ obecny button
            if(otherObject == currentButtonObj) continue;

            GameObject selectionBox = otherObject.GetNamedChild("SelectionBox");
            if(selectionBox != null)
                selectionBox.SetActive(false);

        }
    }


}
