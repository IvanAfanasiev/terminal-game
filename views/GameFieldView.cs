using Terminal.Gui;

class GameFieldView : BaseView
{
    private readonly GameField field;
    private readonly Player player;

    public GameFieldView(GameField field, Player player)
    {
        this.field = field;
        this.player = player;

        Width = field.width + 2;
        Height = field.height + 2;
        CanFocus = true;
    }

    public override void Redraw(Rect bounds)
    {
        // reset color
        Driver.SetAttribute(ColorScheme.Normal);
        SetColor(ConsoleColor.Gray);
        // top border
        Move(0, 0);
        Driver.AddRune('╔');
        for (int i = 0; i < field.width; i++)
            Driver.AddRune('═');
        Driver.AddRune('╗');

        for (int y = 0; y < field.height; y++)
        {
            Move(0, y + 1);
            Driver.AddRune('║');

            for (int x = 0; x < field.width; x++)
            {
                var cell = field.GetCell(x, y);
                var pos = player.GetPosition();

                if ((int)pos.X == x && (int)pos.Y == y)
                {
                    SetColor(player.skin.color);
                    Driver.AddRune(player.skin.symbol);
                }
                else
                {
                    SetColor(cell.skin.color);
                    Driver.AddRune(cell.skin.symbol);
                }
            }

            Driver.SetAttribute(ColorScheme.Normal);
            SetColor(ConsoleColor.Gray);
            Driver.AddRune('║');
        }

        // bottom border
        SetColor(ConsoleColor.Gray);
        Move(0, field.height + 1);
        Driver.AddRune('╚');
        for (int i = 0; i < field.width; i++)
            Driver.AddRune('═');
        Driver.AddRune('╝');
    }
}
