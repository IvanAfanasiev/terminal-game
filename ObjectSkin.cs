class ObjectSkin
{
    public char symbol;
    public ConsoleColor color;

    public ObjectSkin()
    {
        symbol = '■';
        color = ConsoleColor.White;
    }

    public ObjectSkin(char symbol, ConsoleColor color)
    {
        this.symbol = symbol;
        this.color = color;
    }
}