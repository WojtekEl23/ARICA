using System;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit.Utilities;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.UI;

namespace UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets
{
    public class ObjectSpawner : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("The camera that objects will face when spawned. If not set, defaults to the main camera.")]
        Camera m_CameraToFace;

        public Camera cameraToFace
        {
            get
            {
                EnsureFacingCamera();
                return m_CameraToFace;
            }
            set => m_CameraToFace = value;
        }

        [SerializeField]
        [Tooltip("The list of prefabs available to spawn.")]
        List<GameObject> m_ObjectPrefabs = new List<GameObject>();

        public List<GameObject> objectPrefabs
        {
            get => m_ObjectPrefabs;
            set => m_ObjectPrefabs = value;
        }

        [SerializeField]
        [Tooltip("Optional prefab to spawn for each spawned object. Use a prefab with the Destroy Self component to make " +
            "sure the visualization only lives temporarily.")]
        GameObject m_SpawnVisualizationPrefab;

        public GameObject spawnVisualizationPrefab
        {
            get => m_SpawnVisualizationPrefab;
            set => m_SpawnVisualizationPrefab = value;
        }

        [SerializeField]
        [Tooltip("The index of the prefab to spawn. If outside the range of the list, this behavior will select " +
            "a random object each time it spawns.")]
        int m_SpawnOptionIndex = -1;

        public int spawnOptionIndex
        {
            get => m_SpawnOptionIndex;
            set => m_SpawnOptionIndex = value;
        }

        public bool isSpawnOptionRandomized => m_SpawnOptionIndex < 0 || m_SpawnOptionIndex >= m_ObjectPrefabs.Count;

        [SerializeField]
        [Tooltip("Whether to only spawn an object if the spawn point is within view of the camera.")]
        bool m_OnlySpawnInView = true;

        public bool onlySpawnInView
        {
            get => m_OnlySpawnInView;
            set => m_OnlySpawnInView = value;
        }

        [SerializeField]
        [Tooltip("The size, in viewport units, of the periphery inside the viewport that will not be considered in view.")]
        float m_ViewportPeriphery = 0.15f;

        public float viewportPeriphery
        {
            get => m_ViewportPeriphery;
            set => m_ViewportPeriphery = value;
        }

        [SerializeField]
        [Tooltip("When enabled, the object will be rotated about the y-axis when spawned by Spawn Angle Range, " +
            "in relation to the direction of the spawn point to the camera.")]
        bool m_ApplyRandomAngleAtSpawn = true;

        public bool applyRandomAngleAtSpawn
        {
            get => m_ApplyRandomAngleAtSpawn;
            set => m_ApplyRandomAngleAtSpawn = value;
        }

        [SerializeField]
        [Tooltip("The range in degrees that the object will randomly be rotated about the y axis when spawned, " +
            "in relation to the direction of the spawn point to the camera.")]
        float m_SpawnAngleRange = 45f;

        public float spawnAngleRange
        {
            get => m_SpawnAngleRange;
            set => m_SpawnAngleRange = value;
        }

        [SerializeField]
        [Tooltip("Whether to spawn each object as a child of this object.")]
        bool m_SpawnAsChildren;

        public bool spawnAsChildren
        {
            get => m_SpawnAsChildren;
            set => m_SpawnAsChildren = value;
        }

        public event Action<GameObject> objectSpawned;

        [Header("UI Elements")]
        [SerializeField] private GameObject uiCanvasPrefab; // Assign your UI Canvas prefab
        [SerializeField] private Toggle showInfoButtonToggle;
        [SerializeField] private GameObject infoPanel; // Assign the UI panel in the inspector
        [SerializeField] private Text infoText; // Assign the Text UI element
        [SerializeField] private Image InfoImage;
        [SerializeField] private Sprite HospitalImage;
        [SerializeField] private Sprite DataImage;
        [SerializeField] private Sprite RenewableImage;
        [SerializeField] private Sprite BatteryImage;
        [SerializeField] private GameObject otherButton1;
        [SerializeField] private GameObject otherButton2;
        [SerializeField] private GameObject HospitalButton;
        [SerializeField] private GameObject DataButton;
        [SerializeField] private GameObject RenewableButton;
        [SerializeField] private GameObject BatteryButton;



        private GameObject spawnedObject; // Store reference to the spawned object
        private GameObject spawnedCanvas;

        void Awake()
        {
            EnsureFacingCamera();
        }

        void EnsureFacingCamera()
        {
            if (m_CameraToFace == null)
                m_CameraToFace = Camera.main;
        }

        public void RandomizeSpawnOption()
        {
            m_SpawnOptionIndex = -1;
        }

        public bool TrySpawnObject(Vector3 spawnPoint, Vector3 spawnNormal)
        {
            if (spawnedObject != null)
            {
                Debug.Log("An object is already spawned. Only one object allowed.");
                return false;
            }

            var objectIndex = isSpawnOptionRandomized ? UnityEngine.Random.Range(0, m_ObjectPrefabs.Count) : m_SpawnOptionIndex;
            spawnedObject = Instantiate(m_ObjectPrefabs[objectIndex]);
            if (m_SpawnAsChildren)
                spawnedObject.transform.parent = transform;

            spawnedObject.transform.position = spawnPoint;
            EnsureFacingCamera();

            var facePosition = m_CameraToFace.transform.position;
            var forward = facePosition - spawnPoint;
            BurstMathUtility.ProjectOnPlane(forward, spawnNormal, out var projectedForward);
            spawnedObject.transform.rotation = Quaternion.LookRotation(projectedForward, spawnNormal);

            if (m_ApplyRandomAngleAtSpawn)
            {
                var randomRotation = UnityEngine.Random.Range(-m_SpawnAngleRange, m_SpawnAngleRange);
                spawnedObject.transform.Rotate(Vector3.up, randomRotation);
            }

            if (m_SpawnVisualizationPrefab != null)
            {
                var visualizationTrans = Instantiate(m_SpawnVisualizationPrefab).transform;
                visualizationTrans.position = spawnPoint;
                visualizationTrans.rotation = spawnedObject.transform.rotation;
            }

            if (uiCanvasPrefab != null)
            {
                spawnedCanvas = Instantiate(uiCanvasPrefab, spawnedObject.transform);
                spawnedCanvas.transform.localPosition = new Vector3(-0.2f, 0.5f, -0.2f); // Adjust height
                spawnedCanvas.transform.localScale = Vector3.one * 0.01f; // Fix UI scaling

                // Make the UI always face the camera
                spawnedCanvas.transform.LookAt(m_CameraToFace.transform);
                spawnedCanvas.transform.Rotate(0, 180, 0); // Adjust rotation

                Button infoButton = spawnedCanvas.GetComponentInChildren<Button>();
                if (infoButton != null)
                {
                    infoButton.onClick.AddListener(() => ShowModelInfo(spawnedObject));



                }
            }




            objectSpawned?.Invoke(spawnedObject);
            return true;
        }

        void ShowModelInfo(GameObject model)
        {
            if (infoPanel != null && infoText != null)
            {
                InfoImage.gameObject.SetActive(false);
                infoPanel.SetActive(true);
                Debug.Log("Info Panel Activated");

                if (otherButton1 != null) otherButton1.gameObject.SetActive(false);
                if (otherButton2 != null) otherButton2.gameObject.SetActive(false);
                
            }
            else
            {
                Debug.LogError("infoPanel or infoText is not assigned in the Inspector!");
            }
        }

        public void OpenDetailPanel(int buttonNumber)
        {
            if (infoPanel != null)
            {
                infoPanel.SetActive(true);  // Show the panel
                

                // Update text and image based on button clicked
                switch (buttonNumber)
                {
                    case 1:
                        
                        infoText.text = "The model powers the hospital, once each power source has run out. The hospital backup generator will then activate. This generator only provides 30 minutes of use and after the 30 minutes it will run out of energy";
                        InfoImage.sprite = HospitalImage;
                        InfoImage.gameObject.SetActive(true);

                        if (HospitalButton != null)
                            HospitalButton.SetActive(false);
                            
                        else
                            Debug.LogError("HospitalButton is not assigned!");

                        if (DataButton != null)
                            DataButton.SetActive(false);
                        else
                            Debug.LogError("DataButton is not assigned!");

                        if (RenewableButton != null)
                            RenewableButton.SetActive(false);
                        else
                            Debug.LogError("RenewableButton is not assigned!");

                        if (BatteryButton != null)
                            BatteryButton.SetActive(false);
                        else
                            Debug.LogError(" BatteryButton is not assigned!");
                        break;
                    case 2:
                        infoText.text = "The model powers the hospital, once each power source has run out. The hospital backup generator will then activate. This generator only provides 30 minutes of use and after the 30 minutes it will run out of energy";
                        InfoImage.sprite = RenewableImage;
                        InfoImage.gameObject.SetActive(true);

                        if (HospitalButton != null)
                            HospitalButton.SetActive(false);

                        else
                            Debug.LogError("HospitalButton is not assigned!");

                        if (DataButton != null)
                            DataButton.SetActive(false);
                        else
                            Debug.LogError("DataButton is not assigned!");

                        if (RenewableButton != null)
                            RenewableButton.SetActive(false);
                        else
                            Debug.LogError("RenewableButton is not assigned!");

                        if (BatteryButton != null)
                            BatteryButton.SetActive(false);
                        else
                            Debug.LogError(" BatteryButton is not assigned!");
                        break;
                    case 3:
                        infoText.text = "The model powers the hospital, once each power source has run out. The hospital backup generator will then activate. This generator only provides 30 minutes of use and after the 30 minutes it will run out of energy";
                        InfoImage.sprite = DataImage;
                        InfoImage.gameObject.SetActive(true);

                        if (HospitalButton != null)
                            HospitalButton.SetActive(false);

                        else
                            Debug.LogError("HospitalButton is not assigned!");

                        if (DataButton != null)
                            DataButton.SetActive(false);
                        else
                            Debug.LogError("DataButton is not assigned!");

                        if (RenewableButton != null)
                            RenewableButton.SetActive(false);
                        else
                            Debug.LogError("RenewableButton is not assigned!");

                        if (BatteryButton != null)
                            BatteryButton.SetActive(false);
                        else
                            Debug.LogError(" BatteryButton is not assigned!");
                        
                        break;
                    case 4:
                        infoText.text = "The model powers the hospital, once each power source has run out. The hospital backup generator will then activate. This generator only provides 30 minutes of use and after the 30 minutes it will run out of energy";
                        InfoImage.sprite = BatteryImage;
                        InfoImage.gameObject.SetActive(true);

                        if (HospitalButton != null)
                            HospitalButton.SetActive(false);

                        else
                            Debug.LogError("HospitalButton is not assigned!");

                        if (DataButton != null)
                            DataButton.SetActive(false);
                        else
                            Debug.LogError("DataButton is not assigned!");

                        if (RenewableButton != null)
                            RenewableButton.SetActive(false);
                        else
                            Debug.LogError("RenewableButton is not assigned!");

                        if (BatteryButton != null)
                            BatteryButton.SetActive(false);
                        else
                            Debug.LogError(" BatteryButton is not assigned!");
                        break;

                }
            }
        }

        public void CloseInfoPanel()
        {
            if (infoPanel != null)
                infoPanel.SetActive(false);
            infoText.text = "";
            InfoImage.sprite = null;
            if (HospitalButton != null)
                HospitalButton.SetActive(true);

            else
                Debug.LogError("HospitalButton is not assigned!");

            if (DataButton != null)
                DataButton.SetActive(true);
            else
                Debug.LogError("DataButton is not assigned!");

            if (RenewableButton != null)
                RenewableButton.SetActive(true);
            else
                Debug.LogError("RenewableButton is not assigned!");

            if (BatteryButton != null)
                BatteryButton.SetActive(true);
            else
                Debug.LogError(" BatteryButton is not assigned!");
            
            if (otherButton1 != null) otherButton1.gameObject.SetActive(true);
            if (otherButton2 != null) otherButton2.gameObject.SetActive(true);

        }

        public void ToggleInfoButton(bool isOn)
        {
            if (spawnedCanvas != null)
                spawnedCanvas.SetActive(isOn);
        }

        void Start()
        {
            
            if (showInfoButtonToggle != null)
            {
                showInfoButtonToggle.onValueChanged.AddListener(ToggleInfoButton);
            }
        }

    }
}
