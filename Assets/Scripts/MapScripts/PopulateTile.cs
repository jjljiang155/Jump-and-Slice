using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopulateTile : MonoBehaviour
{
    //which enemy to spawn
    public List<int> enemyNum = new List<int>();
    public int tileType;
    public int treeChance;                  //1 is equal to 100%, the higher the number the lower the chance
    float xOffset = -8.6579f;
    float zOffset = -14.9848f;

    public GameObject innerpad;

    public List<GameObject> bigObjects = new List<GameObject>();

    void Start()
    {
        Populate();
        GeneratePad();
    }
    public void GeneratePad()
    {
        //Create object to place tiles in
        GameObject tileHolder = new GameObject();
        tileHolder.name = "InnerPadHolder";
        //instaniate variables
        GameObject curTile;
        Vector3 spawnPoint = Vector3.zero;
        float yVal = 12;
        
        float innerXOffset =  .86f;
        float innerZOffset =  .86f * 1.75f;
        float x = 0;
        float z = (zOffset * .5f);
        float yOffset = .2f;
        float heightVarient = .4f;

        //Place first tile
        curTile = Instantiate(innerpad, spawnPoint, Quaternion.identity);
        curTile.transform.Rotate(90, 0, 0);
        curTile.transform.parent = tileHolder.transform;
        curTile.transform.localPosition =  new Vector3(x, yVal, z - innerZOffset);
        curTile.name = 0 + " " + 0;

        tileHolder.transform.parent = this.transform;
        tileHolder.transform.localPosition = Vector3.zero;

        int counter = 1;
        int colAmount = 0;
        float curXOffset = 0;
            float curZOffset = 0;

        //Loop through rows and columns placing tiles
        for (int row = 0; row < 14; row++)
        {
            if(row <= 1)
            {
                colAmount += 2;
                curXOffset = innerXOffset * row * 3f;
            }
            else if(row <=3)
            {
                colAmount += 3;
                curXOffset = innerXOffset * row * 3f;
            }
            else if(row > 3 && row < 10)
            {
                colAmount = row % 2 == 0 ? 9 : 10;
                curXOffset= row % 2 == 0 ? innerXOffset * 3 * 3f - innerXOffset : innerXOffset * 3 * 3f;
            }
            else if (row == 10){
                colAmount = 7;
                curXOffset = innerXOffset * 5 + innerXOffset;
            }
            else if (row == 11){
                colAmount -= 3;
                curXOffset = innerXOffset * counter * 3f;
                counter-=1;
            }
            else{
                colAmount -= 3;
                curXOffset = innerXOffset * counter;
            }

            for ( int col = colAmount; col > 0; col--)
            {
                //curXOffset is increased each time this loop runs, while curZOffset stays the same. Random y value is generated
                spawnPoint = this.transform.position;
                curTile = Instantiate(innerpad, spawnPoint, Quaternion.identity);
                curTile.transform.Rotate(90, 0, 0);
                curTile.transform.parent = tileHolder.transform;
                
                curTile.transform.localPosition = x % 2 == 0 ?  new Vector3(curXOffset, yVal+ UnityEngine.Random.Range(-heightVarient, heightVarient), curZOffset) : new Vector3(curXOffset, yVal+ UnityEngine.Random.Range(-heightVarient, heightVarient), curZOffset);
                curTile.name = row + " " + col;

                tileHolder.transform.parent = this.transform;
                tileHolder.transform.localPosition = Vector3.zero;

                //Add tile to EnemySpawnController tile list
                //EnemySpawnController.allTiles.Add(curTile);

                curXOffset -= (innerXOffset * 2);
            }

            curXOffset = x * row;
            curZOffset = z+(innerZOffset * row);
        }

        
        //Give gameController tileholder
        //GameController.tileHolder = tileHolder;

        //StartCoroutine(BuildNavMesh());
    }
    void Populate()
    {
        //Chance for trees to spawn on tile
        if (Random.Range(0, treeChance) == 0)
        {
            //Random amount of trees to spawn on tiles
            int treeAmount;
            if (tileType == 3) treeAmount = 1;
            else treeAmount = Random.Range(1, 5);

            Vector3 spawnLoc = Vector3.zero;
            Vector3 randomPoint;
            //Loop through amount of requested trees and place them
            for (int i = 0; i < treeAmount; i++)
            {
                //Find a random point inside circle with the same radius of tile, then add it the tiles position to make sure it's in the right location
                //positions z and y are switched to account for the rotation of the tiles
                randomPoint = ((Vector3)Random.insideUnitCircle * Mathf.Abs(xOffset)) + new Vector3(transform.position.x, transform.position.z, transform.position.y);
                //Since points were found using a 2d circle with the wrong rotation, the y value was put inplace of the z value.
                //Actual y value is adjusted so tree spawns ontop of tile
                if(tileType == 0) spawnLoc = new Vector3(randomPoint.x, 11f + transform.position.y, randomPoint.y);
                else if(tileType == 1) spawnLoc = new Vector3(randomPoint.x, 11f + transform.position.y, randomPoint.y);
                else if(tileType == 3) spawnLoc = new Vector3(randomPoint.x, 11f + transform.position.y, randomPoint.y);

                GameObject curTree = Instantiate(bigObjects[Random.Range(0, bigObjects.Count)], spawnLoc, Quaternion.identity);
                curTree.transform.parent = transform;
            }
        }
    }
}
