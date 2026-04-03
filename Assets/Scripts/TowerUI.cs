using UnityEngine;

public class TowerUI : MonoBehaviour
{
    public TowerPlacement placement;

    public GameObject rangedTower;
    public GameObject wallTower;
    public GameObject meleeTower;

    public void SelectRanged()
    {
        placement.SelectTower(rangedTower);
        Debug.Log("RANGED");
    }

    public void SelectWall()
    {
        placement.SelectTower(wallTower);
    }

    public void SelectMelee()
    {
        placement.SelectTower(meleeTower);
    }
}