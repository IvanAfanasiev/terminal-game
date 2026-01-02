class GameField
{
    public int width { get; }
    public int height { get; }

    private GameObject[,] field;
    private readonly GameObject emptyCell =
        new GameObject("empty", 0, new ObjectSkin(' ', ConsoleColor.Black));

    public GameField(int width, int height)
    {
        this.width = width;
        this.height = height;
        field = new GameObject[width, height];
        Initialize();
    }

    void Initialize()
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                field[x, y] = emptyCell;

        Random rand = new Random();
        for (int i = 0; i < 5; i++)
        {
            int x = rand.Next(2, width - 2);
            int y = rand.Next(2, height - 2);

            if (field[x, y] == emptyCell)
            {
                field[x, y] = rand.Next(0, 2) == 0
                    ? new GameObject("Water", 1, 1,
                        new ObjectSkin('~', ConsoleColor.Blue))
                    : new GameObject("Star", 2, 1,
                        new ObjectSkin('*', ConsoleColor.Yellow));
            }
        }
    }

    public GameObject GetCell(int x, int y) => field[x, y];

    public void ClearCell(int x, int y)
    {
        field[x, y] = emptyCell;
    }

    public void CheckInteraction(Player player)
    {
        var pos = player.GetPosition();
        int x = (int)pos.X;
        int y = (int)pos.Y;

        if (field[x, y] != emptyCell)
        {
            player.InteractWithObject(field[x, y]);
            field[x, y] = emptyCell;
        }
    }
}
