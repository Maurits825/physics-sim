using UnityEngine;

public class NodeRender
{
	//hold some array
	public GameObject[][] nodeObjects;
	public int gridSize; //TODO set this
	
	public void Initialize(Node[][] nodes)
	{
		gridSize = nodes.Length;
		nodeObjects = new GameObject[gridSize][];
		for (int x = 0; x < gridSize; x++)
		{
			nodeObjects[x] = new GameObject[gridSize];
			for (int y = 0; y < gridSize; y++)
			{
				GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				Node n = nodes[x][y];
				obj.transform.position = new Vector3(n.position.x, 0, n.position.y);
				obj.transform.localScale = Vector3.one * 0.5f;

				nodeObjects[x][y] = obj;
			}
		}
	}
	
    public void Render(Node[][] nodes)
	{
		for (int x = 0; x < gridSize; x++)
		{
			for (int y = 0; y < gridSize; y++)
			{
				nodeObjects[x][y].transform.position = new Vector3(nodes[x][y].position.x, nodes[x][y].height, nodes[x][y].position.y);
			}
		}
	}
		
}
