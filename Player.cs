using System.Numerics;

class Player: GameObject
{
    public int score { get; set; }
    public int health;
    Vector2 position;

    public float speed { get; set; } = 0.5f;
    public float reloadTime = 1.0f;
    public float currentReloadTime;

    public Player(string name, ObjectSkin skin) : base(name, 0, skin)
    {
        this.score = 0;
        this.health = 10;
    }


    public Vector2 GetPosition()
    {
        return position;
    }
    public Vector2 MoveTo(Direction dir)
    {
        if (dir == Direction.OnPlace) return position;
        Vector2 offset = Vector2.Zero;
        switch (dir)
        {
            case Direction.Up: offset = new Vector2(0, -1); break;
            case Direction.Down: offset = new Vector2(0, 1); break;
            case Direction.Left: offset = new Vector2(-1, 0); break;
            case Direction.Right: offset = new Vector2(1, 0); break;
        }
        position += offset;
        currentReloadTime = 0;
        return position;
    }

    public void InteractWithObject(GameObject obj)
    {
        var interaction = obj.Interact();
        if (interaction != null)
            interaction(this);
    }

    public void AddScore(int points)
    {
        this.score += points;
        this.speed += 0.5f;
    }
    public void GetDamage(int damage)
    {
        this.health -= damage;
    }

    public bool CanMove()
    {
        return currentReloadTime >= reloadTime;
    }
    internal void RestoreStamina(TimeSpan renderInterval)
    {
        currentReloadTime += (float)renderInterval.TotalSeconds * speed;
        if (currentReloadTime > reloadTime)
            currentReloadTime = reloadTime;
    }
}