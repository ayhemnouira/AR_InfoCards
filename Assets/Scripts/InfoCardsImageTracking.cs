using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class InfoCardsImageTracking : MonoBehaviour
{
    public ARTrackedImageManager trackedImageManager;
    public GameObject cardOverlayPrefab;

    // imageName -> instance overlay
    private Dictionary<string, GameObject> spawnedOverlays = new Dictionary<string, GameObject>();

    // imageName -> ConceptInfo
    private Dictionary<string, ConceptInfo> concepts = new Dictionary<string, ConceptInfo>();

    private void Awake()
    {
        // Initialize concepts with algorithm theme
        concepts["BubbleSort"] = new ConceptInfo(
            "Bubble Sort",
            "Algorithm",
            "Simple sorting algorithm that repeatedly steps through the list, compares adjacent elements and swaps them if they're in the wrong order.",
            "Time Complexity: O(n²) in worst and average cases, O(n) in best case when already sorted. Space Complexity: O(1). It's a stable sorting algorithm but inefficient for large datasets.",
            "Example: Sorting a small list of student exam scores (10-20 elements) where simplicity is more important than performance.",
            DifficultyLevel.Beginner
        );

        concepts["REST_API"] = new ConceptInfo(
            "REST API",
            "Web Development",
            "RESTful API is an architectural style for designing networked applications using HTTP requests to access and manipulate data.",
            "Uses standard HTTP methods: GET (retrieve), POST (create), PUT (update), DELETE (remove). Stateless communication where each request contains all necessary information. Resources are identified by URIs.",
            "Example: A mobile todo list app communicating with a backend server - GET /api/todos to fetch tasks, POST /api/todos to create new ones.",
            DifficultyLevel.Intermediate
        );

        concepts["Singleton"] = new ConceptInfo(
            "Singleton Pattern",
            "Design Pattern",
            "A creational design pattern that ensures a class has only one instance and provides a global point of access to it.",
            "Implemented by making the constructor private and providing a static method to access the instance. Common in game development for managers (GameManager, AudioManager). Can make testing difficult and introduces global state.",
            "Example: A GameManager in Unity that persists across scenes and manages game state, player data, and scene transitions.",
            DifficultyLevel.Advanced
        );
    }

    private void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    private void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (ARTrackedImage img in args.added)
        {
            SpawnOrUpdate(img);
        }

        foreach (ARTrackedImage img in args.updated)
        {
            SpawnOrUpdate(img);
        }

        foreach (ARTrackedImage img in args.removed)
        {
            string name = img.referenceImage.name;
            if (spawnedOverlays.ContainsKey(name))
            {
                spawnedOverlays[name].SetActive(false);
            }
        }
    }

    private void SpawnOrUpdate(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        if (!spawnedOverlays.ContainsKey(imageName))
        {
            // Instantiate a new overlay on this image
            GameObject overlay = Instantiate(cardOverlayPrefab, trackedImage.transform);
            spawnedOverlays[imageName] = overlay;

            // Inject the data
            if (concepts.ContainsKey(imageName))
            {
                ConceptInfo info = concepts[imageName];
                InfoCardUI ui = overlay.GetComponent<InfoCardUI>();
                if (ui != null)
                {
                    ui.SetConcept(info);
                }
            }
        }

        GameObject instance = spawnedOverlays[imageName];
        instance.transform.position = trackedImage.transform.position;
        instance.transform.rotation = trackedImage.transform.rotation;
        instance.SetActive(trackedImage.trackingState == TrackingState.Tracking);
    }
}