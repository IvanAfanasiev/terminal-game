class GameObject
{
    public string name { get; set; }
    public int id { get; set; }
    public int value { get; set; }
    public ObjectSkin skin { get; set; }

public delegate void InteractionMethod(Player player);
    public GameObject(string name, int value, ObjectSkin skin)
    {
        this.name = name;
        this.value = value;
        this.skin = skin;
    }
    public GameObject(string name, int id, int value, ObjectSkin skin)
    {
        this.name = name;
        this.id = id;
        this.value = value;
        this.skin = skin;
    }

    public InteractionMethod? Interact()
    {
        if (id == 1)//for ~
        {
            return AddPoint;
        }
        else if (id == 2)//for *
        {
            return DealDamage;
        }
        else{
            return null;
        }
    }

    void AddPoint(Player player)
    {
        player.AddScore(value);
    }
    void DealDamage(Player player)
    {
        player.GetDamage(value);
    }


    public override string ToString()
    {
        return $"{name} (Value: {value})";
    }
}