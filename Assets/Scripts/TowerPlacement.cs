using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.InputSystem;

public class TowerPlacement : MonoBehaviour
{
    public Transform controller;
    public LayerMask placementMask;

    public GameObject towerPrefab;
    private GameObject ghost;
    public NavMeshSurface surface;

    public Material validMat;
    public Material invalidMat;

    public float maxDistance = 10f;

    public InputActionProperty placeAction;

    void Start()
    {
        CreateGhost();
    }

    void Update()
    {
        if (ghost == null) return;
        if(towerPrefab == null) return;

        UpdateGhost();

        if (placeAction.action.WasPressedThisFrame())
        {
            TryPlace();
        }
    }

    void CreateGhost()
    {
        ghost = Instantiate(towerPrefab);

        foreach (var col in ghost.GetComponentsInChildren<Collider>())
            col.enabled = false;

        SetMaterial(validMat);
        ghost.SetActive(true);
        Debug.Log("CREATED GHOST");
    }

    void UpdateGhost()
    {
        Ray ray = new Ray(controller.position, controller.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance, placementMask))
        {
            ghost.SetActive(true);

            Vector3 pos = hit.point;
            pos.x = Mathf.Round(pos.x);
            pos.z = Mathf.Round(pos.z);

            ghost.transform.position = pos;

            if (IsValidPosition())
                SetMaterial(validMat);
            else
                SetMaterial(invalidMat);
        }
        else
        {
            ghost.SetActive(false);
        }
    }

    bool IsValidPosition()
    {
        Collider[] cols = Physics.OverlapSphere(ghost.transform.position, 0.8f);

        foreach (var col in cols)
        {
            if (col.CompareTag("Tower"))
                return false;
        }

        return true;
    }

    void TryPlace()
    {
        if (!ghost.activeSelf) return;
        if (!IsValidPosition()) return;

        Instantiate(towerPrefab, ghost.transform.position, Quaternion.identity);
        towerPrefab = null;
        ghost.SetActive(false);
    }

    void SetMaterial(Material mat)
    {
        foreach (var r in ghost.GetComponentsInChildren<Renderer>())
        {
            r.material = mat;
        }
    }

    public void SelectTower(GameObject prefab)
    {
        towerPrefab = prefab;

        if (ghost != null)
            Destroy(ghost);

        CreateGhost();
    }
}