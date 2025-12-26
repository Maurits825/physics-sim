
public class WavePhysics
{
    public Node[][] nodes;
    public int gridSize;

    private float totalDeltaTime = 0f;
    private SimProperties simProperties;

    public void Initialize(SimProperties props)
    {
        simProperties = props;
        totalDeltaTime = 0f;

        gridSize = 50;
        nodes = new Node[gridSize][];
        for (int x = 0; x < gridSize; x++)
        {
            nodes[x]= new Node[gridSize];
            for (int y = 0; y < gridSize; y++)
            {
                Node n = new Node(x, y);
                nodes[x][y] = n;
            }
        }

        //add neighbor nodes
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                Node n = nodes[x][y];
                //check all 8 directions
                if (x > 0) n.neighborNodes.Add(nodes[x - 1][y]);
                if (x < gridSize - 1) n.neighborNodes.Add(nodes[x + 1][y]);
                if (y > 0) n.neighborNodes.Add(nodes[x][y - 1]);
                if (y < gridSize - 1) n.neighborNodes.Add(nodes[x][y + 1]);

                //kinda messes stuff up, maybe just do distance based?
                //if (x > 0 && y > 0) n.neighborNodes.Add(nodes[x - 1][y - 1]);
                //if (x < gridSize - 1 && y > 0) n.neighborNodes.Add(nodes[x + 1][y - 1]);
                //if (x > 0 && y < gridSize - 1) n.neighborNodes.Add(nodes[x - 1][y + 1]);
                //if (x < gridSize - 1 && y < gridSize - 1) n.neighborNodes.Add(nodes[x + 1][y + 1]);
            }
        }

        for (int x = 10; x < gridSize-10; x++)
        {
            nodes[x][0].height = 10f;
            nodes[x][0].velocity = 0.5f;
        }

        for (int x = 10; x < gridSize-10; x++)
        {
            nodes[x][gridSize-1].height = 10f;
            nodes[x][gridSize-1].velocity = 0.5f;
        }
        //nodes[15][15].height = 2f;
        //nodes[15][14].height = 2f;
        //nodes[14][15].height = 2f;
        //nodes[14][14].height = 2f;
    }

    public void Tick(float deltaTime)
    {
        totalDeltaTime += deltaTime;
        float tickPerDeltaTime = simProperties.timeStep / simProperties.gameSpeed;

        if (totalDeltaTime >= tickPerDeltaTime && simProperties.gameSpeed > 0)
        {
            while (totalDeltaTime >= tickPerDeltaTime)
            {
                totalDeltaTime -= tickPerDeltaTime;

                for (int x = 0; x < gridSize; x++)
                {
                    for (int y = 0; y < gridSize; y++)
                    {
                        Node node = nodes[x][y];
                        float force = node.CalculateForce();
                        float delatV = force * simProperties.timeStep;
                        node.velocity += delatV;
                        node.nextHeight = node.height + node.velocity * simProperties.timeStep;
                    }
                }

                for (int x = 0; x < gridSize; x++)
                {
                    for (int y = 0; y < gridSize; y++)
                    {
                        nodes[x][y].height = nodes[x][y].nextHeight; 
                    }
                }
            }
        }
    }
}
