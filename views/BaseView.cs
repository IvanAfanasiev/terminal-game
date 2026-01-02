using Terminal.Gui;
using TuiAttribute = Terminal.Gui.Attribute;

class BaseView : View
{
    public BaseView()
    {
        CanFocus = true;
    }

    public void SetColor(ConsoleColor color)
    {
        Driver.SetAttribute(
            new TuiAttribute(ToTuiColor(color), Color.Black)
        );
    }

    private Color ToTuiColor(ConsoleColor color) =>
        color switch
        {
            ConsoleColor.Blue => Color.Blue,
            ConsoleColor.Yellow => Color.BrightYellow,
            ConsoleColor.Green => Color.Green,
            ConsoleColor.Red => Color.Red,
            _ => Color.Gray
        };
}